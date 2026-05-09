using System;
using System.ComponentModel.DataAnnotations;

namespace CUSO_FinalProject.Models
{
    public class MemberProfileViewModel
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public string Gender { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        public string Address { get; set; }
    }
}
