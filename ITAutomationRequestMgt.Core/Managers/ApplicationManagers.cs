using ITAutomationRequestMgt.Core.DTOs;
using ITAutomationRequestMgt.Core.Interfaces.Managers;
using ITAutomationRequestMgt.Core.Interfaces.Repositories;
using ITAutomationRequestMgt.Core.Models;
using ITAutomationRequestMgt.Core.Utilities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.Managers
{
    public class ApplicationManagers : IApplicationManager
    {

        private readonly IApplicationRepository _applicationRepository;

        public ApplicationManagers(IApplicationRepository _applicationRepository)
        {
            this._applicationRepository = _applicationRepository;
        }

        public async Task<SignOffResultDto> ApproveSignOff(long id, string comment, string type)
        {
            return await _applicationRepository.ApproveSignOff(id, comment, type);
        }

        public async Task<AssignedRequestDto> AssignTechnicalOwner(long id, string comment, string devEmail, DateTime startDate, DateTime endDate)
        {
            return await _applicationRepository.AssignTechnicalOwner(id, comment, devEmail, startDate, endDate);
        }

        public async Task<ApplicationDto> CreateApplication(ApplicationDto model)
        {
            return await _applicationRepository.CreateApplication(model);
        }

        public async Task<ApplicationRequestDto> CreateApplicationRequest(ApplicationRequestDto model)
        {
            return await _applicationRepository.CreateApplicationRequest(model);
        }

        public async Task<ChangeRequestDto> CreateChangeRequest(ChangeRequestDto model)
        {
            return await _applicationRepository.CreateChangeRequest(model);
        }

        public async Task<ApplicationDto> GetApplicationById(long id)
        {
            return await _applicationRepository.GetApplicationById(id);
        }

        public async Task<ApplicationRequestDetailsDto> GetApplicationRequestById(long id)
        {
            return await _applicationRepository.GetApplicationRequestById(id);
        }

        public async Task<ApplicationRequestDto[]> GetApplicationRequests()
        {
            return await _applicationRepository.GetApplicationRequests();
        }

        public async Task<ApplicationDto[]> GetApplications()
        {
            return await _applicationRepository.GetApplications();
        }

        public async Task<ChangeRequestDto> GetChangeRequestById(long id)
        {
            return await _applicationRepository.GetChangeRequestById(id);
        }

        public async Task<ChangeRequestDto[]> GetChangeRequests()
        {
            return await _applicationRepository.GetChangeRequests();
        }

       

        public async Task<RequesterApplicationDto[]> GetMyApplicationRequest()
        {
           return await _applicationRepository.GetMyApplicationRequest(); 
        }

        public async Task<PendingRequestDto[]> GetPendingHoDApproval(string email)
        {
            return await _applicationRepository.GetPendingHoDApproval(email);
        }

        public async Task<PendingRequestDto[]> GetPendingITRequests()
        {
            return await _applicationRepository.GetPendingITRequests(); 
        }

        public async Task<AppUserDto[]> GetUsersWithDeveloperRole()
        {
            return await _applicationRepository.GetUsersWithDeveloperRole();
        }

        public async Task<HodApprovalResultDto> HODApproval(long id, string comment, string type)
        {
            return await _applicationRepository.HODApproval(id, comment, type);
        }

        public async Task<SignOffResultDto> InitiateSignOff(long id, string type)
        {
            return await _applicationRepository.InitiateSignOff(id, type);
        }

        public async Task<GoLiveOrDeploymentResultDto> MakeApplicationLiveOrDeployed(long requestId, string type)
        {
            return await _applicationRepository.MakeApplicationLiveOrDeployed(requestId,type);
        }
        public async Task<ApplicationRequestDto> MakeAsReviewed(long requestId)
        {
            return await _applicationRepository.MakeAsReviewed(requestId);
        } 
        public async Task<ApplicationRequestDto> ApproveApplication(long requestId)
        {
            return await _applicationRepository.ApproveApplication(requestId);
        }
        public async Task<ApplicationRequestDocumentDto> GetDocById(long id)
        {
            return await _applicationRepository.GetDocById(id);
        }

        public async Task<ResponseModel<object>> UploadDocumentsAsync(long requestId, IFormFile[] files)
        {
            var documentDtos = new List<ApplicationRequestDocumentDto>();

            foreach (var file in files)
            {
                await using var ms = new MemoryStream();
                await file.CopyToAsync(ms);

                documentDtos.Add(new ApplicationRequestDocumentDto
                {
                    ApplicationRequestId = requestId,
                    FileName = file.FileName,
                    FileBytes = ms.ToArray()
                });
            }

            await _applicationRepository.SaveDocumentsAsync(requestId, documentDtos);

            return new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                Message = "Files uploaded and saved successfully."
            };
        }

        public async Task<ApplicationRequestCommentsDto> AddCommentAsync(ApplicationRequestCommentsDto model)
        {
           return await _applicationRepository.AddCommentAsync(model);
        }
    }
}
