using AsyncLocalTest.Model;

namespace AsyncLocalTest.Interface
{
    public interface IGraphIdentityAccessor
    {
        GraphIdentity Current { get; set; }
    }
}