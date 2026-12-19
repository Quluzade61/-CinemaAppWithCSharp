using System.Text;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.DAL.Repositories.InFile
{
    public class FileMovieRepository : IMovieRepository
    {
        private readonly string _filePath;

        public FileMovieRepository()
        {
            string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CinemaApp");

            Directory.CreateDirectory(folderPath);
            _filePath = Path.Combine(folderPath, "movies.txt");
        }

        public List<Movie> GetAll()
        {
            var movies = new List<Movie>();

            if (!File.Exists(_filePath))
            {
                return movies;
            }

            foreach (var line in File.ReadAllLines(_filePath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split('|');
                if (parts.Length < 5) continue;

                movies.Add(new Movie
                {
                    Id = int.Parse(parts[0]),
                    Title = parts[1],
                    Genre = parts[2],
                    DurationMinutes = int.Parse(parts[3]),
                    AgeLimit = int.Parse(parts[4])
                });
            }

            return movies;
        }

        public Movie? GetById(int id)
        {
            if (id <= 0) return null;

            return GetAll().FirstOrDefault(m => m.Id == id);
        }

        public Movie Add(Movie movie)
        {
            var movies = GetAll();

            movie.Id = movies.Count == 0 ? 1 : movies.Max(m => m.Id) + 1;
            movies.Add(movie);
            SaveAll(movies);

            return movie;
        }

        public void Update(Movie movie)
        {
            var movies = GetAll();
            var existMovie = movies.FirstOrDefault(m => m.Id == movie.Id);

            if (existMovie == null) return;

            existMovie.Title = movie.Title;
            existMovie.Genre = movie.Genre;
            existMovie.DurationMinutes = movie.DurationMinutes;
            existMovie.AgeLimit = movie.AgeLimit;

            SaveAll(movies);
        }

        public void Delete(int id)
        {
            var movies = GetAll();
            var existMovie = movies.FirstOrDefault(m => m.Id == id);

            if (existMovie == null) return;

            movies.Remove(existMovie);
            SaveAll(movies);
        }

        private void SaveAll(List<Movie> movies)
        {
            var lines = movies.Select(m => $"{m.Id}|{m.Title}|{m.Genre}|{m.DurationMinutes}|{m.AgeLimit}");

            File.WriteAllLines(_filePath, lines, Encoding.UTF8);
        }
    }
}