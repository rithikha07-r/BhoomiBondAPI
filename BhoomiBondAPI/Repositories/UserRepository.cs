
using System.Data;
using Dapper;
using BhoomiBondAPI.Models;

namespace BhoomiBondAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnection _connection;

        public UserRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<int> RegisterUserAsync(
            RegisterRequest request,
            string passwordHash)
        {
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            using var transaction = _connection.BeginTransaction();

            try
            {
                // Get RoleId using RoleName
                string roleQuery = @"
                    SELECT RoleId
                    FROM Roles
                    WHERE RoleName = @RoleName";

                int roleId = await _connection.QuerySingleAsync<int>(
                    roleQuery,
                    new { request.RoleName },
                    transaction
                );

                // Insert common user details
                string userQuery = @"
                    INSERT INTO Users
                    (FullName, Email, PhoneNumber, Location,
                     PasswordHash, RoleId)
                    OUTPUT INSERTED.UserId
                    VALUES
                    (@FullName, @Email, @PhoneNumber, @Location,
                     @PasswordHash, @RoleId)";

                int userId = await _connection.QuerySingleAsync<int>(
                    userQuery,
                    new
                    {
                        request.FullName,
                        request.Email,
                        request.PhoneNumber,
                        request.Location,
                        PasswordHash = passwordHash,
                        RoleId = roleId
                    },
                    transaction
                );

                // Insert role-specific details
                switch (request.RoleName.ToLower())
                {
                    case "farmer":

                        await _connection.ExecuteAsync(@"
                            INSERT INTO FarmerDetails
                            (UserId, CropName, LandSize)
                            VALUES
                            (@UserId, @CropName, @LandSize)",
                            new
                            {
                                UserId = userId,
                                request.CropName,
                                request.LandSize
                            },
                            transaction
                        );

                        break;

                    case "student":

                        await _connection.ExecuteAsync(@"
                            INSERT INTO StudentDetails
                            (UserId, College, Course, StudyYear)
                            VALUES
                            (@UserId, @College, @Course, @StudyYear)",
                            new
                            {
                                UserId = userId,
                                request.College,
                                request.Course,
                                request.StudyYear
                            },
                            transaction
                        );

                        break;

                    case "ngo":

                        await _connection.ExecuteAsync(@"
                            INSERT INTO NGODetails
                            (UserId, OrganisationName, SupportType)
                            VALUES
                            (@UserId, @OrganisationName, @SupportType)",
                            new
                            {
                                UserId = userId,
                                request.OrganisationName,
                                request.SupportType
                            },
                            transaction
                        );

                        break;

                    default:
                        throw new Exception("Invalid user role.");
                }

                transaction.Commit();

                return userId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            string query = @"
    SELECT
        U.UserId,
        U.FullName,
        U.Email,
        U.PhoneNumber,
        U.Location,
        U.PasswordHash,
        U.RoleId,
        R.RoleName,
        U.CreatedAt
    FROM Users U
    INNER JOIN Roles R
        ON U.RoleId = R.RoleId
    WHERE U.Email = @Email";
            return await _connection.QueryFirstOrDefaultAsync<User>(
                query,
                new { Email = email }
            );
        }

        public async Task<FarmerProfile?> GetFarmerProfileAsync(int userId)
        {
            string query = @"
        SELECT
            U.UserId,
            U.FullName,
            U.Email,
            U.PhoneNumber,
            U.Location,
            F.CropName,
            F.LandSize
        FROM Users U
        INNER JOIN FarmerDetails F
            ON U.UserId = F.UserId
        WHERE U.UserId = @UserId";

            return await _connection.QueryFirstOrDefaultAsync<FarmerProfile>(
                query,
                new { UserId = userId }
            );
        }

        public async Task<StudentProfile?> GetStudentProfileAsync(int userId)
        {
            string query = @"
        SELECT
            U.UserId,
            U.FullName,
            U.Email,
            U.PhoneNumber,
            U.Location,
            S.College,
            S.Course,
            S.StudyYear
        FROM Users U
        INNER JOIN StudentDetails S
            ON U.UserId = S.UserId
        WHERE U.UserId = @UserId";

            return await _connection.QueryFirstOrDefaultAsync<StudentProfile>(
                query,
                new { UserId = userId }
            );
        }

        public async Task<NGOProfile?> GetNGOProfileAsync(int userId)
        {
            string query = @"
        SELECT
            U.UserId,
            U.FullName,
            U.Email,
            U.PhoneNumber,
            U.Location,
            N.OrganisationName,
            N.SupportType
        FROM Users U
        INNER JOIN NGODetails N
            ON U.UserId = N.UserId
        WHERE U.UserId = @UserId";

            return await _connection.QueryFirstOrDefaultAsync<NGOProfile>(
                query,
                new { UserId = userId }
            );
        }

        public async Task<int> CreateCommunityRequestAsync(
            int farmerUserId,
            CreateCommunityRequest request)
        {
            string query = @"
        INSERT INTO CommunityRequests
        (
            FarmerUserId,
            RequestTitle,
            Description
        )
        OUTPUT INSERTED.RequestId
        VALUES
        (
            @FarmerUserId,
            @RequestTitle,
            @Description
        )";

            return await _connection.QuerySingleAsync<int>(
                query,
                new
                {
                    FarmerUserId = farmerUserId,
                    request.RequestTitle,
                    request.Description
                }
            );
        }

        public async Task<List<CommunityRequestResponse>> GetCommunityRequestsAsync()
        {
            string query = @"
        SELECT
            C.RequestId,
            C.FarmerUserId,
            F.FullName AS FarmerName,
            C.NGOUserId,
            N.FullName AS NGOName,
            C.RequestTitle,
            C.Description,
            C.RequestDate,
            C.Status
        FROM CommunityRequests C
        INNER JOIN Users F
            ON C.FarmerUserId = F.UserId
        LEFT JOIN Users N
            ON C.NGOUserId = N.UserId
        ORDER BY C.RequestDate DESC";

            var requests = await _connection.QueryAsync<CommunityRequestResponse>(
                query
            );

            return requests.ToList();
        }


        public async Task<bool> AssignCommunityRequestAsync(
            int ngoUserId,
            int requestId)
        {
            string query = @"
        UPDATE CommunityRequests
        SET
            NGOUserId = @NGOUserId,
            Status = 'Accepted'
        WHERE
            RequestId = @RequestId
            AND NGOUserId IS NULL
            AND Status = 'Pending'";

            int rowsAffected = await _connection.ExecuteAsync(
                query,
                new
                {
                    NGOUserId = ngoUserId,
                    RequestId = requestId
                }
            );

            return rowsAffected > 0;
        }

        public async Task<List<CommunityRequestResponse>> GetFarmerRequestsAsync(
            int farmerUserId)
        {
            string query = @"
        SELECT
            C.RequestId,
            C.FarmerUserId,
            F.FullName AS FarmerName,
            C.NGOUserId,
            N.FullName AS NGOName,
            C.RequestTitle,
            C.Description,
            C.RequestDate,
            C.Status
        FROM CommunityRequests C
        INNER JOIN Users F
            ON C.FarmerUserId = F.UserId
        LEFT JOIN Users N
            ON C.NGOUserId = N.UserId
        WHERE C.FarmerUserId = @FarmerUserId
        ORDER BY C.RequestDate DESC";

            var requests = await _connection.QueryAsync<CommunityRequestResponse>(
                query,
                new { FarmerUserId = farmerUserId }
            );

            return requests.ToList();
        }

        public async Task<List<CommunityRequestResponse>> GetNGOAssignedRequestsAsync(
            int ngoUserId)
        {
            string query = @"
        SELECT
            C.RequestId,
            C.FarmerUserId,
            F.FullName AS FarmerName,
            C.NGOUserId,
            N.FullName AS NGOName,
            C.RequestTitle,
            C.Description,
            C.RequestDate,
            C.Status
        FROM CommunityRequests C
        INNER JOIN Users F
            ON C.FarmerUserId = F.UserId
        LEFT JOIN Users N
            ON C.NGOUserId = N.UserId
        WHERE C.NGOUserId = @NGOUserId
        ORDER BY C.RequestDate DESC";

            var requests = await _connection.QueryAsync<CommunityRequestResponse>(
                query,
                new { NGOUserId = ngoUserId }
            );

            return requests.ToList();
        }

        public async Task<int> AssignVolunteerAsync(
            int ngoUserId,
            AssignVolunteerRequest request)
        {
            string query = @"
        INSERT INTO VolunteerAssignments
        (
            NGOUserId,
            VolunteerUserId,
            RequestId,
            Status
        )
        OUTPUT INSERTED.AssignmentId
        SELECT
            @NGOUserId,
            @VolunteerUserId,
            @RequestId,
            'Assigned'
        WHERE
            EXISTS
            (
                SELECT 1
                FROM Users U
                INNER JOIN Roles R ON U.RoleId = R.RoleId
                WHERE U.UserId = @NGOUserId
                AND R.RoleName = 'NGO'
            )
            AND EXISTS
            (
                SELECT 1
                FROM Users U
                INNER JOIN Roles R ON U.RoleId = R.RoleId
                WHERE U.UserId = @VolunteerUserId
                AND R.RoleName = 'Student'
            )
            AND
            (
                @RequestId IS NULL
                OR EXISTS
                (
                    SELECT 1
                    FROM CommunityRequests
                    WHERE RequestId = @RequestId
                    AND NGOUserId = @NGOUserId
                    AND Status = 'Accepted'
                )
            )";

            int? assignmentId = await _connection.ExecuteScalarAsync<int?>(
                query,
                new
                {
                    NGOUserId = ngoUserId,
                    VolunteerUserId = request.VolunteerUserId,
                    RequestId = request.RequestId
                }
            );

            return assignmentId ?? 0;
        }

        public async Task<List<VolunteerAssignmentResponse>> GetStudentAssignmentsAsync(
            int studentUserId)
        {
            string query = @"
        SELECT
            V.AssignmentId,
            V.NGOUserId,
            N.FullName AS NGOName,
            V.VolunteerUserId,
            V.RequestId,
            C.RequestTitle,
            V.AssignedDate,
            V.Status
        FROM VolunteerAssignments V
        INNER JOIN Users N
            ON V.NGOUserId = N.UserId
        LEFT JOIN CommunityRequests C
            ON V.RequestId = C.RequestId
        WHERE V.VolunteerUserId = @StudentUserId
        ORDER BY V.AssignedDate DESC";

            var assignments =
                await _connection.QueryAsync<VolunteerAssignmentResponse>(
                    query,
                    new { StudentUserId = studentUserId }
                );

            return assignments.ToList();
        }

        public async Task<List<NGOVolunteerResponse>> GetNGOVolunteersAsync(
            int ngoUserId)
        {
            string query = @"
        SELECT
            V.AssignmentId,
            V.VolunteerUserId,
            U.FullName AS VolunteerName,
            U.Email AS VolunteerEmail,
            U.PhoneNumber AS VolunteerPhone,
            V.RequestId,
            C.RequestTitle,
            V.AssignedDate,
            V.Status
        FROM VolunteerAssignments V
        INNER JOIN Users U
            ON V.VolunteerUserId = U.UserId
        LEFT JOIN CommunityRequests C
            ON V.RequestId = C.RequestId
        WHERE V.NGOUserId = @NGOUserId
        ORDER BY V.AssignedDate DESC";

            var volunteers =
                await _connection.QueryAsync<NGOVolunteerResponse>(
                    query,
                    new { NGOUserId = ngoUserId }
                );

            return volunteers.ToList();
        }


        public async Task<bool> UpdateVolunteerStatusAsync(
            int ngoUserId,
            UpdateVolunteerStatusRequest request)
        {
            string query = @"
        UPDATE VolunteerAssignments
        SET Status = @Status
        WHERE AssignmentId = @AssignmentId
        AND NGOUserId = @NGOUserId";

            int rowsAffected = await _connection.ExecuteAsync(
                query,
                new
                {
                    Status = request.Status,
                    AssignmentId = request.AssignmentId,
                    NGOUserId = ngoUserId
                }
            );

            return rowsAffected > 0;
        }
        // CREATE NGO PROGRAMME
        public async Task<int> CreateProgrammeAsync(
            int ngoUserId,
            CreateProgrammeRequest request)
        {
            string query = @"
        INSERT INTO NGOProgrammes
        (
            NGOUserId,
            ProgrammeName,
            Description,
            Location,
            StartDate,
            EndDate
        )
        OUTPUT INSERTED.ProgrammeId
        VALUES
        (
            @NGOUserId,
            @ProgrammeName,
            @Description,
            @Location,
            @StartDate,
            @EndDate
        )";

            return await _connection.ExecuteScalarAsync<int>(
                query,
                new
                {
                    NGOUserId = ngoUserId,
                    request.ProgrammeName,
                    request.Description,
                    request.Location,
                    request.StartDate,
                    request.EndDate
                }
            );
        }

        // GET NGO PROGRAMMES
        public async Task<List<ProgrammeResponse>> GetNGOProgrammesAsync(
            int ngoUserId)
        {
            string query = @"
        SELECT
            P.ProgrammeId,
            P.NGOUserId,
            U.FullName AS NGOName,
            P.ProgrammeName,
            P.Description,
            P.Location,
            P.StartDate,
            P.EndDate,
            P.Status,
            P.CreatedAt
        FROM NGOProgrammes P
        INNER JOIN Users U
            ON P.NGOUserId = U.UserId
        WHERE P.NGOUserId = @NGOUserId
        ORDER BY P.CreatedAt DESC";

            var programmes =
                await _connection.QueryAsync<ProgrammeResponse>(
                    query,
                    new { NGOUserId = ngoUserId }
                );

            return programmes.ToList();
        }

        // GET AVAILABLE PROGRAMMES FOR STUDENTS
        public async Task<List<StudentProgrammeResponse>> GetAvailableProgrammesAsync()
        {
            string query = @"
        SELECT
            P.ProgrammeId,
            P.NGOUserId,
            U.FullName AS NGOName,
            P.ProgrammeName,
            P.Description,
            P.Location,
            P.StartDate,
            P.EndDate,
            P.Status
        FROM NGOProgrammes P
        INNER JOIN Users U
            ON P.NGOUserId = U.UserId
        WHERE P.Status = 'Upcoming'
        ORDER BY P.StartDate ASC";

            var programmes =
                await _connection.QueryAsync<StudentProgrammeResponse>(query);

            return programmes.ToList();
        }
        // APPLY FOR NGO PROGRAMME
        public async Task<int> ApplyForProgrammeAsync(
            int studentUserId,
            ApplyProgrammeRequest request)
        {
            string query = @"
        INSERT INTO StudentProgrammeApplications
        (
            StudentUserId,
            ProgrammeId
        )
        OUTPUT INSERTED.ApplicationId
        SELECT
            @StudentUserId,
            @ProgrammeId
        WHERE
            EXISTS
            (
                SELECT 1
                FROM Users
                WHERE UserId = @StudentUserId
                AND RoleId = (
                    SELECT RoleId FROM Roles
                    WHERE RoleName = 'Student'
                )
            )
            AND EXISTS
            (
                SELECT 1
                FROM NGOProgrammes
                WHERE ProgrammeId = @ProgrammeId
                AND Status = 'Upcoming'
            )
            AND NOT EXISTS
            (
                SELECT 1
                FROM StudentProgrammeApplications
                WHERE StudentUserId = @StudentUserId
                AND ProgrammeId = @ProgrammeId
            )";

            var applicationId =
                await _connection.ExecuteScalarAsync<int?>(
                    query,
                    new
                    {
                        StudentUserId = studentUserId,
                        request.ProgrammeId
                    }
                );

            return applicationId ?? 0;
        }

        // GET STUDENT APPLICATIONS
        public async Task<List<ProgrammeApplicationResponse>>
            GetStudentApplicationsAsync(int studentUserId)
        {
            string query = @"
        SELECT
            A.ApplicationId,
            A.StudentUserId,
            S.FullName AS StudentName,
            A.ProgrammeId,
            P.ProgrammeName,
            P.NGOUserId,
            N.FullName AS NGOName,
            A.AppliedDate,
            A.Status
        FROM StudentProgrammeApplications A
        INNER JOIN Users S
            ON A.StudentUserId = S.UserId
        INNER JOIN NGOProgrammes P
            ON A.ProgrammeId = P.ProgrammeId
        INNER JOIN Users N
            ON P.NGOUserId = N.UserId
        WHERE A.StudentUserId = @StudentUserId
        ORDER BY A.AppliedDate DESC";

            var applications =
                await _connection.QueryAsync<ProgrammeApplicationResponse>(
                    query,
                    new { StudentUserId = studentUserId }
                );

            return applications.ToList();
        }

        // GET APPLICATIONS FOR NGO PROGRAMMES
        public async Task<List<NGOApplicationResponse>> GetNGOApplicationsAsync(
            int ngoUserId)
        {
            string query = @"
        SELECT
            A.ApplicationId,
            A.StudentUserId,
            S.FullName AS StudentName,
            S.Email AS StudentEmail,
            S.PhoneNumber AS StudentPhone,
            A.ProgrammeId,
            P.ProgrammeName,
            A.AppliedDate,
            A.Status
        FROM StudentProgrammeApplications A
        INNER JOIN Users S
            ON A.StudentUserId = S.UserId
        INNER JOIN NGOProgrammes P
            ON A.ProgrammeId = P.ProgrammeId
        WHERE P.NGOUserId = @NGOUserId
        ORDER BY A.AppliedDate DESC";

            var applications =
                await _connection.QueryAsync<NGOApplicationResponse>(
                    query,
                    new { NGOUserId = ngoUserId }
                );

            return applications.ToList();
        }

        // UPDATE PROGRAMME APPLICATION STATUS
        public async Task<bool> UpdateProgrammeApplicationStatusAsync(
            int ngoUserId,
            int applicationId,
            string status)
        {
            string query = @"
        UPDATE StudentProgrammeApplications
        SET Status = @Status
        WHERE ApplicationId = @ApplicationId
        AND ProgrammeId IN
        (
            SELECT ProgrammeId
            FROM NGOProgrammes
            WHERE NGOUserId = @NGOUserId
        )";

            int rowsAffected = await _connection.ExecuteAsync(
                query,
                new
                {
                    Status = status,
                    ApplicationId = applicationId,
                    NGOUserId = ngoUserId
                }
            );

            return rowsAffected > 0;
        }


        // CREATE STUDENT ACTIVITY
        public async Task<int> CreateActivityAsync(
            int studentUserId,
            CreateActivityRequest request)
        {
            string query = @"
        INSERT INTO StudentActivities
        (
            StudentUserId,
            ProgrammeId,
            ActivityName,
            Description,
            ActivityDate
        )
        OUTPUT INSERTED.ActivityId
        VALUES
        (
            @StudentUserId,
            @ProgrammeId,
            @ActivityName,
            @Description,
            @ActivityDate
        )";

            return await _connection.ExecuteScalarAsync<int>(
                query,
                new
                {
                    StudentUserId = studentUserId,
                    request.ProgrammeId,
                    request.ActivityName,
                    request.Description,
                    request.ActivityDate
                }
            );
        }

        // GET STUDENT ACTIVITIES
        public async Task<List<ActivityResponse>> GetStudentActivitiesAsync(
            int studentUserId)
        {
            string query = @"
        SELECT
            ActivityId,
            StudentUserId,
            ProgrammeId,
            ActivityName,
            Description,
            ActivityDate,
            Status,
            CreatedAt
        FROM StudentActivities
        WHERE StudentUserId = @StudentUserId
        ORDER BY CreatedAt DESC";

            var activities =
                await _connection.QueryAsync<ActivityResponse>(
                    query,
                    new { StudentUserId = studentUserId }
                );

            return activities.ToList();
        }

        // CREATE STUDENT CERTIFICATE
        public async Task<int> CreateCertificateAsync(
            int studentUserId,
            CreateCertificateRequest request)
        {
            string query = @"
        INSERT INTO StudentCertificates
        (
            StudentUserId,
            ActivityId,
            CertificateName,
            CertificateNumber
        )
        OUTPUT INSERTED.CertificateId
        VALUES
        (
            @StudentUserId,
            @ActivityId,
            @CertificateName,
            @CertificateNumber
        )";

            return await _connection.ExecuteScalarAsync<int>(
                query,
                new
                {
                    StudentUserId = studentUserId,
                    request.ActivityId,
                    request.CertificateName,
                    request.CertificateNumber
                }
            );
        }

        // GET STUDENT CERTIFICATES
        public async Task<List<CertificateResponse>> GetStudentCertificatesAsync(
            int studentUserId)
        {
            string query = @"
        SELECT
            CertificateId,
            StudentUserId,
            ActivityId,
            CertificateName,
            IssuedDate,
            CertificateNumber
        FROM StudentCertificates
        WHERE StudentUserId = @StudentUserId
        ORDER BY IssuedDate DESC";

            var certificates =
                await _connection.QueryAsync<CertificateResponse>(
                    query,
                    new { StudentUserId = studentUserId }
                );

            return certificates.ToList();
        }

        // CREATE NGO IMPACT RECORD
        public async Task<int> CreateImpactRecordAsync(
            int ngoUserId,
            CreateImpactRequest request)
        {
            string query = @"
        INSERT INTO NGOImpactRecords
        (
            NGOUserId,
            ImpactTitle,
            Description,
            ImpactCategory,
            BeneficiariesCount,
            ImpactDate
        )
        OUTPUT INSERTED.ImpactId
        VALUES
        (
            @NGOUserId,
            @ImpactTitle,
            @Description,
            @ImpactCategory,
            @BeneficiariesCount,
            @ImpactDate
        )";

            return await _connection.ExecuteScalarAsync<int>(
                query,
                new
                {
                    NGOUserId = ngoUserId,
                    request.ImpactTitle,
                    request.Description,
                    request.ImpactCategory,
                    request.BeneficiariesCount,
                    request.ImpactDate
                }
            );
        }

        // GET NGO IMPACT RECORDS
        public async Task<List<ImpactResponse>> GetNGOImpactRecordsAsync(
            int ngoUserId)
        {
            string query = @"
        SELECT
            ImpactId,
            NGOUserId,
            ImpactTitle,
            Description,
            ImpactCategory,
            BeneficiariesCount,
            ImpactDate,
            CreatedAt
        FROM NGOImpactRecords
        WHERE NGOUserId = @NGOUserId
        ORDER BY CreatedAt DESC";

            var records =
                await _connection.QueryAsync<ImpactResponse>(
                    query,
                    new { NGOUserId = ngoUserId }
                );

            return records.ToList();
        }

    }
}
