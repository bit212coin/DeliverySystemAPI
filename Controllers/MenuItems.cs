using DeliveryBusinessLayer;
using DeliveryDataAccess;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<MenuItemsDTO>> GetAll()
        {
            return Ok(clsMenuItemsBus.GetAllMenuItems());
        }

        [HttpGet("{id}")]
        public ActionResult<MenuItemsDTO> GetById(int id)
        {
            var item = clsMenuItemsBus.GetMenuItemById(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpPost]
        public ActionResult Add([FromBody] MenuItemsDTO item)
        {
            int id = clsMenuItemsBus.AddMenuItem(item);

            if (id <= 0)
                return BadRequest();

            return Ok(new { Item_Id = id });
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] MenuItemsDTO item)
        {
            if (id != item.Item_Id)
                return BadRequest();

            bool result = clsMenuItemsBus.UpdateMenuItem(item);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool result = clsMenuItemsBus.DeleteMenuItem(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}