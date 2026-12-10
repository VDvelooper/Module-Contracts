using ModuleContracts.Abstractions;
using ModuleContracts.Operations;
using ModuleContracts.Operations.Expressions;

namespace ModuleContracts.Commands
{
    public abstract class CommandBase : ICommand, IExperssion
    {
        public abstract string Syntax { get; }
        public abstract int RequiredArgCount { get; }
        public abstract int OptionalArgCount { get; }
        public abstract string Description { get; }
        public abstract ModuleBase? ParentModule { get; }

        public abstract object Execute(ArgumentOperation userInput);

        public object Evaluate()
        {
            return Execute();
        }
        
        //bool TryAssignOperand(object operand1, object? operand2 = null, object? operand3 = null);
        public abstract bool CheckOperandTypeCorrection(object newOperandValue);
        public abstract bool TryAssignOperand(object newOperandValue);
    }
}
