using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace DotnetCRUDApp.Models
{

    public class Student
        {
        // Properties of the Student class
            [Required]
            public int studentId { get; set; }
            [Required]
            public string studentName { get; set; }
            [Required]
            public string studentGender { get; set; }
            [Required]
            public int age { get; set; }
            [Required]
            [JsonProperty("class")] // Map JSON "class" to _class
            public string _class { get; set; }
            [Required]
            public string fatherName { get; set; }
        }

}
