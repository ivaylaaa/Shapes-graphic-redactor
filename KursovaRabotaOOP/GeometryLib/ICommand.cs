namespace GeometryLib
{
    public interface ICommand
    {
        void Execute();
        void Unexecute();
    }
}