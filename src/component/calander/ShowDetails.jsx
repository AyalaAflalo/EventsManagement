import * as React from 'react';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogActions from '@mui/material/DialogActions';
import DialogContent from '@mui/material/DialogContent';
import DialogTitle from '@mui/material/DialogTitle';
import swal from 'sweetalert';


export const  ShowDetails=(props)=> {
  
    const handleClose = () => {
        props.setOpen(false);
    };
    const send=()=>{
        if(props.type == 'PRIVATE' && props.event.title == "בעל עסק ביטל")
        {
          swal("אין אפשרות לעדכן את הפרטים כי בעל עסק ביטל את האירוע")
          return;
        }
        if(props.type == 'COMPANY' && props.event.title == "לקוח ביטל")
        {
          swal("אין אפשרות לעדכן את הפרטים כי הלקוח ביטל את האירוע")
          return;
        }
        props.openDialog(true)
        props.setOpen(false);
        
    }

    return (
        <React.Fragment>

            <Dialog
                open={props.open}
                onClose={handleClose}
            >
                <DialogTitle>פרטי האירוע</DialogTitle>
                <DialogContent>
                 {props.type == 'COMPANY' &&<div> <div>{props.userFirstName}  {props.userLastName}</div>
                  <div>{props.userMail}</div></div>}
                  {props.type == 'PRIVATE' && <div>{props.businessName}</div>}
                </DialogContent>
                <DialogActions>
                    <Button onClick={handleClose}>ביטול</Button>
                    <Button type="submit" onClick={send}>עדכון</Button>
                </DialogActions>
            </Dialog>
        </React.Fragment>
    );
}
