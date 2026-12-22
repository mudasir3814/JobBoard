using JobBoard.Api.DTOs;

namespace JobBoard.Api.Interfaces;

public interface IProfilesService
{
    Task<CandidateView> Candidate(Guid id);
    Task<CandidateView> SaveCandidate(Guid id, CandidateInput input, string tag);
    Task<CandidateView> Resume(Guid id, IFormFile file, string tag);
    Task<byte[]> ReadResume(Guid id);
    Task<CompanyView> Company(Guid id);
    Task<(CompanyView Result, bool Created)> SaveCompany(Guid id, CompanyInput input, string tag);
    Task<CompanyView> Logo(Guid id, IFormFile file, string tag);
    Task<(byte[] Data, string Mime)> ReadLogo(Guid id);
}
