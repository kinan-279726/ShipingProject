using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Exceptions
{
    public class DataAccessExcaptions : Exception
    {
        public DataAccessExcaptions(Exception ex  ,string cutomMessage , ILogger logger)
        {
            logger.LogError($"main Excaption {ex.Message} developer Message {cutomMessage}");
        }
    }
}
