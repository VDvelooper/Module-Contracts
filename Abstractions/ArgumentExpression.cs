using ModuleContracts.Abstractions.Operations;
using ModuleContracts.Operations.Expressions;

namespace ModuleContracts.Abstractions
{
    public abstract class ArgumentExpression : IExpression
    {
        public abstract string Syntax { get; }
        public abstract int RequiredArgCount { get; }
        public abstract int OptionalArgCount { get; }
        public abstract string Description { get; }
        public abstract ModuleBase? ParentModule { get; }

        public abstract object Execute(OperationData data);

        public object Evaluate(OperationData data)
        {
            return Execute(data);
        }

        bool IExpression.CheckOperandTypeCorrection(object newOperandValue) => throw new NotSupportedException();
        bool IExpression.TryAssignOperand(object newOperandValue) => throw new NotSupportedException();
    }
}
