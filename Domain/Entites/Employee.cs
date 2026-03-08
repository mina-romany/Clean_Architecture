using System.ComponentModel.DataAnnotations;

namespace Domain.Entites
{
    public class Employee
    {
        [Key]
        public int Number { get; set; } // nvarchar(255) - string
        public string Name { get; set; } // nvarchar(255) - string
        public string? AccountNumber { get; set; } // nvarchar(150) - string (nullable)
        public int? Branch_ID { get; set; } // int (nullable)
        public int? Department_ID { get; set; } // int (nullable)
        public int? DepartmentSectionID { get; set; } // int (nullable)
        public int? JobPosition_ID { get; set; } // int (nullable)
        public string? Remarks { get; set; } // nvarchar(255) - string (nullable)
        //public string? Password { get; set; } // nvarchar(50) - string (nullable)
        public bool? Active { get; set; } // bit (nullable)
        public int? QualificationStudy_ID { get; set; } // int (nullable)
        public int? MaritalStatus_ID { get; set; } // int (nullable)
        public int? MilitaryStatus_ID { get; set; } // int (nullable)
        public string? Nationality_ID { get; set; } // varchar(50) - string (nullable)
        public int? EmploymentStatus_ID { get; set; } // int (nullable)
        public DateTime? Hiring_Date { get; set; } // datetime (nullable)
        public string? GraduationYear { get; set; } // nvarchar(50) - string (nullable)
        public string? GraduationGrade { get; set; } // nvarchar(50) - string (nullable)
        public DateTime? BirthDate { get; set; } // datetime (nullable)
        public string? BirthPlace { get; set; } // nvarchar(50) - string (nullable)
        public int? ChlidernNumbers { get; set; } // int (nullable)
        public string? IDOrPassport { get; set; } // nvarchar(50) - string (nullable)
        public string? Religion { get; set; } // nvarchar(50) - string (nullable)
        public string? Gender { get; set; } // nvarchar(50) - string (nullable)
        public bool? IsSectionLeader { get; set; } // bit (nullable)
        public DateTime? JobHiringDate { get; set; } // datetime (nullable)
        public string? Address { get; set; } // nvarchar(150) - string (nullable)
        public int? GovernorateID { get; set; } // int (nullable)
        public string? Telephone { get; set; } // nvarchar(50) - string (nullable)
        public string? Mobile { get; set; } // nvarchar(50) - string (nullable)
        public string? SchoolOrinstituteOrFaculty { get; set; } // nvarchar(150) - string (nullable)
        public string? LearningSection { get; set; } // nvarchar(50) - string (nullable)
        public string? PostGraduate { get; set; } // nvarchar(max) - string (nullable)
        public string? AdminLevel { get; set; } // nvarchar(50) - string (nullable)
        public string? Email { get; set; } // nvarchar(150) - string (nullable)
        public bool? BirthDate_Is_Published { get; set; } // bit (nullable)
        public string? Image { get; set; } // nvarchar(50) - string (nullable)
    }
}