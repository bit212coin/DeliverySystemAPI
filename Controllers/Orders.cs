using DeliveryBusinessLayer;
using DeliveryDataAccess;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<OrdersDTO>> GetAll()
        {
            return Ok(clsOrdersBus.GetAllOrders());
        }

        [HttpGet("{id}")]
        public ActionResult<OrdersDTO> GetById(int id)
        {
            var order = clsOrdersBus.GetOrderById(id);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpPost]
        public ActionResult Add([FromBody] OrdersDTO order)
        {
            int id = clsOrdersBus.AddOrder(order);

            if (id <= 0)
                return BadRequest();

            return Ok(new { Order_Id = id });
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] OrdersDTO order)
        {
            if (id != order.Order_Id)
                return BadRequest();

            bool result = clsOrdersBus.UpdateOrder(order);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool result = clsOrdersBus.DeleteOrder(id);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpPut("{id}/status")]
        public ActionResult ChangeStatus(int id, [FromQuery] string status)
        {
            bool result = clsOrdersBus.ChangeOrderStatus(id, status);

            if (!result)
                return BadRequest();

            return Ok();
        }

        [HttpPut("{id}/driver")]
        public ActionResult AssignDriver(int id, [FromQuery] int driverId)
        {
            bool result = clsOrdersBus.AssignDriver(id, driverId);

            if (!result)
                return BadRequest();

            return Ok();
        }

        [HttpGet("{id}/total")]
        public ActionResult<decimal> RecalculateTotal(int id)
        {
            return Ok(clsOrdersBus.RecalculateTotal(id));
        }
    }
}