namespace DigitalSignature.Domain.Enums;

public enum DocumentStatus
{
    Draft = 0,           // Nháp
    PendingSignature = 1, // Chờ ký
    PartiallySigned = 2,  // Ký một phần
    FullySigned = 3,      // Đã ký đủ
    Rejected = 4,         // Từ chối
    Expired = 5,          // Hết hạn
    Cancelled = 6         // Hủy
}