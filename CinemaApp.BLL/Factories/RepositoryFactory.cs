using CinemaApp.BLL.Enums;
using CinemaApp.DAL.Repositories.InFile;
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
                StorageType.File => new FileMovieRepository(),
                _ => throw new ArgumentOutOfRangeException(nameof(storageType))
            };
        }

        public static ISessionRepository CreateSessionRepository(StorageType storageType)
        {
            return storageType switch
            {
                StorageType.InMemory => new InMemorySessionRepository(),
                StorageType.File => new FileSessionRepository(),
                _ => throw new ArgumentOutOfRangeException(nameof(storageType))
            };
        }

        public static ITicketRepository CreateTicketRepository(StorageType storageType)
        {
            return storageType switch
            {
                StorageType.InMemory => new InMemoryTicketRepository(),
                StorageType.File => new FileTicketRepository(),
                _ => throw new ArgumentOutOfRangeException(nameof(storageType))
            };
        }
    }
}