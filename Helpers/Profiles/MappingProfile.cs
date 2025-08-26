using AutoMapper;
using ODC.Models;

namespace ODC.Helpers.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            //User
            CreateMap<User, UserDto>();

            //EkgReports
            CreateMap<EkgReport, EkgReportDto>();

            //Prompt
            CreateMap<Prompt, PromptDto>();
        }
    }
}
