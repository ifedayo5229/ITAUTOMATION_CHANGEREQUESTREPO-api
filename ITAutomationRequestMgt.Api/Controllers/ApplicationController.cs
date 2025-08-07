using ITAutomationRequestMgt.Api.RequestVM;
using ITAutomationRequestMgt.Core.DTOs;
using ITAutomationRequestMgt.Core.Exceptions;
using ITAutomationRequestMgt.Core.Interfaces.Managers;
using ITAutomationRequestMgt.Core.Models;
using ITAutomationRequestMgt.Core.Utilities;
using ITAutomationRequestMgt.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationManager _applicationManager;
        private readonly ILogger<ApplicationController> _logger;

        public ApplicationController(IApplicationManager _applicationManager,
            ILogger<ApplicationController> logger)
        {
            this._applicationManager = _applicationManager;
           this. _logger = logger;

        }

        /// <summary>
        /// Creates a new application request and uploads any attached documents.
        /// </summary>
        /// <remarks>
        /// This endpoint accepts a <c>multipart/form-data</c> payload.  
        /// – Set scalar fields directly on the form (e.g., <c>ApplicationType</c>).  
        /// – Attach files in the <c>UploadFiles</c> collection.
        ///
        /// The request is logged with <see cref="HttpContext.TraceIdentifier"/> so
        /// you can trace it through logs end‑to‑end.
        /// </remarks>
        /// <param name="model">Form data for the request.</param>
        /// <returns>
        /// 200 with a wrapper <see cref="ResponseModel{T}"/> that contains the created request,
        /// or 400 if validation fails.
        /// </returns>
        /// <response code="200">Request created successfully.</response>
        /// <response code="400">Invalid input or business‑rule violation.</response>
        [HttpPost("CreateApplicationRequest")]
        [ProducesResponseType(typeof(ResponseModel<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseModel<string>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateApplicationRequest([FromForm] ApplicationRequestVm model)
        {
            _logger.LogInformation("CreateApplicationRequest triggered at {Time}", DateTime.UtcNow);

          

            try
            {
                var requestDto = new ApplicationRequestDto
                {
                    ApplicationType = model.ApplicationType,
                    FunctionId = model.FunctionId,
                    LocationId = model.LocationId,
                    ApplicationName = model.ApplicationName,
                    Owner = model.Owner,
                    Explanation = model.Explanation,
                    Justification = model.Justification,
                    BusinessImpact = model.BusinessImpact,
                    Documents = new List<ApplicationRequestDocumentDto>()
                };

                if (model.UploadFiles?.Any() == true)
                {
                    foreach (var file in model.UploadFiles)
                    {
                        await using var ms = new MemoryStream();
                        await file.CopyToAsync(ms);
                        requestDto.Documents.Add(new ApplicationRequestDocumentDto
                        {
                            FileName = file.FileName,
                            FileBytes = ms.ToArray()
                        });
                    }
                }

                var created = await _applicationManager.CreateApplicationRequest(requestDto);

                return Ok(new ResponseModel<object>
                {
                    RequestSuccessful = true,
                    ResponseCode = ResponseCodes.Successful,
                    ResponseData = created,
                    Message = "Request submitted successfully."
                });
            }
            catch (BadRequestException ex)
            {
                _logger.LogWarning(ex,
                    "Business validation failed | TraceId: {TraceId}", HttpContext.TraceIdentifier);

                return BadRequest(new ResponseModel<string>
                {
                    RequestSuccessful = false,
                    ResponseCode = ResponseCodes.BadReqeust,
                    Message = ex.Message
                });
            }
        }
    

     [HttpPost("CreateChangeRequest")]
        public async Task<IActionResult> CreateChangeRequest([FromBody] ChangeRequestVm model)
        {
            try
            {
                var change = new ChangeRequestDto
                {
                    Requester = model.Requester,
                    ApplicationId = model.ApplicationId,
                    FunctionId = model.FunctionId,
                    LocationId = model.LocationId,
                    ApplicationName = model.ApplicationName,
                    ChangeExplanation = model.Explanation,
                    Justification = model.Justification,
                    IsAdd = model.IsAdd,
                    IsModify = model.IsModify,
                    IsDelete = model.IsDelete,
                    BusinessImpact = model.BusinessImpact,

                };

                var createdPermit = await _applicationManager.CreateChangeRequest(change);
                return Ok(new ResponseModel<object>
                {
                    RequestSuccessful = true,
                    ResponseCode = ResponseCodes.Successful,
                    ResponseData = createdPermit,
                    Message = "Request submitted successfully."
                });
            }
            catch (BadRequestException ex)
            {
                return BadRequest(new ResponseModel<string>
                {
                    RequestSuccessful = false,
                    ResponseCode = ResponseCodes.BadReqeust,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("GetAllApplicationRequests")]
        public async Task<IActionResult> GetAllApplicationRequests()
        {
            var result = await _applicationManager.GetApplicationRequests();
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result
            });
        }

        [Authorize]
        [HttpGet("GetMyApplicationRequests")]
        public async Task<IActionResult> GetMyApplicationRequests()
        {
            var result = await _applicationManager.GetMyApplicationRequest();
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Permit requests fetched successfully"
            });
        }



        [Authorize]
        [HttpGet("GetITPendingRequests")]
        public async Task<IActionResult> GetITPendingRequests()
        {
            var result = await _applicationManager.GetPendingITRequests();
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Requests fetched successfully"
            });
        }

        [Authorize]
        [HttpGet("GetHodPendingRequests")]
        public async Task<IActionResult> GetHodPendingRequests(string email)
        {
            var result = await _applicationManager.GetPendingHoDApproval(email);
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "requests fetched successfully"
            });
        }

        [Authorize]
        [HttpPost("HodRequestsApproval")]
        public async Task<IActionResult> HodRequestsApproval(long id, string comment , string type)
        {
            var result = await _applicationManager.HODApproval(id,comment,type);
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Approved"
            });
        }

        [Authorize]
        [HttpPost("AssignTechnicalOwner")]
        public async Task<IActionResult> AssignTechnicalOwner([FromBody] long id, string comment, string devemail,DateTime startdate, DateTime enddate)
        {
            var result = await _applicationManager.AssignTechnicalOwner(id, comment, devemail,startdate,enddate);
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Assigned"
            });
        }

        [Authorize]
        [HttpPost("InitiateSignOff")]
        public async Task<IActionResult> InitiateSignOff(long id,  string type)
        {
            var result = await _applicationManager.InitiateSignOff(id,  type);
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Signed off initiated"
            });
        }

        [Authorize]
        [HttpPost("ApproveSignOff")]
        public async Task<IActionResult> ApproveSignOff(long id, string comment, string type)
        {
            var result = await _applicationManager.ApproveSignOff(id, comment, type);
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Signed off initiated"
            });
        }
        [Authorize]
        [HttpPost("MakeApplicationLiveOrDeployed")]
        public async Task<IActionResult> MakeApplicationLiveOrDeployed(long id, string type)
        {
            var result = await _applicationManager.MakeApplicationLiveOrDeployed(id,  type);
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Deployed and Live"
            });
        }

        //[Authorize]
        [HttpPost("MakeAsReviewed")]
        public async Task<IActionResult> MakeAsReviewed([FromBody] long applicationId)
        {
            var result = await _applicationManager.MakeAsReviewed(applicationId);
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Reviewed and awaiting approval"
            });
        }
        [HttpPost("ApproveApplication")]
        public async Task<IActionResult> ApproveApplication([FromBody] long applicationId)
        {
            var result = await _applicationManager.ApproveApplication(applicationId);
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Approved"
            });
        }

       // [Authorize]
        [HttpGet("devs")]
        public async Task<IActionResult> Devs()
        {
            var result = await _applicationManager.GetUsersWithDeveloperRole();
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Devs"
            });
        }

        [Authorize]
        [HttpGet("Applications")]
        public async Task<IActionResult> GetApplications()
        {
            var result = await _applicationManager.GetApplications();
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Applications"
            });
        }
        [Authorize]
        [HttpPost("AddComment")]
        public async Task<IActionResult> AddComment([FromBody] ApplicationRequestCommentVm model)
        {
            if (string.IsNullOrWhiteSpace(model.Comment) || model.ApplicationRequestId <= 0)
            {

                return BadRequest(new ResponseModel<object>
                {
                    RequestSuccessful = false,
                    ResponseCode = ResponseCodes.BadReqeust,
                    Message = "Invalid comment or request ID."
                });
            }

            var username = User.Identity?.Name ?? "Unknown";
            var commentvm = new ApplicationRequestCommentsDto().Assign(model);
            await _applicationManager.AddCommentAsync(commentvm);

            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                Message = "Comment added successfully."
            });
        }

        [Authorize]
        [HttpGet("GetApplicationRequestById/{id}")]
        public async Task<IActionResult> GetApplicationRequestById(long id)
        {
            var result = await _applicationManager.GetApplicationRequestById(id);

            if (result == null)
            {
                return NotFound(new ResponseModel<object>
                {
                    RequestSuccessful = false,
                    ResponseCode = ResponseCodes.NotFound,
                    Message = "Application request not found"
                });
            }

            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Application request fetched successfully"
            });
        }


    }
}

