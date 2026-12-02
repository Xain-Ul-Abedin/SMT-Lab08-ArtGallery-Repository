using ArtGalleryRazorRepository.Models;
using Microsoft.Data.SqlClient;

namespace ArtGalleryRazorRepository.Data
{
    public class ArtworkRepository : IArtworkRepository
    {
        private readonly string _connectionString;

        public ArtworkRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public List<Artwork> GetAll()
        {
            List<Artwork> artworks = new List<Artwork>();
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();

            string query = "SELECT * FROM dbo.Artworks ORDER BY Id DESC";
            using SqlCommand cmd = new SqlCommand(query, con);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                artworks.Add(MapReader(reader));
            }
            return artworks;
        }

        public Artwork? GetById(int id)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();

            string query = "SELECT * FROM dbo.Artworks WHERE Id = @Id";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            return MapReader(reader);
        }

        public void Add(Artwork artwork)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();

            string query = @"
                INSERT INTO dbo.Artworks (Title, ArtistName, Medium, Price, Status, ImagePath)
                VALUES (@Title, @ArtistName, @Medium, @Price, @Status, @ImagePath)";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Title", artwork.Title);
            cmd.Parameters.AddWithValue("@ArtistName", artwork.ArtistName);
            cmd.Parameters.AddWithValue("@Medium", artwork.Medium);
            cmd.Parameters.AddWithValue("@Price", artwork.Price);
            cmd.Parameters.AddWithValue("@Status", artwork.Status);
            cmd.Parameters.AddWithValue("@ImagePath", (object?)artwork.ImagePath ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public bool Update(Artwork artwork)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();

            string query = @"
                UPDATE dbo.Artworks SET
                    Title = @Title,
                    ArtistName = @ArtistName,
                    Medium = @Medium,
                    Price = @Price,
                    Status = @Status,
                    ImagePath = @ImagePath
                WHERE Id = @Id";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", artwork.Id);
            cmd.Parameters.AddWithValue("@Title", artwork.Title);
            cmd.Parameters.AddWithValue("@ArtistName", artwork.ArtistName);
            cmd.Parameters.AddWithValue("@Medium", artwork.Medium);
            cmd.Parameters.AddWithValue("@Price", artwork.Price);
            cmd.Parameters.AddWithValue("@Status", artwork.Status);
            cmd.Parameters.AddWithValue("@ImagePath", (object?)artwork.ImagePath ?? DBNull.Value);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();

            string query = "DELETE FROM dbo.Artworks WHERE Id = @Id";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            return cmd.ExecuteNonQuery() > 0;
        }

        private static Artwork MapReader(SqlDataReader reader)
        {
            return new Artwork
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = reader["Title"] as string ?? string.Empty,
                ArtistName = reader["ArtistName"] as string ?? string.Empty,
                Medium = reader["Medium"] as string ?? string.Empty,
                Price = (decimal)reader["Price"],
                Status = reader["Status"] as string ?? "AVAILABLE",
                ImagePath = reader["ImagePath"] as string
            };
        }
    }
}
