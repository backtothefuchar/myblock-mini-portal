using MyBlockMini.Api.Data;
using MyBlockMini.Api.DTOs;
using MyBlockMini.Api.Services.Interfaces;

namespace MyBlockMini.Api.Services.Implementations
{
    public class WorkflowService : IWorkflowService
    {
        private readonly AppDataStore _dataStore;

        public WorkflowService(AppDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public WorkflowDto? GetWorkflowByClientId(int clientId)
        {
            var workflow = _dataStore.Workflows.FirstOrDefault(w => w.ClientId == clientId);

            if (workflow == null)
            {
                return null;
            }

            return new WorkflowDto
            {
                Id = workflow.Id,
                ClientId = workflow.ClientId,
                Status = workflow.Status,
                W2Received = workflow.W2Received,
                IdVerified = workflow.IdVerified,
                ReturnReviewed = workflow.ReturnReviewed,
                ReadyToFile = workflow.ReadyToFile
            };
        }

        public WorkflowDto? UpdateWorkflowByClientId(int clientId, UpdateWorkflowStatusDto request)
        {
            var workflow = _dataStore.Workflows.FirstOrDefault(w => w.ClientId == clientId);

            if (workflow == null)
            {
                return null;
            }

            workflow.Status = request.Status;
            workflow.W2Received = request.W2Received;
            workflow.IdVerified = request.IdVerified;
            workflow.ReturnReviewed = request.ReturnReviewed;
            workflow.ReadyToFile = request.ReadyToFile;

            return new WorkflowDto
            {
                Id = workflow.Id,
                ClientId = workflow.ClientId,
                Status = workflow.Status,
                W2Received = workflow.W2Received,
                IdVerified = workflow.IdVerified,
                ReturnReviewed = workflow.ReturnReviewed,
                ReadyToFile = workflow.ReadyToFile
            };
        }
    }
}