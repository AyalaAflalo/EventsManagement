import { useEffect, useState } from "react"
import { useNavigate, useParams } from "react-router"
import { getBusinessByCategoryId } from "../../redux/axios/businessOwner"
import { useSelector } from "react-redux"
import swal from "sweetalert"

export const BusinessOwnerList = () => {

    const [list, setList] = useState()

    let currentUser=useSelector(x=>x.UserReducer.currentUser)

    const params = useParams()

    const nav=useNavigate()

    useEffect(() => {
        getBusinessByCategoryId(params['id'])
            .then(x => {
                setList(x.data)
                console.log(x.data);
                debugger
            }
            )
    }, [])
    const toCalendar=(item)=>{

      nav(`../../cala/${item.businessId}`)
        
    }

    return <>
        {list && list.map(item =><div>
            <h2>{item.businessName}</h2>
            <h3>{item.cityName}  | {item.numHouse}</h3>
            <h3>{item.businessMail}</h3>
            <h3>{item.businessPhone}</h3>
            {/* <img src={"../../"+item.businessLogo}></img> */}
            {/* <img src="../../pic3.jpg"></img> */}
            <button onClick={()=>toCalendar(item)}>לוח שנה</button>
            <hr></hr>
        </div> )}
    </>
}