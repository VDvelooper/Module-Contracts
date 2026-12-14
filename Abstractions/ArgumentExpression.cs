using ModuleContracts.Abstractions.Operations;
using ModuleContracts.Operations.Expressions;

namespace ModuleContracts.Abstractions
{
    public abstract class ArgumentExpression : IExpression
    {
        // Defined by IExpression:
        public abstract string Name { get; }
        public abstract string Syntax { get; }
        public abstract Type? InputDataType { get; } // string it could be..
        public abstract int RequiredInputDataCount { get; }
        public abstract Type? OutputDataType { get; }
        public abstract string Description { get; }
        public object Evaluate(OperationData data) { return Execute(data); }


        // Not defined by IExpression:
        public abstract int RequiredArgCount { get; }
        public abstract int OptionalArgCount { get; }
        public abstract ModuleBase? ParentModule { get; }
        public abstract object Execute(OperationData data);
    }
}
