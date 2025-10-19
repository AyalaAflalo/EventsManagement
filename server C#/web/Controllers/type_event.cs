using bll;
using dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class type_event : ControllerBase
    {
        Itype_eventBll itype_event;
        public type_event(Itype_eventBll itype_event)
        {
            this.itype_event = itype_event;
        }
        [HttpGet("GetALL")]
        public ActionResult<List<type_eventDto>> GetAll()
        {
            return Ok(itype_event.getAll());
        }
        [HttpPost("add")]
        public ActionResult<bool> add(type_eventDto c)
        {
            return Ok(itype_event.add(c));
        }
    }
}
