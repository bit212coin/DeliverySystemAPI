using DeliveryBusinessLayer;
using DeliveryDataAccess;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<UsersDTO>> GetAll()
        {
            return Ok(clsUsersBus.GetAllUsers());
        }

        [HttpGet("{id}")]
        public ActionResult<UsersDTO> GetById(int id)
        {
            var user = clsUsersBus.GetUserById(id);

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost]
        public ActionResult Add([FromBody] UsersDTO user)
        {
            int id = clsUsersBus.AddUser(user);

            if (id <= 0)
                return BadRequest();

            return Ok(new { User_Id = id });
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] UsersDTO user)
        {
            if (id != user.User_Id)
                return BadRequest();

            bool result = clsUsersBus.UpdateUser(user);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool result = clsUsersBus.DeleteUser(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}