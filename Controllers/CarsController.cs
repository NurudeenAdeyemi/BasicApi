using BasicApi.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BasicApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        // GET: api/<CarsController>
        [HttpGet]
        public IActionResult Get()
        {
            var cars = Car.cars;
            return Ok(cars);
        }

        // GET api/<CarsController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var car = Car.cars.FirstOrDefault(c => c.Id == id);
            if(car == null)
            {
                return NotFound($"Car with {id} does not exist");
            }
            return Ok(car);
        }

        // POST api/<CarsController>
        [HttpPost]
        public IActionResult Post([FromBody] Car car)
        {
            Car.cars.Add(car);
            return CreatedAtAction(nameof(Get), new { id = car.Id }, car);
        }

        // PUT api/<CarsController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody]Car car)
        {
            var existingCar = Car.cars.FirstOrDefault(c => c.Id == id);
            if (existingCar == null)
            {
                return NotFound();
            }
            existingCar.Make = car.Make;
            existingCar.Model = car.Model;
            existingCar.Year = car.Year;
            existingCar.Color = car.Color;
            return Ok(existingCar);
        }

        // DELETE api/<CarsController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var car = Car.cars.FirstOrDefault(c => c.Id == id);
            if (car == null)
            {
                return NotFound();
            }
            Car.cars.Remove(car);
            return Ok($"Car with id {id} succesfully deleted");
        }
    }
}
