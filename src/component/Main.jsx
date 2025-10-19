import { BrowserRouter } from "react-router-dom"
import store from "../redux/store/store"
import { MyRoutes } from "./routing/myRoutes"
import { Nav } from "./routing/nav"
import { Provider } from "react-redux"

export const Main = () => {
    return <>
        <Provider store={store}>
            <BrowserRouter>
                {/* <Nav></Nav> */}
                <MyRoutes></MyRoutes>
                
            </BrowserRouter>
        </Provider>
    </>
}