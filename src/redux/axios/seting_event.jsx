import axios from "axios"
export const getById=(id) => {
    
    return axios.get(`https://localhost:7279/api/settingEvent/getById/${id}`)
}
export const getByManagerId=(id) => {
    return axios.get(`https://localhost:7279/api/settingEvent/getByManagerId/${id}`)
}
export const getByUserId=(id) => {
    
    return axios.get(`https://localhost:7279/api/settingEvent/getByUserId/${id}`)
}
export const addEvent=(myEvent)=>
{
    return axios.post(`https://localhost:7279/api/settingEvent/add`, myEvent)
}
export const updateEventAxios=(id, status)=>
{
    return axios.post(`https://localhost:7279/api/settingEvent/update/${id}/${status}`)
}
export const haveAEvent=(id)=>
{
    return axios.get(`https://localhost:7279/api/settingEvent/HaveSettingEvent/${id}`)
}
export const removeEvent=(id)=>
{
    return axios.delete(`https://localhost:7279/api/settingEvent/Remove/${id}`)
}