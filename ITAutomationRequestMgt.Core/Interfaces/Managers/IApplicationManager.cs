using ITAutomationRequestMgt.Core.Dtos;
using ITAutomationRequestMgt.Core.DTOs;
using ITAutomationRequestMgt.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Http;


namespace ITAutomationRequestMgt.Core.Interfaces.Managers
{
    public interface IApplicationManager
    {
        Task<ApplicationRequestCommentsDto> AddCommentAsync(ApplicationRequestCommentsDto model);

        Task<ApplicationRequestDetailsDto> GetApplicationRequestById(long id);
        Task<RequesterApplicationDto[]> GetMyApplicationRequest();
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
        Task<GoLiveOrDeploymentResultDto> MakeApplicationLiveOrDeployed(long requestId, string type);
        Task<ApplicationRequestDto> MakeAsReviewed(long requestId);
        Task<ApplicationRequestDto> ApproveApplication(long requestId);
        Task<ApplicationRequestDocumentDto> GetDocById(long id);
        Task<ResponseModel<object>> UploadDocumentsAsync(long requestId, IFormFile[] files);

        //Task<ApplicationRequestDocumentDto> UploadDocuments(long requestId, IFormFile[] files);

    }
}
