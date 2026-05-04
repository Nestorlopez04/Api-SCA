namespace API_SCA.Models
{
    public class ApiResponseDto <T>
    {
        public bool Ok { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
    }
}
