using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Attachments;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.MemberViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private const string MembersPhotoFolder = "MembersPhoto";

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitOfWork unitOfWork, IMapper mapper, IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        public async Task<Result> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var memberRepository = _unitOfWork.GetRepository<Member>();
            var emailExist = await memberRepository.AnyAsync(x => x.Email == model.Email, ct);
            var phoneExist = await memberRepository.AnyAsync(x => x.Phone == model.Phone, ct);

            if (emailExist || phoneExist)
                return Result.Validation("Email or phone number already exists");

            if (model.PhotoFile is null || model.PhotoFile.Length == 0)
                return Result.Validation("Member photo is required");

            await using var stream = model.PhotoFile.OpenReadStream();
            var uploadResult = await _attachmentService.UploadAsync(stream, model.PhotoFile.FileName, MembersPhotoFolder, ct);
            if (!uploadResult.IsSuccess || string.IsNullOrWhiteSpace(uploadResult.Value))
                return Result.Fail(uploadResult.ErrorMessage ?? "Failed to upload photo");

            var member = _mapper.Map<Member>(model);
            member.Photo = uploadResult.Value;

            memberRepository.Add(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            if (result > 0) return Result.Ok();

            _attachmentService.Delete(uploadResult.Value, MembersPhotoFolder);
            return Result.Fail("Failed to create member");
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            if (!members.Any()) return [];

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, false, ct);
            if (member is null) return null;

            var model = _mapper.Map<MemberDetailsViewModel>(member);

            var membership = await _unitOfWork.GetRepository<MemberShip>()
                .FirstOrDefaultAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, false, ct);

            if (membership is not null)
            {
                var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(membership.PlanId, false, ct);
                model.PlanName = plan?.Name;
                model.MembershipStartDate = membership.CreatedAt;
                model.MembershipEndDate = membership.EndDate;
            }

            return model;
        }

        public async Task<HealthRecordViewModel?> GetHealthRecordByMemberIdAsync(int memberId, CancellationToken ct = default)
        {
            var healthRecord = await _unitOfWork.GetRepository<HealthRecord>()
                .FirstOrDefaultAsync(hr => hr.MemberId == memberId, false, ct);
            if (healthRecord is null) return null;

            return _mapper.Map<HealthRecordViewModel>(healthRecord);
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, false, ct);
            if (member is null) return null;

            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<Result> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var memberRepository = _unitOfWork.GetRepository<Member>();
            var member = await memberRepository.GetByIdAsync(id, true, ct);
            if (member is null) return Result.NotFound("Member not found");

            var emailExists = await memberRepository.AnyAsync(m => m.Id != id && m.Email == model.Email, ct);
            var phoneExists = await memberRepository.AnyAsync(m => m.Id != id && m.Phone == model.Phone, ct);
            if (emailExists || phoneExists)
                return Result.Validation("Email or phone number already exists");

            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.Now;

            memberRepository.Update(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed to update member");
        }

        public async Task<Result> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var memberRepository = _unitOfWork.GetRepository<Member>();
            var member = await memberRepository.GetByIdAsync(id, true, ct);
            if (member is null) return Result.NotFound("Member not found");

            var photoName = member.Photo;
            memberRepository.Delete(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            if (result > 0)
            {
                if (!string.IsNullOrWhiteSpace(photoName))
                    _attachmentService.Delete(photoName, MembersPhotoFolder);

                return Result.Ok();
            }

            return Result.Fail("Failed to delete member");
        }
    }
}
