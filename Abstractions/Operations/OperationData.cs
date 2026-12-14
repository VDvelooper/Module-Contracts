using ModuleContracts.Operations;
using System.Diagnostics;

namespace ModuleContracts.Abstractions.Operations
{
    public class DataContainer
    {
        public Dictionary<Type, object> Data;

        public DataContainer(object brokeassNigga) 
        { 
            Data = new Dictionary<Type, object>();
        }

    }

    public class OperationData
    {
        private object? _data = null;

        public OperationData(object? data)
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
