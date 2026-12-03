import { createSlice } from "@reduxjs/toolkit";

const initialState = JSON.parse(localStorage.getItem("cart")) || [];

const cartSlice = createSlice({
  name: "cart",
  initialState,
  reducers: {
    addToCart: (state, action) => {
      state.push({ ...action.payload, cantidad: 1 });
    },
    removeFromCart: (state, action) => {
      return state.filter((p) => p.productoID !== action.payload);
    },
    clearCart: () => [],
    resetQuantities: (state) => {
      const updated = state.map((p) => ({ ...p, cantidad: 1 }));
      return updated;
    },
    updateQuantity: (state, action) => {
      const { productoID, cantidad } = action.payload;
      const producto = state.find((p) => p.productoID === productoID);
      if (producto) producto.cantidad = cantidad;
    },
  },
});

export const {
  addToCart,
  removeFromCart,
  clearCart,
  resetQuantities,
  updateQuantity,
} = cartSlice.actions;
export default cartSlice.reducer;
