using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Model
{
    public class Subject
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int subject_Id { get; set; }
        public string subjectName { get; set; }
        public ICollection<Student> students { get; set; }

    }
}
