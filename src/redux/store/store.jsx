import { createStore } from "redux";
import { combineReducers } from "redux";
import EventTypeReducer from '../reducer/eventTypeReducer.jsx'//"../reducer/EventTypeReducer";
import UserReducer from "../reducer/userReducer.jsx";
import ProviderReducer from "../reducer/providerReducer.jsx";


const reducer = combineReducers({ EventTypeReducer, UserReducer, ProviderReducer })
export const store = createStore(reducer)
window.store = store
export default store