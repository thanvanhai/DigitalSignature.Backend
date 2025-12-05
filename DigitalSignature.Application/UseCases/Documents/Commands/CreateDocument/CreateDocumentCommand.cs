// ============================================
// 1. CreateDocumentCommand.cs
// Path: Application/UseCases/Documents/Commands/CreateDocument/
// ============================================
using MediatR;
using Microsoft.AspNetCore.Http;

namespace DigitalSignature.Application.UseCases.Documents.Commands.CreateDocument;

public class CreateDocumentCommand : IRequest<CreateDocumentResponse>
{
    public IFormFile File { get; set; } = null!;
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? DocumentType { get; set; }
    public string? DocumentNumber { get; set; }
    public int RequiredSignatures { get; set; } = 1;
    public DateTime? ExpiresAt { get; set; }
}