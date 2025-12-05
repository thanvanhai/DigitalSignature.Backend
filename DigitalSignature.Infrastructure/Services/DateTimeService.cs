// ============================================
// 4. DateTimeService.cs
// Path: Infrastructure/Services/DateTimeService.cs
// Service for DateTime (useful for testing)
// ============================================
using DigitalSignature.Application.Common.Interfaces;
using System;

namespace DigitalSignature.Infrastructure.Services;

public class DateTimeService : IDateTime
{
    public DateTime Now => DateTime.Now;
    public DateTime UtcNow => DateTime.UtcNow;
}