using AutoMapper;
using Khier.DTO;
using Khier.DTO.CaseEntity;
using Khier.Models;
using Khier.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Khier.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CaseEntityController : ControllerBase
    {
        private readonly UnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CaseEntityController> _logger;
        public CaseEntityController(UnitOfWork unitOfWork, IMapper mapper, ILogger<CaseEntityController> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet("profile/{id}")]
        public IActionResult GetProfileById(int id)
        {
            var caseEntity = _unitOfWork.CaseEntityRepo.GetById(id);
            if (caseEntity == null)
            {
                return NotFound();
            }
            var dto = _mapper.Map<CaseEntityProfileDTO>(caseEntity);
            return Ok(dto);
        }

        [HttpGet]
        public IActionResult GetAll([
            FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10,
            [FromQuery] string name = null, [FromQuery] string ssn = null,
            [FromQuery] string phone = null, [FromQuery] string category = null,
            [FromQuery] string address = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;

            // start with all
            var query = _unitOfWork.CaseEntityRepo.GetAll();

            // apply filters
            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(c => c.Name.Contains(name) || c.Families.Where(c => c.Name.Contains(name)).Any());

            if (!string.IsNullOrWhiteSpace(ssn))
            {
                query = query.Where(c => c.SSNID.Contains(ssn)||c.Families.Where(c=>c.SSNID==ssn).Any());
            }

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(c => c.Category.Contains(category));

            if (!string.IsNullOrWhiteSpace(address))
                query = query.Where(c => c.Address.Contains(address));

            if (!string.IsNullOrWhiteSpace(phone))
                query = query.Where(c => c.Phones.Any(p => p.PhoneNumber.Contains(phone)));

            var totalCount = query.Count();

            var toSkip = pageSize * (pageNumber - 1);
            var caseEntities = query.Skip(toSkip).Take(pageSize).ToList();

            var dtos = _mapper.Map<List<CaseEntityCardDTO>>(caseEntities);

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

        #region Families
        [HttpPost("addMember/{Id}")]
        public IActionResult AddMember(int Id, FamiliesAddDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u=>u.Id==userId).FirstOrDefault();
            
            var caseEntity = _unitOfWork.CaseEntityRepo.GetById(Id);
            if (caseEntity == null)
                return NotFound("الحالة غير موجودة");

            var sameSSN = _unitOfWork.CaseEntityRepo.Get().Where(c => c.SSNID == dto.SSNID).ToList();
            if (sameSSN.Any())
                return BadRequest("الرقم القومي مسجل من قبل");

            var samSSN = _unitOfWork.FamilyRepo.Get().Where(c => c.SSNID == dto.SSNID).ToList();
            if (samSSN.Any())
                return BadRequest("الرقم القومي مسجل من قبل");


            var familyMember = _mapper.Map<Families>(dto);
            familyMember.CaseEntityId = Id;
            caseEntity.Families.Add(familyMember);
            caseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.CaseEntityRepo.Update(caseEntity);

            _unitOfWork.Save();
            _logger.LogInformation("فرد عائلة: تم اضافة فرد للعائلة رقم={FamilyId} الي حالة رقم={CaseId} بواسطة : {user}", familyMember.Id, Id,user.Name);
            return Ok();
        }

        [HttpPut("updateFamilies/{familyId}")]
        public IActionResult UpdateFamily(int familyId, [FromBody] FamiliesAddDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var family = _unitOfWork.FamilyRepo.GetById(familyId);
            if (family == null) return NotFound();

            family.Name = dto.Name;
            family.SSNID = dto.SSNID;
            family.Relation = dto.Relation;
            family.Education = dto.Education;
            family.Work = dto.Work;
            family.Status = dto.Status;
            family.Notes = dto.Notes;
            family.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.FamilyRepo.Update(family);
            _unitOfWork.Save();
            _logger.LogInformation("تم تعديل احد افراد الاسرة {FamilyId} بواسطة : {user}", familyId,user.Id);
            return NoContent();
        }

        [HttpDelete("deleteFamilies/{familyId}")]
        public IActionResult DeleteFamily(int familyId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var family = _unitOfWork.FamilyRepo.GetById(familyId);
            if (family == null) return NotFound();
            family.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.FamilyRepo.Delete(family);
            _unitOfWork.Save();
            _logger.LogInformation("قام بحذف فرد اسرة : {FamilyId}، من الحالة : {case}، بواسطة : {user} ", familyId,family.CaseEntity.Id,user.Name);
            return NoContent();
        }
        #endregion

        #region House
        [HttpPost("addHouse/{Id}")]
        public IActionResult AddHouse(int Id, HouseAddDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var caseEntity = _unitOfWork.CaseEntityRepo.GetById(Id);
            if (caseEntity == null)
                return NotFound("Case not found");
            var house = _mapper.Map<House>(dto);
            house.CaseEntityId = Id;
            caseEntity.House = house;
            caseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.CaseEntityRepo.Update(caseEntity);
            _unitOfWork.Save();
            _logger.LogInformation("تم اضافة منزل : {HouseId}، الي حالة رقم : {CaseId}، بواسطة : {user}", house.Id, Id,user.Name);
            return Ok();
        }

        [HttpPut("updateHouse/{houseId}")]
        public IActionResult UpdateHouse(int houseId, [FromBody] HouseAddDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var house = _unitOfWork.HouseRepo.GetById(houseId);
            if (house == null) return NotFound();

            house.IsRented = dto.IsRented;
            house.RentAmount = dto.RentAmount;
            house.Notes = dto.Notes;
            house.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.HouseRepo.Update(house);
            _unitOfWork.Save();
            _logger.LogInformation("تم تعديل منزل : {HouseId}، بواسطة : {user}", house.Id, user.Name);
            return NoContent();
        }

        [HttpDelete("deleteHouse/{houseId}")]
        public IActionResult DeleteHouse(int houseId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var house = _unitOfWork.HouseRepo.GetById(houseId);
            if (house == null) return NotFound();
            house.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.HouseRepo.Delete(house);
            _unitOfWork.Save();
            _logger.LogInformation("تم حذف منزل : {HouseId}، من حالة رقم : {CaseId}، بواسطة : {user}", house.Id, house.CaseEntityId, user.Name);
            return NoContent();
        }
        #endregion

        

        #region Phone
        [HttpPost("addPhone/{Id}")]
        public IActionResult AddPhone(int Id, PhoneAddDTO dto)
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
            if (_unitOfWork.PhoneRepo.Get(p => p.PhoneNumber == dto.PhoneNumber).Any())
                return BadRequest("رقم الهاتف مسجل من قبل");

            var phone = _mapper.Map<Phone>(dto);
            phone.CaseEntityId = Id;
            caseEntity.Phones.Add(phone);
            caseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.CaseEntityRepo.Update(caseEntity);
            _unitOfWork.Save();
            _logger.LogInformation("تم اضافة هاتف : {PhoneId}، الي حالة رقم : {CaseId}، بواسطة : {user}", phone.Id, Id, user.Name);
            return Ok();
        }

        [HttpPut("updatephone/{phoneId}")]
        public IActionResult UpdatePhone(int phoneId, [FromBody] PhoneAddDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var phone = _unitOfWork.PhoneRepo.GetById(phoneId);
            if (phone == null) return NotFound();

            // check uniqueness
            if (_unitOfWork.PhoneRepo.Get(p => p.PhoneNumber == dto.PhoneNumber && p.Id != phoneId).Any())
                return BadRequest("رقم الهاتف مسجل من قبل");

            phone.PhoneNumber = dto.PhoneNumber;
            phone.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.PhoneRepo.Update(phone);
            _unitOfWork.Save();
            _logger.LogInformation("تم تعديل هاتف : {PhoneId}، في حالة رقم : {CaseId}، بواسطة : {user}", phone.Id, phone.CaseEntityId, user.Name);
            return NoContent();
        }

        [HttpDelete("deletephone/{phoneId}")]
        public IActionResult DeletePhone(int phoneId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var phone = _unitOfWork.PhoneRepo.GetById(phoneId);
            if (phone == null) return NotFound();
            phone.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.PhoneRepo.Delete(phone);
            _unitOfWork.Save();
            _logger.LogInformation("تم حذف هاتف : {Phone}، من حالة رقم : {CaseId}، بواسطة : {user}", phone.PhoneNumber, phone.CaseEntityId, user.Name);
            return NoContent();
        }

        #endregion

        #region Income
        [HttpPost("addIncome/{Id}")]
        public IActionResult AddIncome(int Id, IncomeAddDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var caseEntity = _unitOfWork.CaseEntityRepo.GetById(Id);
            if (caseEntity == null)
                return NotFound("Case not found");
            var income = _mapper.Map<Income>(dto);
            income.CaseEntityId = Id;
            caseEntity.Incomes.Add(income);
            caseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.CaseEntityRepo.Update(caseEntity);
            _unitOfWork.Save();
            _logger.LogInformation("تم اضافة دخل : {IncomeId}، الي حالة رقم : {CaseId}، بواسطة : {user}", income.Id, Id, user.Name);
            return Ok();
        }

        [HttpPut("updateIncome/{incomeId}")]
        public IActionResult UpdateIncome(int incomeId, [FromBody] IncomeAddDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var income = _unitOfWork.IncomeRepo.GetById(incomeId);
            if (income == null) return NotFound();

            income.Value = dto.Value;
            income.Notes = dto.Notes;
            income.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.IncomeRepo.Update(income);
            _unitOfWork.Save();
            _logger.LogInformation("تم تعديل دخل : {IncomeId}، الي حالة رقم : {CaseId}، بواسطة : {user}", income.Id, income.CaseEntityId, user.Name);
            return NoContent();
        }

        [HttpDelete("deleteIncome/{incomeId}")]
        public IActionResult DeleteIncome(int incomeId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var income = _unitOfWork.IncomeRepo.GetById(incomeId);
            if (income == null) return NotFound();
            income.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.IncomeRepo.Delete(income);
            _unitOfWork.Save();
            _logger.LogInformation("تم حذف دخل : {IncomeId}، من حالة رقم : {CaseId}، بواسطة : {user}", income.Id, income.CaseEntityId, user.Name);
            return NoContent();
        }
        #endregion

        #region Spend
        [HttpPost("addSpend/{Id}")]
        public IActionResult AddSpend(int Id, SpendAddDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var caseEntity = _unitOfWork.CaseEntityRepo.GetById(Id);
            if (caseEntity == null)
                return NotFound("Case not found");
            var spend = _mapper.Map<Spend>(dto);
            spend.CaseEntityId = Id;
            caseEntity.UpdatedAt = DateTime.UtcNow;
            caseEntity.Spends.Add(spend);
            _unitOfWork.CaseEntityRepo.Update(caseEntity);
            _unitOfWork.Save();
            _logger.LogInformation("تم اضافة مصروفات : {SpendId}، الي حالة رقم : {CaseId}، بواسطة : {user}", spend.Id, Id, user.Name);
            return Ok(caseEntity);
        }

        [HttpPut("updatespend/{spendId}")]
        public IActionResult UpdateSpend(int spendId, [FromBody] SpendAddDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var spend = _unitOfWork.SpendRepo.GetById(spendId);
            if (spend == null) return NotFound();

            spend.Value = dto.Value;
            spend.Notes = dto.Notes;
            spend.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.SpendRepo.Update(spend);
            _unitOfWork.Save();
            _logger.LogInformation("تم تعديل مصروفات : {SpendId}، في حالة رقم : {CaseId}، بواسطة : {user}", spend.Id, spend.CaseEntityId, user.Name);
            return NoContent();
        }

        [HttpDelete("deleteSpend/{spendId}")]
        public IActionResult DeleteSpend(int spendId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var spend = _unitOfWork.SpendRepo.GetById(spendId);
            if (spend == null) return NotFound();
            spend.CaseEntity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.SpendRepo.Delete(spend);
            _unitOfWork.Save();
            _logger.LogInformation("تم حذف مصروفات : {SpendId}، في حالة رقم : {CaseId}، بواسطة : {user}", spend.Id, spend.CaseEntityId, user.Name);
            return NoContent();
        }
        #endregion

        #region Images
        [HttpPost("UploadImage/{id}")]
        public async Task<IActionResult> UploadImage(int id, List<IFormFile> images)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var caseEntity = _unitOfWork.CaseEntityRepo.GetById(id);
            if (caseEntity == null) return NotFound();

            var uploadTasks = images.Select(file => FileUpload.UploadAsync(file, _unitOfWork.Cloudinary));
            var results = await Task.WhenAll(uploadTasks);
            caseEntity.UpdatedAt = DateTime.UtcNow;
            foreach (var result in results)
            {
                caseEntity.Images.Add(new Images
                {
                    ImageUrl = result.Url.ToString(),
                    CaseEntityId = caseEntity.Id
                });
            }
            _unitOfWork.CaseEntityRepo.Update(caseEntity);
            _unitOfWork.Save();
            _logger.LogInformation("تم اضافة بعض الصور : {Count}، الي حالة رقم : {CaseId}، بواسطة : {user}", results.Length, caseEntity.Id, user.Name);
            return Ok();
        }

        [HttpDelete("deleteImage/{imageId}")]
        public async Task<IActionResult> DeleteImage(int imageId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var image = _unitOfWork.ImagesRepo.GetById(imageId);
            if (image == null) return NotFound();

            // try delete from cloudinary if possible
            if (!string.IsNullOrWhiteSpace(image.ImageUrl) && _unitOfWork.Cloudinary != null)
            {
                try
                {
                       await FileUpload.DeleteImageAsync(image.ImageUrl, _unitOfWork.Cloudinary);
                    image.CaseEntity.UpdatedAt = DateTime.UtcNow;
                    _unitOfWork.ImagesRepo.Delete(image);
                    _unitOfWork.Save();
                    _logger.LogInformation("تم حذف صورة : {ImageId}، من حالة رقم : {CaseId}، بواسطة : {user}", imageId, image.CaseEntityId, user.Name);
                }
                catch
                {
                    return BadRequest("لم يتم حذف الصورة");
                }
            }
            
            return NoContent();
        }

        
        #endregion

        [HttpPost("AddCase")]
        public IActionResult Add(CaseEntityAddDTO dto)
        {

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            if (_unitOfWork.CaseEntityRepo.Get(s => s.SSNID == dto.SSNID).Any())
                return NotFound("هذا الرقم القومي مسجل من قبل");
            var caseEntity = _mapper.Map<CaseEntity>(dto);
            caseEntity.UserId = userId;
            _unitOfWork.CaseEntityRepo.Add(caseEntity);
            _unitOfWork.Save();
            _logger.LogInformation("تم اضافة حالة : {CaseId}، بواسطة : {user}",caseEntity.Id, user.Name);
            return Ok();
        }

        [HttpGet("CheckSSN")]
        public IActionResult CheckSSN(string ssn)
        {
            var existsInCases = _unitOfWork.CaseEntityRepo.Get(c => c.SSNID == ssn).Any();
            var existsInFamilies = _unitOfWork.FamilyRepo.Get(f => f.SSNID == ssn).Any();
            if (existsInCases || existsInFamilies)
                return Ok(new { Exists = true, Message = "الرقم القومي مسجل بالفعل" });
            return Ok(new { Exists = false, Message = "الرقم القومي غير مسجل بعد" });
        }

        [HttpGet("CheckPhone")]
        public IActionResult CheckPhone(string phoneNumber)
        {
            var existsInCases = _unitOfWork.PhoneRepo.Get(p => p.PhoneNumber == phoneNumber).Any();
            if (existsInCases)
                return Ok(new { Exists = true, Message = "رقم الهاتف مسجل بالفعل" });
            return Ok(new { Exists = false, Message = "رقم الهاتف غير مسجل" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var caseEntity = _unitOfWork.CaseEntityRepo.GetById(id);
            if (caseEntity == null) return NotFound();
            _unitOfWork.CaseEntityRepo.Delete(caseEntity);
            _unitOfWork.Save();
            _logger.LogInformation("تم حذف حالة : {Case}، بواسطة : {user}", caseEntity.Id, user.Name);
            return Ok();
        }

        [HttpPut("update/{id}")]
        public IActionResult UpdateCaseEntity(int id, [FromBody] CaseEntityUpdateDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var user = _unitOfWork.UserRepo.Get().Where(u => u.Id == userId).FirstOrDefault();

            var caseEntity = _unitOfWork.CaseEntityRepo.GetById(id);
            if (caseEntity == null) return NotFound();

            // if SSN changed, ensure uniqueness across cases and families
            if (!string.Equals(caseEntity.SSNID, dto.SSNID, StringComparison.OrdinalIgnoreCase))
            {
                var existsInCases = _unitOfWork.CaseEntityRepo.Get(c => c.SSNID == dto.SSNID).Any();
                var existsInFamilies = _unitOfWork.FamilyRepo.Get(f => f.SSNID == dto.SSNID).Any();
                if (existsInCases || existsInFamilies)
                    return BadRequest("هذا الرقم القومي مسجل من قبل");
            }

            caseEntity.Name = dto.Name;
            caseEntity.SSNID = dto.SSNID;
            caseEntity.Address = dto.Address;
            caseEntity.Education = dto.Education;
            caseEntity.Work = dto.Work;
            caseEntity.Status = dto.Status;
            caseEntity.Notes = dto.Notes;
            caseEntity.Need = dto.Need;
            caseEntity.Category = dto.Category;
            caseEntity.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.CaseEntityRepo.Update(caseEntity);
            _unitOfWork.Save();
            _logger.LogInformation("تم تعديل حالة : {Case}، بواسطة : {user}", caseEntity.Id, user.Name);
            return NoContent();
        }
    }
}
