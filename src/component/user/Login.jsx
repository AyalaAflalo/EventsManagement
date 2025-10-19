import * as React from 'react';
import Box from '@mui/material/Box';
import TextField from '@mui/material/TextField';
import Button from '@mui/material/Button';
import { useState } from 'react';
import { getUserByNameEmail } from '../../redux/axios/userAxios';
import swal from 'sweetalert'
import { useNavigate } from 'react-router';
import { setCurrentUser, setCurrentUserBusiness, setIsUserBusiness } from '../../redux/action/userAction';
import { useDispatch } from 'react-redux';
import { isBussiness } from '../../redux/axios/businessOwner';

export default function Login() {

    const [User, setUser] = new useState({})
    const nav = useNavigate()

    const dispatch = useDispatch()

    const check = () => {
        debugger
        getUserByNameEmail(User.firstName,User.email).then(x => {
            debugger
            if (x.data) {
                dispatch(setCurrentUser(x.data))
                isBussiness(x.data.userId).then(y => {
                    if (y.data) {
                        dispatch(setIsUserBusiness(true))
                        dispatch(setCurrentUserBusiness(y.data))
                        swal("בעל עסק", "שלום וברכה", "success");
                        nav(`/MyCalendarCompany/${x.data.userId}`)
                    }
                    else
                        {
                        swal("לקוח רגיל", "שלום וברכה", "success");
                        nav('/home')
                        }
                })
                
            }
            else {
                swal("אינך רשום במערכת", " עבור להרשמה", "error");
                dispatch(setCurrentUser({}))
                nav('/register')
            }
        })

    }
    return (
        <Box
            component="form"
            sx={{
                '& > :not(style)': { m: 1, width: '25ch' },
            }}
            noValidate
            autoComplete="off"
        >

            <TextField id="outlined-basic" label="שם פרטי" variant="outlined" onChange={(e) => setUser({ ...User, firstName: e.target.value })} /><br></br>
            <TextField id="outlined-basic" label="שם משפחה" variant="outlined" onChange={(e) => setUser({ ...User, lastName: e.target.value })} /><br></br>
            <TextField id="outlined-basic" label="מייל" variant="outlined" onChange={(e) => setUser({ ...User, email: e.target.value })} /> <br></br>
            <Button variant="outlined" onClick={() => { check() }}>שלח</Button>
        </Box>
    );
}