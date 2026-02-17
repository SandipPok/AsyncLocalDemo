using AsyncLocalTest.Interface;

namespace AsyncLocalTest.Implementation
{
    public class TestService : ITestService
    {
        private readonly IGraphIdentityInfoFactory _graphIdentityInfoFactory;
        private readonly IGraphIdentityAccessor _graphIdentityAccessor;

        public TestService(IGraphIdentityInfoFactory graphIdentityInfoFactory, IGraphIdentityAccessor graphIdentityAccessor)
        {
            _graphIdentityInfoFactory = graphIdentityInfoFactory;
            _graphIdentityAccessor = graphIdentityAccessor;
        }

        public Task GetTaskAsync()
        {
            var identity = _graphIdentityAccessor.Current;
            _graphIdentityInfoFactory.Get(identity);

            return Task.CompletedTask;
        }
    }
}
