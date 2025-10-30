using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codefirstframework
{
   public class IPL
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]

        [Required(ErrorMessage = "Please enter Teamid")]
        [RegularExpression(@"^T\d{3}$", ErrorMessage = "invalid teamid")]
        public String Teamid{ get; set; }
        [Column("TeamName",TypeName ="varchar")]
        [StringLength(20)]
        [Required(ErrorMessage ="Please enter Teamname")]
        public string Tname { get; set; }
        [Column( TypeName = "varchar")]
        [MaxLength(20)]
       [ MinLength(3)]
        [Required(ErrorMessage = "Please enter captain name")]
        public String Captain { get; set; }
        [Column(TypeName = "varchar")]
        [MaxLength(20)]
        public string state { get; set; }
        public int Budget { get; set; }

    }
}
