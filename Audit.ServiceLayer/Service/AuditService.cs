using Audit.Model;
using Audit.Model.Common;
using Audit.Model.Response;
using Audit.ServiceLayer.Interface;
using System.Reflection;

namespace Audit.ServiceLayer.Service
{
    public class AuditService : IAuditService
    {
        private const string Created = "Created";
        private const string Updated = "Updated";
        private const string Deleted = "Deleted";

        public AuditResponse GenerateAuditLog(Product before, Product after, string entityName, string userId, string action)
        {
            var auditEntry = new AuditResponse
            {
                EntityName = entityName,
                UserId = userId,
                Action = action,
                Timestamp = DateTime.UtcNow,
                Changes = new List<ChangeDetail>()
            };

            if (action == Created && after != null)
            {
                foreach (var prop in typeof(Product).GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    var newValue = prop.GetValue(after);
                    auditEntry.Changes.Add(new ChangeDetail
                    {
                        PropertyName = prop.Name,
                        OldValue = null,
                        NewValue = newValue?.ToString()
                    });
                }
            }
            else if (action == Deleted && before != null)
            {
                foreach (var prop in typeof(Product).GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    var oldValue = prop.GetValue(before);
                    auditEntry.Changes.Add(new ChangeDetail
                    {
                        PropertyName = prop.Name,
                        OldValue = oldValue?.ToString(),
                        NewValue = null
                    });
                }
            }
            else if (action == Updated && before != null && after != null)
            {
                foreach (var prop in typeof(Product).GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    var oldValue = prop.GetValue(before);
                    var newValue = prop.GetValue(after);

                    if (!object.Equals(oldValue, newValue))
                    {
                        auditEntry.Changes.Add(new ChangeDetail
                        {
                            PropertyName = prop.Name,
                            OldValue = oldValue?.ToString(),
                            NewValue = newValue?.ToString()
                        });
                    }
                }
            }

            return auditEntry;
        }
    }
}
