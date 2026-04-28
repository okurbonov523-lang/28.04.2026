using Dapper;
using Domain;
using Npgsql;

namespace Infrastructure;

public class MovieService : IMovieService
{
    const string connectionString = "Host=localhost;Database=postgres;Username=postgres;Password=sherowv77";

    public List<Movie> GetAllMovies()
    {
        using var connection = new NpgsqlConnection(connectionString);
        return connection.Query<Movie>("SELECT id, title, director, year FROM movies").ToList();
    }

    public Movie? GetMovieById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        return connection.QuerySingleOrDefault<Movie>("SELECT id, title, director, year FROM movies WHERE id = @id", new { id });
    }

    public void AddMovie(Movie movie)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Execute("INSERT INTO movies (title, director, year) VALUES (@Title, @Director, @Year)", movie);
    }

    public void UpdateMovie(Movie movie)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Execute("UPDATE movies SET title = @Title, director = @Director, year = @Year WHERE id = @Id", movie);
    }

    public void DeleteMovie(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Execute("DELETE FROM movies WHERE id = @id", new { id });
    }
}