import * as React from "react";
import { createContext, ReactNode } from "react";
import { Spin } from "antd";

import UnAuthorized from "../components/unAuthorized";
import useLogin from "../api/user/useLogin";
import { IUser } from "../api/interface";

export const UserContext = createContext<IUser | null>(null);

interface IUserProvider {
  userEmail: string;
  children?: ReactNode;
}

export const UserProvider: React.FC<IUserProvider> = ({
  children,
  userEmail,
}) => {
  const { data, isLoading } = useLogin(userEmail);

  React.useEffect(() => {
    if (data) {
      localStorage.setItem("AUTH_TOKEN", data.token);
    }
  }, [data]);

  return (
    <UserContext.Provider value={data ?? null}>
      {isLoading && <Spin spinning fullscreen />}
      {!isLoading && data && children}
      {!isLoading && !data && <UnAuthorized />}
    </UserContext.Provider>
  );
};
