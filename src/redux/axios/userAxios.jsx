import axios from "axios"

export const getAllUser = () => {
    return axios.get('')
}

//login
export const getUserByNameEmail = (firstName, mail) => {
    return axios.get(`https://localhost:7279/api/users/login/${firstName}/${mail}`)
}

//register
export const adduser = (user) => {
    return axios.post(`https://localhost:7279/api/users/add`, user)
}

