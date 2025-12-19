using GymManagmentBLL.Services.Interface;
using GymManagmentBLL.ViewModels.MemberViewModel;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.classes
{
    internal class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Membership> _membershipRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IGenericRepository<HealthRecord> _healthRecordRepository;

        public MemberService(IGenericRepository<Member> MemberRepository,
            IGenericRepository<Membership> membershipRepository ,
            IPlanRepository planRepository ,
            IGenericRepository<HealthRecord> healthRecordRepository

            )
        {

            _memberRepository = MemberRepository;
           _membershipRepository = membershipRepository;
           _planRepository = planRepository;
           _healthRecordRepository = healthRecordRepository;
        }

        public bool CreateMember(CreateMemberViewModel createMember)
        {
            try
            {
                //check f email is exist
                var emailExist = _memberRepository.GetAll(x => x.Email == createMember.Email).Any();
                //check if phone is exist
                var phoneExist = _memberRepository.GetAll(x => x.phone == createMember.Phone).Any();
                if (emailExist || phoneExist)
                    return false;
                var member = new Member()
                {
                    Name = createMember.Name,
                    Email = createMember.Email,
                    phone = createMember.Phone,
                    Gender = createMember.Gender,
                    //DateOfBirth = createMember.DateOfBirth,
                    Address = new Address()
                    {
                        BuldingNumber = createMember.BuildingNumber,
                        City = createMember.City,
                        Street = createMember.Street
                    },
                    HealthRecord = new HealthRecord()
                    {
                        BloodType = createMember.HealthRecord.BloodType,
                        Height = createMember.HealthRecord.Height,
                        weight = createMember.HealthRecord.Weight,
                        note = createMember.HealthRecord.Note
                    }

                };
                return _memberRepository.Add(member) > 0;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public IEnumerable<MemberViewModel> GetAllMember()
        {
            var Members = _memberRepository.GetAll();
            if (Members is null || !Members.Any()) return [];

            #region way 01
            //var MemberViewModel = new List<MemberViewModel>();

            //foreach (var Member in Members)
            //{
            //    var memberviewmodel = new MemberViewModel()
            //    {
            //        Id = Member.Id,
            //        Name = Member.Name,
            //        Email= Member.Email,
            //        photo=Member.photo,
            //        Phone=Member.phone,
            //        Gender= Member.Gender.ToString()
            //    };
            //    MemberViewModel.Add(memberviewmodel);
            //} 
            #endregion
            var MemberViewModel = Members.Select(  member => new MemberViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                photo = member.photo,
                Phone = member.phone,
                Gender = member.Gender.ToString()
            });
            return MemberViewModel;
        }

        public MemberViewModel? GetMemberDetails(int MemberId)
        {
            var Member = _memberRepository.GetById(MemberId);
            if (Member is null) return null;
            var viewmodel = new MemberViewModel()
            {
                Id = Member.Id,
                Name = Member.Name,
                Email = Member.Email,
                photo = Member.photo,
                Phone = Member.phone,
                Gender = Member.Gender.ToString(),
                DateOfBirth = Member.DateOfBirth.ToString("dd/MM/yyyy"),
                Address = $"{Member.Address.BuldingNumber}, {Member.Address.Street}, {Member.Address.City}",
                

            };
            
            //active membership
            var ActiveMembership = _membershipRepository.GetAll(x => x.MemberId == Member.Id && x.Status=="Active").FirstOrDefault();
            if (ActiveMembership != null)
            {
                viewmodel.MembershipStartDate = ActiveMembership.CreatedAt.ToShortDateString();
                viewmodel.MembershipEndDate = ActiveMembership.EndDate.ToString("dd/MM/yyyy");
                var plan = _planRepository.GetPlaneById(ActiveMembership.PlanId);
                viewmodel.PlaneName = plan?.Name;

            }
            return viewmodel;
        }

        public HealthRecord? GetMemberHealthRecord(int MemberId)
        {
            var MemberHealthRecord = _memberRepository.GetById(MemberId);
            if (MemberHealthRecord is null) return null;
            return new HealthRecord()
            {
                BloodType = MemberHealthRecord.HealthRecord.BloodType,
                Height = MemberHealthRecord.HealthRecord.Height,
                weight = MemberHealthRecord.HealthRecord.weight,
                note = MemberHealthRecord.HealthRecord.note
            };
        }
    }
}