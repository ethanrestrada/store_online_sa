import { useEffect, useRef, useState } from "react";
import { Outlet } from "react-router-dom";
import Header from "./header/Header";
import "./Layout.css";
import GuestCartBanner from "./GuestCartBanner";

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
    const observer = typeof ResizeObserver !== "undefined" ? new ResizeObserver(headerSize) : null;
    if (headerRef.current) observer?.observe(headerRef.current);
    window.addEventListener("resize", headerSize);

    return () => {
      window.removeEventListener("resize", headerSize);
      observer?.disconnect();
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
        <GuestCartBanner />
        <Outlet />
      </div>
    </div>
  );
}

export default Layout;
