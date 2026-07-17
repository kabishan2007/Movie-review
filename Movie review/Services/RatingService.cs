using Movie_review.DTOs.Requests;
using Movie_review.DTOs.Responses;
using Movie_review.Models;
using Movie_review.Repositories;

namespace Movie_review.Services
{
    public class RatingService : IRatingService
    {
        private readonly IRatingRepository _ratingRepository;
        private readonly IMovieRepository _movieRepository;

        public RatingService(IRatingRepository ratingRepository, IMovieRepository movieRepository)
        {
            _ratingRepository = ratingRepository;
            _movieRepository = movieRepository;
        }

        public async Task<RatingResponseDto> RateMovieAsync(int UserId, int MovieId, RatingRequestDto request)
        {
            
            var Movie = await _movieRepository.GetMovieByIdAsync(MovieId);
            if (Movie is null)
            {
                throw new KeyNotFoundException("Movie not found.");
            }

            var existingRating = await _ratingRepository.GetRatingByUserAndMovieAsync(UserId,MovieId);

            Rating rating;
            if (existingRating is null)
            {
                rating = new Rating
                {
                    UserId = UserId,
                    MovieId = MovieId,
                    Score = request.Score
                };
               await _ratingRepository.CreateRatingAsync(rating);
            }
            else
            {
                existingRating.Score = request.Score;
                 await _ratingRepository.UpdateRatingAsync(existingRating);
            }


            var newAverage = await _ratingRepository.GetAverageRatingForMovieAsync(MovieId);
            Movie.AverageRating = newAverage;
            await _movieRepository.UpdateMovieAsync(Movie);

            return new RatingResponseDto
            {
                MovieId = MovieId,
                UserId = UserId,
                Score = rating.Score,
                AverageRating = newAverage
            };
        }
    }
}

   