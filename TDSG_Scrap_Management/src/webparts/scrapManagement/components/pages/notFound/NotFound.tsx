import { FrownOutlined } from "@ant-design/icons";
import React from "react";
import { Link } from "react-router-dom";

const NotFound: React.FC = () => {
  return (
    <div
      style={{
        height: "30vw",
        display: "flex",
        flexDirection: "column",
        alignItems: "center",
        justifyContent: "center",
        gap: "10px",
        padding: "20px",
      }}
    >
      <FrownOutlined style={{ color: "#1a3d6e", fontSize: "3rem" }} />

      <strong
        style={{
          backgroundColor: "#1a3d6e",
          color: "white",
          padding: "10px 20px",
          borderRadius: "8px",
          fontWeight: "bold",
        }}
      >
        Not Found
      </strong>

      <p>
        <Link
          to="/"
          style={{
            color: "#1a3d6e",
            textDecoration: "none",
            fontWeight: "bold",
          }}
        >
          Click here to go back to homepage.
        </Link>
      </p>
    </div>
  );
};


export default NotFound;
