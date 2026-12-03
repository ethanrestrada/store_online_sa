import { useEffect, useRef, useState } from "react";
import { Outlet } from "react-router-dom";
import Header from "./header/Header";
import "./Layout.css";

function Layout() {
  const headerRef = useRef(null);
  const [headerHeight, setHeaderHeight] = useState(0);

  useEffect(() => {
    const headerSize = () => {
      if (headerRef.current) {
        const height = headerRef.current.offsetHeight;
        setHeaderHeight(height);
      }
    };

    headerSize();
    window.addEventListener("resize", headerSize);

    return () => {
      window.removeEventListener("resize", headerSize);
    };
  }, []);

  return (
    <div className="app-layout">
      <Header ref={headerRef} headerHeight={headerHeight} />
      <div
        className="main-content"
        style={{
          paddingTop: `${headerHeight + 20}px`,
        }}
      >
        <Outlet />
      </div>
    </div>
  );
}

export default Layout;
