using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace jquery_ajax_crud.Models
{
    public class Student
    {
        [Key]
        public int stdudent_id { get; set; }

        [Required]
        public string student_name { get; set; }

        [Required]
        public int student_age { get; set; }

        [Required]
        [EmailAddress]
        public string student_email { get; set; }

        // Foreign Keys
        public int country_id { get; set; }
        public int state_id { get; set; }
        public int city_id { get; set; }
        public int villege_id { get; set; }



        // Navigation properties 

        [ForeignKey(nameof(country_id))]
        public BCountry? dirjumpcountry { get; set; }

        [ForeignKey(nameof(state_id))]
        public BState? dirstatejump { get; set; }

        [ForeignKey(nameof(city_id))]
        public BCity? dirjumpcity { get; set; }

        [ForeignKey(nameof(villege_id))]
        public BVillege? dirjumpvillege { get; set; }
    }
}
