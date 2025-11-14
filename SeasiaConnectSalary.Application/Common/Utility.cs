// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.Extensions.Logging;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace SeasiaConnectSalary.Application.Common
{
    public class Utility
    {

        public void LogErrorData(Exception ex, ILogger _logger, string requestJson, Guid? userId, string apiUrl)
        {
            string userIdValue = userId != null ? userId.ToString() : string.Empty;
            _logger.LogError($"Error API Url: {apiUrl}");
            _logger.LogError($"Error API request: {requestJson}");
            _logger.LogError($"Error User login id: {userIdValue}");
            _logger.LogError($"Error Message {ex.Message}");
            _logger.LogError($"Error inner message: {ex.InnerException?.Message}");
            _logger.LogError($"Error inner strack trace: {ex.StackTrace}");
        }
    }
}
