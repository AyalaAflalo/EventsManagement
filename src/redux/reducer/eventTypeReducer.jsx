import produce from 'immer'

const eventTypesState = {
    listEventType: [],
    currentEventType: {},
    

}
export const EventTypeReducer = produce(
    (state, action) => {
        switch (action.type) {
            case 'SET_EVENT_TYPE_LIST': state.listEventType = action.payload
                break;
            case 'SET_CURRENT_EVENT_TYPE': state.listEventType = action.payload
                break;
           
        }
    }, eventTypesState
)
export default EventTypeReducer