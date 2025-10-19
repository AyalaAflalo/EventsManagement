import { useEffect, useState } from "react"
import { useNavigate, useParams } from "react-router"
import { getAllCategoriesForEventType } from "../../redux/axios/category"

export const Categories = () => {

    const [list, setList] = useState()

    const params = useParams()

    const nav = useNavigate()

    useEffect(() => {
        getAllCategoriesForEventType(params['id'])
            .then(x => {
                setList(x.data)
                console.log(x.data);
            }
            )
    }, [])

    const getBusiness = (id) => {
        nav(`/home/business/${id}`)
    }

    return <>
        {list && list.map(item =>
            // <div className="mydiv">
            //     <h2>שם בעל עסק: {item.businessName}</h2>
            //     <h3>עיר:{item.cityName}</h3>
            //     <h3>רחוב:{item.streetName}</h3>
            //     <h3>מספר בית:{item.numHouse}</h3>
            // </div>
            <button onClick={() => { getBusiness(item.categoryId) }} style={{margin:'9%', color:'#1B0F86', backgroundColor:"#CFCAFC", borderColor:'#CFCAFC', height:'100px', width:'160px', borderRadius:'10px'}}>{item.categoryName}</button>
        )}
    </>
}