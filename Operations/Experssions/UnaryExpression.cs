using ModuleContracts.Operations.Expressions;

namespace ModuleContracts.Operations.Experssions
{
    public abstract class UnaryExpression : IExperssion
    {
        public object Operand { get; private set; }
        public Type OperandType { get; private set; } // rename to -> ValueType

        public UnaryExpression(Type valueType)
        {
            OperandType = valueType;
        }

        public abstract object Evaluate();

        public bool CheckOperandTypeCorrection(object newOperandValue)
        {

            return newOperandValue.GetType() == OperandType;

        }

        public bool TryAssignOperand(object newOperandValue)
        {
            if (newOperandValue.GetType() != OperandType) return false;

            Operand = newOperandValue;

            return true;
        }
    }
}
