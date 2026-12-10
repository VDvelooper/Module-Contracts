using ModuleContracts.Operations;

namespace ModuleContracts.Abstractions.Operations
{
    public class OperationData
    {
        private bool? _bool = null;
        private double? _double = null;
        private string? _string = null;

        public bool? BoolValue
        {
            get { return _bool; }
            set { if (value != null) _bool = value; }
        }
        public double? DoubleValue
        {
            get { return _double; }
            set { if (value != null) _double = value; }
        }
        public string? StringValue
        {
            get { return _string; }
            set { if (value != null) _bool = value; }
        }

        public UnaryOperation? OperationResult { get; } = null;

        public bool TryQuerryData(out bool? boolValue, out double? doubleValue, out string? stringValue)
        {
            boolValue = BoolValue;
            doubleValue = DoubleValue;
            stringValue = StringValue;

            return BoolValue == null || DoubleValue == null || StringValue == null;
        }

    }
}
