using ModuleContracts.Abstractions.Operations;

namespace ModuleContracts.Operations.Expressions
{
    public interface IExpression
    {
        object Evaluate(OperationData data);
        //bool TryAssignOperand(object operand1, object? operand2 = null, object? operand3 = null);
        bool CheckOperandTypeCorrection(object newOperandValue);
        bool TryAssignOperand(object newOperandValue);
    }
}
