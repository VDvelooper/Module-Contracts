using ModuleContracts.Abstractions.Operations;
using ModuleContracts.Operations.Expressions;

namespace ModuleContracts.Operations
{
    public class Operation : IOperation
    {
        public IExpression Definition { get; }
        public OperationData OperationData { get; }

        public Operation(IExpression definition, OperationData data)
        {
            Definition = definition;
            OperationData = data;
        }
    }
}
