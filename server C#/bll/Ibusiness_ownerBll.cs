using dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bll
{
    public interface Ibusiness_ownerBll
    {
        public List<businessownerDto> getAll();
        public bool add(businessownerDto c);
        public List<businessownerDto> getbyidCategory(int id);
        public Boolean ifBusinessowner(int idmanager);
        public List<categoryDto> getAllcategoryId( List<int> idbusiness);
        public List<businessownerDto> getAllbusinessName(int idCategory);
        public businessownerDto getById(int id);
        public int getByName(string name);

    }
}
