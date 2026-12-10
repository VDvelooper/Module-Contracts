using ModuleContracts.Operations.Expressions;

namespace ModuleContracts.Abstractions.Operations
{
    public interface IOperation
    {
        public string OperationName { get; }
        public string OperationSymbol { get; }
        public int OperandCount { get; }
        public bool OperandBeforeSymbol { get; set; }
        
        //public OperationData? Execute(List<OperationData> data);
        public bool TryConvertToOprType(string raw, out OperationData operands); // dont need
        public bool TryConvertToOprType(List<string> raw, out List<OperationData>? operands); // dont need
    }
}