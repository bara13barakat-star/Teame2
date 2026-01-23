import React, { useState } from "react";
import SidebarTitleIcon from "../../icons/Sidebar/SidebarTitleIcon";
import SidebarControlPanelIcon from "../../icons/Sidebar/SidebarControlPanelIcon";
import SidebarTaskManagementIcon from "../../icons/Sidebar/SidebarTaskManagementIcon";
import "./Sidebar.css";
import Swal from "sweetalert2";
import { httpClient } from "../../interceptor/axios-interceptor";
import { useNavigate } from "react-router-dom";
export default function Sidebar({  isOffcanvas = false,className }) {
  const [isCollapsed, setIsCollapsed] = useState(!isOffcanvas);
  const navigate=useNavigate()
  function isActivePath(pathName) {
    return location.pathname == pathName
      ? isCollapsed
        ? "active"
        : "active-glass"
      : "";
  }
  function toggleSideBar() {
    setIsCollapsed((e) => !e);
  }
  async function signout(){
    try{
      const response=await httpClient.delete("/api/account/sign-out")
      navigate("/")
    }catch(e){
      Swal.fire({title:"Error",icon:"error",text:e.response?.data.message})
    }
  } 
  return (
    <div
      className={`d-flex flex-column flex-shrink-0 p-3 text-white  vh-100 sidebar-container ${isCollapsed && "w-fit bg-dark-blue"} ${!isOffcanvas?"position-fixed regular-sidebar":"offcanvas-sidebar"} `}
    >
      <button
        onClick={toggleSideBar}
        className={`btn d-flex align-items-center  mb-3 gap-2  text-white text-decoration-none ${isCollapsed?"justify-content-center":"me-2"}`}
      >
        <SidebarTitleIcon />

        <span className={`sidebar-title ${isCollapsed && "hide"}`}>
          Add to list
        </span>
      </button>
      <hr />
      <ul className="nav nav-pills flex-column mb-auto">
        <li className={`nav-item ${isCollapsed && "collapsed-nav-item"}`}>
          <a
            href="#"
            className={`nav-link ${isActivePath("/dashboard")} text-white `}
            aria-current="page"
          >
            <SidebarControlPanelIcon />
            <span className={`${isCollapsed && "hide"}`}>لوحة التحكم</span>
          </a>
        </li>
        <li className={`nav-item ${isCollapsed && "collapsed-nav-item"}`}>
          <a
            href="#"
            className={`nav-link text-white ${isActivePath("/task-management")} ${isCollapsed && "collapsed-nav-link"}`}
          >
            <SidebarTaskManagementIcon />
            <span className={`${isCollapsed && "hide"}`}>إدارة المهام</span>
          </a>
        </li>
      </ul>
      <hr />
      <div className="dropdown">
        <a
          href="#"
          className="d-flex align-items-center text-white text-decoration-none dropdown-toggle"
          id="dropdownUser1"
          data-bs-toggle="dropdown"
          aria-expanded="false"
        >
          <img
            src="https://github.com/mdo.png"
            alt=""
            width="32"
            height="32"
            className="rounded-circle me-2"
          /> 
          <strong className={`${isCollapsed && "hide"} me-2`}>Ahmed</strong>
        </a>
        <ul
          className="dropdown-menu dropdown-menu-dark text-small shadow"
          aria-labelledby="dropdownUser1"
        >
          <li>
            <a className="dropdown-item" href="#">
              New project...
            </a>
          </li>
          <li>
            <a className="dropdown-item" href="#">
              Settings
            </a>
          </li>
          <li>
            <a className="dropdown-item" href="#">
              Profile
            </a>
          </li>
          <li>
            <hr className="dropdown-divider" />
          </li>
          <li>
            <button className="dropdown-item" onClick={e=>signout()}>
              Sign out
            </button>
          </li>
        </ul>
      </div>
    </div>
  );
}
