using System;
using System.Collections.Generic;
using ITAutomationRequestMgt.Core.Utilities;
using System.Net;

namespace ITAutomationRequestMgt.Core.Exceptions
{
    public class BadRequestException : BaseException
    {
        public BadRequestException(string message) : base(message)
        {
            httpStatusCode = HttpStatusCode.BadRequest;
            Code = ResponseCodes.BadReqeust;
        }
    }
}
