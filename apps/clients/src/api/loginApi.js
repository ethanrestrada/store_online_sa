import { createApi } from "@reduxjs/toolkit/query/react";
import { baseQuery } from "./baseQuery";

export const loginApi = createApi({
  reducerPath: "loginApi",
  baseQuery,
  endpoints: (builder) => ({
    login: builder.mutation({
      query: (credencial) => ({
        url: "/clientes/login",
        method: "POST",
        body: credencial,
      }),
    }),
  }),
});

export const { useLoginMutation } = loginApi;
