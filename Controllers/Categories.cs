using DeliveryBusinessLayer;
using DeliveryDataAccess;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<CategoriesDTO>> GetAll()
        {
            return Ok(clsCategoriesBus.GetAllCategories());
        }

        [HttpGet("{id}")]
        public ActionResult<CategoriesDTO> GetById(int id)
        {
            var category = clsCategoriesBus.GetCategoryById(id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        [HttpPost]
        public ActionResult Add([FromBody] CategoriesDTO category)
        {
            int id = clsCategoriesBus.AddCategory(category);

            if (id <= 0)
                return BadRequest();

            return Ok(new { Category_Id = id });
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] CategoriesDTO category)
        {
            if (id != category.Category_Id)
                return BadRequest();

            bool result = clsCategoriesBus.UpdateCategory(category);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool result = clsCategoriesBus.DeleteCategory(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}