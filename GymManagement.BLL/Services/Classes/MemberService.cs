using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.MemberViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var memberRepository = _unitOfWork.GetRepository<Member>();
            //check email
            var EmailExist = await memberRepository.AnyAsync(x => x.Email == model.Email, ct);
            //check phone
            var PhoneExist = await memberRepository.AnyAsync(x => x.Phone == model.Phone, ct);

            //email or phone exist return false
            if (EmailExist || PhoneExist) return false;
            //else return true and add member
            var member = new Member
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Gender = model.Gender,
                DateOfBirth = model.DateOfBirth,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    City = model.City,
                    Street = model.Street,
                },
                HealthRecord = new HealthRecord
                {
                    BloodType = model.HealthRecordViewModel.BloodType,
                    Weight = model.HealthRecordViewModel.Weight,
                    Height = model.HealthRecordViewModel.Height,
                    Note = model.HealthRecordViewModel.Note
                }
            };
            memberRepository.Add(member);
            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            if (!members.Any()) return [];

            var memberviewmodel = members.Select(m => new MemberViewModel()
            {
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Photo = m.Photo,
                Gender = m.Gender.ToString(),
                Id = m.Id,
            });
            return memberviewmodel;
        }

        public async Task<MemberDetailsViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, false, ct);
            if (member is null) return null;

            var membership = await _unitOfWork.GetRepository<MemberShip>()
                .FirstOrDefaultAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, false, ct);
            var plan = membership is null ? null : await _unitOfWork.GetRepository<Plan>().GetByIdAsync(membership.PlanId, false, ct);

            return new MemberDetailsViewModel
            {
                Id = member.Id,
                Photo = member.Photo,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth,
                PlanName = plan?.Name,
                MembershipStartDate = membership?.CreatedAt,
                MembershipEndDate = membership?.EndDate,
                Address = member.Address is null ? "" :
                    $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            };
        }

        public async Task<HealthRecordViewModel?> GetHealthRecordByMemberIdAsync(int memberId, CancellationToken ct = default)
        {
            var healthRecord = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(hr => hr.MemberId == memberId, false, ct);
            if (healthRecord is null) return null;

            return new HealthRecordViewModel
            {
                BloodType = healthRecord.BloodType,
                Weight = healthRecord.Weight,
                Height = healthRecord.Height,
                Note = healthRecord.Note
            };
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, false, ct);
            if (member is null) return null;

            return new UpdateMemberViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Photo = member.Photo,
                BuildingNumber = member.Address.BuildingNumber,
                Street = member.Address.Street,
                City = member.Address.City
            };
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var memberRepository = _unitOfWork.GetRepository<Member>();
            var member = await memberRepository.GetByIdAsync(id, true, ct);
            if (member is null) return false;

            var emailExists = await memberRepository.AnyAsync(m => m.Id != id && m.Email == model.Email, ct);
            if (emailExists) return false;

            var phoneExists = await memberRepository.AnyAsync(m => m.Id != id && m.Phone == model.Phone, ct);
            if (phoneExists) return false;

            member.Name = model.Name;
            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.Street = model.Street;
            member.Address.City = model.City;
            member.UpdatedAt = DateTime.Now;

            memberRepository.Update(member);
            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var memberRepository = _unitOfWork.GetRepository<Member>();
            var member = await memberRepository.GetByIdAsync(id, true, ct);
            if (member is null) return false;

            memberRepository.Delete(member);
            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }
    }
}
