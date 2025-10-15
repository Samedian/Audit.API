using Audit.Model.Request;
using Audit.ServiceLayer.Service;
using Microsoft.AspNetCore.Mvc;

namespace Audit.Controller.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditController : ControllerBase
    {
        private readonly AuditService _auditService;

        public AuditController()
        {
            _auditService = new AuditService(); 
        }

        [HttpPost("log")]
        public IActionResult LogChange([FromBody] AuditRequest request)
        {
            if (request == null || request.Action == null)
                return BadRequest("Invalid request.");

            var auditLog = _auditService.GenerateAuditLog(
                request.Before,
                request.After,
                request.EntityName,
                request.UserId,
                request.Action
            );

            return Ok(auditLog);
        }
    }

}

