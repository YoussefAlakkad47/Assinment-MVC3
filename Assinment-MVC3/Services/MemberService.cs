using Assinment_MVC3.Models;
using Assinment_MVC3.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Assinment_MVC3.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _members;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository members, IMapper mapper)
        {
            _members = members;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<MemberViewModel>> GetAllAsync()
        {
            var members = await _members.GetAllAsync();
            return _mapper.Map<List<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetDetailsAsync(int id)
        {
            var member = await _members.GetDetailsAsync(id);
            if (member is null)
            {
                return null;
            }

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<UpdateMemberViewModel?> GetForEditAsync(int id)
        {
            var member = await _members.GetByIdAsync(id);
            if (member is null)
            {
                return null;
            }

            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<DeleteMemberViewModel?> GetForDeleteAsync(int id)
        {
            var member = await _members.GetDetailsAsync(id);
            if (member is null)
            {
                return null;
            }

            var current = member.Memberships
                .Where(membership => membership.EndDate > DateTime.Now)
                .OrderBy(membership => membership.StartDate)
                .FirstOrDefault();

            return new DeleteMemberViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                PlanName = current?.Plan.Name
            };
        }

        public async Task<MemberCommandResult> CreateAsync(CreateMemberViewModel model)
        {
            Trim(model);

            if (await _members.EmailExistsAsync(model.Email))
            {
                return MemberCommandResult.Fail("This email is already used.");
            }

            if (await _members.PhoneExistsAsync(model.Phone))
            {
                return MemberCommandResult.Fail("This phone is already used.");
            }

            var member = _mapper.Map<Member>(model);
            var now = DateTime.Now;
            member.JoinDate = now;
            member.CreatedAt = now;
            member.UpdatedAt = now;

            _members.Add(member);
            return await SaveAsync("Member added.");
        }

        public async Task<MemberCommandResult> UpdateAsync(int id, UpdateMemberViewModel model)
        {
            Trim(model);

            var member = await _members.GetByIdAsync(id);
            if (member is null)
            {
                return MemberCommandResult.Missing();
            }

            if (await _members.EmailExistsAsync(model.Email, id))
            {
                return MemberCommandResult.Fail("This email is already used.");
            }

            if (await _members.PhoneExistsAsync(model.Phone, id))
            {
                return MemberCommandResult.Fail("This phone is already used.");
            }

            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.Now;
            return await SaveAsync("Member updated.");
        }

        public async Task<MemberCommandResult> DeleteAsync(int id)
        {
            var member = await _members.GetByIdAsync(id);
            if (member is null)
            {
                return MemberCommandResult.Missing();
            }

            if (await _members.HasActiveMembershipAsync(id))
            {
                return MemberCommandResult.Fail("A member with an active membership can't be removed.");
            }

            _members.Remove(member);
            return await SaveAsync("Member removed.");
        }

        private async Task<MemberCommandResult> SaveAsync(string success)
        {
            try
            {
                await _members.SaveChangesAsync();
                return MemberCommandResult.Ok(success);
            }
            catch (DbUpdateException)
            {
                return MemberCommandResult.Fail("This member can't be saved. Email, phone, or an existing membership is blocking the change.");
            }
        }

        private static void Trim(CreateMemberViewModel model)
        {
            model.Name = model.Name.Trim();
            model.Email = model.Email.Trim();
            model.Phone = model.Phone.Trim();
            model.BuildingNumber = model.BuildingNumber.Trim();
            model.Street = model.Street.Trim();
            model.City = model.City.Trim();
        }

        private static void Trim(UpdateMemberViewModel model)
        {
            model.Email = model.Email.Trim();
            model.Phone = model.Phone.Trim();
            model.BuildingNumber = model.BuildingNumber.Trim();
            model.Street = model.Street.Trim();
            model.City = model.City.Trim();
        }
    }
}
