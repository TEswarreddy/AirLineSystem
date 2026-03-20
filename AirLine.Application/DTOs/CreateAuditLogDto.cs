namespace AirLine.Application.DTOs
{
    public class CreateAuditLogDto
    {
        public Guid UserId { get; set; }
        public string UserEmail { get; set; }= null!;
        public string Action { get; set; }= null!;
        public string EntityName { get; set; }= null!;
        public Guid? EntityId { get; set; }= null!;
        public string Severity { get; set; } = "Info";
        public string Description { get; set; }= null!;
        public string IPAddress { get; set; }= null!;
    }
}