using AutoMapper;
using SoruCevapPortali.Models;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Category, CategoryModel>().ReverseMap();
            CreateMap<Question, QuestionModel>();
            CreateMap<Answer, AnswerModel>();
            CreateMap<AppUser, UserModel>().ReverseMap();
            CreateMap<AppRole, RoleModel>().ReverseMap();
        }
    }
}
