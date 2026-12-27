using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizesApi.DTOs;
using QuizesApi.Helpers;
using QuizesApi.Models;
using QuizesApi.Repositories.Interfaces;
using System.Security.Claims;

namespace QuizesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // All endpoints require authentication as a baseline
    public class ExamDetailController : ControllerBase
    {
        private readonly IExamRepo _repo;
        private readonly ElsewedySchoolSysDbDevContext _context;
        private readonly ILogger<ExamDetailController> _logger;

        public ExamDetailController(IExamRepo repo, ElsewedySchoolSysDbDevContext context, ILogger<ExamDetailController> logger)
        {
            _repo = repo;
            _context = context;
            _logger = logger;
        }

        // ---------------------------------------------------------------------------
        // Internal helpers — delegate to ClaimsHelper to avoid duplication
        // ---------------------------------------------------------------------------

        private (long AccountId, List<string> Roles) GetRequesterInfo() =>
            ClaimsHelper.GetRequesterInfo(User);

        private static bool IsStaff(List<string> roles) =>
            ClaimsHelper.IsStaff(roles);

        // ---------------------------------------------------------------------------
        // GET /api/examdetail
        // Accessible by all authenticated users.
        // Students see only exams assigned to their class.
        // Staff (Teacher/Admin/Board/Superadmin) see all exams.
        // ---------------------------------------------------------------------------
        /// <summary>
        /// الـ Endpoint ده بيجيب كل الامتحانات الموجودة في السيستم.
        /// لو المستخدم Teacher أو Admin أو أي Role من الـ Staff، بيقدر يشوف كل الامتحانات.
        /// لكن لو المستخدم Student، بيتم تحديد الامتحانات اللي يقدر يشوفها بناءً على الـ Class ID بتاعه.
        /// وفي حالة إن الطالب عنده Class ID، بيتم مقارنته بالـ Class IDs المرتبطة بكل امتحان.
        /// في النهاية، بيانات الامتحان بتتبعت باستخدام DTO مناسب، بحيث الإجابات الصحيحة متظهرش للطلاب.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExamReadDto>>> GetAll()
        {
            var (accountId, roles) = GetRequesterInfo();

            var exams = await _repo.GetAllAsync();

            // Apply student-specific class filter
            if (accountId > 0 && !IsStaff(roles))
            {
                var studentExtension = await _context.StudentExtensions
                    .FirstOrDefaultAsync(se => se.AccountId == accountId);

                if (studentExtension == null)
                {
                    // Student has no extension record — show all exams without class filtering.
                    // This is a safe fallback: the exam-start endpoint will enforce class checks
                    // independently. Showing exams in the listing does not grant access to them.
                }
                else if (!studentExtension.ClassId.HasValue)
                {
                    // Student has an extension record but no class assigned — show no exams
                    exams = Enumerable.Empty<ExamDetail>();
                }
                else
                {
                    var filterClassId = studentExtension.ClassId.Value.ToString();
                    exams = exams.Where(e =>
                        !string.IsNullOrEmpty(e.ClassId) &&
                        e.ClassId.Split(',', StringSplitOptions.RemoveEmptyEntries).Contains(filterClassId));
                }
            }

            return Ok(exams.Select(e => IsStaff(roles) ? MapToDto(e) : MapToDtoForStudent(e)));
        }

        // ---------------------------------------------------------------------------
        // GET /api/examdetail/{id}
        // Accessible by all authenticated users.
        // Students are blocked if the exam is not assigned to their class.
        // ---------------------------------------------------------------------------
        /// <summary>
        /// الـ Endpoint ده بيجيب تفاصيل امتحان معين باستخدام الـ Exam ID.
        /// الأول بيتأكد إن الامتحان موجود، ولو مش موجود بيرجع NotFound (404).
        /// لو المستخدم Student، بيتم التحقق إن الامتحان متعيّن للـ Class بتاعه.
        /// لو الطالب مش مسموح له يدخل على الامتحان، بيرجع Forbidden (403).
        /// أما الـ Staff فبيقدر يشوف تفاصيل الامتحان حسب صلاحياته.
        /// وبيتم استخدام DTO مختلف للطلاب عشان الـ CorrectAnswer متظهرش في الـ Response.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ExamReadDto>> GetById(long id)
        {
            var exam = await _repo.GetByIdAsync(id);
            if (exam == null) return NotFound();

            var (accountId, roles) = GetRequesterInfo();

            // Student class-assignment check
            if (accountId > 0 && !IsStaff(roles))
            {
                var studentExtension = await _context.StudentExtensions
                    .FirstOrDefaultAsync(se => se.AccountId == accountId);

                if (studentExtension != null && studentExtension.ClassId.HasValue)
                {
                    var studentClassId = studentExtension.ClassId.Value.ToString();
                    bool hasAccess = string.IsNullOrEmpty(exam.ClassId) ||
                                     exam.ClassId.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                 .Contains(studentClassId);

                    if (!hasAccess)
                        return StatusCode(403, new { message = "You do not have access to this exam. It is not assigned to your class." });
                }
            }

            return Ok(IsStaff(roles) ? MapToDto(exam) : MapToDtoForStudent(exam));
        }

        // ---------------------------------------------------------------------------
        // POST /api/examdetail
        // Only Teachers and Admin-level roles may create exams.
        // ---------------------------------------------------------------------------
        /// <summary>
        /// الـ Endpoint ده مسؤول عن إنشاء امتحان جديد في السيستم.
        /// متاح للـ Teachers والـ Admin والـ Board والـ Superadmin بس.
        /// بيحدد حساب الشخص اللي أنشأ الامتحان، ويتأكد إن الحساب موجود في قاعدة البيانات.
        /// بعد كده بيجمع الـ Class IDs اللي الامتحان هيتعيّن ليها، سواء Class واحد أو أكتر.
        /// بيجهّز بيانات الامتحان زي العنوان والمادة والوصف والصف الدراسي وموعد البداية والنهاية.
        /// بعد كده بيبعت بيانات الامتحان مع الـ Question IDs والـ Class IDs للـ Repository عشان يتم الحفظ.
        /// وفي النهاية بيرجع بيانات الامتحان بعد إنشائه بنجاح باستخدام CreatedAtAction.
        /// ولو حصل أي Error أثناء العملية، بيتم تسجيله في الـ Logs وإرجاع Internal Server Error (500).
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Teacher,Admin,Board,Superadmin")]
        public async Task<ActionResult<ExamReadDto>> Create(ExamCreateDto dto)
        {
            _logger.LogInformation("[Create Exam] Title={Title}, GradeId={GradeId}, ClassIds={ClassIdsCount}",
                dto.Title, dto.GradeId, dto.ClassIds?.Count);
            try
            {
                var (accountId, _) = GetRequesterInfo();

                // For staff-created exams the creator is always the authenticated user.
                // We only fall back to the DTO value as a last resort for compatibility
                // with older clients, and only if it points to a real account.
                if (accountId <= 0 && dto.CreatedBy_AccID > 0)
                    accountId = dto.CreatedBy_AccID;

                if (accountId <= 0 && dto.CreatedBy.HasValue)
                    accountId = dto.CreatedBy.Value;

                if (accountId <= 0)
                    return BadRequest(new { message = "Unable to determine account ID. Please log in again." });

                var accountExists = await _context.Accounts.AnyAsync(a => a.Id == accountId);
                if (!accountExists)
                    return BadRequest(new { message = $"Account with ID {accountId} does not exist." });

                // ---- Validation: title is required and must be unique ----
                if (string.IsNullOrWhiteSpace(dto.Title))
                    return BadRequest(new { message = "Exam title is required." });

                var normalizedTitle = dto.Title.Trim();
                bool titleExists = await _context.ExamDetails
                    .AnyAsync(e => e.Title != null && e.Title.Trim().ToLower() == normalizedTitle.ToLower());
                if (titleExists)
                    return Conflict(new { message = $"An exam with the title \"{normalizedTitle}\" already exists. Exam titles must be unique." });

                // ---- Validation: dates must be provided and ordered ----
                if (dto.StartDate == default || dto.EndDate == default)
                    return BadRequest(new { message = "Exam start and end dates are required." });
                if (dto.EndDate <= dto.StartDate)
                    return BadRequest(new { message = "Exam end date must be later than the start date." });
                // fatma: Validate optional DurationMinutes
                if (dto.DurationMinutes.HasValue && dto.DurationMinutes.Value <= 0)
                    return BadRequest(new { message = "Exam duration must be greater than 0 minutes." });

                // Resolve class IDs
                var classIdsToProcess = new List<long>();
                if (dto.ClassIds != null && dto.ClassIds.Count > 0)
                {
                    foreach (var classIdValue in dto.ClassIds)
                    {
                        if (classIdValue is long longId)
                            classIdsToProcess.Add(longId);
                        else if (classIdValue is int intId)
                            classIdsToProcess.Add(intId);
                        else if (long.TryParse(classIdValue?.ToString(), out long parsedId))
                            classIdsToProcess.Add(parsedId);
                    }
                }
                else if (dto.ClassId.HasValue)
                {
                    classIdsToProcess.Add(dto.ClassId.Value);
                }

                if (classIdsToProcess.Count == 0)
                    return BadRequest(new { message = "At least one class must be selected." });

                // ---- Validation: class IDs must exist and be de-duplicated ----
                var distinctClassIds = classIdsToProcess.Distinct().ToList();
                var existingClassIds = await _context.TblClasses
                    .Where(c => distinctClassIds.Contains(c.Id))
                    .Select(c => c.Id)
                    .ToListAsync();
                var invalidClassIds = distinctClassIds.Except(existingClassIds).ToList();
                if (invalidClassIds.Any())
                    return BadRequest(new { message = $"The following class IDs do not exist: {string.Join(", ", invalidClassIds)}" });

                // ---- Validation: question IDs must exist and be de-duplicated ----
                var distinctQuestionIds = (dto.QuestionIds ?? new List<long>()).Where(id => id > 0).Distinct().ToList();
                if (distinctQuestionIds.Any())
                {
                    var existingQuestionIds = await _context.QuestionBanks
                        .Where(q => distinctQuestionIds.Contains(q.QuestionId))
                        .Select(q => q.QuestionId)
                        .ToListAsync();
                    var invalidQuestionIds = distinctQuestionIds.Except(existingQuestionIds).ToList();
                    if (invalidQuestionIds.Any())
                        return BadRequest(new { message = $"The following question IDs do not exist: {string.Join(", ", invalidQuestionIds)}" });
                }

                _logger.LogInformation("[Create Exam] Creating exam for classes: {ClassIds}", string.Join(", ", distinctClassIds));

                var newExam = new ExamDetail
                {
                    Title = dto.Title,
                    ExamSubject = dto.ExamSubject,
                    // fatma (old): ExamDescription = dto.ExamDescription,
                    // fatma: Encode DurationMinutes into ExamDescription without modifying DB schema
                    ExamDescription = ExamDurationHelper.EncodeDescriptionWithDuration(dto.ExamDescription, dto.DurationMinutes),
                    GradeId = dto.GradeId,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    CreatedBy_AccId = accountId,
                    SubjectId = dto.SubjectId
                };

                await _repo.AddAsync(newExam, distinctQuestionIds, distinctClassIds);

                var savedExam = await _repo.GetByIdAsync(newExam.ExamId);
                if (savedExam == null) return NotFound();

                return CreatedAtAction(nameof(GetById), new { id = savedExam.ExamId }, MapToDto(savedExam));
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? "No inner details";
                _logger.LogError(ex, "[Create Exam] Failed. Message={Message} | Inner={Inner}", ex.Message, innerMessage);
                return StatusCode(500, new { message = $"Error creating exam: {ex.Message}" });
            }
        }

        // ---------------------------------------------------------------------------
        // PUT /api/examdetail/{id}
        // Only Teachers and Admin-level roles may update exams.
        // ---------------------------------------------------------------------------
        /// <summary>
        /// الـ Endpoint ده مسؤول عن تعديل بيانات امتحان موجود باستخدام الـ Exam ID.
        /// متاح للـ Teachers والـ Admin والـ Board والـ Superadmin بس.
        /// الأول بيجيب الامتحان من قاعدة البيانات، ولو مش موجود بيرجع NotFound (404).
        /// بعد كده بيحدّث بيانات الامتحان زي العنوان والمادة والوصف والصف الدراسي ومواعيد الامتحان.
        /// كمان بيحدّث الـ Class IDs والـ Questions المرتبطة بالامتحان من خلال الـ Repository.
        /// بعد حفظ التعديلات، بيجيب بيانات الامتحان مرة تانية ويرجع النسخة المحدثة.
        /// ولو حصل أي Error أثناء التعديل، بيتم تسجيل تفاصيله في الـ Logs وإرجاع Internal Server Error (500).
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher,Admin,Board,Superadmin")]
        public async Task<ActionResult<ExamReadDto>> Update(long id, ExamUpdateDto dto)
        {
            try
            {
                var exam = await _repo.GetByIdAsync(id);
                if (exam == null) return NotFound();

                // ---- Validation: title is required and must be unique (excluding this exam) ----
                if (string.IsNullOrWhiteSpace(dto.Title))
                    return BadRequest(new { message = "Exam title is required." });

                var normalizedTitle = dto.Title.Trim();
                bool titleExists = await _context.ExamDetails
                    .AnyAsync(e => e.ExamId != id && e.Title != null && e.Title.Trim().ToLower() == normalizedTitle.ToLower());
                if (titleExists)
                    return Conflict(new { message = $"An exam with the title \"{normalizedTitle}\" already exists. Exam titles must be unique." });

                // ---- Validation: dates must be provided and ordered ----
                if (dto.StartDate == default || dto.EndDate == default)
                    return BadRequest(new { message = "Exam start and end dates are required." });
                if (dto.EndDate <= dto.StartDate)
                    return BadRequest(new { message = "Exam end date must be later than the start date." });
                // fatma: Validate optional DurationMinutes
                if (dto.DurationMinutes.HasValue && dto.DurationMinutes.Value <= 0)
                    return BadRequest(new { message = "Exam duration must be greater than 0 minutes." });

                exam.Title = dto.Title;
                exam.ExamSubject = dto.ExamSubject;
                // fatma (old): exam.ExamDescription = dto.ExamDescription;
                // fatma: Encode DurationMinutes into ExamDescription without modifying DB schema
                exam.ExamDescription = ExamDurationHelper.EncodeDescriptionWithDuration(dto.ExamDescription, dto.DurationMinutes);
                exam.GradeId = dto.GradeId;
                exam.StartDate = dto.StartDate;
                exam.EndDate = dto.EndDate;
                exam.SubjectId = dto.SubjectId;

                var classIds = new List<long>();
                if (dto.ClassIds != null && dto.ClassIds.Any())
                    classIds.AddRange(dto.ClassIds);
                else if (dto.ClassId.HasValue)
                    classIds.Add(dto.ClassId.Value);

                // ---- Validation: class IDs must exist and be de-duplicated ----
                var distinctClassIds = classIds.Distinct().ToList();
                if (distinctClassIds.Any())
                {
                    var existingClassIds = await _context.TblClasses
                        .Where(c => distinctClassIds.Contains(c.Id))
                        .Select(c => c.Id)
                        .ToListAsync();
                    var invalidClassIds = distinctClassIds.Except(existingClassIds).ToList();
                    if (invalidClassIds.Any())
                        return BadRequest(new { message = $"The following class IDs do not exist: {string.Join(", ", invalidClassIds)}" });
                }

                // ---- Validation: question IDs must exist and be de-duplicated ----
                var distinctQuestionIds = (dto.QuestionIds ?? new List<long>()).Where(id2 => id2 > 0).Distinct().ToList();
                if (distinctQuestionIds.Any())
                {
                    var existingQuestionIds = await _context.QuestionBanks
                        .Where(q => distinctQuestionIds.Contains(q.QuestionId))
                        .Select(q => q.QuestionId)
                        .ToListAsync();
                    var invalidQuestionIds = distinctQuestionIds.Except(existingQuestionIds).ToList();
                    if (invalidQuestionIds.Any())
                        return BadRequest(new { message = $"The following question IDs do not exist: {string.Join(", ", invalidQuestionIds)}" });
                }

                await _repo.UpdateAsync(exam, distinctQuestionIds, distinctClassIds);
                await _repo.SaveChangesAsync();

                var updatedExam = await _repo.GetByIdAsync(id);
                if (updatedExam == null) return NotFound();

                return Ok(MapToDto(updatedExam));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Update Exam] Failed for ExamId={ExamId}. Message={Message}", id, ex.Message);
                if (ex.InnerException != null)
                    _logger.LogError("[Update Exam] Inner exception: {Inner}", ex.InnerException.Message);

                return StatusCode(500, new { message = $"Failed to save exam: {ex.Message}" });
            }
        }

        // ---------------------------------------------------------------------------
        // DELETE /api/examdetail/{id}
        // Only Admin-level roles may delete exams.
        // ---------------------------------------------------------------------------
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Board,Superadmin")]
        public async Task<ActionResult> Delete(long id)
        {
            await _repo.DeleteAsync(id);
            await _repo.SaveChangesAsync();
            return NoContent();
        }

        // ---------------------------------------------------------------------------
        // GET /api/examdetail/subjects
        // Accessible by all authenticated users.
        // ---------------------------------------------------------------------------
       
        /// <summary>
        /// الـ Endpoint ده بيجيب قائمة المواد المرتبطة بالامتحانات من جدول Statuses.
        /// بيعمل Filter على السجلات اللي الـ BusinessEntity بتاعها بيساوي "Exams".
        /// بعد كده بيرجع الـ ID واسم المادة (StatusName) لكل سجل.
        /// البيانات دي ممكن تتستخدم في الـ Frontend عشان تعرض المواد في Dropdown أو أي اختيار خاص بالامتحانات.
        /// </summary>
        [HttpGet("subjects")]
        public async Task<ActionResult<IEnumerable<object>>> GetSubjects()
        {
            var subjects = await _context.Statuses
                .Where(s => s.BusinessEntity == "Exams")
                .Select(s => new { id = s.Id, statusName = s.StatusName })
                .ToListAsync();
            return Ok(subjects);
        }

        // ---------------------------------------------------------------------------
        // Mapping helpers
        // ---------------------------------------------------------------------------

        /// <summary>
        /// Full mapping used by Teachers and Admin-level roles.
        /// Includes CorrectAnswer so staff can manage and verify exam content.
        /// </summary>
        private static ExamReadDto MapToDto(ExamDetail e)
        {
            // fatma: Extract clean description and DurationMinutes
            var (cleanDesc, durationMinutes) = ExamDurationHelper.ExtractDurationAndCleanDescription(e.ExamDescription);
            return new ExamReadDto
            {
                ExamId = e.ExamId,
                Title = e.Title,
                SubjectName = e.Subject?.StatusName ?? e.ExamSubject,
                // fatma (old): ExamDescription = e.ExamDescription,
                ExamDescription = cleanDesc,
                GradeId = e.GradeId,
                SubjectId = e.SubjectId,
                ClassId = e.ClassId,
                StartDate = DateTime.SpecifyKind(e.StartDate.GetValueOrDefault(), DateTimeKind.Utc),
                EndDate = DateTime.SpecifyKind(e.EndDate.GetValueOrDefault(), DateTimeKind.Utc),
                DurationMinutes = durationMinutes, // fatma: Return teacher-configured duration
                Questions = e.ExamQuestionBanks
                    .Where(eq => eq.Question != null)
                    .Select(eq => new QuestionBankReadDto
                    {
                        QuestionId = eq.Question!.QuestionId,
                        QuestionTitle = eq.Question.QuestionTitle,
                        OptionA = eq.Question.OptionA,
                        OptionB = eq.Question.OptionB,
                        OptionC = eq.Question.OptionC,
                        OptionD = eq.Question.OptionD,
                        OptionE = eq.Question.OptionE,
                        OptionF = eq.Question.OptionF,
                        OptionG = eq.Question.OptionG,
                        OptionH = eq.Question.OptionH,
                        UsedOptions = eq.Question.UsedOptions ?? 4,
                        CorrectAnswer = eq.Question.CorrectAnswer,   // ← included for staff
                        QuestionSubject = eq.Question.QuestionSubject,
                        Mark = eq.Question.Mark ?? 0
                    }).ToList(),
                TotalMarks = e.ExamQuestionBanks.Sum(eq => eq.Question?.Mark ?? 0)
            };
        }

        /// <summary>
        /// Student-safe mapping.  Identical to MapToDto except CorrectAnswer is
        /// explicitly set to null so it is never serialised into the response.
        /// Used for GET /examdetail and GET /examdetail/{id} when the requester is a Student.
        ///
        /// NOTE: Students should start exams via the dedicated
        /// GET /studentexamanswer/student/{id}/exam/{id}/questions endpoint which uses the
        /// even more restrictive ExamForStudentDto.  This mapping covers the exam-listing
        /// page where questions are included in the list response for display purposes
        /// (question count, marks) but must not expose the correct answer.
        /// </summary>
        private static ExamReadDto MapToDtoForStudent(ExamDetail e)
        {
            // fatma: Extract clean description and DurationMinutes
            var (cleanDesc, durationMinutes) = ExamDurationHelper.ExtractDurationAndCleanDescription(e.ExamDescription);
            return new ExamReadDto
            {
                ExamId = e.ExamId,
                Title = e.Title,
                SubjectName = e.Subject?.StatusName ?? e.ExamSubject,
                // fatma (old): ExamDescription = e.ExamDescription,
                ExamDescription = cleanDesc,
                GradeId = e.GradeId,
                SubjectId = e.SubjectId,
                ClassId = e.ClassId,
                StartDate = DateTime.SpecifyKind(e.StartDate.GetValueOrDefault(), DateTimeKind.Utc),
                EndDate = DateTime.SpecifyKind(e.EndDate.GetValueOrDefault(), DateTimeKind.Utc),
                DurationMinutes = durationMinutes, // fatma: Return teacher-configured duration
                Questions = e.ExamQuestionBanks
                    .Where(eq => eq.Question != null)
                    .Select(eq => new QuestionBankReadDto
                    {
                        QuestionId = eq.Question!.QuestionId,
                        QuestionTitle = eq.Question.QuestionTitle,
                        OptionA = eq.Question.OptionA,
                        OptionB = eq.Question.OptionB,
                        OptionC = eq.Question.OptionC,
                        OptionD = eq.Question.OptionD,
                        OptionE = eq.Question.OptionE,
                        OptionF = eq.Question.OptionF,
                        OptionG = eq.Question.OptionG,
                        OptionH = eq.Question.OptionH,
                        UsedOptions = eq.Question.UsedOptions ?? 4,
                        CorrectAnswer = null,    // ← never sent to students
                        QuestionSubject = eq.Question.QuestionSubject,
                        Mark = eq.Question.Mark ?? 0
                    }).ToList(),
                TotalMarks = e.ExamQuestionBanks.Sum(eq => eq.Question?.Mark ?? 0)
            };
        }
    }
}
