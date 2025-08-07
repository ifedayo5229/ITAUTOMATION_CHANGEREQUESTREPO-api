using ITAutomationRequestMgt.Core.Interfaces.Managers;
using ITAutomationRequestMgt.Core.Models;
using ITAutomationRequestMgt.Core.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.StaticFiles;
using System.Linq;
using System.Collections.Generic;
using ITAutomationRequestMgt.Api.RequestVM; // needed for FileExtensionContentTypeProvider


namespace ITAutomationRequestMgt.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly IApplicationManager _applicationManager;
        private readonly ILogger<ApplicationController> _logger;

        public DocumentsController(IApplicationManager _applicationManager,
            ILogger<ApplicationController> logger)
        {
            this._applicationManager = _applicationManager;
            this._logger = logger;

        }

        [HttpGet("DownloadDocument/{id:long}")]
        public async Task<IActionResult> DownloadDocument(long id)
        {
            var document = await _applicationManager.GetDocById(id);
            if (document == null || string.IsNullOrWhiteSpace(document.FilePath) || !System.IO.File.Exists(document.FilePath))
            {
                return NotFound(new ResponseModel<object>
                {
                    RequestSuccessful = false,
                    ResponseCode = ResponseCodes.NotFound,
                    Message = "Document not found."
                });
            }

            var fileName = Path.GetFileName(document.FileName);
            var fileBytes = await System.IO.File.ReadAllBytesAsync(document.FilePath);
            var provider = new FileExtensionContentTypeProvider();
            provider.TryGetContentType(fileName, out var contentType);

            return File(fileBytes, contentType ?? "application/octet-stream", fileName);
        }

        [HttpPost("UploadDocument")]
        public async Task<IActionResult> UploadDocument([FromForm] UploadDocumentVm model)
        {
            if (model.UploadFiles == null || !model.UploadFiles.Any())
            {
                return BadRequest(new ResponseModel<object>
                {
                    RequestSuccessful = false,
                    ResponseCode = ResponseCodes.BadReqeust,
                    Message = "No files uploaded."
                });
            }

            var result = await _applicationManager.UploadDocumentsAsync(long.Parse(model.ApplicationRequestId), model.UploadFiles);

            if (!result.RequestSuccessful)
                return BadRequest(result);

            return Ok(result);
        }


        //[HttpPost("UploadDocument")]
        //public async Task<IActionResult> UploadDocument([FromForm] IFormFile[] uploadFiles)
        //{
        //    if (uploadFiles == null || !uploadFiles.Any())
        //    {
        //        return BadRequest(new ResponseModel<object>
        //        {
        //            RequestSuccessful = false,
        //            ResponseCode = ResponseCodes.BadReqeust,
        //            Message = "No files uploaded."
        //        });
        //    }

        //    var uploadDirectory = Path.Combine(Directory.GetCurrentDirectory(), "UploadedDocuments");

        //    if (!Directory.Exists(uploadDirectory))
        //    {
        //        Directory.CreateDirectory(uploadDirectory);
        //    }

        //    var savedFiles = new List<string>();

        //    foreach (var file in uploadFiles)
        //    {
        //        var fileName = Path.GetFileName(file.FileName);
        //        var filePath = Path.Combine(uploadDirectory, fileName);

        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await file.CopyToAsync(stream);
        //        }

        //        savedFiles.Add(filePath);

        //        // Optionally, save fi


        //    }
        //    return Ok(new ResponseModel<object>
        //    {
        //        RequestSuccessful = true,
        //        ResponseCode = ResponseCodes.Successful,
        //        Message = "Files uploaded successfully.",
        //        ResponseData = savedFiles
        //    });
        //}
    }
}
