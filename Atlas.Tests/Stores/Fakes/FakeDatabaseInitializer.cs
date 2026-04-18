using Atlas.Contracts.Infrastructure;

namespace Atlas.Tests.Stores.Fakes
{
    internal class FakeDatabaseInitializer : IDatabaseInitializer
    {
        public bool Initialized { get; private set; }

        public void Initialize()
        {
            Initialized = true;
        }
    }
}


