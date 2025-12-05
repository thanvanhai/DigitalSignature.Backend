namespace DigitalSignature.Domain.Enums;

public enum SignRequestStatus
{
    Pending = 0,      // Chờ ký
    InProgress = 1,   // Đang xử lý
    Completed = 2,    // Hoàn thành
    Failed = 3,       // Thất bại
    Rejected = 4,     // Từ chối
    Expired = 5       // Hết hạn
}