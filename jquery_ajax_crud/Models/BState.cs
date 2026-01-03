using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace jquery_ajax_crud.Models
{
    public class BState
    {
        [Key]
        public int state_id { get; set; }

        [Required]
        public string state_name { get; set; }

        
        public int country_id { get; set; }

        [ForeignKey("country_id")]
        public BCountry jumpcountry { get; set; }
    }
}
