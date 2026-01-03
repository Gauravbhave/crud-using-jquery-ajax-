using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace jquery_ajax_crud.Models
{
    public class BCity
    {
        [Key]
        public int city_id { get; set; }

        [Required]
        public string city_name { get; set; }

        public int state_id { get; set; }

        [ForeignKey("state_id")]
        public BState jumpstate { get; set; }

    }
}
