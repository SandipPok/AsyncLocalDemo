using AsyncLocalTest.Interface;
using AsyncLocalTest.Model;

namespace CallAsyncLocalTest
{
    public class Function
    {
        private readonly ITestService _testService;
        private readonly IGraphIdentityAccessor _graphIdentityAccessor;

        public Function(ITestService testService, IGraphIdentityAccessor graphIdentityAccessor)
        {
            _testService = testService;
            _graphIdentityAccessor = graphIdentityAccessor;
        }
        public async Task RunAsync()
        {
            _graphIdentityAccessor.Current = new GraphIdentity()
            {
                TenantID = "Pasang",
                UserUniqueID = "Pasang UniqueID",
                UserObjectID = "Pasang ObjectID"
            };
            await _testService.GetTaskAsync();

            await TestAgain();
        }

        public async Task TestAgain()
        {
            _graphIdentityAccessor.Current = new GraphIdentity()
            {
                TenantID = "Mahamad",
                UserUniqueID = "Mahamad UniqueID",
                UserObjectID = "Mahamad ObjectID"
            };
            await _testService.GetTaskAsync();
        }
    }
}
