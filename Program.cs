using MovieNightMetrics.Classes;

var movies = Serializer.DeserializeFromFile<List<Movie>>("Data/movies.json");

if (movies is null)
{
    Console.WriteLine("Failed to load games.");
    return;
}

// DateOnly objects can be compared directly using comparison operators.
// You will need to create DateOnly objects for the start and end of the decade.
var NYD1990 = new DateOnly(1990, 1, 1);
var NYE1999 = new DateOnly(1999, 12, 31);

// 1. MOVIES FROM THE 90'S

// find all movies released in the 1990's (1990 - 1999 [inclusive])
var moviesByReleaseDate = movies
    .OrderBy(movie => movie.ReleaseDate)
    // sort the results (asc) by ReleaseDate
    .Where((movie) => movie.ReleaseDate > NYD1990 && movie.ReleaseDate < NYE1999);

// print the results with a descriptive message
ConsoleUtils.PrintEach(moviesByReleaseDate, "Movies released in the 90's, sorted ASCENDINGLY");

// 2. TOP 5 HIGHEST RATED MOVIES

// find the 5 movies with the highest RATING
var topFiveMovies = movies
    .Take(5)
    .OrderBy(movie => movie.Rating)
    .Select(movie => new
    {
        Title = movie.Title,
        Director = movie.Director,
        Rating = movie.Rating,
    });

// print the Title, Rating, and Director of these movies
Console.WriteLine("\n****** Top 5 Movie Titles, Rating, and Director ******");

// use .Select() to project the data into a new, anonymous object for display
foreach (var movie in topFiveMovies)
{
    Console.WriteLine($"{movie.Title} - {movie.Director} / {movie.Rating}");
}

// 3. METRICS ON "ACTION" MOVIES
var actionMovieData = movies
    // find all movies with the genre "action"
    .Where(movie => movie.Genre == "Action")
    // calculate the count of these movies
    .Count();

var actionMovieAverageDuration = movies
    .Where(movie => movie.Genre == "Action")
    // calculate the average duration of these movies
    .Average(movie => movie.DurationInMinutes);

var latestMovieReleased = movies
    // find the latest released "action" movie
    .Where(movie => movie.Genre == "Action")
    .Max(movie => movie.ReleaseDate);

// print all three metrics with descriptive messages
Console.WriteLine("\n****** Top 5 Movie Titles, Rating, and Director ******");
Console.WriteLine($"Count of Action Movies: {actionMovieData}");
Console.WriteLine($"Average Duration of Action Movies: {actionMovieAverageDuration} mins");
Console.WriteLine($"Latest Action Movie Released -> {latestMovieReleased}");

// 4. HIGHEST RATED DRAMA MOVIE

// find the higest-rated movie where Genre == "Drama"
var highestRatedDrama = movies
    .Where(movie => movie.Genre == "Drama")
    .OrderByDescending(movie => movie.Rating)
    // use a method like .FirstOrDefault() to retrieve the single movie object
    .FirstOrDefault();

// print {Title} & {Rating} of that movie
if (highestRatedDrama is not null)
{
    Console.WriteLine("\n****** Highest Rated Drama..? ******");
    Console.WriteLine(
        $"The highest rated drama is {highestRatedDrama.Title}, and it is rated {highestRatedDrama.Rating} / 10."
    );
}

// ALL DIRECTORS
// select the unique Director names from the movie collection
var uniqueDirector = movies
    .Select(movie => movie.Director)
    .Distinct()
    .OrderBy(director => director)
    .ToList();

Console.WriteLine("\n***** Unique Director Names *****");

// sort the names alphabetically
// print the list of unique director names
foreach (var director in uniqueDirector)
{
    Console.WriteLine($"{director}");
}

// JAM MASTER CHALLENGES!

// 1. LONGEST AND SHORTEST MOVIES
// find and print the {Title} and {DurationInMinutes} for both the longest and shortest movie in the entire collection
// use .FirstOrDefault() with a query or the .Min() / .Max() aggregation methods
var shortestMovie = movies
    .OrderBy(movie => movie.DurationInMinutes)
    .Select(movie => new { ShortTitle = movie.Title, ShortLength = movie.DurationInMinutes })
    .FirstOrDefault();

var longestMovie = movies
    .OrderByDescending(movie => movie.DurationInMinutes)
    .Select(movie => new { LongTitle = movie.Title, LongLength = movie.DurationInMinutes })
    .FirstOrDefault();

Console.WriteLine("\n***** Unique Director Names *****");

if (shortestMovie is not null)
{
    Console.WriteLine(
        $"Shortest movie -> Title: {shortestMovie.ShortTitle} Length: {shortestMovie.ShortLength} mins long."
    );
}
if (longestMovie is not null)
{
    Console.WriteLine(
        $"Longest movie -> Title: {longestMovie.LongTitle} Length: {longestMovie.LongLength} mins long."
    );
}

// 2. MOVIES BY DIRECTOR

Console.WriteLine("Hi! Type the Director's Name.");
string? searchDirector = Console.ReadLine();

// prompt the user to enter a director's name
// use LINQ to find all movies directed by that person
var directedBy = movies
    .Where(movie => movie.Director == searchDirector)
    .Select(movie => new { Title = movie.Title, Date = movie.ReleaseDate });

if (!directedBy.Any())
{
    // if no movies found, print a descriptive message
    Console.WriteLine($"I'm sorry, your search for films by {searchDirector} returned no results.");
}
else
{
    // print the {Title} and {ReleaseDate} of all the movies found
    foreach (var movie in directedBy)
    {
        Console.WriteLine($"Title: {movie.Title} - Release Date: {movie.Date}");
    }
}

// 3. HIGHLY RATED SHORT FILMS
// find all movies with a Rating of 8.0 or higher && a duration of less than 120 minutes
var highlyRatedShorts = movies
    .Where(movie => movie.Rating >= 8 && movie.DurationInMinutes < 120)
    .Select(movie => new
    {
        Title = movie.Title,
        Rating = movie.Rating,
        Length = movie.DurationInMinutes,
    });

Console.WriteLine("\n***** Highly Rated Short Films *****");

if (!highlyRatedShorts.Any())
{
    Console.WriteLine("There are no films that meet your criteria.");
}
else
{
    foreach (var movie in highlyRatedShorts)
    {
        Console.WriteLine($"Title: {movie.Title} Rating: {movie.Rating} Length: {movie.Length}");
    }
}
// print Title, Rating, and DurationInMinutes for all movies that fit that criteria
