import React, { useEffect, useState } from "react";
import { Calendar, momentLocalizer } from "react-big-calendar";
import moment from "moment";
import events from "./events";
import "react-big-calendar/lib/css/react-big-calendar.css";
import { useParams } from "react-router";
import { addEvent, getById, getByManagerId, updateEventAxios } from "../../redux/axios/seting_event";
import { DialogRadioGroup } from "./DialogRadioGroup";
import { useSelector } from "react-redux";
import { ShowDetails } from "./ShowDetails";



moment.locale("en-GB");
const localizer = momentLocalizer(moment);

export const MyCalendarCompany=() => {

  const [eventsData, setEventsData] = useState([]);

  const params = useParams()

  const [openDialog, setOpenDialog] = React.useState(false);
  const [openDetails, setOpenDetails] = React.useState(false);
  const [title, setTitle] = useState("")
  const [eventDay, setEventDay] = useState()
  const handleOpenDialog=(value)=>{
    setOpenDialog(value)
  }
  const handleOpenDetails=(value)=>{
    setOpenDetails(value)
  }
  const changeTitle=(value)=>{
    setTitle(value)
  }

  useEffect(() => {
    getByManagerId(params['id'])
      .then(x => {
        const adapterEvents = x.data.map(e => (e!=null && e.settingDate!=null &&  e.settingHour!=null&&e.settingHourEnd!=null&&
         {
            id: e.settingId,
            title: e.settingStatus,
            start: new Date(e.settingDate.slice(0,4), e.settingDate.slice(5,7)-1, e.settingDate.slice(8,10), e.settingHour.slice(0,2), e.settingHour.slice(3,5)),
            end: new Date(e.settingDate.slice(0,4), e.settingDate.slice(5,7)-1, e.settingDate.slice(8,10), e.settingHourEnd.slice(0,2), e.settingHourEnd.slice(3,5)),
            userFirstName:e.userFirstName,
            userLastName:e.userLastName,
            userMail:e.userMail
          }
        ))
        console.log(adapterEvents);
        setEventsData(adapterEvents)
      }).catch(x => {
        console.log("Error in load data event");
        console.log(x);
      })
  }, [title, eventsData])

  const handleSelect = (e) => {
    setOpenDetails(true)
    console.log(e);
    setEventDay(e)
  }

  const updateEvent=(e)=>{
    console.log(e.start);
    console.log(e.end);
    if (title != "") {
      setEventsData([
        ...eventsData,
        {
          id: e.id,
          title: title,
          start: new Date(e.start),
          end: new Date(e.start),
          userFirstName:e.userFirstName,
          userLastName:e.userLastName,
          userMail:e.userMail
        }
      ])
      
    updateEventAxios(e.id, title)
    setTitle("")
    
    };
    
  }

  const eventStyleGetter = (event, start, end, isSelected) => {
    console.log(event);
    var backgroundColor
    if (event.title == 'ממתין לאישור')
      backgroundColor = '#4A3CC8'
    else if (event.title == 'אושר')
      backgroundColor = '#4FF065'
    else if (event.title == 'לקוח ביטל' || event.title == 'בעל עסק ביטל')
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
        onSelectEvent={handleSelect}
        eventPropGetter={eventStyleGetter}
      />
      { openDialog && eventDay &&
        <DialogRadioGroup setOpen={handleOpenDialog} event={eventDay} type={"COMPANY"}
        open={openDialog} title={title} setTitle={changeTitle} changeNewEvent={updateEvent}/>
      }
       { openDetails && eventDay &&
       <ShowDetails  setOpen={handleOpenDetails}  type={"COMPANY"} event={eventDay}
       open={openDetails} openDialog={handleOpenDialog} userFirstName={eventDay.userFirstName} userLastName={eventDay.userLastName}
       userMail={eventDay.userMail}/>
       }
    </div>
  );
}
