using AutoMapper; using TenderManagementAPI.DTOs.Submission; using TenderManagementAPI.Models;
namespace TenderManagementAPI.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<TenderSubmission, SubmissionResponseDto>();
            CreateMap<TenderSubmission, SubmissionDetailsResponse>();
            CreateMap<SubmissionUpdateDto, TenderSubmission>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
