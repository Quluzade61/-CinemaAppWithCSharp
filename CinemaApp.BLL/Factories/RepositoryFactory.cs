using CinemaApp.BLL.Enums;
using CinemaApp.DAL.Repositories.InMemory;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.BLL.Factories
{
    internal static class RepositoryFactory
    {
        public static IMovieRepository CreateMovieRepository(StorageType storageType)
        {
            return storageType switch
            {
                StorageType.InMemory => new InMemoryMovieRepository(),
                StorageType.File => throw new NotImplementedException(""),
                _ => throw new ArgumentOutOfRangeException(nameof(storageType))
            };
        }

        public static ISessionRepository CreateSessionRepository(StorageType storageType)
        {
            return storageType switch
            {
                StorageType.InMemory => new InMemorySessionRepository(),
                StorageType.File => throw new NotImplementedException(""),
                _ => throw new ArgumentOutOfRangeException(nameof(storageType))
            };
        }

        public static ITicketRepository CreateTicketRepository(StorageType storageType)
        {
            return storageType switch
            {
                StorageType.InMemory => new InMemoryTicketRepository(),
                StorageType.File => throw new NotImplementedException(""),
                _ => throw new ArgumentOutOfRangeException(nameof(storageType))
            };
        }
    }
}