using ModuleContracts.Operations;

namespace ModuleContracts.ServiceContracts
{
    public interface ICommandExecuterContract
    {
        void ExecuteCommandChain(OperationChain? operationChain);
    }
}
