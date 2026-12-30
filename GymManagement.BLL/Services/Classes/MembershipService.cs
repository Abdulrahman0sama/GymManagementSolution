using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.MembershipViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MembershipService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _unitOfWork.MembershipRepository.GetAllMembershipsWithMembersAndPlansAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<Result> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(model.MemberId, ct: ct);
            if (member is null) return Result.NotFound("Member not found");

            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(model.PlanId, ct: ct);
            if (plan is null) return Result.NotFound("Plan not found");
            if (!plan.IsActive) return Result.Fail("Plan is not active");

            var today = DateTime.Today;
            var startDate = model.StartDate?.Date ?? today;
            if (startDate < today) return Result.Validation("Start date cannot be in the past");

            var hasActive = await _unitOfWork.MembershipRepository
                .AnyAsync(m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now, ct);
            if (hasActive) return Result.Fail("Member already has an active membership");

            var createdMembership = _mapper.Map<MemberShip>(model);
            createdMembership.CreatedAt = startDate;
            createdMembership.EndDate = startDate.AddDays(plan.DurationDays);

            _unitOfWork.MembershipRepository.Add(createdMembership);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed to create membership");
        }

        public async Task<Result> DeleteActiveMembershipAsync(int membershipId, CancellationToken ct = default)
        {
            var membership = await _unitOfWork.MembershipRepository.GetByIdAsync(membershipId, true, ct);
            if (membership is null) return Result.NotFound("Membership not found");
            if (!membership.IsActive) return Result.Fail("Membership is already expired");

            _unitOfWork.MembershipRepository.Delete(membership);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed to cancel membership");
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync(p => p.IsActive, ct: ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }
    }
}
