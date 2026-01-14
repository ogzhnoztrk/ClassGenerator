using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CG.Models
{
    public class ColumnInfo
    {
        public string col_name { get; set; }
        public string data_type { get; set; }
        public bool is_nullable { get; set; }
    }
}
