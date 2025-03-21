import { Button } from "antd";
import * as React from "react";
import { useLocation, useNavigate } from "react-router-dom";
import { UserContext } from "../../context/userContext";

interface IHeader {
  title: string;
}

const Header: React.FC<IHeader> = ({ title }) => {
  const location = useLocation();
  const navigate = useNavigate();
  const user = React.useContext(UserContext);
  return (
    <header className="header">
      <nav className="navbar">
        <div
          className="container-fluid justify-content-start align-items-center px-0 mx-2rem"
          style={{ borderBottom: "1px solid #ddd" }}
        >
          <div
            style={{
              display: "flex",
              justifyContent: "space-between",
              alignItems: "center",
              width: "100%",
            }}
          >
            <p className="title">{title}</p>
            {location.pathname === "/" && (user?.isAdmin || user?.isFromIGTeam) && (
              <Button
                type="primary"
                style={{
                  textDecoration: "none",
                  backgroundColor: "rgba(255, 0, 0, 0.1)",
                  borderRadius: "4px",
                  fontWeight: "600",
                  color: "black",
                  border: "none",
                  margin: "8px",
                }}
                onClick={() => navigate("/masterlist")}
              >
                Master Configuration
              </Button>
            )}
          </div>
        </div>
      </nav>
    </header>
  );
};

export default Header;
