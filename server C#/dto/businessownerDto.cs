using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dto
{
    public class businessownerDto
    {
        public int BusinessId { get; set; }

        public string BusinessName { get; set; } = null!;

        public int ManagerId { get; set; }

        public string CityName { get; set; } = null!;

        public string StreetName { get; set; } = null!;

        public int NumHouse { get; set; }

        public string BusinessMail { get; set; } = null!;

        public int BusinessPhone { get; set; }

        public string BusinessLogo { get; set; } = null!;

        public int? CategoryId { get; set; }
        public string categoryname { get; set; } = null!;
    }
}
