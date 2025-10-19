import produce from 'immer'
const userState = {
    // listUser:[],
    currentUser: {},
    currentBusiness: {},
    IsuserB: false
}

export const UserReducer = produce(
    (state, action) => {
        switch (action.type) {
            // case 'Fill-User': state.listUser = action.payload; break;
            case 'SET_CURRENT_USER': state.currentUser = action.payload;
                break;
            case 'SET_CURRENT_USER_BUSINESS': state.currentBusiness = action.payload
                break;
            case 'SET_IS_USER_BUSINESS': state.IsuserB = action.payload
                break;
        }
    }, userState
)
export default UserReducer