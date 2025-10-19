
export const validMail = (email) => {
    if (!email)
    return { error: true, helperText: 'שדה חובה' }
    else if (!/^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,4}$/i.test(email))
       return { error: true, helperText: 'מייל לא תקין' }
    else  return { error: false, helperText: '' }
}
export const validPhone = (phone) => {
    if (!phone)
    return { error: true, helperText: 'שדה חובה' }
    else if (!/^[0-9]{9,10}$/i.test(phone))
       return { error: true, helperText: 'טלפון לא תקין' }
    else  return { error: false, helperText: '' }
}
export const validFname = (Fname) => {
    if (!Fname)
    return { error: true, helperText: 'שדה חובה' }
    else if (Fname.length>20)
      return { error: true, helperText: 'ארוך מידי '}
    else if (!/^[A-Za-zא-ת ]{1,20}$/i.test(Fname))
       return { error: true, helperText: 'שם כולל אותיות בלבד' }
    else  return { error: false, helperText: '' }
}
export const validLname = (lname) => {
    if (!lname)
    return { error: true, helperText: 'שדה חובה' }
    else if (lname.length>20)
      return { error: true, helperText: 'ארוך מידי '}
    else if (!/^[A-Za-zא-ת ]{1,20}$/i.test(lname))
       return { error: true, helperText: 'שם כולל אותיות בלבד' }
    else  return { error: false, helperText: '' }
}