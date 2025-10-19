using bll;
using dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class settingEvent : ControllerBase
    {
        IsettingEventBll isettingEvent;
        public settingEvent(IsettingEventBll isettingEvent)
        {
            this.isettingEvent = isettingEvent;
        }
        [HttpGet("GetALL")]
        public ActionResult<List<settingEventDto>> GetAll()
        {
            return Ok(isettingEvent.getAll());
        }
        [HttpPost("add")]
        public ActionResult<bool> add(settingEventDto c)
        {
            return Ok(isettingEvent.add(c));
        }
        [HttpPost("update/{id}/{status}")]
        public ActionResult<bool> update(int id, string status)
        {
            return Ok(isettingEvent.update(id, status));
        }


        [HttpGet("getById/{id}")]
        //מקבל קוד עסק ושולף את כל הארועים שלו
        public ActionResult<settingEventDto> getById(int id)
        {
            return Ok(isettingEvent.getById(id));
        }
        [HttpGet("getByManagerId/{id}")]
        //מקבל קוד בעל עסק ושולף את כל הארועים שלו
        public ActionResult<settingEventDto> getByManagerId(int id)
        {
            return Ok(isettingEvent.getByManagerId(id));
        }
        [HttpGet("getByUserId/{id}")]
        //מקבל קוד משתמש ושולף את כל הארועים שלו
        public ActionResult<settingEventDto> getByUserId(int id)
        {
            return Ok(isettingEvent.getByUserId(id));
        }
        //בודק האם יש למשתמש כבר אירוע
        [HttpGet("HaveSettingEvent/{id}")]
        public ActionResult<settingEventDto> HaveSettingEvent(int id)
        {
            settingEventDto? settingEvent = isettingEvent.HaveSettingEvent(id);
            if(settingEvent != null) 
                return Ok(settingEvent);
            return Ok(false);
        }
        //מחיקת אירוע
        [HttpDelete("Remove/{eventId}")]
        public ActionResult<bool> DeleteSettingEvent(int eventId) 
        {
            bool flag = isettingEvent.remove(eventId);
            return Ok(flag); 
        }
    }
}
