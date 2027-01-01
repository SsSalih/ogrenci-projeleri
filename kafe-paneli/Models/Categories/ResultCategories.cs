namespace KafeProject.Models.Categories
{
    public class ResultCategories
    {
        public class ApiResponse<T>
        {
            public bool Succes { get; set; }
            public string Message { get; set; }
            public T Data { get; set; }
            public string ErrorCode { get; set; }
        }

        public class ResultCategory
        {
            public int Id { get; set; }
            public string Name { get; set; }
            
        }
    }
}
