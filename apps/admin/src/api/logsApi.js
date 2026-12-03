import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const logsApi = createApi({
  reducerPath: "logsApi",
  baseQuery,
  endpoints: (builder) => ({
    getLogs: builder.query({
      query: ({
        pageNumber = 1,
        pageSize = 10,
        orderBy = "nombre asc",
        filtro = "activo",
        sucursalID = 0,
      }) => {
        const params = new URLSearchParams();

        params.append("pageNumber", pageNumber);
        params.append("pageSize", pageSize);
        params.append("orderBy", orderBy);
        params.append("filtro", filtro);
        params.append("sucursalId", sucursalID);

        return `/logs?${params.toString()}`;
      },
    }),
  }),
});

export const { useGetLogsQuery } = logsApi;
