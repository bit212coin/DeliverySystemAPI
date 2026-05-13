using DeliveryBusinessLayer;
using DeliveryDataAccess;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<OrderItemsDTO>> GetAll()
        {
            return Ok(clsOrderItemsBus.GetAllOrderItems());
        }

        [HttpGet("{id}")]
        public ActionResult<OrderItemsDTO> GetById(int id)
        {
            var item = clsOrderItemsBus.GetOrderItemById(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpPost]
        public ActionResult Add([FromBody] OrderItemsDTO item)
        {
            int id = clsOrderItemsBus.AddOrderItem(item);

            if (id <= 0)
                return BadRequest();

            return Ok(new { Order_Item_Id = id });
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] OrderItemsDTO item)
        {
            if (id != item.Order_Item_Id)
                return BadRequest();

            bool result = clsOrderItemsBus.UpdateOrderItem(item);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool result = clsOrderItemsBus.DeleteOrderItem(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}