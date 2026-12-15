using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.DAL.Repositories.InMemory
{
    public class InMemoryMovieRepository : IMovieRepository
    {
        private static readonly List<Movie> _movies = new();

        public Movie Add(Movie movie)
        {
            movie.Id = _movies.Count == 0 ? 1 : _movies.Max(m => m.Id) + 1;

            return movie;
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Movie> GetAll()
        {
            throw new NotImplementedException();
        }

        public Movie GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Movie movie)
        {
            throw new NotImplementedException();
        }
    }
}