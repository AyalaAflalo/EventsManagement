import axios from "axios";

export const addbussines = (bussines, list, file) => {
    debugger
    const axiosb=false,axiosa=false
    const name=bussines.businessName
    const obj = { businessOwner: bussines, eventsTypes: list, logo: file }
    debugger
    console.log(obj);
     return axios.post(`https://localhost:7279/api/business_owner/add`,bussines)
    debugger
     // axios.get(`https://localhost:7279/api/business_owner/getByName/${name}`)
    debugger
    // list.forEach(eventid => {
    //     debugger
    //      axiosa=axios.post(`https://localhost:7279/api/association/add`,{businessId:id,eventId:eventid})
    // });
    // debugger
    // return axiosa && axiosb;
}

export const isBussiness = (id) => {
    return axios.get(`https://localhost:7279/api/business_owner/IsById/${id}`)
}

export const getBusinessByCategoryId = (categoryId) => {
    return axios.get(`https://localhost:7279/api/business_owner/GetById/${categoryId}`)
}