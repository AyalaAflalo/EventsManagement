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
    public class associationBll:IassociationBll
    {
        IassociationDal idal;
        IMapper iMapper;
        public associationBll(IassociationDal idal)
        {
            this.idal = idal;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<myProfile>();
            });
            iMapper = config.CreateMapper();
        }

        public List<associationDto> getAll()
        {
            List<Association> l = idal.getAll();
            return iMapper.Map<List<Association>, List<associationDto>>(l);
        }


        //פונקציה המקבלת קוד  סוג ארוע ושולפת את כל הקודים של בעלי הארוע ששיכים לסוג ארוע שקשורות לארוע הזה
        public List<int> getbyIdTypeEvent(int idtypeEvent)
        {
            
            //שליפת כל הקישורים
            List<Association> list = idal.getAll();
            if(list.Count == 0) 
                return null;
            List<associationDto> l = iMapper.Map<List<Association>, List<associationDto>>(list);

            //הגדרת רשימת קטגוריות
            List<int> lc = new List<int>();

            foreach (var item in l)
            {
                if (item.EventId == idtypeEvent)
                {
                    int h = item.BusinessId;

                    lc.Add(h);

                }
            }
            return lc;
        }



        //___________________________
        public bool add(associationDto c)
        {

            return idal.add(iMapper.Map<associationDto, Association>(c));
        }

        //פונקציה המקבלת קוד  סוג ארוע ושולפת את כל הקודים של בעלי הארוע ששיכים לסוג ארוע שקשורות לארוע הזה
        //public List<int> getbyIdTypeEvent(int idtypeEvent)
        //{
        //    //הגדרת רשימת קטגוריות
        //    List<int> lc = new List<int>();
        //    //שליפת כל הקישורים
        //    List<Association> list = idal.getAll();
        //    List<associationDto> l = iMapper.Map<List<Association>, List<associationDto>>(list);
        //    foreach (var item in l)
        //    {
        //        if (item.EventId == idtypeEvent)
        //        {
        //            int h = item.BusinessId;

        //            lc.Add(h);

        //        }
        //    }
        //    return lc;
        //}
    }
}
