using Lojas.Contracts.Infrastructure;

namespace Lojas.Tests.Fakes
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
