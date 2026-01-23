import React from "react";
import Sidebar from "../Sidebar/Sidebar";
import SidebarTitleIcon from "../../icons/Sidebar/SidebarTitleIcon";
import "./Navbar.css";
export default function Navbar() {
  return (
    <>
      <nav className="navbar navbar-expand-lg navbar-dark bg-dark-primary">
        <div className="container-fluid">
          <a className="navbar-brand" href="#">
            To Do List
          </a>
          <button
            className="navbar-toggler"
            type="button"
            data-bs-toggle="offcanvas"
            data-bs-target="#offcanvas-sidebar"
            aria-controls="navbarSupportedContent"
            aria-expanded="false"
            aria-label="Toggle navigation"
          >
            <SidebarTitleIcon />
          </button>
        </div>
      </nav>
      <div tabIndex={-1} id="offcanvas-sidebar" className="offcanvas offcanvas-end">
        <Sidebar isOffcanvas={true}  />
      </div>
    </>
  );
}
