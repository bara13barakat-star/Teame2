import React, { useEffect, useState } from "react";
import { Outlet, useNavigate } from "react-router-dom";
import { isAuthorized } from "../shared-functions/SharedFunctions";

export default function UnAuth() {
  const navigate = useNavigate();
  const [isAuth, setIsAuth] = useState(null);

  useEffect(() => {
    isAuthorized().then((res) => {
      setIsAuth(res);
      if(res){
        navigate("/dashboard")
      }
    });
  }, []);
  return !isAuth ? <Outlet /> : null;
}
