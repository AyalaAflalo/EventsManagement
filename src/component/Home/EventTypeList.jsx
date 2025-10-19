// import * as React from 'react';
import ImageList from '@mui/material/ImageList';
import ImageListItem from '@mui/material/ImageListItem';
import ImageListItemBar from '@mui/material/ImageListItemBar';
import ListSubheader from '@mui/material/ListSubheader';
import IconButton from '@mui/material/IconButton';
import InfoIcon from '@mui/icons-material/Info';
import { getAllEventType } from '../../redux/axios/eventTypeAxios';
import { useState } from 'react';
import { useEffect } from 'react'


import { useNavigate } from 'react-router';
export default function EventTypeList() {

  const [listTypeEvent, setlistTypeEvent] = useState([])

  const nav = useNavigate()

  useEffect(() => {
    getAllEventType()
      .then(x => {
        setlistTypeEvent(x.data)
        console.log(x.data);
      })

  }, [])

  const getCategories = (id) => {
    nav(`categories/${id}`)
  }

  return (<>


    <ImageList sx={{ width: 1300, height: 1000 }}>
      <ImageListItem key="Subheader" cols={2}>
        <ListSubheader component="div"></ListSubheader>
      </ImageListItem>
      {listTypeEvent.map((item) => (
        <ImageListItem key={item.eventId} onClick={() => getCategories(item.eventId)}>
          <img
            // src={item.eventId==1?pic1:item.eventId==2?pic2:
            // item.eventId==3?pic3 :item.eventId==4?pic4
            // :item.eventId==5?pic5 :item.eventId==6?pic6 :item.eventId==7?pic7 
            // :item.eventId==8?pic8
            // :item.eventId==9?pic9
            //  :pic10}
            src={`https://localhost:7279/pic/${item.eventName}.jpg`}
            // srcSet={`file://C:\Users\Public\חומר מהמערכת הקודמת\Desktop\פרויקט שכבות\web\pictures\pic${item.eventId}.jpg`}
            // alt={item.eventName}
            loading="lazy"
            style={{width:"650px",height:"300px"}}
          />
          
          <ImageListItemBar
            title={item.eventName}
            actionIcon={
              <IconButton
                sx={{ color: 'rgba(255, 255, 255, 0.54)' }}
                aria-label={`info about ${item.eventName}`}
              >
                <InfoIcon />
              </IconButton>
            }
            
          />
        </ImageListItem>
      ))}
    </ImageList>
  </>
  );
}
