using System;
using GeometryLib;
namespace GeometryProject
{
    public delegate void ShapeEvent(string msg);

    public class SceneManager
    {
        public event ShapeEvent OnAdded;

        public void AddShape(Shape s)
        {
            OnAdded?.Invoke($"Успешно добавена фигура: {s.GetType().Name}");
        }
    }
}