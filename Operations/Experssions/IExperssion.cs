namespace ModuleContracts.Operations.Expressions
{
    public interface IExperssion
    {
        object Evaluate();
        //bool TryAssignOperand(object operand1, object? operand2 = null, object? operand3 = null);
        bool CheckOperandTypeCorrection(object newOperandValue);
        bool TryAssignOperand(object newOperandValue);
    }
}
