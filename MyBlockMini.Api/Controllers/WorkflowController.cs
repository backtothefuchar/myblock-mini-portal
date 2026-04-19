using Microsoft.AspNetCore.Mvc;
using MyBlockMini.Api.DTOs;
using MyBlockMini.Api.Services.Interfaces;

namespace MyBlockMini.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkflowController : ControllerBase
    {
        private readonly IWorkflowService _workflowService;

        public WorkflowController(IWorkflowService workflowService)
        {
            _workflowService = workflowService;
        }

        [HttpGet("client/{clientId}")]
        public ActionResult<WorkflowDto> GetWorkflowByClientId(int clientId)
        {
            var workflow = _workflowService.GetWorkflowByClientId(clientId);

            if (workflow == null)
            {
                return NotFound($"Workflow for client ID {clientId} was not found.");
            }

            return Ok(workflow);
        }

        [HttpPut("client/{clientId}")]
        public ActionResult<WorkflowDto> UpdateWorkflowByClientId(int clientId, UpdateWorkflowStatusDto request)
        {
            var updatedWorkflow = _workflowService.UpdateWorkflowByClientId(clientId, request);

            if (updatedWorkflow == null)
            {
                return NotFound($"Workflow for client ID {clientId} was not found.");
            }

            return Ok(updatedWorkflow);
        }
    }
}