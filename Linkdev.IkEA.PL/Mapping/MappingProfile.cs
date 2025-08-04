using AutoMapper;
using Linkdev.IKEA.BLL.Dtos.DepartmentsDTOs;

namespace Linkdev.IkEA.PL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region DepartmentProfile

            CreateMap<DepartmentDetails, UpdatedDepartmentDTOs>();

            #endregion
        }
    }
}
