using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace CarolErpPublicWebApp.DTO.Request
{
    public class PasswordDto
    {
        public int EMP_CODE { get; set; }
        public string PASSWORD { get; set; }
        public string Tag { get; set; }
        public string Nonce { get; set; }
    }
}
