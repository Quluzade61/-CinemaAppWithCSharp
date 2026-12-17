using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Enums;
using CinemaApp.DAL.Models;
using CinemaApp.BLL.Factories;
using CinemaApp.BLL.Exceptions;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.BLL.Services
{
    public class MovieService
    {
        private readonly IMovieRepository _movieRepository;
        private static readonly int[] _allowedAgeLimits = [0, 6, 12, 16, 18];

        public MovieService(StorageType storageType)
        {
            _movieRepository = RepositoryFactory.CreateMovieRepository(storageType);
        }

        public List<MovieDto> GetAll()
        {
            return _movieRepository.GetAll().Select(ToDto).ToList();
        }

        public MovieDto? GetById(int id)
        {
            var movie = _movieRepository.GetById(id);

            return movie == null ? null : ToDto(movie);
        }

        public List<MovieDto> Search(string keyword)
        {
            string search = keyword?.Trim() ?? string.Empty;

            return _movieRepository.GetAll()
                .Where(m => m.Title.Contains(search, StringComparison.OrdinalIgnoreCase))
                .Select(ToDto)
                .ToList();
        }

        public MovieDto Add(MovieDto movieDto)
        {
            ValidateMovie(movieDto);

            var movie = new Movie()
            {
                Title = movieDto.Title.Trim(),
                Genre = movieDto.Genre.Trim(),
                AgeLimit = movieDto.AgeLimit,
                DurationMinutes = movieDto.DurationMinutes
            };

            var added = _movieRepository.Add(movie);
            return ToDto(added);
        }

        public void Update(MovieDto movieDto)
        {
            var existMovie = _movieRepository.GetById(movieDto.Id);

            if (existMovie == null)
            {
                throw new BusinessException($"Movie With ID {movieDto.Id} Was Not Found.");
            }

            ValidateMovie(movieDto, excludeId: movieDto.Id);

            var updatedMovie = new Movie()
            {
                Id = movieDto.Id,
                Title = movieDto.Title.Trim(),
                Genre = movieDto.Genre.Trim(),
                AgeLimit = movieDto.AgeLimit,
                DurationMinutes = movieDto.DurationMinutes
            };

            _movieRepository.Update(updatedMovie);
        }

        public void Delete(int id)
        {
            var existMovie = _movieRepository.GetById(id);

            if (existMovie == null)
            {
                throw new BusinessException($"Movie With ID {id} Was Not Found.");
            }

            _movieRepository.Delete(id);
        }

        private static MovieDto ToDto(Movie movie)
        {
            return new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Genre = movie.Genre,
                AgeLimit = movie.AgeLimit,
                DurationMinutes = movie.DurationMinutes
            };
        }

        private void ValidateMovie(MovieDto movieDto, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(movieDto.Title))
            {
                throw new BusinessException("The Movie Title Cannot be Empty.");
            }

            string normalizedTitle = movieDto.Title.Trim();
            bool titleExists = _movieRepository.GetAll()
                .Any(m => m.Id != excludeId && m.Title
                .Equals(normalizedTitle, StringComparison.OrdinalIgnoreCase));

            if (titleExists)
            {
                throw new BusinessException($"A Movie Titled {normalizedTitle} Already Exists.");
            }

            if (string.IsNullOrWhiteSpace(movieDto.Genre))
            {
                throw new BusinessException("Genre Cannot Be Empty.");
            }

            if (movieDto.Genre.Any(char.IsDigit))
            {
                throw new BusinessException("Genre Cannot Contain Numbers.");
            }

            if (movieDto.DurationMinutes < 30 || movieDto.DurationMinutes > 300)
            {
                throw new BusinessException("Duration Must be Between 30 and 300 Minutes.");
            }

            if (!_allowedAgeLimits.Contains(movieDto.AgeLimit))
            {
                throw new BusinessException("Age Rating Must be 0, 6, 12, 16, or 18.");
            }
        }
    }
}