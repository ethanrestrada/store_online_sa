import { BrowserRouter, Routes, Route } from "react-router-dom";
import Layout from "./components/Layout";
import ProductCollection from "./pages/ProductCollection";
import HomePage from "./pages/HomePage";
import "./App.css";
import NotFound from "./pages/NotFound";
import ProductView from "./pages/ProductView";
import Cart from "./pages/Cart";
import Account from "./pages/Account";
import Marcas from "./pages/Marcas";
import LoginAccount from "./components/account/LoginAccount";
import CreateAccount from "./components/account/CreateAccount";
import ProtectedRoute from "./components/ProtectedRoute";
import AccountInfo from "./components/account/AccountInfo";
import Cotizacion from "./pages/Cotizacion";

function App() {
  return (
    <>
      <BrowserRouter>
        <Routes>
          <Route
            path="/"
            element={
              <ProtectedRoute>
                <Layout />
              </ProtectedRoute>
            }
          >
            <Route path="collections" element={<ProductCollection />} />
            <Route path="collections/:slug" element={<ProductCollection />} />

            <Route path="collections/view/:id" element={<ProductView />} />

            <Route path="shopping-cart" element={<Cart />} />
            <Route path="account" element={<Account />} />
            <Route path="login" element={<LoginAccount />} />
            <Route path="signin" element={<CreateAccount />} />
            <Route path="account-info" element={<AccountInfo />} />
            <Route path="marcas" element={<Marcas />} />
            <Route path="cotizaciones" element={<Cotizacion />} />

            <Route index element={<ProductCollection />} />

            {/* NOT FOUND */}
            <Route path="*" element={<NotFound />} />
          </Route>
        </Routes>
      </BrowserRouter>
    </>
  );
}

export default App;
