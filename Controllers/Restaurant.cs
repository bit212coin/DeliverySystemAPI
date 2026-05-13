using DeliveryBusinessLayer;
using DeliveryDataAccess;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<RestaurantsDTO>> GetAll()
        {
            return Ok(clsRestaurantsBus.GetAllRestaurants());
        }

        [HttpGet("{id}")]
        public ActionResult<RestaurantsDTO> GetById(int id)
        {
            var restaurant = clsRestaurantsBus.GetRestaurantById(id);

            if (restaurant == null)
                return NotFound();

            return Ok(restaurant);
        }

        [HttpPost]
        public ActionResult Add([FromBody] RestaurantsDTO restaurant)
        {
            int id = clsRestaurantsBus.AddRestaurant(restaurant);

            if (id <= 0)
                return BadRequest();

            return Ok(new { Restaurant_Id = id });
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] RestaurantsDTO restaurant)
        {
            if (id != restaurant.Restaurant_Id)
                return BadRequest();

            bool result = clsRestaurantsBus.UpdateRestaurant(restaurant);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool result = clsRestaurantsBus.DeleteRestaurant(id);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpPut("{id}/status")]
        public ActionResult ChangeStatus(int id, [FromQuery] bool isOpen)
        {
            bool result = clsRestaurantsBus.ChangeRestaurantStatus(id, isOpen);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}