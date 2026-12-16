using ModuleContracts.Operations.Expressions;

namespace ModuleContracts.Abstractions.Operations
{
    public interface IOperation // ON RUNTIME !!!
    {
        IExpression Definition { get; }
        OperationData OperationData { get; set; }


        public bool DoesTypeMatch(object data)
        {
            return data.GetType() == Definition.InputDataType;
        }

        public bool TryAssignData(object data)
        {
            if (data == null) return false;
            if (data.GetType() != Definition.InputDataType) return false;

            OperationData.AssingData(data);

            return true;
        }
    }
}