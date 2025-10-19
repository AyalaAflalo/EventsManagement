import axios from "axios"
export const getAllCategory = () => {
    return axios.get(`https://localhost:7279/api/category/GetALL`)
}

export const getAllCategoriesForEventType = (idtypeEvent) => {
    return axios.get(`https://localhost:7279/api/association/getbyIdTypeEvent/${idtypeEvent}`)
}