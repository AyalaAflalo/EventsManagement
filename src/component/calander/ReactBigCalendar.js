import React, { useEffect, useState } from "react";
import { Calendar, momentLocalizer } from "react-big-calendar";
import moment from "moment";
import events from "./events";
import 'react-big-calendar/lib/css/react-big-calendar.css'
import { useParams } from "react-router";
import { addEvent, getById, haveAEvent } from "../../redux/axios/seting_event";
import { DialogRadioGroup } from "./DialogRadioGroup";
import { useSelector } from "react-redux";
import swal from "sweetalert";
import { DialogCheckDateEvent } from "./DialogCheckDateEvent";

moment.locale("en-GB");
const localizer = momentLocalizer(moment);

export default function ReactBigCalendar() {
  let currentUser=useSelector(x=>x.UserReducer.currentUser)

  const [eventsData, setEventsData] = useState(events);

  const params = useParams()
  const [list, setList] = useState([]);
  const[checkDateEvent, setCheckDateEvent] = useState(false)
  const [openDialog, setOpenDialog] = React.useState(false);
  const [title, setTitle] = useState("")
  const [eventDay, setEventDay] = useState()
  const[dateFind, setDateFind] = useState()

  const handleOpenDialogCheckDate=(value)=>{
    setCheckDateEvent(value)
  }
  const handleOpenDialog=(value)=>{
    setOpenDialog(value)
  }
  const changeTitle=(value)=>{
    setTitle(value)
  }

  const notConnect=()=>{
    swal("אין אפשרות לקבוע אירוע כשאתה לא מחובר", "", "error")
  }

  useEffect(() => {
    getById(params['id'])
      .then(x => {
       
        const adapterEvents = x.data.map(e => ( e!=null && e.settingDate!=null &&  e.settingHour!=null&&e.settingHourEnd!=null&&
          {
            id: e.settingId,
            title: e.settingStatus == "בעל עסק ביטל" || e.settingStatus == "לקוח ביטל"? "בוטל":e.settingStatus,
            start: new Date(e.settingDate.slice(0,4), e.settingDate.slice(5,7)-1, e.settingDate.slice(8,10), e.settingHour.slice(0,2), e.settingHour.slice(3,5)),
            end: new Date(e.settingDate.slice(0,4), e.settingDate.slice(5,7)-1, e.settingDate.slice(8,10), e.settingHourEnd.slice(0,2), e.settingHourEnd.slice(3,5)),
          }
        ))
        setEventsData(adapterEvents)
      }).catch(x => {
        console.log("Error in load data event");
        console.log(x);
      })
     
  }, [eventsData])

  const handleSelect = (e) => {
    setEventDay(e)
    const isEventExists = eventsData.some(event =>
      moment(e.start).isBetween(moment(event.start), moment(event.end), null, '[]')
    );
    if(isEventExists)
    {
      swal("אין אפשרות לקבוע אירוע בשעה זו כי הוא כבר תפוס", "", "warning")
      return
    }
    haveAEvent(currentUser.userId ).then(x => {
      console.log(x.data);
      if(x.data != false)
        {         

          if(x.data &&( x.data.settingDate.slice(0,4)!= e.start.getFullYear() 
          || x.data.settingDate.slice(5,7)!= e.start.getMonth()+1 
        || x.data.settingDate.slice(8,10)!= e.start.getDate()))
          {  console.log(new Date(x.data.settingDate.slice(0,10) ));
            setCheckDateEvent(true)
            setDateFind(x.data.settingDate)
        }
        }
      

    })  
    setOpenDialog(true)
   

  }

  const addNewEvent=(e)=>{
    let today = new Date()
    if (e.start < today)
    {  
      swal("אין אפשרות לבחור אירוע בתאריך שעבר", "", "warning")
      return;
    }
    console.log(e.start);
    console.log(e.end);
    if (title != "") {
      setEventsData([
        ...eventsData,
        {
          id: 100 + Math.random() * (100000 - 100),
          title: title,
          start: new Date(e.start),
          end: new Date(e.end)
        }
      ])
    
      
    addEvent({ businessId: params['id'], settingStatus: title, settingAllDay: true, settingDate: e.start, settingHourEnd: e.end.toTimeString().slice(0, 5), settingHour: e.start.toTimeString().slice(0, 5), userId: currentUser.userId })
    setTitle("")
    
    };
    
  }

  const eventStyleGetter = (event, start, end, isSelected) => {
    var backgroundColor
    if (event.title == 'ממתין לאישור')
      backgroundColor = '#4A3CC8'
    else if (event.title == 'אושר')
      backgroundColor = '#4FF065'
    else if (event.title == 'בוטל')
      backgroundColor = '#E43057'
    var style = {
      backgroundColor: backgroundColor,
      borderRadius: '5px',
      opacity: 0.8,
      color: 'black',
      border: '3px',
      display: 'block'
    };
    return {
      style: style
    };
  }

  return (
    <div className="App"  style={{height:"110vh"}}>
      <Calendar
        views={["month", "day", "agenda", "week"]}
        selectable
        rtl
        localizer={localizer}
        defaultDate={new Date()}
        defaultView="week"
        events={eventsData}
        onSelectSlot={currentUser.userId? handleSelect : notConnect}
        eventPropGetter={eventStyleGetter}
      />
      { openDialog && eventDay &&
        <DialogRadioGroup setOpen={handleOpenDialog} event={eventDay} type={"CATALOG"}
        open={openDialog} title={title} setTitle={changeTitle} changeNewEvent={addNewEvent}/>
      }
      {checkDateEvent && dateFind &&
      <DialogCheckDateEvent setOpen={handleOpenDialogCheckDate} type={"CATALOG"} dateFind={dateFind}
      open={openDialog} send={handleOpenDialog}/>
      }
    </div>
  );
}
