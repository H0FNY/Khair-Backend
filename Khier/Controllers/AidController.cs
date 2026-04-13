using AutoMapper;
using Khier.DTO;
using Khier.Models;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Khier.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AidController : ControllerBase
    {

        private readonly UnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CaseEntityController> _logger;
        public AidController(UnitOfWork unitOfWork, IMapper mapper, ILogger<CaseEntityController> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        #region Aid

        [HttpPost("addAid/{Id}")]
        public IActionResult AddAid(int Id, AidAddDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var caseEntity = _unitOfWork.CaseEntityRepo.GetById(Id);
            if (caseEntity == null)
                return NotFound("الحالة لم تعد موجودة");
            var aid = _mapper.Map<Aid>(dto);
            aid.CaseEntityId = Id;
            caseEntity.Aids.Add(aid);
            caseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.CaseEntityRepo.Update(caseEntity);
            _unitOfWork.Save();
            _logger.LogInformation("تم اضافة مساعدة الي : {Case}، بواسطة : {user}", caseEntity.Id, user.Name);
            return Ok();
        }


        [HttpPost("addAid/bulk")]
        public IActionResult AddAidBulk([FromBody] AidBulkAddDTO dto)
        {
            if (dto == null || dto.CaseEntityIds == null || !dto.CaseEntityIds.Any())
                return BadRequest("لم تقم بتحديد اي حالة او لم تقم بإضافة مساعدة");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var created = new List<int>();
            foreach (var caseId in dto.CaseEntityIds.Distinct())
            {
                var caseEntity = _unitOfWork.CaseEntityRepo.GetById(caseId);
                if (caseEntity == null)
                    continue;

                var aid = new Aid
                {
                    Description = dto.Description,
                    Notes = dto.Notes,
                    CaseEntityId = caseId,
                    UserId = dto.UserId
                };
                caseEntity.Aids.Add(aid);
                caseEntity.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.CaseEntityRepo.Update(caseEntity);
                created.Add(caseId);
                _logger.LogInformation("تم اضافة مساعدة الي : {Case}، بواسطة : {user}", caseEntity.Id, user.Name);
            }

            if (!created.Any())
                return NotFound("لم يكن هناك حالات صالحة لإضافة المساعدة");

            _unitOfWork.Save();
            return Ok(new { AddedTo = created });
        }

        [HttpPut("updateAid/{aidId}")]
        public IActionResult UpdateAid(int aidId, [FromBody] AidAddDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var aid = _unitOfWork.AidRepo.GetById(aidId);
            if (aid == null) return NotFound();

            aid.Description = dto.Description;
            aid.Notes = dto.Notes;
            aid.UserId = dto.UserId;
            aid.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.AidRepo.Update(aid);
            _unitOfWork.Save();
            _logger.LogInformation("تم تعديل مساعدة الي : {Case}، بواسطة : {user}", aid.CaseEntityId, user.Name);
            return NoContent();
        }

        [HttpDelete("deleteAid/{aidId}")]
        public IActionResult DeleteAid(int aidId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var aid = _unitOfWork.AidRepo.GetById(aidId);
            if (aid == null) return NotFound();
            aid.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.AidRepo.Delete(aid);
            _unitOfWork.Save();
            _logger.LogInformation("تم حذف مساعدة الي : {Case}، بواسطة : {user}", aid.CaseEntityId, user.Name);
            return NoContent();
        }

        // GET aids added by a user with filters and pagination
        [HttpGet("myAids/{userId}")]
        public IActionResult GetAidsByUser(
            string userId,
            [FromQuery] int? caseId = null,
            [FromQuery] string caseName = null,
            [FromQuery] string description = null,
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize <= 0) pageSize = 20;

            var baseQuery = _unitOfWork.AidRepo.GetAll().Where(a => a.UserId == userId);

            if (caseId.HasValue)
                baseQuery = baseQuery.Where(a => a.CaseEntityId == caseId.Value);

            if (!string.IsNullOrWhiteSpace(caseName))
                baseQuery = baseQuery.Where(a => a.CaseEntity != null && a.CaseEntity.Name.Contains(caseName));

            if (!string.IsNullOrWhiteSpace(description))
                baseQuery = baseQuery.Where(a => a.Description.Contains(description)||a.Notes.Contains(description));

            if (dateFrom.HasValue)
                baseQuery = baseQuery.Where(a => a.Date >= dateFrom.Value);

            if (dateTo.HasValue)
                baseQuery = baseQuery.Where(a => a.Date <= dateTo.Value);

            var totalCount = baseQuery.Count();

            var toSkip = pageSize * (pageNumber - 1);
            var aids = baseQuery.OrderByDescending(a => a.Date).Skip(toSkip).Take(pageSize).ToList();

            var dtos = _mapper.Map<List<AidCardDTO>>(aids);

            var totalPages = (int)System.Math.Ceiling(totalCount / (double)pageSize);

            var response = new
            {
                Items = dtos,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages
            };

            return Ok(response);
        }

        [HttpGet("countmyAids/{userId}")]
        public IActionResult GetCountAidsByUser(string userId)
        {
            
            var baseQuery = _unitOfWork.AidRepo.GetAll().Where(a => a.UserId == userId);
            var totalCount = baseQuery.Count();


            return Ok(totalCount);
        }

        #endregion
    }
}
