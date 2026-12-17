using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories.Interfaces
{
    public interface IMovieRepository
    {
        List<Movie> GetAll();
        Movie? GetById(int id);
        Movie Add(Movie movie);
        void Update(Movie movie);
        void Delete(int id);
    }
}