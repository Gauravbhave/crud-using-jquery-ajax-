using jquery_ajax_crud.Data;
using jquery_ajax_crud.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace jquery_ajax_crud.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        public StudentController(AppDbContext dbcontent)
        {
            _dbcontext = dbcontent;
        }

        [HttpGet]
        public IActionResult Getallstudents()
        {
            var alldata = _dbcontext.Students.Include(x => x.dirjumpcountry).Include(x => x.dirstatejump)
                          .Include(x => x.dirjumpcity).Include(x => x.dirjumpvillege).ToList();

            return Ok(alldata);
        }


        [HttpGet("{id}")]
        public IActionResult Getstudentbyid(int id)
        {
            var singlerow = _dbcontext.Students.Include(x => x.dirjumpcountry).Include(x => x.dirstatejump)
                            .Include(x => x.dirjumpcity).Include(x => x.dirjumpvillege).FirstOrDefault(x => x.stdudent_id == id);

            if (singlerow == null)
            {
                return NotFound();
            }
            return Ok(singlerow);
        }

        [HttpPost]
        public IActionResult Createstudent([FromBody] Student std)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _dbcontext.Students.Add(std);
                _dbcontext.SaveChanges();
                return Ok(std);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
            }
        }


        [HttpPut("{id}")]
        public IActionResult Editstudentbyid(int id, [FromBody] Student stu)
        {

            if (ModelState.IsValid)
            {
                var findrow = _dbcontext.Students.FirstOrDefault(x => x.stdudent_id == id);

                if (findrow == null)
                {
                    return NotFound();
                }

                findrow.student_name = stu.student_name;
                findrow.student_age = stu.student_age;
                findrow.student_email = stu.student_email;
                findrow.country_id = stu.country_id;
                findrow.state_id = stu.state_id;
                findrow.city_id = stu.city_id;
                findrow.villege_id = stu.villege_id;

                _dbcontext.SaveChanges();
                return Ok(findrow);
            }
            return BadRequest();
        }

        [HttpDelete("{id}")]
        public IActionResult Deletestudentbyid(int id)
        {

            var studentrow = _dbcontext.Students.FirstOrDefault(x => x.stdudent_id == id);
            if (studentrow == null)
            {
                return NotFound();
            }
            _dbcontext.Students.Remove(studentrow);
            _dbcontext.SaveChanges();
            return Ok(studentrow);
        }


        [HttpGet("country/{countryid}")]
        public IActionResult Getstates(int countryid)
        {
            var getselectedstates = _dbcontext.Mystates.Where(x => x.country_id == countryid).ToList();
            if (getselectedstates.Count == 0)
            {
                return NotFound("No state found for this country");
            }
            return Ok(getselectedstates);
        }


        [HttpGet("state/{stateid}")]
        public IActionResult Getcities(int stateid)
        {
            var getselectedcities = _dbcontext.Mycities.Where(x => x.state_id == stateid).ToList();
            if (getselectedcities.Count == 0)
            {
                return NotFound("No cities found for this state");
            }
            return Ok(getselectedcities);
        }


        [HttpGet("city/{cityid}")]
        public IActionResult GetVillege(int cityid)
        {
            var getselectedvillege = _dbcontext.Myvilleges.Where(x => x.city_id == cityid).ToList();
            if (getselectedvillege.Count == 0)
            {
                return NotFound("No villege found for this city");
            }
            return Ok(getselectedvillege);
        }



        [HttpGet("search/{username}")]
        public IActionResult searchingusername(string username)
        {
           if(string.IsNullOrWhiteSpace(username))
           {
                return BadRequest("Name empty nahi hona chahiye");
           }

            var students = _dbcontext.Students.Where(x => x.student_name.Contains(username)).ToList();

            if (students.Count == 0)
            {
                return NotFound("No student found !");
            }
            return Ok(students);   
        }

        [HttpGet("sort/age/{order}")]
        public IActionResult sortbyage(string order)
        {
            var student = _dbcontext.Students
                        .Include(s => s.dirjumpcountry)
                        .Include(s => s.dirstatejump)
                        .Include(s => s.dirjumpcity)
                        .Include(s => s.dirjumpvillege).ToList();

            if (order.ToLower() == "asc")
            {
                student = student.OrderBy(x => x.student_age).ToList();
            }
            else
            {
                student = student.OrderByDescending(x => x.student_age).ToList();
            }
            return Ok(student);
        }


        [HttpGet("filter/{myvalue}")]
        public IActionResult filtertable(string myvalue)
        {
            var studentlist = _dbcontext.Students
                       .Include(s => s.dirjumpcountry)
                       .Include(s => s.dirstatejump)
                       .Include(s => s.dirjumpcity)
                       .Include(s => s.dirjumpvillege).AsQueryable();

            if (myvalue == "teenager")
            {
                studentlist = studentlist.Where(x => x.student_age < 18);
            }
            else if (myvalue == "adult")
            {
                studentlist = studentlist.Where(x => x.student_age >= 18 && x.student_age <= 50);
            }
            else if (myvalue == "old")
            {
                studentlist = studentlist.Where(x => x.student_age >= 51);
            }
            else if (myvalue == "all")
            {
                studentlist = studentlist;
            }
            else
            {
                return BadRequest("Invalid filter value !");
            }

            return Ok(studentlist.ToList());
        }


        
    }
}
