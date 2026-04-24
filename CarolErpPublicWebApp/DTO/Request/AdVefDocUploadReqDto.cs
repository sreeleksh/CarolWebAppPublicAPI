using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CarolErpPublicWebApp.DTO.Request
{

    public class AdminVerfDocUploadReqDto
    {
        public string p_value { get; set; } = string.Empty;
        public string DocData1 { get; set; }
        public string DocData2 { get; set; }
        public string DocData3 { get; set; }
    }
}
