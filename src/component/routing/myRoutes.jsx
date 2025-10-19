import { Route, Routes } from "react-router-dom"

import { Home } from "../Home"
import { Nav } from "./nav"
import Login from "../user/Login"
import Register from "../user/Register"

import ReactBigCalendar from "../calander/ReactBigCalendar"
import EventTypeList from "../Home/EventTypeList"
import { Categories } from "../Home/Categories"
import { BusinessOwnerList } from "../Home/BusinessOwnerList"
import { MyCalendarCompany } from "../calander/MyCalendarCompany"
import { MyCalendarPrivate } from "../calander/MyCalendarPrivate"

export const MyRoutes = () => {
    return (
        <Routes>
            <Route path={'/'} element={<Nav></Nav>}>
                <Route path="" element={<Home></Home>}></Route>
                <Route path="home" element={<Home></Home>}>
                    <Route path="" element={<EventTypeList></EventTypeList>}></Route>
                    <Route path="eventTypes" element={<EventTypeList></EventTypeList>}></Route>
                    <Route path="categories/:id" element={<Categories></Categories>}></Route>
                    <Route path="business/:id" element={<BusinessOwnerList></BusinessOwnerList>}></Route>
                </Route>

                <Route path="MyCalendaraPrivate/:id" element={<MyCalendarPrivate></MyCalendarPrivate>}></Route>
                <Route path="MyCalendarCompany/:id" element={<MyCalendarCompany></MyCalendarCompany>}></Route>
                <Route path="login" element={<Login></Login>}></Route>
                <Route path="register" element={<Register></Register>}></Route>
                <Route path="cala/:id" element={<ReactBigCalendar></ReactBigCalendar>}></Route>
            </Route>
        </Routes>
    )
}