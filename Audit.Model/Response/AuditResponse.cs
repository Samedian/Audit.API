using Newtonsoft.Json.Linq;

namespace Audit.Model.Response
{
    public class AuditResponse
    {
        public string EntityName { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public List<ChangeDetail> Changes { get; set; } = new();
    }

    public class ChangeDetail
    {
        public string PropertyName { get; set; } = string.Empty ;
        public string OldValue { get; set; } = string.Empty;
        public string NewValue { get; set; } = string.Empty;
    }
}
