using DeliveryBusinessLayer;
using DeliveryDataAccess;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<ReviewsDTO>> GetAll()
        {
            return Ok(clsReviewsBus.GetAllReviews());
        }

        [HttpGet("{id}")]
        public ActionResult<ReviewsDTO> GetById(int id)
        {
            var review = clsReviewsBus.GetReviewById(id);

            if (review == null)
                return NotFound();

            return Ok(review);
        }

        [HttpPost]
        public ActionResult Add([FromBody] ReviewsDTO review)
        {
            int id = clsReviewsBus.AddReview(review);

            if (id <= 0)
                return BadRequest();

            return Ok(new { Review_Id = id });
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] ReviewsDTO review)
        {
            if (id != review.Review_Id)
                return BadRequest();

            bool result = clsReviewsBus.UpdateReview(review);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool result = clsReviewsBus.DeleteReview(id);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpGet("restaurant/{restaurantId}/rating")]
        public ActionResult<double> GetRating(int restaurantId)
        {
            return Ok(clsReviewsBus.GetRestaurantRating(restaurantId));
        }
    }
}