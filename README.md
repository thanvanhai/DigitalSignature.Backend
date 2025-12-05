DigitalSignature.Backend/
│
├── src/
│   ├── DigitalSignature.API/                     # 🌐 Presentation Layer
│   │   ├── Controllers/
│   │   │   ├── DocumentsController.cs
│   │   │   ├── SignaturesController.cs
│   │   │   └── AuthController.cs
│   │   ├── Middlewares/
│   │   │   ├── ExceptionHandlerMiddleware.cs
│   │   │   └── RequestLoggingMiddleware.cs
│   │   ├── Filters/
│   │   │   └── ValidationFilter.cs
│   │   ├── Extensions/
│   │   │   └── ServiceCollectionExtensions.cs
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   └── Program.cs
│   │
│   ├── DigitalSignature.Application/             # 🎯 Application Layer (Use-Cases, CQRS)
│   │   ├── UseCases/
│   │   │   ├── Documents/
│   │   │   │   ├── Commands/
│   │   │   │   │   ├── CreateDocument/
│   │   │   │   │   │   ├── CreateDocumentCommand.cs
│   │   │   │   │   │   ├── CreateDocumentCommandHandler.cs
│   │   │   │   │   │   └── CreateDocumentCommandValidator.cs
│   │   │   │   │   ├── UpdateDocument/
│   │   │   │   │   └── DeleteDocument/
│   │   │   │   └── Queries/
│   │   │   │       ├── GetDocument/
│   │   │   │       │   ├── GetDocumentQuery.cs
│   │   │   │       │   └── GetDocumentQueryHandler.cs
│   │   │   │       ├── GetDocumentsList/
│   │   │   │       └── SearchDocuments/
│   │   │   └── Signatures/
│   │   │       ├── Commands/
│   │   │       │   ├── SignDocument/
│   │   │       │   │   ├── SignDocumentCommand.cs
│   │   │       │   │   ├── SignDocumentCommandHandler.cs
│   │   │       │   │   └── SignDocumentCommandValidator.cs
│   │   │       │   └── VerifyOtp/
│   │   │       └── Queries/
│   │   │           ├── ValidateSignature/
│   │   │           │   ├── ValidateSignatureQuery.cs
│   │   │           │   └── ValidateSignatureQueryHandler.cs
│   │   │           └── GetCertificateInfo/
│   │   ├── Common/
│   │   │   ├── Behaviors/                        # MediatR Pipeline
│   │   │   │   ├── ValidationBehavior.cs
│   │   │   │   ├── LoggingBehavior.cs
│   │   │   │   └── TransactionBehavior.cs
│   │   │   ├── Mappings/                         # AutoMapper Profiles
│   │   │   │   ├── DocumentMappingProfile.cs
│   │   │   │   └── SignatureMappingProfile.cs
│   │   │   └── Exceptions/
│   │   │       ├── ValidationException.cs
│   │   │       └── NotFoundException.cs
│   │   ├── Interfaces/                           # Application-level contracts
│   │   │   └── ICurrentUserService.cs
│   │   ├── DTOs/                                 # Application DTOs (for API responses)
│   │   │   ├── Documents/
│   │   │   │   ├── DocumentDto.cs
│   │   │   │   └── DocumentListDto.cs
│   │   │   └── Signatures/
│   │   │       ├── SignDocumentDto.cs
│   │   │       └── SignatureResponseDto.cs
│   │   └── DependencyInjection.cs                # Register Application services
│   │
│   ├── DigitalSignature.Domain/                  # 🧩 Domain Layer (Pure business logic)
│   │   ├── Entities/                             # Aggregate Roots & Entities
│   │   │   ├── Document.cs
│   │   │   ├── Signature.cs
│   │   │   ├── User.cs
│   │   │   └── SignatureProvider.cs
│   │   ├── ValueObjects/                         # Immutable domain objects
│   │   │   ├── HashInfo.cs
│   │   │   ├── SignMetadata.cs
│   │   │   └── Email.cs
│   │   ├── Enums/
│   │   │   ├── DocumentStatus.cs
│   │   │   ├── SignatureStatus.cs
│   │   │   └── ProviderType.cs
│   │   ├── Specifications/                       # Reusable query filters
│   │   │   ├── DocumentByUserSpec.cs
│   │   │   └── ActiveSignaturesSpec.cs
│   │   ├── Services/                             # Domain Services (pure business logic)
│   │   │   └── DocumentHashService.cs
│   │   ├── Interfaces/                           # Domain contracts
│   │   │   ├── Repositories/
│   │   │   │   ├── IRepository.cs
│   │   │   │   ├── IDocumentRepository.cs
│   │   │   │   └── ISignatureRepository.cs
│   │   │   ├── ISignatureProvider.cs
│   │   │   └── ISignatureProviderFactory.cs
│   │   ├── Models/                               # ✅ Domain Models (NEW)
│   │   │   └── Signature/
│   │   │       ├── SignDocumentRequest.cs        # Domain model for sign request
│   │   │       ├── SignResult.cs                 # Domain model for sign result
│   │   │       ├── ValidateResult.cs             # Domain model for validation
│   │   │       ├── SignatureInfo.cs              # Signature information
│   │   │       └── CertificateInfo.cs            # Certificate information
│   │   └── Exceptions/
│   │       ├── DomainException.cs
│   │       ├── InvalidDocumentException.cs
│   │       └── InvalidSignatureException.cs
│   │
│   ├── DigitalSignature.Infrastructure/          # 🔧 Infrastructure Layer
│   │   ├── Persistence/
│   │   │   ├── ApplicationDbContext.cs           # EF DbContext
│   │   │   ├── Configurations/                   # EF Fluent API configs
│   │   │   │   ├── DocumentConfiguration.cs
│   │   │   │   ├── SignatureConfiguration.cs
│   │   │   │   └── UserConfiguration.cs
│   │   │   ├── Interceptors/
│   │   │   │   └── AuditableEntityInterceptor.cs
│   │   │   └── Migrations/
│   │   ├── Repositories/                         # Repository implementations
│   │   │   ├── Repository.cs                     # Generic repository
│   │   │   ├── DocumentRepository.cs
│   │   │   └── SignatureRepository.cs
│   │   ├── SignatureProviders/                   # ✅ Signature Provider Implementations
│   │   │   ├── MisaSignProvider.cs               # MISA implementation
│   │   │   ├── VnptSignProvider.cs               # VNPT implementation
│   │   │   ├── ViettelSignProvider.cs            # Viettel implementation
│   │   │   └── SignatureProviderFactory.cs       # Factory implementation
│   │   ├── ExternalServices/                     # External API integrations
│   │   │   ├── OtpService.cs
│   │   │   ├── SmsService.cs
│   │   │   └── CaApiService.cs
│   │   ├── FileStorage/                          # File storage implementations
│   │   │   ├── IFileStorageService.cs
│   │   │   ├── S3FileStorageService.cs
│   │   │   ├── MinioFileStorageService.cs
│   │   │   └── LocalFileStorageService.cs
│   │   ├── Identity/                             # Authentication & Authorization
│   │   │   ├── JwtTokenService.cs
│   │   │   └── CurrentUserService.cs
│   │   └── DependencyInjection.cs                # Register Infra services
│   │
│   └── DigitalSignature.Shared/                  # 🗂 Shared Library (Cross-cutting concerns)
│       ├── Constants/
│       │   ├── ErrorCodes.cs
│       │   ├── CacheKeys.cs
│       │   └── AppConstants.cs
│       ├── Results/                              # Result pattern
│       │   ├── Result.cs
│       │   ├── ResultT.cs
│       │   ├── Error.cs
│       │   └── PagedResult.cs
│       ├── Helpers/
│       │   ├── HashHelper.cs
│       │   ├── DateTimeHelper.cs
│       │   └── FileHelper.cs
│       └── Extensions/
│           ├── StringExtensions.cs
│           ├── EnumExtensions.cs
│           └── CollectionExtensions.cs
│
└── tests/
    ├── DigitalSignature.UnitTests/
    │   ├── Domain/
    │   ├── Application/
    │   └── Infrastructure/
    └── DigitalSignature.IntegrationTests/
        ├── Controllers/
        └── Repositories/

📋 DEPENDENCY FLOW
API → Application → Domain ← Infrastructure
                      ↑
                    Shared

# Xóa migration cũ
Remove-Migration -Project DigitalSignature.Infrastructure

# Tạo migration mới
Add-Migration InitialCreate `
  -Project DigitalSignature.Infrastructure `
  -StartupProject DigitalSignature.API `
  -OutputDir "Persistence/Migrations"

# Update database
Update-Database `
  -Project DigitalSignature.Infrastructure `
  -StartupProject DigitalSignature.API

# Tạo migration với tên cụ thể
Add-Migration AddSignatureProviders `
  -Project DigitalSignature.Infrastructure `
  -StartupProject DigitalSignature.API `
  -OutputDir "Persistence/Migrations"

# Rollback migration
Update-Database -Migration PreviousMigrationName `
  -Project DigitalSignature.Infrastructure `
  -StartupProject DigitalSignature.API