import * as React from 'react';
import Box from '@mui/material/Box';
import TextField from '@mui/material/TextField';
import Button from '@mui/material/Button';
import Checkbox from '@mui/material/Checkbox';
import FormControlLabel from '@mui/material/FormControlLabel';
import { useState } from 'react';
import { adduser } from '../../redux/axios/userAxios';
import swal from 'sweetalert'
import { useEffect } from 'react';
import { getAllCategory } from '../../redux/axios/category';
import { Label, PhotoCamera } from '@mui/icons-material';
import { useNavigate } from 'react-router';
import { getAllEventType } from '../../redux/axios/eventTypeAxios';
import MultipleSelectChip from './MultiSelect';
import { setCurrentUser, setCurrentUserBusiness, setIsUserBusiness } from '../../redux/action/userAction';
import { useDispatch } from 'react-redux';
import { addbussines } from '../../redux/axios/businessOwner';
import { IconButton } from '@mui/material';
import { validFname, validLname, validMail, validPhone } from './validations';

export default function Register() {

    const [isBuss, setIsBuss] = useState(false)
    const [isusernormal, setisusernormal] = useState(true)
    const [User, setUser] = useState({})
    const [bussines, setbussines] = useState({})
    const [idmanager, setidmanager] = useState(0)
    const [listcategori, setlistcategori] = useState([])
    const [listEventTypes, setlistEventTypes] = useState([])
    const [selectedTypes, setSelectedTypes] = useState([])
    const [file, setFile] = useState()

    let mydispatch = useDispatch()

    const [errors,seterrors]=useState({})

    const nav = useNavigate()

    useEffect(() => {


    }, [])

    //בדיקה האם בעל עסק
    const Check = () => {
        setIsBuss(isBuss => !isBuss)
        getAllEventType()
            .then(x => {
                setlistEventTypes(x.data)
            })
        getAllCategory()
            .then(x => {
                let l = x.data
                setlistcategori(l)
                console.log(listcategori);
            })
    }
    //נרשם שמשתמש רגיל
    const chekus = () => {
        debugger
        if (!errors.userFirstName.error && !errors.userLastName.error &&
            !errors.userMail.error && !errors.userPhone.error) {
            adduser(User).then(x => {
                setidmanager(x.data.userId)
                swal(`נרשמת בהצלחה למערכת!`, " ", "success");
                //שמירה ברידקס`

                mydispatch(setCurrentUser({ id: x.data.userId, firstName: x.data.userFirstName, lastName: x.data.userLastName }))

                setisusernormal(false)
            })
        }
        else
            alert("הטופס אינו תקין!!")
    }
    const finish = () => {
        nav('/home')
    }
    //כבעל עסק נרשם
    const addBussnis = () => {
        
        console.log(bussines);
        console.log(file);
        debugger
        setbussines({ ...bussines, managerId: idmanager,categoryname:" ",businessLogo:" "})
        //הוספת כל סוגי האירועים שבחר לטבלת קישורים
        const l = []
        selectedTypes.forEach(s => {
            l.push(s.eventId)
        });
        console.log(l);
        debugger
        addbussines(bussines, l, file).then(x => {
            if (x.data) {
                console.log(x.data);
                swal("העסק נוסף בהצלחה", " ", "success");

                //שמירה ברידקס
                mydispatch(setCurrentUserBusiness(x.data))
                mydispatch(setIsUserBusiness(true))

                nav('/home')
            }
        })
        .catch(e=>{
            console.log(e);})

    }
    return (
        <Box
            component="form"
            sx={{
                '& .MuiTextField-root': { m: 1, width: '25ch' },
            }}
            noValidate
            autoComplete="off"
        >
            <div>
                <br></br>
                {/* רגיל */}

                {isusernormal && !isBuss && <>

                    <TextField
                        {...errors.userFirstName}
                        required
                        id="outlined-required"
                        label="שם פרטי"
                        onChange={(e) => {setUser({ ...User, userFirstName: e.target.value })
                    seterrors({...errors,userFirstName:validFname(e.target.value)})}}
                    /><br></br>
                    <TextField
                        {...errors.userLastName}
                        required
                        id="outlined-required"
                        label="שם משפחה"
                        onChange={(e) => {setUser({ ...User, userLastName: e.target.value })
                        seterrors({...errors,userLastName:validLname(e.target.value)})}}
                    /><br></br>
                    <TextField
                        {...errors.userPhone}
                        required
                        id="outlined-required"
                        label="טלפון"
                        onChange={(e) => {setUser({ ...User, userPhone: e.target.value })
                        seterrors({...errors,userPhone:validPhone(e.target.value)})
                    }}
                    /><br></br>
                    <TextField
                     {...errors.userMail}
                        required
                        id="outlined-required"
                        label="מייל"
                        onChange={(e) =>{ 
                            setUser({ ...User, userMail: e.target.value })
                            seterrors({...errors,userMail:validMail(e.target.value)})
                    }}
                    /><br></br>
                    <Button variant="outlined" onClick={() => { chekus() }}>הרשם</Button><br></br>
                    <br></br>
                </>
                }

                {/* שאלה האם להמשיך רישום בכעל עסק */}
                {!isBuss && !isusernormal && <div>
                    <label>האם אתה מעוניין להמשיך רישום כבעל עסק?</label><br></br>
                    <Button variant="outlined" onClick={() => Check()}>המשך רישום</Button>
                    <Button variant="outlined" onClick={() => finish()}>סיים רישום</Button><br></br>
                </div>
                }

                {/* בעל עסק */}
                {isBuss && !isusernormal && <><TextField
                    required
                    id="outlined-required"
                    label="שם עסק"
                    onChange={(e) => setbussines({ ...bussines, businessName: e.target.value })}
                /><br></br>
                    <TextField
                        required
                        id="outlined-required"
                        label="עיר"
                        onChange={(e) => setbussines({ ...bussines, cityName: e.target.value })}
                    /><br></br>
                    <TextField
                        required
                        id="outlined-required"
                        label="רחוב"
                        onChange={(e) => setbussines({ ...bussines, streetName: e.target.value })}
                    /><br></br>
                    <TextField
                        required
                        id="outlined-required"
                        label="מס בית"
                        onChange={(e) => setbussines({ ...bussines, numHouse: e.target.value })}
                    /><br></br>
                    <TextField
                        required
                        id="outlined-required"
                        label="מייל עסק"
                        onChange={(e) => setbussines({ ...bussines, businessMail: e.target.value })}
                    /><br></br>
                    <TextField
                        required
                        id="outlined-required"
                        label="טלפון עסק"
                        onChange={(e) => setbussines({ ...bussines, businessPhone: e.target.value })}
                    /><br></br>
                    {/* style={width:"30px"} */}
                    <select class="form-select form-col-4" aria-label="Default select example" onChange={(e) => setbussines({ ...bussines, categoryId: e.target.value })}>
                        <option selected disabled>בחר קטגוריה</option>
                        {
                            listcategori.map((item) => (
                                <option key={item.categoryId} value={item.categoryId}
                                >{item.categoryName}</option>
                            ))
                        }
                    </select>

                    <MultipleSelectChip list={listEventTypes} selectedTypes={selectedTypes} setSelectedTypes={setSelectedTypes}></MultipleSelectChip>

                    {/* <TextField
                        required
                        id="outlined-required"
                        label=" תמונה"
                        onChange={(e) => setbussines({ ...bussines, businessLogo: e.target.value })}
                    /><br></br> */}

                    <div>
                        <input
                            accept="image/*"
                            display="none"
                            id="contained-button-file"
                            multiple
                            type="file"
                            onChange={(e) => setFile(e.target.value)}
                        />
                        <label htmlFor="icon-button-file">
                            <IconButton color="primary" aria-label="upload picture" component="span">
                                <PhotoCamera />
                            </IconButton>
                        </label>

                    </div>

                    <Button variant="outlined" onClick={() => { addBussnis() }}>הרשם כבעל עסק</Button>
                </>
                }
            </div>

        </Box>
    );
}