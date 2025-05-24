using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.DTOs
{
    internal class BasicInfo
    {
        /* Data Members Of BasicInfo */
        public Guid ID { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string DateOfBirth { get; set; }
        public string DateOfJoin { get; set; }
        public string Role { get; set; }

        /* Constructors */
    }
}
