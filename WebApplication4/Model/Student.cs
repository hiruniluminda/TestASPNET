using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebApplication4.Model
{
    public class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int student_Id { get; set; }
        public string studentName { get; set; }
        public string studentDescription { get; set; }
        public string birth_Date { get; set; }
        public string school { get; set; }
        public int subject_Id { get; set; }

        [ForeignKey("subject_Id")]
        [JsonIgnore]
        public virtual Subject? Subject { get; set; }
    }
}
