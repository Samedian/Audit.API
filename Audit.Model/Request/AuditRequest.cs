using Audit.Model.Common;

namespace Audit.Model.Request
{
    public class AuditRequest
    {
        public Product Before { get; set; }= new Product();
        public Product After { get; set; } = new Product();
        public string EntityName { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
    }
}
