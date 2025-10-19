using bll;
using dal.modules;
using dto;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class users : ControllerBase
    {
        IusersBll iusers;
        Ibusiness_ownerBll ibusiness_OwnerBll;
        public users(IusersBll iusers, Ibusiness_ownerBll ibusiness_OwnerBll)
        {
            this.iusers = iusers;
            this.ibusiness_OwnerBll = ibusiness_OwnerBll;
        }
        [EnableCors]
        [HttpGet("GetALL")]
        public ActionResult<List<usersDto>> GetAll()
        {
            return Ok(iusers.getAll());
        }
        [HttpPost("add")]
        public ActionResult<usersDto> add(usersDto c)
        {
            return Ok(iusers.add(c));
        }
        //זימון 2 הפונקציות שכתבנו  
        [HttpGet("login/{name}/{mail}")]
        
        public ActionResult<usersDto> login(string name,string mail)
        {
           usersDto iduser= iusers.ifUser(name,mail);
            return Ok(iduser);

        }
       
    }
}
