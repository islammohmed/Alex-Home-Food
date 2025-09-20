using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Alex_Home_Food.Business.Interfaces;
using Alex_Home_Food.DTOs;
using System.Security.Claims;

namespace Alex_Home_Food.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // All order operations require authentication
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAllOrders()
        {
            try
            {
                var orders = await _orderService.GetAllOrdersAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all orders");
                return StatusCode(500, "An error occurred while retrieving orders");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrderById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid order ID");
                }

                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null)
                {
                    return NotFound($"Order with ID {id} not found");
                }

                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting order with ID {OrderId}", id);
                return StatusCode(500, "An error occurred while retrieving the order");
            }
        }

        [HttpGet("{id}/details")]
        public async Task<ActionResult<OrderDto>> GetOrderWithItems(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid order ID");
                }

                var order = await _orderService.GetOrderWithItemsAsync(id);
                if (order == null)
                {
                    return NotFound($"Order with ID {id} not found");
                }

                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting order details with ID {OrderId}", id);
                return StatusCode(500, "An error occurred while retrieving the order details");
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrdersByUserId(int userId)
        {
            try
            {
                if (userId <= 0)
                {
                    return BadRequest("Invalid user ID");
                }

                // Check if the current user is accessing their own orders or is an admin
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != userId.ToString())
                {
                    var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (!userRoles.Contains("Admin"))
                    {
                        return Forbid("You can only access your own orders");
                    }
                }

                var orders = await _orderService.GetOrdersByUserIdAsync(userId);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting orders for user {UserId}", userId);
                return StatusCode(500, "An error occurred while retrieving user orders");
            }
        }

        [HttpGet("my-orders")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetMyOrders()
        {
            try
            {
                var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(currentUserIdClaim, out int currentUserId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                var orders = await _orderService.GetOrdersByUserIdAsync(currentUserId);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting current user orders");
                return StatusCode(500, "An error occurred while retrieving your orders");
            }
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrdersByStatus(string status)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(status))
                {
                    return BadRequest("Status cannot be empty");
                }

                var orders = await _orderService.GetOrdersByStatusAsync(status);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting orders with status {Status}", status);
                return StatusCode(500, "An error occurred while retrieving orders by status");
            }
        }

        [HttpGet("date-range")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrdersByDateRange(
            [FromQuery] DateTime startDate, 
            [FromQuery] DateTime endDate)
        {
            try
            {
                if (startDate > endDate)
                {
                    return BadRequest("Start date cannot be greater than end date");
                }

                var orders = await _orderService.GetOrdersByDateRangeAsync(startDate, endDate);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting orders between {StartDate} and {EndDate}", startDate, endDate);
                return StatusCode(500, "An error occurred while retrieving orders by date range");
            }
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] OrderDto orderDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Set the user ID from the current authenticated user
                var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(currentUserIdClaim, out int currentUserId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                orderDto.UserId = currentUserId;
                orderDto.Status = "Pending"; // Set initial status

                var createdOrder = await _orderService.CreateOrderAsync(orderDto);
                return CreatedAtAction(nameof(GetOrderById), new { id = createdOrder.Id }, createdOrder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating order");
                return StatusCode(500, "An error occurred while creating the order");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderDto>> UpdateOrder(int id, [FromBody] OrderDto orderDto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid order ID");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != orderDto.Id)
                {
                    return BadRequest("Order ID in URL does not match order ID in body");
                }

                var updatedOrder = await _orderService.UpdateOrderAsync(orderDto);
                if (updatedOrder == null)
                {
                    return NotFound($"Order with ID {id} not found");
                }

                return Ok(updatedOrder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating order with ID {OrderId}", id);
                return StatusCode(500, "An error occurred while updating the order");
            }
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult<OrderDto>> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto statusDto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid order ID");
                }

                if (string.IsNullOrWhiteSpace(statusDto.Status))
                {
                    return BadRequest("Status cannot be empty");
                }

                var updatedOrder = await _orderService.UpdateOrderStatusAsync(id, statusDto.Status);
                if (updatedOrder == null)
                {
                    return NotFound($"Order with ID {id} not found");
                }

                return Ok(updatedOrder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating order status for ID {OrderId}", id);
                return StatusCode(500, "An error occurred while updating the order status");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteOrder(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid order ID");
                }

                var result = await _orderService.DeleteOrderAsync(id);
                if (!result)
                {
                    return NotFound($"Order with ID {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting order with ID {OrderId}", id);
                return StatusCode(500, "An error occurred while deleting the order");
            }
        }
    }
}