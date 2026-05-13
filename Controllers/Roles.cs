using DeliveryBusinessLayer;
using DeliveryBusinessLayer;
using DeliveryDataAccess;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<RolesDTO>> GetAll()
        {
            return Ok(clsRolesBus.GetAllRoles());
        }

        [HttpGet("{id}")]
        public ActionResult<RolesDTO> GetById(int id)
        {
            var role = clsRolesBus.GetRoleById(id);

            if (role == null)
                return NotFound();

            return Ok(role);
        }

        [HttpPost]
        public ActionResult Add([FromBody] RolesDTO role)
        {
            int id = clsRolesBus.AddRole(role);

            if (id <= 0)
                return BadRequest();

            return Ok(new { Role_Id = id });
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] RolesDTO role)
        {
            if (id != role.Role_Id)
                return BadRequest();

            bool result = clsRolesBus.UpdateRole(role);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool result = clsRolesBus.DeleteRole(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}