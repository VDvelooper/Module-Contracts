using ModuleContracts.Abstractions.Operations;

namespace ModuleContracts.Operations.Expressions
{
    public interface IExpression // IN SOURCE CODE NOT RUNTIME !!!
    {
        string Name { get; }
        string Syntax { get; }
        Type? InputDataType { get; }
        int RequiredInputDataCount { get; }
        Type? OutputDataType { get; }
        string Description { get; }

        object Evaluate(OperationData data);
    }
}
