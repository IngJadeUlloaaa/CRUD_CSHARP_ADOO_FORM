using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud.Models
{
    public class UserModels
    {
        public int id { get; set; }

        public string Nickname { get; set; }

        public string Passwd { get; set; }

        public DateTimeOffset Created_at { get; set; }
    }
}
