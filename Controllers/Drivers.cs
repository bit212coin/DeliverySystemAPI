using DeliveryBusinessLayer;
using DeliveryDataAccess;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriversController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<DriversDTO>> GetAll()
        {
            return Ok(clsDriversBus.GetAllDrivers());
        }

        [HttpGet("{id}")]
        public ActionResult<DriversDTO> GetById(int id)
        {
            var driver = clsDriversBus.GetDriverById(id);

            if (driver == null)
                return NotFound();

            return Ok(driver);
        }

        [HttpPost]
        public ActionResult Add([FromBody] DriversDTO driver)
        {
            int id = clsDriversBus.AddDriver(driver);

            if (id <= 0)
                return BadRequest();

            return Ok(new { Driver_Id = id });
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] DriversDTO driver)
        {
            if (id != driver.Driver_Id)
                return BadRequest();

            bool result = clsDriversBus.UpdateDriver(driver);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool result = clsDriversBus.DeleteDriver(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}