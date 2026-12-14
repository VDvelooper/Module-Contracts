using ModuleContracts.Abstractions.Operations;
using ModuleContracts.Operations.Expressions;

namespace ModuleContracts.Operations.Experssions
{
    public abstract class BinaryExpression : IExpression
    {
        public abstract string Name { get; }
        public abstract string Syntax { get; }
        public abstract Type InputDataType { get; }
        public abstract int RequiredInputDataCount { get; }
        public abstract Type OutputDataType { get; }
        public abstract string Description { get; }

        public abstract object Evaluate(OperationData data);

        
        // this was in summary previously attached to Evaluate()
        // "Important: when defining the Evaluate method, CHECK FOR THE OperandsType TO BE NOT NULL -> if it is then it is a bool returning operation (like == or !=)"
    }
}