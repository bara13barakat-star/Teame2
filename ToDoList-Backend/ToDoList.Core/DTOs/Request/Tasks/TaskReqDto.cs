using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ToDoList.Core.Enums;

namespace ToDoList.Core.DTOs.Request.Tasks
{
    public class TaskReqDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime DeliveryDate { get; set; }
        public Priority Priority { get; set; }
    }
}
