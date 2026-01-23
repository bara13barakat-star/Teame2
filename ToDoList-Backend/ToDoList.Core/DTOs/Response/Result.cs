using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Core.DTOs.Response
{
    public class Result<T>
    {
        public string? Message { get; set; }
        public T? Data { get; set; } =default;
        public bool Success { get; set; }
        public Result(T? data, string? message = null)
        {
            Success = true;
            Data = data;
            Message = message;
        }
        public Result(string? message)
        {
            Message = message;
            Success = false;

        }
        public Result(bool success, string? message)
        {
            Success = success;
            Message = message;
        }
    };

}
