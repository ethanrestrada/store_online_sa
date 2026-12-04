import { Outlet } from "react-router-dom";
import SideBar from "./SideBar";
import { useState } from "react";
import "./Layout.css";

function Layout() {
  const [isCollapse, setIsCollapse] = useState(false);

  return (
    <div className="app-layout">
      <SideBar isCollapse={isCollapse} setIsCollapse={setIsCollapse} />
      <div
        className={`main-content ${
          !isCollapse && window.innerWidth > 768 ? "collapse" : ""
        }`}
      >
        <Outlet />
      </div>
    </div>
  );
}

export default Layout;
