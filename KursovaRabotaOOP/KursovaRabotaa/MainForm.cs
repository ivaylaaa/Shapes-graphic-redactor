using GeometryLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.Json;
using System.Windows.Forms;

namespace GeometryProject
{
    public partial class MainForm : Form
    {
        private List<Shape> shapes = new List<Shape>();
        private Panel panelCanvas;
        private ListBox listBoxShapes;
        private Button btnRect;
        private Button btnUndo;
        private Button btnCircle;
        private Button btnRedo;
        private Button btnSave;
        private Button btnLoad;
        private Button btnStats;
        private CommandInvoker invoker = new CommandInvoker();

        private Random rng = new Random();

        public MainForm()
        {
            InitializeComponent();
            this.Text = "Геометричен Редактор";
        }

        private void btnAddCircle_Click(object sender, EventArgs e)
        {
            int x = rng.Next(20, panelCanvas.Width - 50);
            int y = rng.Next(20, panelCanvas.Height - 50);

            var circle = new Circle(x, y, 30, Color.Red);
            invoker.ExecuteCommand(new AddShapeCommand(shapes, circle));
            UpdateUI();
        }

        private void btnAddRect_Click(object sender, EventArgs e)
        {
            int x = rng.Next(10, panelCanvas.Width - 110);
            int y = rng.Next(10, panelCanvas.Height - 60);

            int width = rng.Next(40, 100);
            int height = rng.Next(30, 70);

            var rect = new GeometryLib.Rectangle(x, y, width, height, Color.Blue);
            invoker.ExecuteCommand(new AddShapeCommand(shapes, rect));
            UpdateUI();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            invoker.Undo();
            UpdateUI();
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            invoker.Redo();
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (listBoxShapes != null)
            {
                listBoxShapes.Items.Clear();
                foreach (var s in shapes) listBoxShapes.Items.Add(s.GetInfo());
            }
            panelCanvas.Invalidate();
        }

        private void InitializeComponent()
        {
            panelCanvas = new Panel();
            listBoxShapes = new ListBox();
            btnRect = new Button();
            btnUndo = new Button();
            btnCircle = new Button();
            btnRedo = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            btnStats = new Button();
            SuspendLayout();
            
            panelCanvas.BackColor = Color.White;
            panelCanvas.Location = new Point(300, 30);
            panelCanvas.Name = "panelCanvas";
            panelCanvas.Size = new Size(350, 350);
            panelCanvas.TabIndex = 5;
            panelCanvas.Paint += panelCanvas_Paint;
           
            listBoxShapes.Location = new Point(20, 200);
            listBoxShapes.Name = "listBoxShapes";
            listBoxShapes.Size = new Size(250, 144);
            listBoxShapes.TabIndex = 4;
            
            btnRect.Location = new Point(130, 30);
            btnRect.Name = "btnRect";
            btnRect.Size = new Size(94, 31);
            btnRect.TabIndex = 3;
            btnRect.Text = "Rectangle";
            btnRect.Click += btnAddRect_Click;
           
            btnUndo.Location = new Point(20, 67);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(75, 32);
            btnUndo.TabIndex = 2;
            btnUndo.Text = "Undo";
            btnUndo.Click += btnUndo_Click;
            
            btnCircle.Location = new Point(20, 30);
            btnCircle.Name = "btnCircle";
            btnCircle.Size = new Size(75, 31);
            btnCircle.TabIndex = 1;
            btnCircle.Text = "Circle";
            btnCircle.Click += btnAddCircle_Click;
            
            btnRedo.Location = new Point(130, 67);
            btnRedo.Name = "btnRedo";
            btnRedo.Size = new Size(94, 32);
            btnRedo.TabIndex = 0;
            btnRedo.Text = "Redo";
            btnRedo.Click += btnRedo_Click;
         
            btnSave.Location = new Point(20, 105);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 30);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;
           
            btnLoad.Location = new Point(130, 105);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 30);
            btnLoad.TabIndex = 7;
            btnLoad.Text = "Load";
            btnLoad.Click += btnLoad_Click;
        
            btnStats.Location = new Point(20, 151);
            btnStats.Name = "btnStats";
            btnStats.Size = new Size(204, 30);
            btnStats.TabIndex = 8;
            btnStats.Text = "LINQ Stats";
            btnStats.Click += btnStats_Click;
            
            ClientSize = new Size(689, 414);
            Controls.Add(btnRedo);
            Controls.Add(btnCircle);
            Controls.Add(btnUndo);
            Controls.Add(btnRect);
            Controls.Add(listBoxShapes);
            Controls.Add(panelCanvas);
            Controls.Add(btnSave);
            Controls.Add(btnLoad);
            Controls.Add(btnStats);
            Name = "MainForm";
            ResumeLayout(false);
        }

        private void panelCanvas_Paint(object sender, PaintEventArgs e)
        {
            foreach (var s in shapes) s.Draw(e.Graphics);
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            if (!shapes.Any()) { MessageBox.Show("Няма фигури!"); return; }

            double totalArea = shapes.Sum(s => s.CalculateArea());

            int circlesCount = shapes.Count(s => s is Circle);

            double maxArea = shapes.Select(s => s.CalculateArea()).DefaultIfEmpty(0).Max();

            var sortedColors = shapes.OrderBy(s => s.ColorName).Select(s => s.ColorName).Distinct();

            string report = $"Обща площ: {totalArea:F2}\n" +
                            $"Брой кръгове: {circlesCount}\n" +
                            $"Най-голяма площ: {maxArea:F2}\n" +
                            $"Цветове в проекта: {string.Join(", ", sortedColors)}";

            MessageBox.Show(report, "LINQ Статистика");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "JSON|*.json" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    string json = JsonSerializer.Serialize(shapes, options);
                    File.WriteAllText(sfd.FileName, json);
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "JSON|*.json" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string json = File.ReadAllText(ofd.FileName);
                    var loadedShapes = JsonSerializer.Deserialize<List<Shape>>(json);
                    if (loadedShapes != null)
                    {
                        shapes = loadedShapes;
                        UpdateUI();
                    }
                }
            }
        }
    }
}