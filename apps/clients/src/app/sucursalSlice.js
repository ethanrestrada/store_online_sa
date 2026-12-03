import { createSlice } from "@reduxjs/toolkit";

const initialState = JSON.parse(localStorage.getItem("sucursal")) || null;

const sucursalSlice = createSlice({
  name: "sucursal",
  initialState,
  reducers: {
    setSucursal: (state, action) => action.payload,
    clearSucursal: () => null,
  },
});

export const { setSucursal, clearSucursal } = sucursalSlice.actions;
export default sucursalSlice.reducer;
