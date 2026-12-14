using ModuleContracts.Abstractions;

namespace ModuleContracts.Operations
{
    public class OperationChain
    {
        public List<Operation>? Operations { get; private set; }
        public List<ParsedFlag>? Flags { get; private set; }
        public bool IsFlagged { get { return Flags!.Count > 0; } }

        public OperationChain(List<Operation> operations, List<ParsedFlag> parsedFlags)
        { 
            Operations = operations.Count > 0 ? operations : new List<Operation>();
            Flags = parsedFlags.Count > 0 ? parsedFlags : new List<ParsedFlag>();
        }

        // idk hogy kell-e ez, csak átmásoltam a volt UserInput osztályból
        public bool TryGetFlag(FlagID id, out ParsedFlag? found)
        {
            if (Flags == null) { found = null; return false;}

            found = Flags.Where(x => x.FlagID == id).FirstOrDefault();
            return Flags.Where(x => x.FlagID == id).Any();
        }
    }
}
