using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ProjectAppContactos.Models.Dtos.Common
{
    public class ResponseDto<T>
    {
        public T? Data { get; set; }
        public string? Message { get; set; }
        [JsonIgnore]
        public int StatusCode { get; set; }
        public bool Status { get; set; }

    }
}
