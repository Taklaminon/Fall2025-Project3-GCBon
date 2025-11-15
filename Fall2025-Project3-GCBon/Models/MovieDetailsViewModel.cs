namespace Fall2025_Project3_GCBon.Models
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; }
        // Actors
        public List<Actor> Actors { get; set; } = new();

        public List<ReviewWithSentiment> Reviews { get; set; } = new();
        public double AverageSentiment => Reviews.Any()
        ? Reviews.Average(r => r.Sentiment)
        : 0.0;

    }

    public class ReviewWithSentiment
    {
        public string Review { get; set; }
        public double Sentiment { get; set; }
    }

}
