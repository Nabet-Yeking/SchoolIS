using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.DTOs
{
    internal sealed class Announcement
    {
        public string Subject { get; set; }
        public string Message { get; set; }
        public string PostDate { get; set; }
    }
}
