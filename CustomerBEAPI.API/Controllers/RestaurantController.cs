using CustomerBEAPI.Application.DTOs;
using CustomerBEAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CustomerBEAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RestaurantController : ControllerBase
    {
        private readonly IRestaurantService _restaurantService;

        public RestaurantController(IRestaurantService restaurantService)
        {
            _restaurantService = restaurantService;
        }

        [HttpPost("tables")]
        public async Task<IActionResult> CreateTable([FromBody] CreateTableDto dto)
        {
            try
            {
                var result = await _restaurantService.CreateTableAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException != null ? ex.InnerException.Message : ex.Message);
            }
        }

        [HttpGet("slots")]
        public async Task<IActionResult> GetAvailableSlots([FromQuery] DateTime date)
        {
            try
            {
                var result = await _restaurantService.GetAvailableSlotsAsync(date);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("reservations")]
        public async Task<IActionResult> BookTable([FromBody] BookTableDto dto)
        {
            try
            {
                var result = await _restaurantService.BookTableAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("reservations/{id}")]
        public async Task<IActionResult> GetReservation(int id)
        {
            try
            {
                var result = await _restaurantService.GetReservationAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("reservations/{id}")]
        public async Task<IActionResult> CancelReservation(int id)
        {
            try
            {
                var success = await _restaurantService.CancelReservationAsync(id);
                if (success)
                    return Ok(new { Message = "Reservation cancelled successfully." });
                return NotFound("Reservation not found.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
