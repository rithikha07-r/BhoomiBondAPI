
using BhoomiBondAPI.Models;

namespace BhoomiBondAPI.Repositories
{
    public interface IUserRepository
    {
        Task<int> RegisterUserAsync(
            RegisterRequest request,
            string passwordHash);

        Task<User?> GetUserByEmailAsync(string email);

        Task<FarmerProfile?> GetFarmerProfileAsync(int userId);

        Task<StudentProfile?> GetStudentProfileAsync(int userId);

        Task<NGOProfile?> GetNGOProfileAsync(int userId);

        Task<int> CreateCommunityRequestAsync(
            int farmerUserId,
            CreateCommunityRequest request);

        Task<List<CommunityRequestResponse>> GetCommunityRequestsAsync();

        Task<bool> AssignCommunityRequestAsync(
            int ngoUserId,
            int requestId);
        Task<List<CommunityRequestResponse>> GetFarmerRequestsAsync(
    int farmerUserId);
        Task<List<CommunityRequestResponse>> GetNGOAssignedRequestsAsync(
    int ngoUserId);

        Task<int> AssignVolunteerAsync(
    int ngoUserId,
    AssignVolunteerRequest request);

        Task<List<VolunteerAssignmentResponse>> GetStudentAssignmentsAsync(
    int studentUserId);

        Task<List<NGOVolunteerResponse>> GetNGOVolunteersAsync(
    int ngoUserId);

        Task<bool> UpdateVolunteerStatusAsync(
    int ngoUserId,
    UpdateVolunteerStatusRequest request);

        Task<int> CreateProgrammeAsync(
    int ngoUserId,
    CreateProgrammeRequest request);

        Task<List<ProgrammeResponse>> GetNGOProgrammesAsync(
            int ngoUserId);

        Task<List<StudentProgrammeResponse>> GetAvailableProgrammesAsync();

        Task<int> ApplyForProgrammeAsync(
    int studentUserId,
    ApplyProgrammeRequest request);

        Task<List<ProgrammeApplicationResponse>> GetStudentApplicationsAsync(
            int studentUserId);
        Task<List<NGOApplicationResponse>> GetNGOApplicationsAsync(
    int ngoUserId);

        Task<bool> UpdateProgrammeApplicationStatusAsync(
            int ngoUserId,
            int applicationId,
            string status);

        Task<int> CreateActivityAsync(
    int studentUserId,
    CreateActivityRequest request);

        Task<List<ActivityResponse>> GetStudentActivitiesAsync(
            int studentUserId);


        Task<int> CreateCertificateAsync(
            int studentUserId,
            CreateCertificateRequest request);

        Task<List<CertificateResponse>> GetStudentCertificatesAsync(
            int studentUserId);

        Task<int> CreateImpactRecordAsync(
            int ngoUserId,
            CreateImpactRequest request);

        Task<List<ImpactResponse>> GetNGOImpactRecordsAsync(
            int ngoUserId);

    }
}
