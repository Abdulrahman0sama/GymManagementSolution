using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.MemberViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _memberrepository;
        private readonly IGenericRepository<MemberShip> _membershipRepository;
        private readonly IGenericRepository<Plan> _planRepository;
        private readonly IGenericRepository<HealthRecord> _healthRecordRepository;

        public MemberService(IGenericRepository<Member> memberrepository,
            IGenericRepository<MemberShip> membershipRepository,
            IGenericRepository<Plan> planRepository,
            IGenericRepository<HealthRecord> healthRecordRepository)
        {
            _memberrepository = memberrepository;
            _membershipRepository = membershipRepository;
            _planRepository = planRepository;
            _healthRecordRepository = healthRecordRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            //check email
            var EmailExist = await _memberrepository.AnyAsync(x=>x.Email == model.Email,ct);
            //check phone
            var PhoneExist = await _memberrepository.AnyAsync(x => x.Phone == model.Phone,ct);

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
                HealthRecord =new HealthRecord
                {
                    BloodType=model.HealthRecordViewModel.BloodType,
                    Weight=model.HealthRecordViewModel.Weight,
                    Height=model.HealthRecordViewModel.Height,
                    Note=model.HealthRecordViewModel.Note
                }
            };
            var Result = await _memberrepository.AddAsync(member);
            return Result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
           var members= await _memberrepository.GetAllAsync(ct: ct);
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
            var member = await _memberrepository.GetByIdAsync(id, false, ct);
            if (member is null) return null;

            var membership = await _membershipRepository
                .FirstOrDefaultAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, false, ct);
            var plan = membership is null ? null : await _planRepository.GetByIdAsync(membership.PlanId, false, ct);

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
            var healthRecord = await _healthRecordRepository.FirstOrDefaultAsync(hr => hr.MemberId == memberId, false, ct);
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
            var member = await _memberrepository.GetByIdAsync(id, false, ct);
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
            var member = await _memberrepository.GetByIdAsync(id, true, ct);
            if (member is null) return false;

            var emailExists = await _memberrepository.AnyAsync(m => m.Id != id && m.Email == model.Email, ct);
            if (emailExists) return false;

            var phoneExists = await _memberrepository.AnyAsync(m => m.Id != id && m.Phone == model.Phone, ct);
            if (phoneExists) return false;

            member.Name = model.Name;
            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.Street = model.Street;
            member.Address.City = model.City;
            member.UpdatedAt = DateTime.Now;

            var result = await _memberrepository.UpdateAsync(member);
            return result > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberrepository.GetByIdAsync(id, false, ct);
            if (member is null) return false;

            var result = await _memberrepository.DeleteAsync(member);
            return result > 0;
        }
    }
}
