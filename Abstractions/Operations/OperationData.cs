namespace ModuleContracts.Abstractions.Operations
{
    public class OperationData
    {
        private object? _data = null;

        public OperationData(object? data)
        {
            _data = data;
        }

        public void AssingData(object data)
        {
            _data = data;
        }

        public bool TryQuerryData<T>(out T data)
        {
            data = default!;

            if (_data == null) return false;

            data = (T)_data;

            if (data == null) return false;

            return true;
        }
    }
}
