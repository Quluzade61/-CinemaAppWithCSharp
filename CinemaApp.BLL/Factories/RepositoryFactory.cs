using CinemaApp.BLL.Enums;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.BLL.Factories
{
    internal static class RepositoryFactory
    {
        public static IMovieRepository CreateMovieRepository(StorageType storageType)
        {
            return storageType switch
            {
                StorageType.InMemory => new InMemoryRepository(),
                StorageType.File => new NotImplementedException(""),
                _ => throw new ArgumentOutOfRangeException(nameof(storageType))
            };
        }
    }
}