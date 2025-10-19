using bll;
using dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class association : ControllerBase
    {
        IassociationBll iassociation;
        Ibusiness_ownerBll Ibusiness_ownerBll;
        IcategoryBll IcategoryBll;
        public association(IassociationBll iassociation, Ibusiness_ownerBll Ibusiness_ownerBll, IcategoryBll IcategoryBll)
        {
            this.iassociation = iassociation;
            this.Ibusiness_ownerBll = Ibusiness_ownerBll;
            this.IcategoryBll = IcategoryBll;   
        }
        [HttpGet("GetALL")]
        public ActionResult<List<associationDto>> GetAll()
        {
            return Ok(iassociation.getAll());
        }



        [HttpPost("add")]
        public ActionResult<bool> add(associationDto c)
        {
            return Ok(iassociation.add(c));
        }




        [HttpGet("getbyIdTypeEvent/{idtypeEvent}")]

        public ActionResult<List<categoryDto>> getbyIdTypeEvent(int idtypeEvent)
        {
            //קודים של כל בעלי העסקים הקשורים לסוג ארוע הזה
            List<int> ids = iassociation.getbyIdTypeEvent(idtypeEvent);
            //קודים של כל הקטגוריות
            List<categoryDto> idc=null;
            if (ids != null) {
                 idc =Ibusiness_ownerBll.getAllcategoryId(ids); 
            }
            //return Ok(IcategoryBll.getAllCategorybyid(idc));
            return Ok(idc);

        }



        //שלפנו את כל הקטגוריות של הארועים ונתוכם שלפנו את כל הקטגוריות שקשורות לאירוע זה 
        //כעת שליפת אנשי העסקים שקשורים לאותה קטגוריה ספציפית
        [HttpGet("getbusinessName/{idCategory}")]
        public ActionResult<List<businessownerDto>> getbusinessName(int idCategory)
        {

            return Ok(Ibusiness_ownerBll.getAllbusinessName(idCategory));

        }


    }
}
