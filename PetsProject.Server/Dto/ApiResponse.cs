namespace PetsProject.Server.Dto
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }//enum Status { ResponseQuery, Error, Partially ResponseQuery }
        public string Message { get; set; }
        public T? Data { get; set; }

        public ApiResponse(T? data, string message = "Success", bool success = true)
        {
            Data = data;
            Message = message;
            Success = success;
        }
    }
}
