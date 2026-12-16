using ModuleContracts.Abstractions;
using ModuleContracts.Abstractions.Operations;

namespace ModuleContracts.Operations
{
    public class ArgumentOperation
    {
        public string RawInput;
        public ArgumentExpression Expression;

        public OperationData? Data
        {
            get { return _data; }
            set
            {
                _data = value;
                FillArgsList();
            }
        }

        public List<string> RequiredArgs;
        public List<string> OptionalArgs;
        
        public ArgumentOperation(ArgumentExpression command, string raw) 
        {
            RawInput = raw;
            Expression = command;

            RequiredArgs = null!;
            OptionalArgs = null!;

            _data = null;
        }

        private void FillArgsList()
        {
            if (Data == null) return;

            List<string> allArguments;

            if (!Data.TryQuerryData<List<string>>(out allArguments)) return;
            if (allArguments.Count == 0) return;

            for (int i = 0; i < allArguments.Count; i++)
            {
                string arg = allArguments[i];

                if (Expression.RequiredArgCount - 1 - i > 0)
                {
                    RequiredArgs.Add(arg);
                }
                else if (Expression.OptionalArgCount - 1 - i > 0)
                {
                    OptionalArgs.Add(arg);
                }
            }
        }

        private OperationData? _data;
    }
}
