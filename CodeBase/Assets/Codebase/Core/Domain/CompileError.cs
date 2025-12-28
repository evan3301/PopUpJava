namespace Codebase.Core.Domain
{
    public sealed class CompileError
    {
        public int Line;
        public int Column;
        public string Message;

        public CompileError(int line, int column, string message)
        {
            Line = line;
            Column = column;
            Message = message;
        }

        public override string ToString() => $"Line {Line}, Col {Column}: {Message}";
    }
}