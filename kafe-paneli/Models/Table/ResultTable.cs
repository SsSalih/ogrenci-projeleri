namespace KafeProject.Models.Table
{
    public class ApiResponse<T>
    {
        public bool Succes { get; set; }   
        public string Message { get; set; }
        public T Data { get; set; }
        public string ErrorCode { get; set; }
    }
    public class ResultTable
    {
        public int Id { get; set; }
        public int TableNumber { get; set; }
        public int Capacity { get; set; }
        public bool IsActive { get; set; }
    }
}
