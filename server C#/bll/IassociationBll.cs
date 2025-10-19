using dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bll
{
    public interface IassociationBll
    {
        public List<associationDto> getAll();
        public bool add(associationDto c);

        //פונקציה המקבלת קוד  סוג ארוע ושולפת את כל הקודים  שקשורות לארוע הזה
        public List<int> getbyIdTypeEvent(int idtypeEvent);
    }
}
