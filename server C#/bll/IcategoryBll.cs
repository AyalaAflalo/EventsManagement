using dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bll
{
    public interface IcategoryBll
    {
        public List<categoryDto> getAll();
        public bool add(categoryDto c);
        public List<categoryDto> getAllCategorybyid(List<int?> lc);
        public categoryDto getById(int? id);

    }
}
