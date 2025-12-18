using System;
using CarRental.Domain.Entities;

namespace CarRental.Data.Services
{
    public interface IPdfService
    {
        byte[] GenerateRentalReceipt(Rental rental);
    }
}