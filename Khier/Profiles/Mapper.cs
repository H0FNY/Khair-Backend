using AutoMapper;
using Khier.DTO;
using Khier.Models;
using System.Linq;

namespace Khier.Profiles
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<CaseEntityAddDTO, CaseEntity>().AfterMap((src, des) =>
            {
                des.Name = src.Name;
                des.SSNID = src.SSNID;
                des.Address = src.Address;
                des.Education = src.Education;
                des.Work = src.Work;
                des.Status = src.Status;
                des.Notes = src.Notes;
                des.Need = src.Need;
                des.Category = src.Category;
                des.UserId = src.UserId;
            });

            CreateMap<FamiliesAddDTO, Families>().AfterMap((src, des) =>
            {
                des.Name = src.Name;
                des.SSNID = src.SSNID;
                des.Relation = src.Relation;
                des.Education = src.Education;
                des.Work = src.Work;
                des.Status = src.Status;
                des.Notes = src.Notes;
            });

            // map Families model to FamilyCardDTO
            CreateMap<Families, FamilyCardDTO>().AfterMap((src, des) =>
            {
                des.Id = src.Id;
                des.Name = src.Name;
                des.SSNID = src.SSNID;
                des.Relation = src.Relation;
                des.Education = src.Education;
                des.Work = src.Work;
                des.Status = src.Status;
                des.Notes = src.Notes;
            });

            CreateMap<CaseEntity, CaseEntityCardDTO>().AfterMap((src, des) =>
            {
                des.Id = src.Id;
                des.Name = src.Name;
                des.Address = src.Address;
                des.Education = src.Education;
                des.Work = src.Work;
                des.Status = src.Status;
                des.Category = src.Category;
                des.FamilyCount = src.Families.Count;
                des.CreatedAt = src.CreatedAt;
                des.UpdatedAt = src.UpdatedAt;
                des.UserId = src.UserId;
                des.UserName = src.User.Name;
                des.ProfileImageUrl = src.User.ProfileImageUrl;
            });

            // detailed profile mapping
            CreateMap<CaseEntity, CaseEntityProfileDTO>()
                .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id))
                .ForMember(d => d.Name, opt => opt.MapFrom(s => s.Name))
                .ForMember(d => d.SSNID, opt => opt.MapFrom(s => s.SSNID))
                .ForMember(d => d.Address, opt => opt.MapFrom(s => s.Address))
                .ForMember(d => d.Education, opt => opt.MapFrom(s => s.Education))
                .ForMember(d => d.Work, opt => opt.MapFrom(s => s.Work))
                .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status))
                .ForMember(d => d.Notes, opt => opt.MapFrom(s => s.Notes))
                .ForMember(d => d.Need, opt => opt.MapFrom(s => s.Need))
                .ForMember(d => d.Category, opt => opt.MapFrom(s => s.Category))
                .ForMember(d => d.CreatedAt, opt => opt.MapFrom(s => s.CreatedAt))
                .ForMember(d => d.UpdatedAt, opt => opt.MapFrom(s => s.UpdatedAt))
                .ForMember(d => d.UserId, opt => opt.MapFrom(s => s.UserId))
                .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.User.Name))
                .ForMember(d => d.ProfileImageUrl, opt => opt.MapFrom(s => s.User.ProfileImageUrl))
                .ForMember(d => d.Houses, opt => opt.MapFrom(s => s.House))
                .ForMember(d => d.Families, opt => opt.MapFrom(s => s.Families))
                .ForMember(d => d.Incomes, opt => opt.MapFrom(s => s.Incomes))
                .ForMember(d => d.Phones, opt => opt.MapFrom(s => s.Phones))
                .ForMember(d => d.Aids, opt => opt.MapFrom(s => s.Aids))
                .ForMember(d => d.Spends, opt => opt.MapFrom(s => s.Spends))
                .ForMember(d => d.Images, opt => opt.MapFrom(s => s.Images.Select(i => new ImageDTO { Id = i.Id, ImageUrl = i.ImageUrl }).ToList()));

            CreateMap<HouseAddDTO, House>().AfterMap((src, des) =>
            {
                des.IsRented = src.IsRented;
                des.RentAmount = src.RentAmount;
                des.Notes = src.Notes;
            });
            CreateMap<House, HouseCardDTO>().AfterMap((src, des) =>
            {
                des.Id = src.Id;
                des.IsRented = src.IsRented;
                des.RentAmount = src.RentAmount;
                des.Notes = src.Notes;
            });
            CreateMap<IncomeAddDTO, Income>().AfterMap((src, des) =>
            {
                des.Value = src.Value;
                des.Notes = src.Notes;
            });
             CreateMap<Income, IncomeCardDTO>().AfterMap((src, des) =>
             {
                 des.Id = src.Id;
                 des.Value = src.Value;
                 des.Notes = src.Notes;
             });
            CreateMap<PhoneAddDTO, Phone>().AfterMap((src, des) =>
            {
                des.PhoneNumber = src.PhoneNumber;
            });
            CreateMap<Phone, PhoneCardDTO>().AfterMap((src, des) =>
            {
                des.Id = src.Id;
                des.PhoneNumber = src.PhoneNumber;
            });
            CreateMap<AidAddDTO, Aid>().AfterMap((src, des) =>
            {
                des.Description = src.Description;
                des.Notes = src.Notes;
            });
            CreateMap<Aid, AidCardDTO>().AfterMap((src, des) =>
            {
                des.Id = src.Id;
                des.Description = src.Description;
                des.Notes = src.Notes;
                des.UserId = src.UserId;
                des.UserName = src.User.Name;
                des.ProfileImageUrl = src.User.ProfileImageUrl;
                des.CaseEntityId = src.CaseEntityId;
                des.CaseEntityName = src.CaseEntity.Name;
            });
            CreateMap<SpendAddDTO, Spend>().AfterMap((src, des) =>
            {
                des.Value = src.Value;
                des.Notes = src.Notes;
            });
            CreateMap<Spend, SpendCardDTO>().AfterMap((src, des) =>
            {
                des.Id = src.Id;
                des.Value = src.Value;
                des.Notes = src.Notes;
            });
            CreateMap<User,UserProfileDTO>().AfterMap((src, des) =>
            {
                des.Id = src.Id;
                des.Username = src.UserName;
                des.Name = src.Name;
                des.Phone = src.PhoneNumber;
                des.Address = src.Address;
                des.ProfileImageUrl = src.ProfileImageUrl;
            });
        }
    }
}
