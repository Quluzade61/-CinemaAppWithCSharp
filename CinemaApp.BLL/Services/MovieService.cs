using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Enums;
using CinemaApp.BLL.Factories;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.BLL.Services
{
    public class MovieService
    {
        private readonly IMovieRepository _movieRepository;
        private static readonly int[] AllowedAgeLimits = [0, 6, 12, 16, 18];

        public MovieService(StorageType storageType)
        {
            _movieRepository = RepositoryFactory.CreateMovieRepository(storageType);
        }

        private void ValidateMovie(MovieDto dto, int? excludeId = null)
        {

        }
    }
}