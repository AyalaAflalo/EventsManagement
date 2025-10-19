import axios from "axios"

export const getAllProvider=()=>{
    return axios.get('https://localhost:44348/api/Provider/GetAllProviders')

}