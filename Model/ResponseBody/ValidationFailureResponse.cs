using WinITTask.Exceptions;

namespace WinITTask.Model.ResponseBody
{
    public class ValidationFailureResponse
    {
        public string Status { get; set; } 
        public string Message { get; set; } 
        public List<FieldError> ValidationErrors { get; set; } 
    }
}

