using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace CarRental.Data.Services
{
    public interface IExportService
    {
        Task<byte[]> ExportToExcelAsync<T>(IEnumerable<T> data, string sheetName);
        Task<string> ExportToCsvAsync<T>(IEnumerable<T> data);
    }
}