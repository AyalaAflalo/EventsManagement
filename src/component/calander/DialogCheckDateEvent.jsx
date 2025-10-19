import * as React from 'react';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogActions from '@mui/material/DialogActions';
import { DialogContentText, DialogTitle } from '@mui/material';

export const  DialogCheckDateEvent=(props)=> {
  

    const handleClose = () => {
        props.setOpen(false) 
        props.send(false)
    };
    const send=()=>{
       props.send(true)
       props.setOpen(false) 
    }

    return (
        <React.Fragment >

            <Dialog
                open={props.open}
                onClose={handleClose}
                
            >
                 <DialogTitle style={{fontSize:"25px"}}>וודא את תאריך האירוע</DialogTitle>
                <DialogContentText style={{margin: 15}}>
                   
                    המערכת מצאה כי יש לך כבר אירוע בתראיך אחרת: ביום {props.dateFind.slice(0,10)} 
                    <br/> 
                    האם הינך בטוח שברצונך לקבוע את האירוע במועד שבחרתם 
              
                </DialogContentText>
                <DialogActions>
                    <Button onClick={handleClose}>לא</Button>
                    <Button type="submit" onClick={send}>כן</Button>
                </DialogActions>
            </Dialog>
        </React.Fragment>
    );
}
