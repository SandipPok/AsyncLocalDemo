using AsyncLocalTest.Interface;
using AsyncLocalTest.Model;

namespace AsyncLocalTest.Implementation
{
    public sealed class GraphIdentityInfoFactory : IGraphIdentityInfoFactory
    {
        public GraphIdentityInfo Get(GraphIdentity identity)
        {
            if (string.IsNullOrEmpty(identity.UserObjectID))
            {
                identity.TenantID = "TestTenant";
                identity.UserObjectID = "TestUserObjectId";
                identity.UserUniqueID = "TestUserUniqueId";
            }
            return new GraphIdentityInfo(identity.TenantID, identity.UserObjectID, identity.UserUniqueID);
        }
    }
}
