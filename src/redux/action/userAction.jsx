// export const FillUser = (value) => {
//     return { type: 'Fill-User', payload: value }
// }
export const setCurrentUser = (value) => {
    return { type: 'SET_CURRENT_USER', payload: value }
}

export const setCurrentUserBusiness = (value) => {
    return { type: 'SET_CURRENT_USER_BUSINESS', payload: value }
}

export const setIsUserBusiness = (value) => {
    return { type: 'SET_IS_USER_BUSINESS', payload: value }
}