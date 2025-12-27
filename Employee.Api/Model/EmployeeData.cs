using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.Api.Model
{
    [Table("employeeMaster", Schema = "dbo")] // ⭐ Nom EXACT de votre table
    public class EmployeeData
    {
        [Key]
        [Column("employeeId")] // ⭐ Nom EXACT : "employedd" avec 'l' minuscule
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int employeeId { get; set; }

        [Column("firstName")]
        [MaxLength(50)]
        public string firstName { get; set; } = "";

        [Column("lastName")]
        [MaxLength(50)]
        public string lastName { get; set; } = "";

        [Column("email")]
        [MaxLength(50)]
        public string email { get; set; } = "";

        [Column("contantNo")]
        [MaxLength(50)]
        public string contantNo { get; set; } = "";

        [Column("city")]
        [MaxLength(50)]
        public string city { get; set; } = "";

        [Column("address")]
        [MaxLength(50)]
        public string address { get; set; } = "";
    }
}