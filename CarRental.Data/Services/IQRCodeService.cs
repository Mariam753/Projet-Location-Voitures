using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Data.Services
{
    public interface IQRCodeService
    {
        string GenerateQRCode(string content);
        byte[] GenerateQRCodeBytes(string content);
    }
}

