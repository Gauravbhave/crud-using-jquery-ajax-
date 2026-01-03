using System.ComponentModel.DataAnnotations;

namespace jquery_ajax_crud.Models
{
    public class BCountry
    {
        [Key]
        public int country_id { get; set; }

        [Required]
        public string country_name { get; set; }
    }
}
