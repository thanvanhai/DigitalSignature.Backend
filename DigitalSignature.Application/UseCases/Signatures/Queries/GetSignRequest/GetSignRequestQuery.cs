// ============================================
// 9. GetSignRequestQuery.cs
// Path: Application/UseCases/Signatures/Queries/GetSignRequest/
// ============================================
using MediatR;

namespace DigitalSignature.Application.UseCases.Signatures.Queries.GetSignRequest;

public class GetSignRequestQuery : IRequest<GetSignRequestResponse>
{
    public Guid SignRequestId { get; set; }
}