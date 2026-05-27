using System.Collections.Generic;

namespace GeometryLib
{
    public class AddShapeCommand : ICommand
    {
        private List<Shape> _targetList;
        private Shape _shape;

        public AddShapeCommand(List<Shape> list, Shape shape)
        {
            _targetList = list;
            _shape = shape;
        }

        public void Execute() => _targetList.Add(_shape);
        public void Unexecute() => _targetList.Remove(_shape);
    }
}