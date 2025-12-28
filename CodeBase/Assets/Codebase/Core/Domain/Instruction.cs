namespace Codebase.Core.Domain
{
    public enum OpCode { MoveSteps, TurnLeft, TurnRight }

    public sealed class Instruction
    {
        public string TargetName;
        public OpCode Op;
        public float Value;

        public Instruction(string targetName, OpCode op, float value)
        {
            TargetName = targetName;
            Op = op;
            Value = value;
        }
    }
}