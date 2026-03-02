namespace OnlineShop.ApiResponses
{
    public class ApiResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
        public object statusCode { get; set; }

        public object data { get; set; }

        public static ApiResponse Success(object data, string message = "Operation successful")
        {
            return new ApiResponse
            {
                success = true,
                statusCode = 200,
                message = message,
                data = data
            };
        }
        public static ApiResponse Failure(string message = "Operation failed", object data = null)
        {
            return new ApiResponse
            {
                success = false,
                statusCode = 400,
                message = message,
                data = data
            };
        }
    }
}
