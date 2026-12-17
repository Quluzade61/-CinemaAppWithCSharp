using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.DAL.Repositories.InMemory
{
    public class InMemoryMovieRepository : IMovieRepository
    {
        private static readonly List<Movie> _movies = new();

        public List<Movie> GetAll()
        {
            return _movies.ToList();
        }

        public Movie? GetById(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return _movies.FirstOrDefault(x => x.Id == id);
        }

        public Movie Add(Movie movie)
        {
            movie.Id = _movies.Count == 0 ? 1 : _movies.Max(m => m.Id) + 1;

            _movies.Add(movie);

            return movie;
        }

        public void Update(Movie movie)
        {
            var existMovie = GetById(movie.Id);

            if (existMovie == null)
            {
                return;
            }

            existMovie.Title = movie.Title;
            existMovie.Genre = movie.Genre;
            existMovie.AgeLimit = movie.AgeLimit;
            existMovie.DurationMinutes = movie.DurationMinutes;

        }

        public void Delete(int id)
        {
            var existMovie = GetById(id);

            if (existMovie == null)
            {
                return;
            }

            _movies.Remove(existMovie);
        }
    }
}