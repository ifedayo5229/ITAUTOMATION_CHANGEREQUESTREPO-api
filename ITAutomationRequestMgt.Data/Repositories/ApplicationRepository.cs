using ITAutomationRequestMgt.Core.Dtos;
using ITAutomationRequestMgt.Core.DTOs;
using ITAutomationRequestMgt.Core.Enums;
using ITAutomationRequestMgt.Core.Exceptions;
using ITAutomationRequestMgt.Core.Interfaces.Repositories;
using ITAutomationRequestMgt.Core.Interfaces.Services;
using ITAutomationRequestMgt.Core.Models;
using ITAutomationRequestMgt.Core.Utilities;
using ITAutomationRequestMgt.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace ITAutomationRequestMgt.Data.Repositories
{
    public class ApplicationRepository : IApplicationRepository
    {
        private readonly APPContext dbContext;
        private readonly IHttpContextService httpContextService;



        public ApplicationRepository(APPContext aPPContext, IHttpContextService httpContextService)
        {

            this.dbContext = aPPContext;
            this.httpContextService = httpContextService;

        }
        public Task<ChangeRequestDto[]> GetChangeRequests()
        {
            throw new NotImplementedException();
        }

        public Task<ApplicationDto> CreateApplication(ApplicationDto model)
        {
            throw new NotImplementedException();
        }

        public async Task<ApplicationRequestDto> CreateApplicationRequest(ApplicationRequestDto model)
        {
        


            var user = await dbContext.AppUsers
                                      .AsNoTracking()
                                      .SingleOrDefaultAsync(u => u.Email == model.Owner);
            
            if (user is null)
                throw new NotFoundException($"Owner with email {model.Owner} not found.");

            model.HODToApprove = user.HeadOfUnitEmail;

            var entity = new ApplicationRequest().Assign(model);

            entity.Requester = model.Owner;
            entity.RequestDate = DateTime.Now;  
            entity.Department = user.FunctionName;
            entity.LocationId = user.LocationId;
            entity.LocationName = user.LocationName;
            entity.FunctionId = user.FunctionId;
            entity.CreatedBy = model.Owner;
            entity.PendingWith = "Application Team";
            entity.PendingWithPosition = "Application Developers";
            entity.HODApprovalStatus = "Pending";
            entity.RequestType = "Application";
            entity.Status = "Pending Application Team Review";
            entity.CreatedDate = DateTime.UtcNow;   

           
            await using var transaction = await dbContext.Database.BeginTransactionAsync();

            try
            {
           
                dbContext.ApplicationRequests.Add(entity);
                await dbContext.SaveChangesAsync();   

               
                if (model.Documents is { Count: > 0 })
                {
                    var uploadRoot = Path.Combine("wwwroot", "uploads");
                    Directory.CreateDirectory(uploadRoot);

                    foreach (var doc in model.Documents)
                    {
                        var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(doc.FileName)}";
                        var diskPath = Path.Combine(uploadRoot, uniqueName);
                        await File.WriteAllBytesAsync(diskPath, doc.FileBytes);

                        dbContext.ApplicationRequestDocuments.Add(new ApplicationRequestDocument
                        {
                            ApplicationRequestId = entity.Id,
                            FilePath = diskPath,    
                            FileName = doc.FileName ,
                            CreatedBy = httpContextService.CurrentUserEmail() ,
                            CreatedDate =DateTime.UtcNow,
                            
                        });
                    }
                }

                await dbContext.SaveChangesAsync();   
                await transaction.CommitAsync();

                return new ApplicationRequestDto().Assign(entity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new ApplicationException($"Error creating application request: {ex.Message}", ex);
            }
        }

        public async Task<PendingRequestDto[]> GetPendingHoDApproval(string email)
        {
            var user = httpContextService.CurrentUserEmail();

            var applicationRequests = await dbContext.ApplicationRequests
                .Where(x => !x.IsDeleted
                            && x.IsActive
                            && x.PendingWith == user
                            && (x.HODApprovalStatus == "Pending"))
                .Select(x => new PendingRequestDto
                {
                    Type = "Application",
                    Title = x.Explanation,
                    Status = x.Status,
                    RequestedBy = x.Requester,
                    DateCreated = x.RequestDate,
                    RequestId = x.Id
                })
                .ToListAsync();

            var changeRequests = await dbContext.ChangeRequests
                .Where(x => !x.IsDeleted
                            && x.IsActive
                            && x.PendingWith == user
                            && (x.HODApprovalStatus == "Pending"))
                .Select(x => new PendingRequestDto
                {
                    Type = "Change",
                    Title = x.ChangeExplanation,
                    Status = x.Status,
                    RequestedBy = x.Requester,
                    DateCreated = x.RequestDate,
                    RequestId = x.Id
                })
                .ToListAsync();

            return applicationRequests
                .Concat(changeRequests)
                .OrderByDescending(r => r.DateCreated)
                .ToArray();
        }

        public async Task<HodApprovalResultDto> HODApproval(long id, string comment, string type)
        {
            var currentUser = httpContextService.CurrentUsername();
            var now = DateTime.Now;

            if (type == "Application")
            {
                var request = await dbContext.ApplicationRequests.FindAsync(id);
                if (request == null)
                    throw new Exception("Application request not found.");

                request.HodApprovalDate = now;
                request.HODApprovalStatus = "Approved";
                request.HODApprovalComment = comment;
                request.PendingWith = null;
                request.PendingWithPosition = "Application Developer";
                request.Status = "Pending Assignment";
                request.ModifiedBy = currentUser;
                request.ModifiedDate = now;

                await dbContext.SaveChangesAsync();

                return new HodApprovalResultDto
                {
                    Id = request.Id,
                    Type = "Application",
                    Title = request.Explanation,
                    Status = request.Status,
                    HODApprovalStatus = request.HODApprovalStatus,
                    HODApprovalComment = request.HODApprovalComment,
                    HodApprovalDate = request.HodApprovalDate,
                    PendingWithPosition = request.PendingWithPosition
                };
            }
            else if (type == "Change")
            {
                var change = await dbContext.ChangeRequests.FindAsync(id);
                if (change == null)
                    throw new Exception("Change request not found.");

                change.HodApprovalDate = now;
                change.HODApprovalStatus = "Approved";
                change.HODApprovalComment = comment;
                change.PendingWith = null;
                change.PendingWithPosition = "Application Developer";
                change.Status = "Pending Assignment";
                change.ModifiedBy = currentUser;
                change.ModifiedDate = now;

                await dbContext.SaveChangesAsync();

                return new HodApprovalResultDto
                {
                    Id = change.Id,
                    Type = "Change",
                    Title = change.ChangeExplanation,
                    Status = change.Status,
                    HODApprovalStatus = change.HODApprovalStatus,
                    HODApprovalComment = change.HODApprovalComment,
                    HodApprovalDate = change.HodApprovalDate,
                    PendingWithPosition = change.PendingWithPosition
                };
            }

            throw new ArgumentException("Invalid request type.");
        }


        public async Task<PendingRequestDto[]> GetPendingITRequests()
        {
            var user = httpContextService.CurrentUserEmail();

            var applicationRequests = await dbContext.ApplicationRequests
                .Where(x => !x.IsDeleted
                            && x.IsActive
                            && x.PendingWithPosition == "Application Developer"
                            && x.Status == "Pending Assignment")
                .Select(x => new PendingRequestDto
                {
                    Type = "Application",
                    Title = x.Explanation,
                    Status = x.Status,
                    RequestedBy = x.Requester,
                    DateCreated = x.RequestDate,
                    RequestId = x.Id
                })
                .ToListAsync();

            var changeRequests = await dbContext.ChangeRequests
                .Where(x => !x.IsDeleted
                            && x.IsActive
                            && x.PendingWithPosition == "Application Developer"
                            && x.Status == "Pending Assignment")
                .Select(x => new PendingRequestDto
                {
                    Type = "Change",
                    Title = x.ChangeExplanation,
                    Status = x.Status,
                    RequestedBy = x.Requester,
                    DateCreated = x.RequestDate,
                    RequestId = x.Id
                })
                .ToListAsync();

            return applicationRequests
                .Concat(changeRequests)
                .OrderByDescending(r => r.DateCreated)
                .ToArray();
        }

        public async Task<AssignedRequestDto> AssignTechnicalOwner(long id, string comment, string devEmail, DateTime startDate, DateTime endDate)
        {
            var username = httpContextService.CurrentUsername();
            var now = DateTime.Now;

          
            
                var request = await dbContext.ApplicationRequests.FindAsync(id);
                if (request == null) return null;

                request.TechnicalOwner = devEmail;
                request.StartDate = startDate;
                request.EndDate = endDate;
                request.PendingWith = null;
                request.PendingWithPosition = "Application Developer";
                request.Status = "Implementation InProgress";
                request.TechnicalAssignmentComment = comment;
                request.ModifiedBy = username;
                request.ModifiedDate = now;

                await dbContext.SaveChangesAsync();


            return new AssignedRequestDto().Assign(request);
        }

        public async Task<AppUserDto[]> GetUsersWithDeveloperRole()
        {
            var ss = await dbContext.AppUsers
                .Where(u => u.Position != null && u.Position.ToLower().Contains("Application Developer"))
                .Select(u => new AppUserDto
                {
                    
                    Email = u.Email,
                })
                .ToArrayAsync();

            return ss;
        }

        public async Task<ChangeRequestDto> CreateChangeRequest(ChangeRequestDto model)
        {
            try
            {
                // Get the current user from context
                var requesterEmail = httpContextService.CurrentUserEmail();
                model.Requester = requesterEmail;
                var user = await dbContext.AppUsers.FirstOrDefaultAsync(u => u.Email == model.Requester);
                model.Department = user.Unit;
                model.HODToApprove = user.HeadOfUnit;
                if (user == null)
                    throw new NotFoundException("User not found.");

               // user.LineManagerEmail = model.HODToApprove;

                ChangeRequest entity = new ChangeRequest().Assign(model);

                entity.CreatedBy = httpContextService.CurrentUsername();
                entity.HODToApprove = model.HODToApprove;
                entity.PendingWith = model.HODToApprove;
                entity.Type = "Change";

                dbContext.ChangeRequests.Add(entity);
                await dbContext.SaveChangesAsync();

                return new ChangeRequestDto().Assign(entity);


            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error creating permit request: {ex.Message}", ex);
            }


        }

        public Task<ApplicationDto> GetApplicationById(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<ApplicationRequestDetailsDto> GetApplicationRequestById(long id)
        {
            var request = await dbContext.ApplicationRequests.FirstOrDefaultAsync(x => x.Id == id);
            if (request == null) return null;

            var dto = new ApplicationRequestDto().Assign(request);

            // Fetch related documents
            var documents = await dbContext.ApplicationRequestDocuments
                .Where(d => d.ApplicationRequestId == id)
                .ToListAsync();
            dto.Documents = documents.Select(d => new ApplicationRequestDocumentDto().Assign(d)).ToList();

            // Fetch comments
            var comments = await dbContext.ApplicationRequestComments
                .Where(c => c.ApplicationRequestId == id)
                .ToListAsync();
            var commentDtos = comments.Select(c => new ApplicationRequestCommentsDto().Assign(c)).ToList();

            return new ApplicationRequestDetailsDto
            {
                Request = dto,
                Comments = commentDtos
            };
        }


        //public async Task<ApplicationRequestDto[]> GetApplicationRequests()
        //{
        //    ApplicationRequest[] result = await dbContext.ApplicationRequests.Where(x => x.IsActive).ToArrayAsync();

        //    if (result.Length <= 0)
        //        return Array.Empty<ApplicationRequestDto>();

        //    var response = result.Select(r => new ApplicationRequestDto().Assign(r)).ToArray();

        //    return response;
        //}
        public async Task<ApplicationRequestDto[]> GetApplicationRequests()
        {
            var result = await dbContext.ApplicationRequests.ToListAsync();

            var documents = await dbContext.ApplicationRequestDocuments
                .Select(doc => new ApplicationRequestDocumentDto
                {
                    Id = doc.Id,
                    ApplicationRequestId = doc.ApplicationRequestId,
                    FileName = doc.FileName,
                    FilePath = doc.FilePath
                }).ToListAsync();

            var response = result
                .Select(r =>
                {
                    var dto = new ApplicationRequestDto().Assign(r); // your custom mapping
                    dto.Documents = documents.Where(d => d.ApplicationRequestId == r.Id).ToList();
                    return dto;
                })
                .ToArray();

            return response;
        }



        public async Task<ApplicationDto[]> GetApplications()
        {
            Application[] result = await dbContext.Applications.Where(x => x.IsActive).ToArrayAsync();

            if (result.Length <= 0)
                return Array.Empty<ApplicationDto>();

            var response = result.Select(r => new ApplicationDto().Assign(r)).ToArray();

            return response;
        }

        public Task<ChangeRequestDto> GetChangeRequestById(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<SignOffResultDto> InitiateSignOff(long id, string type)
        {
            var currentUser = httpContextService.CurrentUsername();
            var now = DateTime.Now;

            if (type == "Application")
            {
                var request = await dbContext.ApplicationRequests.FindAsync(id);
                if (request == null)
                    throw new Exception("Application request not found.");

                request.Status = "Pending Sign-Off";
                request.SignOffStage = "Requester";
                request.PendingWith = request.Requester; // Assuming this stores requester email
                request.PendingWithPosition = "Requester";
                request.ModifiedBy = currentUser;
                request.ModifiedDate = now;

                await dbContext.SaveChangesAsync();

                return new SignOffResultDto
                {
                    Id = request.Id,
                    Type = "Application",
                    Status = request.Status,
                    CurrentStage = request.SignOffStage,
                    PendingWith = request.PendingWith
                };
            }

            // TODO: Handle ChangeRequest
            if (type == "Change")
            {
                var request = await dbContext.ApplicationRequests.FindAsync(id);
                if (request == null)
                    throw new Exception("Change request not found.");

                request.Status = "Pending Sign-Off";
                request.SignOffStage = "Requester";
                request.PendingWith = request.Requester; // Assuming this stores requester email
                request.PendingWithPosition = "Requester";
                request.ModifiedBy = currentUser;
                request.ModifiedDate = now;

                await dbContext.SaveChangesAsync();

                return new SignOffResultDto
                {
                    Id = request.Id,
                    Type = "Change",
                    Status = request.Status,
                    CurrentStage = request.SignOffStage,
                    PendingWith = request.PendingWith
                };
            }

            throw new ArgumentException("Invalid request type.");
        }

        public async Task<SignOffResultDto> ApproveSignOff(long id, string comment, string type)
        {
            var currentUser = httpContextService.CurrentUsername();

            var now = DateTime.Now;

            if (type == "Application")
            {
                var request = await dbContext.ApplicationRequests.FindAsync(id);
                if (request == null)
                    throw new Exception("Application request not found.");

                switch (request.SignOffStage)
                {
                    case "Requester":
                        request.SignOffRequesterComment = comment;
                        request.SignOffStage = "HOD";
                        request.PendingWithPosition = "HOD";
                        request.PendingWith = request.HODToApprove; // HOD email
                        break;

                    case "HOD":
                        request.SignOffHODComment = comment;
                        request.SignOffStage = "IS Security & IT Internal Control";
                        var control = (await GetUsersWithIsolatorRole()).FirstOrDefault();
                        request.ISSecurity_ITInternalControlToApprove = control.Email;
                        if (string.IsNullOrEmpty(control.Email))
                            throw new Exception("No user found with IS Security & IT Internal Control role.");
                        request.PendingWithPosition = "IS Security & IT Internal Control";
                        request.PendingWith = request.ISSecurity_ITInternalControlToApprove; // IS Security email
                        break;

                    case "IS Security":
                        request.SignOffISSecurity_ITInternalControlComment = comment;
                        request.SignOffStage = "Completed";
                        request.Status = "Ready to go Live";
                        request.PendingWith = null;
                        request.PendingWithPosition = null;
                        break;

                    default:
                        throw new Exception("Invalid sign-off stage.");
                }

                request.ModifiedBy = currentUser;
                request.ModifiedDate = now;

                await dbContext.SaveChangesAsync();

                return new SignOffResultDto
                {
                    Id = request.Id,
                    Type = "Application",
                    Status = request.Status,
                    CurrentStage = request.SignOffStage,
                    PendingWith = request.PendingWith
                };
            }

            // TODO: Handle ChangeRequest
            if (type == "Change")
            {
                var request = await dbContext.ApplicationRequests.FindAsync(id);
                if (request == null)
                    throw new Exception("Application request not found.");

                switch (request.SignOffStage)
                {
                    case "Requester":
                        request.SignOffRequesterComment = comment;
                        request.SignOffStage = "HOD";
                        request.PendingWithPosition = "HOD";
                        request.PendingWith = request.HODToApprove; // HOD email
                        break;

                    case "HOD":
                        request.SignOffHODComment = comment;
                        request.SignOffStage = "IS Security & IT Internal Control";
                        var control = (await GetUsersWithIsolatorRole()).FirstOrDefault();
                        request.ISSecurity_ITInternalControlToApprove = control.Email;
                        if (string.IsNullOrEmpty(control.Email))
                            throw new Exception("No user found with IS Security & IT Internal Control role.");
                        request.PendingWithPosition = "IS Security & IT Internal Control";
                        request.PendingWith = request.ISSecurity_ITInternalControlToApprove; // IS Security email
                        break;

                    case "IS Security":
                        request.SignOffISSecurity_ITInternalControlComment = comment;
                        request.SignOffStage = "Completed";
                        request.Status = "Ready to go Live";
                        request.PendingWith = null;
                        request.PendingWithPosition = null;
                        break;

                    default:
                        throw new Exception("Invalid sign-off stage.");
                }

                request.ModifiedBy = currentUser;
                request.ModifiedDate = now;

                await dbContext.SaveChangesAsync();

                return new SignOffResultDto
                {
                    Id = request.Id,
                    Type = "Change ",
                    Status = request.Status,
                    CurrentStage = request.SignOffStage,
                    PendingWith = request.PendingWith
                };
            }
            throw new ArgumentException("Invalid request type.");
        }

        public async Task<GoLiveOrDeploymentResultDto> MakeApplicationLiveOrDeployed(long requestId, string type)
        {
            var currentUser = httpContextService.CurrentUsername();
            var now = DateTime.Now;

            if (type == "Application")
            {
                var request = await dbContext.ApplicationRequests.FindAsync(requestId);
                if (request == null)
                    throw new Exception("Application request not found.");

                if (request.Status != "Ready to go Live")
                    throw new Exception("Application is not yet approved for go-live.");

                var existingApp = await dbContext.Applications
                    .FirstOrDefaultAsync(x => x.RequestId == request.Id);

                if (existingApp != null)
                    throw new Exception("This application has already been created and is live.");

                var application = new Application
                {
                    ApplicationName = request.ApplicationName,
                    Explanation = request.Explanation,
                    ApplicationOwner = request.Owner,
                    TechnicalOwner = request.TechnicalOwner,
                    CreatedDate = now,
                    DateWentLive = now,
                    CreatedBy = currentUser,
                    ControlNumber = request.ControlNumber,
                    Department = request.Department,
                    RequestId = request.Id,
                    Status = "Live",
                };

                request.Status = "Live";
                request.ModifiedBy = currentUser;
                request.ModifiedDate = now;

                dbContext.Applications.Add(application);
                await dbContext.SaveChangesAsync();

                return new GoLiveOrDeploymentResultDto
                {
                    RequestId = request.Id,
                    RequestType = "Application",
                    ApplicationName = application.ApplicationName,
                    FinalStatus = "Live",
                    ActionDate = now,
                    PerformedBy = currentUser,
                };
            }
            else if (type == "Change")
            {
                var change = await dbContext.ChangeRequests.FindAsync(requestId);
                if (change == null)
                    throw new Exception("Change request not found.");

                if (change.Status != "Ready to go Live")
                    throw new Exception("Change request is not yet approved for deployment.");

                change.Status = "Deployed";
                change.ModifiedBy = currentUser;
                change.ModifiedDate = now;

                await dbContext.SaveChangesAsync();

                return new GoLiveOrDeploymentResultDto
                {
                    RequestId = change.Id,
                    RequestType = "Change",
                    ApplicationName = change.ApplicationName,
                    FinalStatus = "Deployed",
                    ActionDate = now,
                    PerformedBy = currentUser,
                };
            }

            throw new ArgumentException("Invalid request type.");
        }


        public async Task<ApplicationRequestDto> MakeAsReviewed(long requestId)
        {
            var currentUser = httpContextService.CurrentUsername();
            var now = DateTime.Now;

         
            
                var request = await dbContext.ApplicationRequests.FindAsync(requestId);
                if (request == null)
                    throw new Exception("Application request not found.");

               
                request.Status = "Reviewed by Application and Awaiting approval";
                request.ModifiedBy = currentUser;
                request.ModifiedDate = now;

                await dbContext.SaveChangesAsync();


            return new ApplicationRequestDto().Assign(request);



        }
        public async Task<ApplicationRequestDto> ApproveApplication(long requestId)
        {
            var currentUser = httpContextService.CurrentUsername();
            var now = DateTime.Now;



            var request = await dbContext.ApplicationRequests.FindAsync(requestId);
            if (request == null)
                throw new Exception("Application request not found.");


            request.Status = "Approved and Ready for Implementation";
            request.ModifiedBy = currentUser;
            request.ModifiedDate = now;

            await dbContext.SaveChangesAsync();


            return new ApplicationRequestDto().Assign(request);



        }

        public async Task<UserDetailAndRoleDto[]> GetUsersWithIsolatorRole()
        {
            var usersWithIsolatorRole = await dbContext.AppUsers
                .Where(user => !user.IsDeleted && user.IsActive)
                .Join(dbContext.UserRoles,
                      user => user.Id,
                      userRole => userRole.UserId,
                      (user, userRole) => new { user, userRole })
                .Join(dbContext.Roles,
                      ur => ur.userRole.RoleId,
                      role => role.Id,
                      (ur, role) => new { ur.user, role })
                .Where(r => r.role.RoleName == "IS Security & IT Internal Control")
                .Select(r => new UserDetailAndRoleDto
                {
                    Id = r.user.Id,
                    FirstName = r.user.FirstName,
                    LastName = r.user.LastName,
                    Email = r.user.Email,
                    Position = r.user.Position,
                    EmployeeId = r.user.EmployeeId,
                    LocationName = r.user.LocationName,
                    FunctionName = r.user.FunctionName,
                    RoleName = r.role.RoleName,
                    RoleId = r.role.Id
                })
                .ToArrayAsync();

            return usersWithIsolatorRole;
        }

        public async Task<RequesterApplicationDto[]> GetMyApplicationRequest()
        {
            var user = httpContextService.CurrentUserEmail();

            var applicationRequests = await dbContext.ApplicationRequests
                .Where(x => !x.IsDeleted
                            && x.IsActive
                            && x.Requester == user
                            )
                .Select(x => new RequesterApplicationDto
                {
                    Type = "Application",
                    Justification = x.Justification,
                    ApplicationType = x.ApplicationType,
                    LocationName = x.LocationName,
                    FunctionName = x.Department,
                    Explanation = x.Explanation,
                    ApplicationName = x.ApplicationName,
                    Status = x.Status,
                    Requester = x.Requester,
                    RequestDate = x.RequestDate,
                    Id = x.Id
                })
                .ToListAsync();

            var changeRequests = await dbContext.ChangeRequests
                .Where(x => !x.IsDeleted
                            && x.IsActive
                            && x.Requester == user
                            )
                .Select(x => new RequesterApplicationDto
                {
                    Type = "Change",
                    Justification = x.Justification,
                    //ApplicationType = x.ApplicationType,
                    ApplicationName = x.ApplicationName,
                    FunctionName = x.Department,
                    Explanation = x.ChangeExplanation,
                    Status = x.Status,
                    Requester = x.Requester,
                    RequestDate = x.RequestDate,
                    Id = x.Id
                })
                .ToListAsync();

            return applicationRequests
                .Concat(changeRequests)
                .OrderByDescending(r => r.RequestDate)
                .ToArray();
        }

        public async Task<ApplicationRequestDocumentDto> GetDocById(long id)
        {
            var entity = await dbContext.ApplicationRequestDocuments.Where(x => x.Id == id).FirstOrDefaultAsync();
            return new ApplicationRequestDocumentDto().Assign(entity);
        }

        public async Task SaveDocumentsAsync(long requestId, List<ApplicationRequestDocumentDto> documents)
        {
            var uploadRoot = Path.Combine("wwwroot", "uploads");
            Directory.CreateDirectory(uploadRoot);

            foreach (var doc in documents)
            {
                var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(doc.FileName)}";
                var diskPath = Path.Combine(uploadRoot, uniqueName);
                await File.WriteAllBytesAsync(diskPath, doc.FileBytes);

                dbContext.ApplicationRequestDocuments.Add(new ApplicationRequestDocument
                {
                    ApplicationRequestId = requestId,
                    FilePath = diskPath,
                    FileName = doc.FileName
                });
            }

            await dbContext.SaveChangesAsync();
        }

        public  async Task<ApplicationRequestCommentsDto> AddCommentAsync(ApplicationRequestCommentsDto model)
        {
            var entity = new ApplicationRequestComments
            {
                ApplicationRequestId = model.ApplicationRequestId,
                Comment = model.Comment,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = httpContextService.CurrentUserEmail()
            };

            dbContext.ApplicationRequestComments.Add(entity);

            await dbContext.SaveChangesAsync();

            return  new ApplicationRequestCommentsDto().Assign(entity);
        }
    }
}

