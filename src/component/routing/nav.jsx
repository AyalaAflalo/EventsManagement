import { Outlet, useNavigate } from "react-router-dom"
import { NavLink } from "react-router-dom"

import "../../style/nav.css"
import { useDispatch, useSelector } from "react-redux"
import { useEffect } from "react"
import { setCurrentUser, setCurrentUserBusiness, setIsUserBusiness } from "../../redux/action/userAction"

export const Nav = () => {
    let currentUser=useSelector(x=>x.UserReducer.currentUser)
   let isBusiness = useSelector(x => x.UserReducer.IsuserB)
   let dispatch = useDispatch()

    return <div >
        <nav className="navbar navbar-expand-sm navbar-dark bg-dark sticky-top">
            <div className="container-fluid" id="myNav">
                <button className="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#mynavbar">
                    <span className="navbar-toggler-icon"></span>
                </button>
                <div className="collapse navbar-collapse" id="mynavbar">
               { !isBusiness &&  <NavLink className={"myLink"} to={'/home'} style={{marginLeft:'210px', marginRight:'50px'}}>קטלוג</NavLink>}

                   {Object.keys(currentUser).length == 0 && <NavLink className={"myLink"} to={'/login'} style={{marginLeft:'210px', marginRight:'50px'}}>כניסה לאיזור האישי</NavLink>} 
                   {Object.keys(currentUser).length == 0 && <NavLink className={"myLink"} to={'/register'} style={{marginLeft:'210px', marginRight:'50px'}}>הרשמה</NavLink>}

                   {!isBusiness && Object.keys(currentUser).length != 0 &&
                    <NavLink className={"myLink"} to={`/MyCalendaraPrivate/${currentUser.userId}`} style={{marginLeft:'210px', marginRight:'50px'}}>יומן שלי</NavLink>}
                   {isBusiness && Object.keys(currentUser).length != 0 && 
                   <NavLink className={"myLink"} to={`/MyCalendarCompany/${currentUser.userId}`} style={{marginLeft:'210px', marginRight:'50px'}}>יומן שלי</NavLink>}
                      {Object.keys(currentUser).length != 0 && 
                      <NavLink className={"myLink"} to={'/login'} onClick={()=>{dispatch(setCurrentUser({})); dispatch(setIsUserBusiness(false));  dispatch(setCurrentUserBusiness({}))}} style={{marginLeft:'210px', marginRight:'50px'}}>יציאה</NavLink>}
                </div>
               {Object.keys(currentUser).length != 0 && <div  style={{marginLeft:'210px', marginRight:'50px', color:'white'}}>{currentUser.userFirstName} {currentUser.userLastName}</div>}

            </div>
        </nav>

        <Outlet></Outlet>

    </div>
}