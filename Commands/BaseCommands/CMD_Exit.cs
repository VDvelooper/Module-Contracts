using ModuleContracts.Feedback.Error;
using ModuleContracts.Feedback;
using ModuleContracts.Operations;
using ModuleContracts.Abstractions;

namespace ModuleContracts.Commands.BaseCommands
{
    public class CMD_Exit : Abstractions.ArgumentExpression
    {
        public override string Syntax { get; }
        public override int RequiredArgCount { get; }
        public override int OptionalArgCount { get; }
        public override string Description { get; }
        public override ModuleBase ParentModule { get; }

        public CMD_Exit(string syntax, int requiredArgCount, int optionalArgCount, string description, ModuleBase parentModule)
        {
            Syntax = syntax;
            RequiredArgCount = requiredArgCount;
            OptionalArgCount = optionalArgCount;
            Description = description;
            ParentModule = parentModule;
        }


        public override object Execute()
        {
            if (ParentModule == null) return new NotFound("The sender module is null.");
            if (!ParentModule.IsProgram) return null;
            if (!ParentModule.IsProgramRunning) return null;

            ParentModule.IsProgramRunning = false;

            return null;
        }
    }
}
