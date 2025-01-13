import { useQuery } from "@tanstack/react-query";
import CryptoJS from "crypto-js";
import { v4 as uuidv4 } from "uuid";

import http from "../../http";
import { LOGIN_API } from "../../URLS";
import {
  CRYPTO_IV,
  CRYPTO_PASSWORD,
  CRYPTO_SALT,
} from "../../../GLOBAL_CONSTANT";
import { IUser } from "../../interface";

const login = async (email: string) => {
  const key = CryptoJS.PBKDF2(CRYPTO_PASSWORD, CRYPTO_SALT, {
    iterations: 1000,
    keySize: 128 / 32,
  });

  const encrypedData = CryptoJS.AES.encrypt(
    JSON.stringify({ email, uuid: uuidv4() }),
    key,
    {
      iv: CryptoJS.enc.Utf8.parse(CRYPTO_IV),
    }
  );

  const response = await http.post<{ data: IUser }>(LOGIN_API, {
    authData: encrypedData.ciphertext.toString(CryptoJS.enc.Base64),
  });
  return response.data.data;
};

const useLogin = (userEmail: string) =>
  useQuery<IUser>({
    queryKey: ["login"],
    queryFn: () => login(userEmail),
    enabled: !!userEmail, // Ensure the query only runs if an email is provided
    staleTime: 1000 * 60 * 30, // Cache the result for 30 minutes
    cacheTime: 1000 * 60 * 30, // Keep the data in cache for 30 minutes
  });

export default useLogin;
