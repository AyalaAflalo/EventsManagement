import axios from "axios"

export const getAllEventType = () => {
    return axios.get(`https://localhost:7279/api/type_event/GetALL`)
}