namespace webfilm.Models
{
    public class MovieGenre
    {
        // ID của Phim
        public int MovieId { get; set; }
        public Movie Movie { get; set; }

        // ID của Thể loại
        public int GenreId { get; set; }
        public Genre Genre { get; set; }
    }
}