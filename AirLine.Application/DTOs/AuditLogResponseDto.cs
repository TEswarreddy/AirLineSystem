namespace AirLine.Application.DTOs
{
    public class AuditLogResponseDto
    {
        public Guid Id { get; set; }
        public string UserEmail { get; set; } = null!;
        public string Action { get; set; }= null!;
        public string EntityName { get; set; }= null!;
        public Guid? EntityId { get; set; }= null!;
        public string Severity { get; set; }= null!;
        public string Description { get; set; }= null!;
        public string IPAddress { get; set; }= null!;
        public DateTime CreatedAt { get; set; }
    }
}