using ModuleContracts.Abstractions.Operations;
using ModuleContracts.Operations.Expressions;

namespace ModuleContracts.Operations.Experssions
{
    public abstract class UnaryExpression : IExpression
    {
        // Defined by IExpression:
        public abstract string Name { get; }
        public abstract string Syntax { get; }
        public abstract Type InputDataType { get; }
        public abstract int RequiredInputDataCount { get; }
        public abstract Type OutputDataType { get; }
        public abstract string Description { get; }
        public abstract object Evaluate(OperationData data);


        // Not defined by IExpression:
        public abstract bool OperandBeforeSymbol { get; }
    }
}
