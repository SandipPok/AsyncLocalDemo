using AsyncLocalTest.Model;

namespace AsyncLocalTest.Interface
{
    public interface IGraphIdentityInfoFactory
    {
        GraphIdentityInfo Get(GraphIdentity identity);
    }
}
