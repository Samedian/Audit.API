using Audit.Model.Common;
using Audit.Model.Response;

namespace Audit.ServiceLayer.Interface
{
    public interface IAuditService
    {
        public AuditResponse GenerateAuditLog(Product before, Product after, string entityName, string userId, string action);
    }
}
