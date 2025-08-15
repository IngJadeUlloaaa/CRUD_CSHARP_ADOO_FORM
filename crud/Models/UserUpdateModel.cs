using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud.Models
{
    public class UserUpdateModel
    {
        public int id { get; set; }
        public string Nickname { get; set; }
        public string Passwd { get; set; }
    }
}
