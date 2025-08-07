using ITAutomationRequestMgt.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.Interfaces.Repositories
{
    public interface IApplicationRepository
    {
        Task<ApplicationRequestCommentsDto> AddCommentAsync(ApplicationRequestCommentsDto model);

        Task<ApplicationRequestDetailsDto> GetApplicationRequestById(long id);
        Task<PendingRequestDto[]> GetPendingHoDApproval(string email);
        Task<HodApprovalResultDto> HODApproval(long id, string comment, string type);
        Task<AssignedRequestDto> AssignTechnicalOwner(long id, string comment, string devEmail, DateTime startDate, DateTime endDate); 
        Task<AppUserDto[]> GetUsersWithDeveloperRole();
        Task<ApplicationRequestDto> CreateApplicationRequest(ApplicationRequestDto model);
        Task<ApplicationRequestDto[]> GetApplicationRequests();
        Task<ApplicationDto> GetApplicationById(long id);
        Task<ApplicationDto> CreateApplication(ApplicationDto model);
        Task<ApplicationDto[]> GetApplications();
        Task<ChangeRequestDto> GetChangeRequestById(long id);
        Task<ChangeRequestDto> CreateChangeRequest(ChangeRequestDto model);
        Task<ChangeRequestDto[]> GetChangeRequests();
        Task<SignOffResultDto> InitiateSignOff(long id, string type);
        Task<SignOffResultDto> ApproveSignOff(long id, string comment, string type);
        Task<PendingRequestDto[]> GetPendingITRequests();
        Task<RequesterApplicationDto[]> GetMyApplicationRequest();
        Task<GoLiveOrDeploymentResultDto> MakeApplicationLiveOrDeployed(long requestId, string type);
        Task<ApplicationRequestDto> MakeAsReviewed(long requestId);
        Task<ApplicationRequestDto> ApproveApplication(long requestId);
        Task<ApplicationRequestDocumentDto> GetDocById(long id);
        Task SaveDocumentsAsync(long requestId, List<ApplicationRequestDocumentDto> documents);


    }
}
