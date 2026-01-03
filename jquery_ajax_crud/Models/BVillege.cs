using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace jquery_ajax_crud.Models
{
    public class BVillege
    {
        [Key]
        public int villege_id { get; set; }

        [Required]
        public string villege_name { get; set; }

        public int city_id { get; set; }

        [ForeignKey("city_id")]
        public BCity jumpcity { get; set; }

        


    }
}
