using Assinment_MVC3.Models;
using Assinment_MVC3.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Assinment_MVC3.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _members;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachments;

        public MemberService(IMemberRepository members, IMapper mapper, IAttachmentService attachments)
        {
            _members = members;
            _mapper = mapper;
            _attachments = attachments;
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

            var model = _mapper.Map<UpdateMemberViewModel>(member);
            model.ExistingPhoto = member.Photo;
            return model;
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
                PlanName = current?.Plan.Name,
                Photo = member.Photo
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
            var uploaded = await UploadPhotoAsync(model.PhotoFile);
            if (model.PhotoFile is { Length: > 0 } && uploaded is null)
            {
                return MemberCommandResult.Fail("Photo must be a jpg or png file under 5 MB.");
            }

            var now = DateTime.Now;
            member.Photo = uploaded;
            member.JoinDate = now;
            member.CreatedAt = now;
            member.UpdatedAt = now;

            _members.Add(member);
            var created = await SaveAsync("Member added.");
            if (created.Error is not null && uploaded is not null)
            {
                _attachments.Delete(uploaded, AttachmentFolders.Members);
            }

            return created;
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

            var previous = member.Photo;
            var uploaded = await UploadPhotoAsync(model.PhotoFile);
            if (model.PhotoFile is { Length: > 0 } && uploaded is null)
            {
                return MemberCommandResult.Fail("Photo must be a jpg or png file under 5 MB.");
            }

            _mapper.Map(model, member);
            if (uploaded is not null)
            {
                member.Photo = uploaded;
            }

            member.UpdatedAt = DateTime.Now;
            var updated = await SaveAsync("Member updated.");
            if (updated.Success is not null && uploaded is not null && !string.IsNullOrEmpty(previous))
            {
                _attachments.Delete(previous, AttachmentFolders.Members);
            }

            if (updated.Error is not null && uploaded is not null)
            {
                _attachments.Delete(uploaded, AttachmentFolders.Members);
            }

            return updated;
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

            var photo = member.Photo;
            _members.Remove(member);
            var removed = await SaveAsync("Member removed.");
            if (removed.Success is not null && !string.IsNullOrEmpty(photo))
            {
                _attachments.Delete(photo, AttachmentFolders.Members);
            }

            return removed;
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

        private async Task<string?> UploadPhotoAsync(IFormFile? file)
        {
            if (file is null || file.Length == 0)
            {
                return null;
            }

            await using var stream = file.OpenReadStream();
            return await _attachments.UploadAsync(stream, file.FileName, AttachmentFolders.Members);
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
