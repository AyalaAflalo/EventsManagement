using bll;
using dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class category : ControllerBase
    {
        IcategoryBll icategory;
        public category(IcategoryBll icategory)
        {
            this.icategory = icategory;
        }
        [HttpGet("GetALL")]
        public ActionResult<List<categoryDto>> GetAll()
        {
            return Ok(icategory.getAll());
        }
        [HttpPost("add")]
        public ActionResult<bool> add(categoryDto c)
        {
            return Ok(icategory.add(c));
        }
    }
}
