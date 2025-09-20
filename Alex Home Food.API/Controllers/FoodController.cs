using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Alex_Home_Food.Business.Interfaces;
using Alex_Home_Food.DTOs;

namespace Alex_Home_Food.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FoodController : ControllerBase
    {
        private readonly IFoodService _foodService;
        private readonly ILogger<FoodController> _logger;

        public FoodController(IFoodService foodService, ILogger<FoodController> logger)
        {
            _foodService = foodService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FoodDto>>> GetAllFoods()
        {
            try
            {
                var foods = await _foodService.GetAllFoodsAsync();
                return Ok(foods);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all foods");
                return StatusCode(500, "An error occurred while retrieving foods");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FoodDto>> GetFoodById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid food ID");
                }

                var food = await _foodService.GetFoodByIdAsync(id);
                if (food == null)
                {
                    return NotFound($"Food with ID {id} not found");
                }

                return Ok(food);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting food with ID {FoodId}", id);
                return StatusCode(500, "An error occurred while retrieving the food");
            }
        }

        [HttpPost]
        [Authorize] // Require authentication for creating food items
        public async Task<ActionResult<FoodDto>> CreateFood([FromBody] FoodDto foodDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdFood = await _foodService.AddFoodAsync(foodDto);
                return CreatedAtAction(nameof(GetFoodById), new { id = createdFood.Id }, createdFood);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating food");
                return StatusCode(500, "An error occurred while creating the food");
            }
        }

        [HttpPut("{id}")]
        [Authorize] // Require authentication for updating food items
        public async Task<ActionResult<FoodDto>> UpdateFood(int id, [FromBody] FoodDto foodDto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid food ID");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != foodDto.Id)
                {
                    return BadRequest("Food ID in URL does not match food ID in body");
                }

                var updatedFood = await _foodService.UpdateFoodAsync(foodDto);
                if (updatedFood == null)
                {
                    return NotFound($"Food with ID {id} not found");
                }

                return Ok(updatedFood);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating food with ID {FoodId}", id);
                return StatusCode(500, "An error occurred while updating the food");
            }
        }

        [HttpDelete("{id}")]
        [Authorize] // Require authentication for deleting food items
        public async Task<ActionResult> DeleteFood(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid food ID");
                }

                var result = await _foodService.DeleteFoodAsync(id);
                if (!result)
                {
                    return NotFound($"Food with ID {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting food with ID {FoodId}", id);
                return StatusCode(500, "An error occurred while deleting the food");
            }
        }
    }
}