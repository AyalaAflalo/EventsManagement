using dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bll
{
    public interface IusersBll
    {
        public List<usersDto> getAll();
        public usersDto add(usersDto c);
        public usersDto ifUser(string nameUser, string mail);
    }
}
