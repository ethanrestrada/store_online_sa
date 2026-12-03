import { createApi } from "@reduxjs/toolkit/query/react";
import { baseQuery } from "./baseQuery";

export const backupApi = createApi({
  reducerPath: "backup",
  baseQuery,
  endpoints: (builder) => ({
    startBackup: builder.mutation({
      query: () => ({
        url: "/backup/ejecutar",
        method: "POST",
      }),
    }),
  }),
});

export const { useStartBackupMutation } = backupApi;
