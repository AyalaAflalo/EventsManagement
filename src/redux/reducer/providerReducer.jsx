import produce from 'immer'
const providerState = {
    listProvider: []
}
export const ProviderReducer = produce(
    (state, action) => {
        switch (action.payload) {
            case 'Fill-Provider':state.listProvider=action.payload;break;
        }
    }, providerState
)
export default ProviderReducer