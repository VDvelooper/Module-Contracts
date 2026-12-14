using ModuleContracts.Abstractions.Operations;

namespace ModuleContracts.Operations
{
    public class BinaryOperation
    {
        public IOperation Operation { get; private set; }
        public List<OperationData> Data { get; private set; }

        public BinaryOperation(IOperation operation, List<OperationData> data)
        {
            Operation = operation;
            Data = data;
        }
    }
}
