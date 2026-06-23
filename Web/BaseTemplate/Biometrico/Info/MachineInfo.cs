using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Biometrico.Info
{
    public class MachineInfo
    {
        public int MachineNumber { get; set; }
        public int IndRegID { get; set; }
        public DateTime DateTimeRecord { get; set; }
        public int dwInOutMode { get; set; }
        public string NameUser { get; set; }

    }
}