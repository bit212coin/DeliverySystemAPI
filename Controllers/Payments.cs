using DeliveryBusinessLayer;
using DeliveryDataAccess;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<PaymentsDTO>> GetAll()
        {
            return Ok(clsPaymentsBus.GetAllPayments());
        }

        [HttpGet("{id}")]
        public ActionResult<PaymentsDTO> GetById(int id)
        {
            var payment = clsPaymentsBus.GetPaymentById(id);

            if (payment == null)
                return NotFound();

            return Ok(payment);
        }

        [HttpPost]
        public ActionResult Add([FromBody] PaymentsDTO payment)
        {
            int id = clsPaymentsBus.AddPayment(payment);

            if (id <= 0)
                return BadRequest();

            return Ok(new { Payment_Id = id });
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] PaymentsDTO payment)
        {
            if (id != payment.Payment_Id)
                return BadRequest();

            bool result = clsPaymentsBus.UpdatePayment(payment);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool result = clsPaymentsBus.DeletePayment(id);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpPut("{id}/pay")]
        public ActionResult MarkAsPaid(int id, [FromQuery] string transactionId = null)
        {
            bool result = clsPaymentsBus.MarkAsPaid(id, transactionId);

            if (!result)
                return NotFound();

            return Ok("Payment marked as paid");
        }

        [HttpGet("order/{orderId}")]
        public ActionResult<PaymentsDTO> GetByOrder(int orderId)
        {
            var payment = clsPaymentsBus.GetPaymentByOrderId(orderId);

            if (payment == null)
                return NotFound();

            return Ok(payment);
        }
    }
}