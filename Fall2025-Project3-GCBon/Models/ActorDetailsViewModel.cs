namespace Fall2025_Project3_GCBon.Models
{
    public class ActorDetailsViewModel
    {
        public Actor Actor { get; set; }
        // Actors
        public List<Movie> Movies { get; set; } = new();

        public List<ReviewWithSentiment> Reviews { get; set; } = new();
        public double AverageSentiment => Reviews.Any()
        ? Reviews.Average(r => r.Sentiment)
        : 0.0;

    }
}
