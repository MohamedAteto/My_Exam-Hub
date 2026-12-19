using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizesApi.DTOs;
using QuizesApi.Helpers;
using QuizesApi.Models;
using QuizesApi.Repositories.Interfaces;

namespace QuizesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardRepo _dashboardRepo;
    private readonly ElsewedySchoolSysDbDevContext _context;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(IDashboardRepo dashboardRepo, ElsewedySchoolSysDbDevContext context, ILogger<DashboardController> logger)
    {
        _dashboardRepo = dashboardRepo;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// الـ Endpoint
    ///  ده بيجيب البيانات الأساسية اللي الـ 
    /// Dashboard محتاجها عشان يعرض الفلاتر والاختيارات.
    /// بيجيب الصفوف الدراسية (Grades)، والفصول (Classes)، والمواد (Subjects)، والامتحانات (Exams).
    /// كمان بيحوّل الـ Class IDs المرتبطة بكل امتحان من String فيها IDs مفصولة بفواصل إلى List من IDs.
    /// في النهاية بيرجع كل البيانات في Response واحد عشان الـ Frontend يستخدمها في الفلاتر.
    /// </summary>

    [HttpGet("lookup-data")]
    [Authorize]
    public async Task<ActionResult> GetLookupData()
    {
        var grades = await _context.Grades
            .Select(g => new { id = g.Id, gradeName = g.GradeName })
            .ToListAsync();
        
        var classes = await _context.TblClasses
            .Select(c => new { id = c.Id, className = c.ClassName, gradeId = c.GradeId })
            .ToListAsync();
        
        if (classes.Any()) {
            var s = classes[0];
            _logger.LogDebug("[Lookup] Sample Class: ID={Id}, Name={Name}, GradeId={GradeId}", s.id, s.className, s.gradeId);
        } else {
            _logger.LogDebug("[Lookup] No classes found in Tbl_Class");
        }

        var exams = await _context.ExamDetails.ToListAsync();

        var classMap = classes
            .Where(c => !string.IsNullOrEmpty(c.className))
            .GroupBy(c => c.className)
            .ToDictionary(g => g.Key, g => g.First().id);

        var gradeMap = grades
            .Where(g => !string.IsNullOrEmpty(g.gradeName))
            .GroupBy(g => g.gradeName)
            .ToDictionary(g => g.Key, g => g.First().id);

        var mappedExams = exams.Select(e => {
            return new {
                e.ExamId,
                e.Title,
                GradeId = e.GradeId,
                ClassId = e.ClassId,
                Classes = !string.IsNullOrEmpty(e.ClassId) 
                    ? e.ClassId.Split(',', StringSplitOptions.RemoveEmptyEntries)
                               .Select(s => long.TryParse(s, out long id) ? id : 0)
                               .Where(id => id > 0)
                               .ToList()
                    : new List<long>()
            };
        });

        _logger.LogDebug("[Lookup] Exams mapped: {Count}", mappedExams.Count());

        var subjects = await _context.Statuses
            .Where(s => s.BusinessEntity == "Exams")
            .Select(s => new { id = s.Id, statusName = s.StatusName })
            .ToListAsync();

        return Ok(new { grades, classes, subjects, exams = mappedExams });
    }

    /// <summary>
    /// Get dashboard data for a specific student
    /// </summary>
    /// <param name="id">Student account ID</param>
    /// <returns>Student dashboard with exam statistics and leaderboard</returns>
    /// <summary>
    /// الـ Endpoint ده بيجيب الـ Dashboard الخاص بطالب معين باستخدام الـ Account ID بتاعه.
    /// بيعرض إحصائيات أداء الطالب ونتائج الامتحانات، مع إمكانية فلترة البيانات حسب الصف والفصل والامتحان والمادة والتاريخ.
    /// الأول بيتأكد إن نطاق التواريخ صحيح، وبعد كده بيجمع الفلاتر في LeaderboardFilterDto.
    /// كمان بيتحقق من هوية المستخدم وصلاحياته؛ الطالب يقدر يشوف الـ Dashboard الخاص بيه بس، لكن الـ Staff يقدر يشوف Dashboard أي طالب.
    /// في النهاية بيطلب البيانات من الـ Repository ويرجعها، ولو الطالب مش موجود بيرجع NotFound (404).
    /// </summary>
    [HttpGet("student/{id}")]
    [Authorize] // Requires authentication
    public async Task<ActionResult<StudentDashboardDto>> GetStudentDashboard(
        long id,
        [FromQuery] long? gradeId = null,
        [FromQuery] long? classId = null,
        [FromQuery] long? examId = null,
        [FromQuery] long? subjectId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            // Validate date range
            if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
            {
                return BadRequest(new { message = "Start date must be before or equal to end date" });
            }

            var filters = new LeaderboardFilterDto
            {
                GradeId = gradeId,
                ClassId = classId,
                ExamId = examId,
                SubjectId = subjectId,
                StartDate = startDate,
                EndDate = endDate
            };
            // Verify the requesting user is the student or an authorised staff member
            var (requesterId, roles) = ClaimsHelper.GetRequesterInfo(User);
            var isAdmin = ClaimsHelper.IsStaff(roles); // Teachers and above may view any student's dashboard
            var isSelf = requesterId == id;

            // Ownership check: a Student may only view their own dashboard.
            // Teachers, Admins, Board, and Superadmins may view any student's dashboard.
            if (!isAdmin && !isSelf)
            {
                return Forbid();
            }

            var dashboard = await _dashboardRepo.GetStudentDashboardAsync(id, filters);
            
            if (dashboard == null)
                return NotFound(new { message = "Student not found" });

            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving student dashboard", error = ex.Message });
        }
    }

    /// <summary>
    /// Get dashboard data for a specific teacher
    /// </summary>
    /// <param name="id">Teacher account ID</param>
    /// <returns>Teacher dashboard with exam statistics and student performance</returns>
    /// /// <summary>
    /// الـ Endpoint ده بيجيب الـ Dashboard الخاص بمدرس معين باستخدام الـ Account ID بتاعه.
    /// بيعرض إحصائيات المدرس وأداء الطلاب، مع إمكانية فلترة البيانات حسب الصف والفصل والامتحان والمادة والتاريخ.
    /// بيتم التحقق من صحة نطاق التواريخ، وبعد كده تجهيز الفلاتر وإرسالها للـ Repository.
    /// كمان بيتحقق من صلاحيات المستخدم؛ المدرس يقدر يشوف الـ Dashboard الخاص بيه بس، بينما الـ Admin والـ Board والـ Superadmin يقدروا يشوفوا Dashboard أي مدرس حسب صلاحياتهم.
    /// لو المدرس مش موجود بيرجع NotFound (404)، ولو المستخدم معندوش صلاحية بيرجع Forbidden (403).
    /// </summary>
    [HttpGet("teacher/{id}")]
    [Authorize] // Requires authentication
    public async Task<ActionResult<TeacherDashboardDto>> GetTeacherDashboard(
        long id,
        [FromQuery] long? gradeId = null,
        [FromQuery] long? classId = null,
        [FromQuery] long? examId = null,
        [FromQuery] long? subjectId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            // Validate date range
            if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
            {
                return BadRequest(new { message = "Start date must be before or equal to end date" });
            }

            var filters = new LeaderboardFilterDto
            {
                GradeId = gradeId,
                ClassId = classId,
                ExamId = examId,
                SubjectId = subjectId,
                StartDate = startDate,
                EndDate = endDate
            };
            _logger.LogDebug("[Teacher Dashboard] id={Id}, Grade={Grade}, Class={Class}, Subject={Subject}", id, gradeId, classId, subjectId);
            // Verify the requesting user is the teacher or an authorised admin
            var (requesterId, roles) = ClaimsHelper.GetRequesterInfo(User);
            // Admins, Board, and Superadmins may view any teacher's dashboard
            var isAdmin = ClaimsHelper.IsAdmin(roles);
            var isSelf = requesterId == id;

            // Ownership check: a Teacher may only view their own dashboard.
            // Admins, Board, and Superadmins may view any teacher's dashboard.
            if (!isAdmin && !isSelf)
            {
                return Forbid();
            }

            var dashboard = await _dashboardRepo.GetTeacherDashboardAsync(id, filters);
            
            if (dashboard == null)
                return NotFound(new { message = "Teacher not found" });

            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving teacher dashboard", error = ex.Message });
        }
    }

    /// <summary>
    /// Get global dashboard data for superadmin
    /// </summary>
    /// <returns>Superadmin dashboard with global statistics</returns>
     /// <summary>
    /// الـ Endpoint ده مسؤول عن جلب الإحصائيات العامة للسيستم وعرضها في Dashboard الإدارة.
    /// متاح للـ Superadmin والـ Admin والـ Board بس.
    /// بيسمح للإدارة بفلترة البيانات حسب الصف والفصل والامتحان والمادة ونطاق التاريخ.
    /// بعد التحقق من صحة التواريخ، بيبعت الفلاتر للـ Repository عشان يجهز الإحصائيات العامة ويرجعها.
    /// </summary>
    [HttpGet("superadmin")]
    [Authorize(Roles = "Superadmin,Admin,Board")] // Only superadmin/admin/board can access
    public async Task<ActionResult<SuperadminDashboardDto>> GetSuperadminDashboard(
        [FromQuery] long? gradeId = null,
        [FromQuery] long? classId = null,
        [FromQuery] long? examId = null,
        [FromQuery] long? subjectId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            // Validate date range
            if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
            {
                return BadRequest(new { message = "Start date must be before or equal to end date" });
            }

            var filters = new LeaderboardFilterDto
            {
                GradeId = gradeId,
                ClassId = classId,
                ExamId = examId,
                SubjectId = subjectId,
                StartDate = startDate,
                EndDate = endDate
            };

            var dashboard = await _dashboardRepo.GetSuperadminDashboardAsync(filters);
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving superadmin dashboard", error = ex.Message });
        }
    }

    /// <summary>
    /// Get leaderboard for a specific exam with optional filters
    /// </summary>
    /// <param name="examId">Exam ID</param>
    /// <param name="gradeId">Optional: Filter by grade</param>
    /// <param name="classId">Optional: Filter by class</param>
    /// <param name="startDate">Optional: Filter by start date</param>
    /// <param name="endDate">Optional: Filter by end date</param>
    /// <returns>Leaderboard with top students and highlighted performers</returns>
    /// <summary>
    /// الـ Endpoint ده بيجيب ترتيب الطلاب في امتحان معين بناءً على النتائج والدرجات.
    /// بيستقبل Exam ID من الـ URL، مع إمكانية فلترة النتائج حسب الصف والفصل والتاريخ.
    /// كمان بيسمح بتحديد طريقة تجميع البيانات عن طريق GroupBy، والاختيار الافتراضي هو Student.
    /// بعد تجهيز الفلاتر، بيبعت البيانات للـ Repository عشان يحسب ويرجع الـ Leaderboard.
    /// لو الامتحان مش موجود بيرجع NotFound (404).
    /// </summary>
    [HttpGet("leaderboard/{examId}")]
    [Authorize] // Requires authentication
    public async Task<ActionResult<LeaderboardDto>> GetLeaderboard(
        long examId,
        [FromQuery] long? gradeId = null,
        [FromQuery] long? classId = null,
        [FromQuery] long? examIdParam = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] string groupBy = "Student")
    {
        try
        {
            // Validate date range
            if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
            {
                return BadRequest(new { message = "Start date must be before or equal to end date" });
            }

            var filters = new LeaderboardFilterDto
            {
                GradeId = gradeId,
                ClassId = classId,
                ExamId = examIdParam ?? examId,
                StartDate = startDate,
                EndDate = endDate,
                GroupBy = groupBy
            };

            var leaderboard = await _dashboardRepo.GetLeaderboardAsync(examId, filters);
            
            if (leaderboard == null)
                return NotFound(new { message = "Exam not found" });

            return Ok(leaderboard);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving leaderboard", error = ex.Message });
        }
    }

    /// <summary>
    /// Get combined leaderboard for a specific grade (aggregated scores from all exams)
    /// </summary>
    /// <param name="gradeId">Optional: Filter by grade</param>
    /// <returns>Combined leaderboard</returns>
    /// <summary>
    /// الـ Endpoint ده بيجيب الـ Combined Leaderboard، يعني ترتيب الطلاب بناءً على نتائج مجموعة من الامتحانات بدل امتحان واحد بس.
    /// بيسمح بفلترة النتائج حسب الصف والفصل والامتحان والمادة ونطاق التاريخ.
    /// كمان بيسمح بتحديد طريقة تجميع البيانات عن طريق GroupBy، والافتراضي هو Student.
    /// بيبعت الفلاتر للـ Repository عشان يحسب الترتيب المجمع ويرجع النتائج.
    /// </summary>
    [HttpGet("leaderboard/combined")]
    [Authorize]
    public async Task<ActionResult<LeaderboardDto>> GetCombinedLeaderboard(
        [FromQuery] long? gradeId = null,
        [FromQuery] long? classId = null,
        [FromQuery] long? examId = null,
        [FromQuery] long? subjectId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] string groupBy = "Student")
    {
        try
        {
            // Validate date range
            if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
            {
                return BadRequest(new { message = "Start date must be before or equal to end date" });
            }

            var filters = new LeaderboardFilterDto
            {
                GradeId = gradeId,
                ClassId = classId,
                ExamId = examId,
                SubjectId = subjectId,
                StartDate = startDate,
                EndDate = endDate,
                GroupBy = groupBy
            };
            var leaderboard = await _dashboardRepo.GetCombinedLeaderboardAsync(filters);
            return Ok(leaderboard);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving combined leaderboard", error = ex.Message });
        }
    }

    /// <summary>
    /// Get statistics for a specific exam
    /// </summary>
    /// <param name="examId">Exam ID</param>
    /// <returns>Exam statistics including pass/fail rates</returns>
    /// <summary>
    /// الـ Endpoint ده بيجيب الإحصائيات الخاصة بامتحان معين باستخدام الـ Exam ID.
    /// الإحصائيات بتشمل نسب النجاح والرسوب وغيرها من البيانات اللي بيحسبها الـ Repository.
    /// لو الامتحان مش موجود بيرجع NotFound (404)، ولو العملية تمت بنجاح بيرجع بيانات الإحصائيات.
    /// </summary>
    [HttpGet("exam/{examId}/stats")]
    [Authorize] // Requires authentication
    public async Task<ActionResult<ExamStatsDto>> GetExamStats(long examId)
    {
        try
        {
            var stats = await _dashboardRepo.GetExamStatsAsync(examId);
            
            if (stats == null)
                return NotFound(new { message = "Exam not found" });

            return Ok(stats);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving exam statistics", error = ex.Message });
        }
    }

    /// <summary>
    /// الـ Endpoint ده بيجيب قائمة بحسابات المدرسين الموجودة في السيستم.
    /// متاح للـ Superadmin والـ Admin والـ Board بس.
    /// بيطلب بيانات المدرسين من الـ Repository ويرجعها للـ Frontend عشان يستخدمها في عرض وإدارة بيانات المدرسين.
    /// </summary>
    [HttpGet("teachers")]
    [Authorize(Roles = "Superadmin,Admin,Board")]
    public async Task<ActionResult<List<TeacherAccountDto>>> GetTeachers()
    {
        try
        {
            var teachers = await _dashboardRepo.GetTeachersAsync();
            return Ok(teachers);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving teachers", error = ex.Message });
        }
    }

    /// <summary>
    /// الـ Endpoint ده بيجيب قائمة الطلاب وبيانات الأداء الخاصة بيهم من السيستم.
    /// متاح للـ Teachers والـ Admin والـ Board والـ Superadmin بس.
    /// بيطلب البيانات من الـ Repository ويرجعها للـ Frontend عشان يستخدمها في عرض ومتابعة أداء الطلاب.
    /// </summary>
    [HttpGet("students")]
    [Authorize(Roles = "Teacher,Admin,Board,Superadmin")]
    public async Task<ActionResult<List<StudentPerformanceDto>>> GetStudents()
    {
        try
        {
            var students = await _dashboardRepo.GetStudentsAsync();
            return Ok(students);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving students", error = ex.Message });
        }
    }
    
}
