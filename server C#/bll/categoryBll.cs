using AutoMapper;
using dal.modules;
using dal;
using dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bll
{
    public class categoryBll : IcategoryBll
    {
        IcategoryDal idal;
        IMapper iMapper;
        public categoryBll(IcategoryDal idal)
        {
            this.idal = idal;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<myProfile>();
            });
            iMapper = config.CreateMapper();
        }

        public List<categoryDto> getAll()
        {
            List<Category> l = idal.getAll();
            return iMapper.Map<List<Category>, List<categoryDto>>(l);
        }

        public bool add(categoryDto c)
        {

            return idal.add(iMapper.Map<categoryDto, Category>(c));
        }
        public List<categoryDto> getAllCategorybyid(List<int?> lc)
        {
            var l = idal.getAll();
            List<categoryDto> k = new List<categoryDto>();
            foreach (var item in lc)
            {
                k.Add(iMapper.Map<Category, categoryDto>(l.FirstOrDefault(l => l.CategoryId == item)));
            }
            return k;
        }

        public categoryDto getById(int? id)
        {
            Category c=idal.getById(id);
            return iMapper.Map<Category, categoryDto>(c);
        }
    }
}
