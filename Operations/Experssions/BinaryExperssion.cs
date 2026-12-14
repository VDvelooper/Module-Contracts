using ModuleContracts.Abstractions.Operations;
using ModuleContracts.Operations.Expressions;
using System.Runtime.InteropServices;

namespace ModuleContracts.Operations.Experssions
{
    public abstract class BinaryExperssion : IExpression
    {
        public object Operand1 { get; private set; }
        public object Operand2 { get; private set; }
        public Type? OperandsType { get; private set; } // rename to -> ValueType

        public BinaryExperssion(Type? valueType)
        {
            OperandsType = valueType;
        }

        /// <summary>
        /// Important: when defining the Evaluate method, CHECK FOR THE OperandsType TO BE NOT NULL -> if it is then it is a bool returning operation (like == or !=)
        /// </summary>
        public abstract object Evaluate(OperationData data);

        public bool CheckOperandTypeCorrection(object newOperandValue)
        {
            if (OperandsType == null)
            {
                if (newOperandValue.GetType() != typeof(UnaryExpression) &&
                    /*operand2.GetType() != typeof(BinaryExperssion)*/
                    newOperandValue.GetType() != typeof(bool) &&
                    newOperandValue.GetType() != typeof(double) &&
                    newOperandValue.GetType() != typeof(string))
                    return false;
            }
            else if (newOperandValue.GetType() != OperandsType)
            {
                return false;
            }

            return true;
        }

        public bool TryAssignOperand1(object operand1, object operand2)
        {
            if (operand1.GetType() != OperandsType) return false;
            
            Operand1 = operand1;

            return true;
        }

        public bool TryAssignOperand2(object operand2)
        {
            if (OperandsType == null)
            {
                if (operand2.GetType() != typeof(UnaryExpression) &&
                    /*operand2.GetType() != typeof(BinaryExperssion)*/
                    operand2.GetType() != typeof(bool) &&
                    operand2.GetType() != typeof(double) &&
                    operand2.GetType() != typeof(string))
                    return false;

                return true;
            }
            else
            {
                if (operand2.GetType() != OperandsType) return false;

                Operand2 = operand2;

                return true;
            }
        }
    }
}