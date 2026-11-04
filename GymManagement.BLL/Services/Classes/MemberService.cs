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

        public MemberService(IGenericRepository<Member> memberrepository)
        {
            _memberrepository = memberrepository;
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
    }
}
