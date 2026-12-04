import { useDispatch, useSelector } from "react-redux";
import { addToCart, clearCart, removeFromCart, updateQuantity } from "../app/cartSlice";
import { useGetCarritoQuery, useSetCartProductMutation, useRemoveCartProductMutation, useEmptyCartMutation } from "../api/carritosApi";
import useCustomerId from "./useCustomerId";

export default function useCart() {
  const customerId = useCustomerId();
  const guest = useSelector(state => state.cart);
  const dispatch = useDispatch();
  const query = useGetCarritoQuery(customerId, { skip: !customerId, refetchOnMountOrArgChange: true, refetchOnFocus: true });
  const [setProduct, setting] = useSetCartProductMutation();
  const [removeProduct, removing] = useRemoveCartProductMutation();
  const [empty, emptying] = useEmptyCartMutation();
  const cart = customerId ? (query.currentData?.detalles ?? []).map(d => ({
    productoID: d.productoID, nombre: d.nombreProducto, cantidad: d.cantidad, precio: d.precioUnitario, productoActivo: d.productoActivo,
  })) : guest;
  const assertSession = () => {
    if (query.isError || !query.currentData) throw new Error("Cargue el carrito de su cuenta antes de modificarlo.");
  };
  return {
    cart, guest, customerId, query,
    ready: !customerId || Boolean(query.currentData && !query.isError && !query.isFetching),
    busy: !!customerId && (query.isFetching || setting.isLoading || removing.isLoading || emptying.isLoading),
    add: async product => {
      if (customerId) { assertSession(); await setProduct({ productoID: product.productoID, cantidad: 1 }).unwrap(); }
      else dispatch(addToCart(product));
    },
    setQuantity: async (productoID, cantidad) => {
      if (!Number.isSafeInteger(cantidad) || cantidad <= 0) throw new Error("La cantidad debe ser un entero positivo.");
      if (customerId) { assertSession(); await setProduct({ productoID, cantidad }).unwrap(); }
      else dispatch(updateQuantity({ productoID, cantidad }));
    },
    remove: async id => {
      if (customerId) { assertSession(); await removeProduct(id).unwrap(); } else dispatch(removeFromCart(id));
    },
    clear: async () => {
      if (customerId) { assertSession(); await empty().unwrap(); } else dispatch(clearCart());
    },
  };
}
