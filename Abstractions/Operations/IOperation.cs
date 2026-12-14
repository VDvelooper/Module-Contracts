using ModuleContracts.Operations.Expressions;
using System.Net;

namespace ModuleContracts.Abstractions.Operations
{
    public interface IOperation
    {
        public string OperationName { get; }
        public string OperationSymbol { get; }
        public int OperandCount { get; }
        public bool OperandBeforeSymbol { get; set; }
    }
}