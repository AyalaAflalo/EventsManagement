import * as React from 'react';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogActions from '@mui/material/DialogActions';
import DialogContent from '@mui/material/DialogContent';
import DialogTitle from '@mui/material/DialogTitle';
import Radio from '@mui/material/Radio';
import RadioGroup from '@mui/material/RadioGroup';
import FormControlLabel from '@mui/material/FormControlLabel';
import FormControl from '@mui/material/FormControl';
import { removeEvent } from '../../redux/axios/seting_event';


export const  DialogRadioGroup=(props)=> {
    const today = new Date()
    const handleChange =(event)=>{
        props.setTitle(event.target.value)

    }
    const addDays=(date, num)=>{
        var newDate = new Date(date)
        newDate.setDate(date.getDate() + num)
        return newDate
    }
    const handleClose = () => {
        props.setOpen(false);
        props.setTitle("")

    };
    const send=()=>{
        props.changeNewEvent(props.event)
        props.setOpen(false);
    }
    const remove=()=>{
        removeEvent(props.event.id)
        props.setOpen(false);
    }
    return (
        <React.Fragment>

            <Dialog
                open={props.open}
                onClose={handleClose}
            >
                <DialogTitle>בחר את סטטוס האירוע</DialogTitle>
                <DialogContent>
                    <FormControl>
                        <RadioGroup
                            aria-labelledby="demo-radio-buttons-group-label"
                            name="radio-buttons-group"
                            value={props.title}
                            onChange={handleChange}
                        >
                            <FormControlLabel value="ממתין לאישור" control={<Radio />} label="ממתין לאישור" />
                        {addDays(props.event.start, -7) > today && props.type=='PRIVATE' &&  <FormControlLabel value="לקוח ביטל" control={<Radio />} label="לקוח ביטל" />}
                        {addDays(props.event.start, -7) > today && props.type=='COMPANY' &&  <FormControlLabel value="בעל עסק ביטל" control={<Radio />} label="בעל עסק ביטל" />}
                        {addDays(props.event.start, -7) <= today && <div>יש אפשרות לבטל אירוע עד שבוע לפני בלבד</div>}
                         {props.type!='PRIVATE' && props.type != "CATALOG" &&  <FormControlLabel value="אושר" control={<Radio />} label="אושר" />}
                        </RadioGroup>
                        { props.type=='COMPANY' && (props.event.title == "לקוח ביטל" || props.event.title =="בעל עסק ביטל") && <Button variant="outlined" onClick={remove}>מחיקת האירוע מכלל הלוח אירועים</Button>}
                    </FormControl>

                </DialogContent>
                <DialogActions>
                    <Button onClick={handleClose}>ביטול</Button>
                    <Button type="submit" onClick={send}>אישור</Button>
                </DialogActions>
            </Dialog>
        </React.Fragment>
    );
}
