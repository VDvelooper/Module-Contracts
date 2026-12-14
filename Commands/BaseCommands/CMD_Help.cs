using ModuleContracts.Abstractions;
using ModuleContracts.Feedback;
using ModuleContracts.Operations;

namespace ModuleContracts.Commands.BaseCommands
{
    internal class CMD_Help : Abstractions.ArgumentExpression
    {
        public string Syntax { get; }
        public int RequiredArgCount { get; }
        public int OptionalArgCount { get; }
        public string Description { get; }
        public ModuleBase ParentModule { get; }

        public CMD_Help(string syntax, int requiredArgCount, int optionalArgCount, string description, ModuleBase parentModule)
        {
            Syntax = syntax;
            RequiredArgCount = requiredArgCount;
            OptionalArgCount = optionalArgCount;
            Description = description;
            ParentModule = parentModule;
        }


        public IFeedback? Run(ArgumentOperation userInput)
        {
            ParentModule.BaseCommands.ForEach(command => ParentModule.Contracts.ConsoleViewContract.Message($"{command.Syntax} - {command.Description}"));

            return null;
        }
    }
}
