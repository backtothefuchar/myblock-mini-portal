using MyBlockMini.Api.DTOs;

namespace MyBlockMini.Api.Services.Interfaces
{
    public interface IWorkflowService
    {
        WorkflowDto? GetWorkflowByClientId(int clientId);
        WorkflowDto? UpdateWorkflowByClientId(int clientId, UpdateWorkflowStatusDto request);
    }
}