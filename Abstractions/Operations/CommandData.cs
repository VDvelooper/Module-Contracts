namespace ModuleContracts.Abstractions.Operations
{
    public class CommandData
    {
        public List<string> RequiredArgs;
        public List<string> OptionalArgs;
        ModuleBase? ParentModule { get; }

        public CommandData(List<string> requiredArgs, List<string> optionalArgs)
        {

        }
    }
}
