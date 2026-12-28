using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Student[]> Get()
        {
            try
            {
                Student[] students = DBStudentsMock.students.ToArray();
                return Ok(students);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status400BadRequest, e.Message);
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Student))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Get(int id)
        {
            try
            {
                Student stu2Find = DBStudentsMock.students.FirstOrDefault(stu => stu.ID == id);
                if (stu2Find == null)
                {
                    return NotFound($"student with id= {id} was not found in the Get by ID!");
                }
                return Ok(stu2Find);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Student))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Post([FromBody] Student value)
        {
            try
            {
                if (value == null)
                    return BadRequest(value);
                else if (value.ID != 0)
                    return StatusCode(StatusCodes.Status500InternalServerError);

                value.ID = DBStudentsMock.students.Max(stu => stu.ID) + 1;
                DBStudentsMock.students.Add(value);

                return CreatedAtAction(nameof(Get), new { id = value.ID }, value);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}



