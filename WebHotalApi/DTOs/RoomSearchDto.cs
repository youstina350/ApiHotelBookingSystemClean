namespace WebHotalApi.DTOs
{
    public class RoomSearchDto
    {
        public string? Name { get; set; }
        public int? RoomTypeId { get; set; }
        public int? Page { get; set; } = 1;
        public int? PageSize { get; set; } = 6;
    }
}
