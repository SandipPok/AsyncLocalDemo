using AsyncLocalTest.Interface;
using AsyncLocalTest.Model;

namespace AsyncLocalTest.Implementation
{
    public sealed class GraphIdentityAccessor : IGraphIdentityAccessor
    {
        private static readonly AsyncLocal<GraphIdentity?> _current = new();

        public GraphIdentity Current
        {
            get => _current.Value ?? new GraphIdentity();
            set => _current.Value = value;
        }
    }
}
