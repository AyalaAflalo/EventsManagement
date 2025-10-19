using bll;
using dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class business_owner : ControllerBase
    {

        Ibusiness_ownerBll ibusiness_Owner;
        public business_owner(Ibusiness_ownerBll ibusiness_Owner)
        {
            this.ibusiness_Owner = ibusiness_Owner;
        }
        [HttpGet("GetALL")]
        public ActionResult<List<businessownerDto>> GetAll()
        {
            return Ok(ibusiness_Owner.getAll());
        }

        [HttpGet("GetById/{id}")]
        public ActionResult<List<businessownerDto>> GetById(int id)
        {
            return Ok(ibusiness_Owner.getbyidCategory(id));
        }
        [HttpPost("add")]
        public ActionResult<bool> add(businessownerDto c)
        {
            return Ok(ibusiness_Owner.add(c));
        }
        [HttpGet("IsById/{id}")]
        public ActionResult<bool> IsById(int id)
        {
            return Ok(ibusiness_Owner.ifBusinessowner(id));
        }
        [HttpGet("getByName/{name}")]
        public ActionResult<int> getByName(string name)
        {
            return Ok(ibusiness_Owner.getByName(name));
        }
    }
}
