import React, { useEffect, useState } from "react";
import { Outlet } from "react-router-dom";
import Login from "../pages/UnAuth/Login/login";
import Sidebar from "../shared-components/Sidebar/Sidebar";
import Navbar from "../shared-components/Navbar/Navbar";
import { isAuthorized } from "../shared-functions/SharedFunctions";

export default  function Auth() {
  const [isLargeScreen, setIsLargeScreen] = useState(null);
  const [isAuth,setIsAuth]=useState(null)
  useEffect(() => {
    isAuthorized().then(res=>{
      setIsAuth(res)
    })
  },[]);
 
  return isAuth!==null?isAuth===true ? (
    <>
      {/* {isLargeScreen===true?<Sidebar />:isLargeScreen===false?<Navbar/>:null} */}
      <Sidebar/>
      <Navbar/>
      <Outlet />
    </>
  ) : (
    <Login />
  ):null;
}
