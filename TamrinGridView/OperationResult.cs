using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamrinGridView
{
    public class OperationResult
    {
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public static OperationResult Faild(string message)
        {
            return new OperationResult
            {
                IsSuccess = false,
                Message = message
            };
        }
        public static OperationResult Success()
        {
            return new OperationResult
            {
                IsSuccess = true
            };
        }
    }
}
