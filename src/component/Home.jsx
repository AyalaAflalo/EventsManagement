import { Outlet } from "react-router"
import EventTypeList from "./Home/EventTypeList"


export const Home = () => {

    return <>
        {console.log('home')}
        {/* <EventTypeList></EventTypeList> */}
        <Outlet></Outlet>
    </>
}