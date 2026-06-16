using AutoMapper;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TenderManagementAPI.DTOs.Common;
using TenderManagementAPI.DTOs.Submission;
using TenderManagementAPI.Models;
using TenderManagementAPI.Models.Enums;
using TenderManagementAPI.Repositories.Interfaces;
using TenderManagementAPI.Services.Interfaces;

namespace TenderManagementAPI.Services
{
    public class SubmissionService : ISubmissionService
    {
        private readonly ISubmissionRepository _submissionRepository;
        private readonly ITenderRepository _tenderRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly IMapper _mapper;

        public SubmissionService(
            ISubmissionRepository submissionRepository,
            ITenderRepository tenderRepository,
            IFileStorageService fileStorageService,
            IMapper mapper)
        {
            _submissionRepository = submissionRepository;
            _tenderRepository = tenderRepository;
            _fileStorageService = fileStorageService;
            _mapper = mapper;
        }

        public async Task<SubmissionResponseDto> CreateDraftAsync(SubmissionCreateDto dto, int userId)
        {
            var document = await _tenderRepository.GetDocumentByIdAsync(dto.TenderDocumentId);
            if (document == null)
                throw new ArgumentException("Tender document not found");

            var submission = new TenderSubmission
            {
                TenderDocumentId = dto.TenderDocumentId,
                UserId = userId,
                TenderTitle = dto.TenderTitle,
                CompanyName = dto.CompanyName,
                ContactPerson = dto.ContactPerson,
                ContactEmail = dto.ContactEmail,
                TenderValue = dto.TenderValue,
                Status = SubmissionStatus.Draft,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            var created = await _submissionRepository.CreateAsync(submission);

            await _submissionRepository.LogActivityAsync(new UserActivity
            {
                UserId = userId,
                Action = "CreateDraft",
                Details = $"Created draft submission: {created.TenderTitle}",
                CreatedAt = DateTime.UtcNow
            });

            return _mapper.Map<SubmissionResponseDto>(created);
        }

        public async Task<SubmissionResponseDto> UpdateAsync(int id, SubmissionUpdateDto dto, int userId)
        {
            var submission = await _submissionRepository.GetByIdAndUserAsync(id, userId);
            if (submission == null)
                throw new ArgumentException("Submission not found");

            if (submission.Status == SubmissionStatus.Submitted)
                throw new InvalidOperationException("Cannot update a submitted tender");

            _mapper.Map(dto, submission);
            submission.UpdatedAt = DateTime.UtcNow;

            await _submissionRepository.UpdateAsync(submission);

            await _submissionRepository.LogActivityAsync(new UserActivity
            {
                UserId = userId,
                Action = "UpdateSubmission",
                Details = $"Updated submission: {submission.TenderTitle}",
                CreatedAt = DateTime.UtcNow
            });

            return _mapper.Map<SubmissionResponseDto>(submission);
        }

        public async Task<SubmissionResponseDto> AutoSaveAsync(int id, AutoSaveDto dto, int userId)
        {
            var submission = await _submissionRepository.GetByIdAndUserAsync(id, userId);
            if (submission == null)
                throw new ArgumentException("Submission not found");

            if (submission.Status == SubmissionStatus.Submitted)
                throw new InvalidOperationException("Cannot auto-save a submitted tender");

            if (!string.IsNullOrEmpty(dto.TenderTitle))
                submission.TenderTitle = dto.TenderTitle;
            if (!string.IsNullOrEmpty(dto.CompanyName))
                submission.CompanyName = dto.CompanyName;
            if (!string.IsNullOrEmpty(dto.ContactPerson))
                submission.ContactPerson = dto.ContactPerson;
            if (!string.IsNullOrEmpty(dto.ContactEmail))
                submission.ContactEmail = dto.ContactEmail;
            if (dto.TenderValue.HasValue)
                submission.TenderValue = dto.TenderValue.Value;
            if (dto.Notes != null)
                submission.Notes = dto.Notes;

            submission.UpdatedAt = DateTime.UtcNow;

            await _submissionRepository.UpdateAsync(submission);

            return _mapper.Map<SubmissionResponseDto>(submission);
        }

        public async Task<SubmissionDetailsResponse> GetByIdAsync(int id, int userId)
        {
            var submission = await _submissionRepository.GetByIdAndUserAsync(id, userId);
            if (submission == null)
                throw new ArgumentException("Submission not found");

            var result = _mapper.Map<SubmissionDetailsResponse>(submission);

            var document = await _tenderRepository.GetDocumentByIdAsync(submission.TenderDocumentId);
            if (document != null)
            {
                result.TenderDocument = new TenderDocumentDto
                {
                    Id = document.Id,
                    FileName = document.OriginalFileName,
                    OriginalFileName = document.OriginalFileName,
                    UploadedAt = document.UploadedAt
                };
            }

            var signature = await _submissionRepository.GetSignatureAsync(id);
            if (signature != null)
            {
                result.Signature = new SignatureDto
                {
                    Id = signature.Id,
                    ImagePath = signature.ImagePath,
                    SignedAt = signature.SignedAt
                };
            }

            var images = await _submissionRepository.GetSupportingImagesAsync(id);
            result.SupportingImages = images.Select(img => new SupportingImageDto
            {
                Id = img.Id,
                ImagePath = img.ImagePath,
                UploadedAt = img.UploadedAt
            }).ToList();

            return result;
        }

        public async Task<bool> SubmitAsync(int id, int userId)
        {
            var submission = await _submissionRepository.GetByIdAndUserAsync(id, userId);
            if (submission == null)
                throw new ArgumentException("Submission not found");

            if (string.IsNullOrWhiteSpace(submission.TenderTitle))
                throw new InvalidOperationException("Tender title is required");
            if (string.IsNullOrWhiteSpace(submission.CompanyName))
                throw new InvalidOperationException("Company name is required");
            if (string.IsNullOrWhiteSpace(submission.ContactPerson))
                throw new InvalidOperationException("Contact person is required");
            if (string.IsNullOrWhiteSpace(submission.ContactEmail))
                throw new InvalidOperationException("Contact email is required");
            if (submission.TenderValue <= 0)
                throw new InvalidOperationException("Tender value must be greater than 0");

            var hasSignature = await _submissionRepository.HasSignatureAsync(id);
            if (!hasSignature)
                throw new InvalidOperationException("Digital signature is required before submission");

            var success = await _submissionRepository.UpdateStatusAsync(id, SubmissionStatus.Submitted, DateTime.UtcNow);

            if (success)
            {
                await _submissionRepository.LogActivityAsync(new UserActivity
                {
                    UserId = userId,
                    Action = "SubmitTender",
                    Details = $"Submitted tender: {submission.TenderTitle}",
                    CreatedAt = DateTime.UtcNow
                });
            }

            return success;
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var submission = await _submissionRepository.GetByIdAndUserAsync(id, userId);
            if (submission == null)
                throw new ArgumentException("Submission not found");

            if (submission.Status == SubmissionStatus.Submitted)
                throw new InvalidOperationException("Cannot delete a submitted tender");

            return await _submissionRepository.SoftDeleteAsync(id);
        }

        public async Task<IEnumerable<SubmissionResponseDto>> GetUserDraftsAsync(int userId)
        {
            var drafts = await _submissionRepository.GetUserDraftsAsync(userId);
            return _mapper.Map<IEnumerable<SubmissionResponseDto>>(drafts);
        }

        public async Task<IEnumerable<SubmissionResponseDto>> GetUserCompletedAsync(int userId)
        {
            var completed = await _submissionRepository.GetUserCompletedAsync(userId);
            return _mapper.Map<IEnumerable<SubmissionResponseDto>>(completed);
        }

        public async Task<IEnumerable<string>> UploadImagesAsync(int submissionId, List<IFormFile> files, int userId)
        {
            var submission = await _submissionRepository.GetByIdAndUserAsync(submissionId, userId);
            if (submission == null)
                throw new ArgumentException("Submission not found");

            var savedPaths = new List<string>();

            foreach (var file in files)
            {
                var extension = Path.GetExtension(file.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                    throw new ArgumentException($"Invalid image format: {file.FileName}");

                var fileName = await _fileStorageService.SaveFileAsync(file, "images");
                var imagePath = Path.Combine("images", fileName);

                await _submissionRepository.AddSupportingImageAsync(new SupportingImage
                {
                    SubmissionId = submissionId,
                    ImagePath = imagePath,
                    UploadedAt = DateTime.UtcNow
                });

                savedPaths.Add(imagePath);
            }

            await _submissionRepository.LogActivityAsync(new UserActivity
            {
                UserId = userId,
                Action = "UploadImages",
                Details = $"Uploaded {files.Count} image(s) for submission {submissionId}",
                CreatedAt = DateTime.UtcNow
            });

            return savedPaths;
        }

        public async Task<string> UploadSignatureAsync(int submissionId, IFormFile file, int userId)
        {
            var submission = await _submissionRepository.GetByIdAndUserAsync(submissionId, userId);
            if (submission == null)
                throw new ArgumentException("Submission not found");

            if (submission.Status == SubmissionStatus.Submitted)
                throw new InvalidOperationException("Cannot add signature to submitted tender");

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                throw new ArgumentException("Signature must be an image file (JPG, JPEG, PNG)");

            var fileName = await _fileStorageService.SaveFileAsync(file, "signatures");
            var imagePath = Path.Combine("signatures", fileName);

            // Remove existing signature if any (optional)
            var existing = await _submissionRepository.GetSignatureAsync(submissionId);
            if (existing != null)
            {
                _fileStorageService.DeleteFile(existing.ImagePath);
                // We could update, but for simplicity we'll add new one (table allows multiple? We'll keep only one by deleting old)
                // For now, we just add; later you might want to delete old record.
            }

            await _submissionRepository.AddSignatureAsync(new Signature
            {
                SubmissionId = submissionId,
                ImagePath = imagePath,
                SignedBy = userId,
                SignedAt = DateTime.UtcNow
            });

            await _submissionRepository.LogActivityAsync(new UserActivity
            {
                UserId = userId,
                Action = "UploadSignature",
                Details = $"Added signature for submission {submissionId}",
                CreatedAt = DateTime.UtcNow
            });

            return imagePath;
        }

        public async Task<byte[]> ExportToPdfAsync(int submissionId, int userId)
        {
            var submission = await GetByIdAsync(submissionId, userId);

            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.Header().Text("Tender Submission Summary").Bold().FontSize(20);

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text($"Tender Title: {submission.TenderTitle}");
                        column.Item().Text($"Company: {submission.CompanyName}");
                        column.Item().Text($"Contact: {submission.ContactPerson} ({submission.ContactEmail})");
                        column.Item().Text($"Value: {submission.TenderValue:C}");
                        column.Item().Text($"Status: {submission.Status}");
                        column.Item().Text($"Created: {submission.CreatedAt:yyyy-MM-dd HH:mm}");
                        column.Item().Text($"Last Updated: {submission.UpdatedAt:yyyy-MM-dd HH:mm}");
                        if (submission.SubmittedAt.HasValue)
                            column.Item().Text($"Submitted: {submission.SubmittedAt:yyyy-MM-dd HH:mm}");

                        column.Item().Text("Notes:").Bold();
                        column.Item().Text(submission.Notes ?? "No notes provided");

                        if (submission.Signature != null)
                            column.Item().Text($"Signature added at: {submission.Signature.SignedAt:yyyy-MM-dd HH:mm}");

                        column.Item().Text($"Supporting Images: {submission.SupportingImages.Count}");
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }

        public async Task<(IEnumerable<SubmissionResponseDto> Items, int TotalCount)> GetFilteredSubmissionsAsync(
            int userId, SubmissionStatus? status, string? search, PaginationParams pagination)
        {
            var items = await _submissionRepository.GetFilteredSubmissionsAsync(
                userId, status, search, pagination.PageNumber, pagination.PageSize);
            var totalCount = await _submissionRepository.GetFilteredCountAsync(userId, status, search);

            return (_mapper.Map<IEnumerable<SubmissionResponseDto>>(items), totalCount);
        }
    }
}