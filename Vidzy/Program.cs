

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;

namespace Vidzy
{
    class Program
    {
        static void LINQExercises(VidzyContext context)
        {
            // 1. Action movies sorted by name
            IQueryable<Video> videosByName = context.Videos.OrderBy(v => v.Name);

            Console.WriteLine("\tVideos ordered by name");
            foreach (var video in videosByName)
            {
                Console.WriteLine(video.Name);
            }

            // 2. Gold drama movies sorted by release date (newest first)
            var goldDramaVideos = context.Videos
                .Where(videos => videos.Classification == Classification.Gold && videos.Genre.Name == "Drama")
                .OrderBy(videos => videos.ReleaseDate);

            Console.WriteLine("\n\tGold drama movies sorted by release date (newest first):");
            foreach (var video in goldDramaVideos)
            {
                Console.WriteLine(video.Name);
            }

            // 3. All movies projected into an anonymous type with two properties: MovieName and Genre
            var allVideos = context.Videos
                .Select(v => new
                {
                    MovieName = v.Name,
                    Genre = v.Genre.Name
                });

            Console.WriteLine("\n\tAll movies with their genres:");
            foreach (var video in allVideos)
            {
                Console.WriteLine($"{video.MovieName} - {video.Genre}");
            }

            // 4. All movies grouped by their classification: Project the group into a new
            // anonymous type with two properties: Classification(string), Movies (IEnumerable<Video>).
            // For each group, display the classification and list of videos in that class sorted alphabetically.
            var videosGroupedByClassification = context.Videos
                .GroupBy(v => v.Classification) // this results in an IGrouping<Classification, Video>
                .Select(g => new
                {
                    Classification = g.Key, // Key group: Gold, Silver, etc.
                    Movies = g // this is the collection of videos in that group, i.e., IEnumerable<Video>
                });

            Console.WriteLine("\n\tAll movies grouped by their classification:");
            foreach (var group in videosGroupedByClassification)
            {
                Console.WriteLine($"\nClassification: {group.Classification}");
                foreach (var element in group.Movies.OrderBy(e => e.Name)) // Sort each group by video name
                {
                    Console.WriteLine(element.Name);
                }
            }

            // 5. List of classifications sorted alphabetically and count of videos in them
            var classificationCounts = context.Videos
                .GroupBy(g => g.Classification)
                .Select(g => new
                {
                    Classification = g.Key,
                    Count = g.Count()
                })
                .OrderBy(g => g.Classification.ToString());

            Console.WriteLine("\n\tClassifications sorted alphabetically with video counts:");
            foreach (var group in classificationCounts)
            {
                Console.WriteLine($"{group.Classification}: {group.Count} videos");
            }

            // 6. List of genres and number of videos they include, sorted by the number of videos.
            // Genres with the highest number of videos come first.
            var genresVideos = context.Genres // from Genres
                .GroupJoin(context.Videos, // join videos
                g => g.Id, // on Genre.Id
                v => v.GenreId, // = on Video.GenreId
                (g, v) => new
                {
                    GenreName = g.Name, // select Genre name
                    numberVideos = v.Count() // count of videos in that genre
                })
                .OrderByDescending(gv => gv.numberVideos); // order by number of videos descending

            Console.WriteLine("\n\tList of genres and number of videos they include, sorted by the number of videos:");
            foreach (var genreVideo in genresVideos)
            {
                Console.WriteLine($"Genre: {genreVideo.GenreName} - Quantity: {genreVideo.numberVideos}");
            }
        }
        static void Main(string[] args)
        {
            var context = new VidzyContext();

            //LINQExercises(context);

        }
    }
}
