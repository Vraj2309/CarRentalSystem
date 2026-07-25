using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Interfaces
{
    public interface ILoggerService 
    {
        void LogInformation(string message);
        void LogWarning(string message);
        void LogError(string message);

    }
}
