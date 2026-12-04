import CategoriaCollection from "./pages/collections/CategoriaCollection";
import CategoriaForm from "./pages/forms/CategoriaForm";
import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";
import "./App.css";
import Login from "./pages/Login";
import ProtectedRoute from "./components/ProtectedRoute";
import Layout from "./components/layout/Layout";
import Dashboard from "./pages/Dashboard";
import ProductCollection from "./pages/collections/ProductCollection";
import SucursalCollection from "./pages/collections/SucursalCollection";
import ClienteCollection from "./pages/collections/ClienteCollection";
import PromocionCollection from "./pages/collections/PromocionCollection";
import UsuarioCollection from "./pages/collections/UsuarioCollection";
import MarcaCollection from "./pages/collections/MarcaCollection";
import ProductoForm from "./pages/forms/ProductForm";
import PromocionForm from "./pages/forms/PromocionForm";
import SucursalForm from "./pages/forms/SucursalForm";
import ClienteForm from "./pages/forms/ClienteForm";
import UsuarioForm from "./pages/forms/UsuarioForm";
import NotFound from "./pages/NotFound";
import VentaCollection from "./pages/collections/VentaCollection";
import ProductoInfo from "./pages/infos/ProductoInfo";
import MarcaForm from "./pages/forms/MarcaForm";
import VentaForm from "./pages/forms/VentaForm";
import LogCollection from "./pages/collections/LogCollection";
import Configuracion from "./pages/Configuracion";
import TrasladoCollection from "./pages/collections/TrasladoCollection";
import TrasladoForm from "./pages/forms/TrasladoForm";
import PromocionInfo from "./pages/infos/PromocionInfo";
import ClienteInfo from "./pages/infos/ClienteInfo";
import MarcaInfo from "./pages/infos/MarcaInfo";
import UsuarioInfo from "./pages/infos/UsuarioInfo";
import Pedidos from "./pages/Pedidos";
import Cotizaciones from "./pages/Cotizaciones";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<Login />} />

        <Route
          path="/"
          element={
            <ProtectedRoute>
              <Layout />
            </ProtectedRoute>
          }
        >
          <Route index element={<Navigate to="/dashboard" />} />

          {/* Collections */}
          <Route path="/dashboard" element={<Dashboard />} />
          <Route path="/productos" element={<ProductCollection />} />
          <Route path="/ventas" element={<VentaCollection />} />
          <Route path="/pedidos" element={<Pedidos />} />
          <Route path="/cotizaciones" element={<Cotizaciones />} />
          <Route path="/cotizaciones/:id" element={<Cotizaciones />} />
          <Route path="/traslados" element={<TrasladoCollection />} />
          <Route path="/clientes" element={<ClienteCollection />} />
          <Route path="/marcas" element={<MarcaCollection />} />
          <Route path="/promociones" element={<PromocionCollection />} />
          <Route path="/usuarios" element={<ProtectedRoute administratorOnly><UsuarioCollection /></ProtectedRoute>} />
          <Route path="/logs" element={<LogCollection />} />
          <Route path="/configuracion" element={<Configuracion />} />
          <Route path="/categorias" element={<CategoriaCollection />} />
          <Route path="/categorias/new" element={<CategoriaForm />} />
          <Route path="/categorias/:id" element={<CategoriaForm readOnly />} />
          <Route path="/categorias/:id/edit" element={<CategoriaForm />} />
          <Route path="/sucursales" element={<ProtectedRoute administratorOnly><SucursalCollection /></ProtectedRoute>} />
          <Route path="/sucursales/new" element={<ProtectedRoute administratorOnly><SucursalForm /></ProtectedRoute>} />
          <Route path="/sucursales/:id" element={<ProtectedRoute administratorOnly><SucursalForm readOnly /></ProtectedRoute>} />
          <Route path="/sucursales/:id/edit" element={<ProtectedRoute administratorOnly><SucursalForm /></ProtectedRoute>} />

          {/* INFO */}
          <Route path="/productos/:id" element={<ProductoInfo />} />
          <Route path="/promociones/:id" element={<PromocionInfo />} />
          <Route path="/clientes/:id" element={<ClienteInfo />} />
          <Route path="/marcas/:id" element={<MarcaInfo />} />
          <Route path="/usuarios/:id" element={<ProtectedRoute administratorOnly><UsuarioInfo /></ProtectedRoute>} />

          {/* EDITS */}

          {/* PRODUCTOS */}
          <Route path="/productos/new" element={<ProductoForm />} />
          <Route path="/productos/:id/edit" element={<ProductoForm />} />
          {/* PROMOCIONES */}
          <Route path="/promociones/new" element={<PromocionForm />} />
          <Route path="/promociones/:id/edit" element={<PromocionForm />} />
          {/* VENTAS */}
          <Route path="/ventas/:id" element={<VentaForm readOnly />} />
          <Route path="/ventas/new" element={<VentaForm />} />
          <Route path="/ventas/:id/edit" element={<VentaForm />} />
          {/* CLIENTES */}
          <Route path="/clientes/new" element={<ClienteForm />} />
          <Route path="/clientes/:id/edit" element={<ClienteForm />} />
          {/* MARCAS */}
          <Route path="/marcas/new" element={<MarcaForm />} />
          <Route path="/marcas/:id/edit" element={<MarcaForm />} />
          {/* USUARIOS */}
          <Route path="/usuarios/new" element={<ProtectedRoute administratorOnly><UsuarioForm /></ProtectedRoute>} />
          <Route path="/usuarios/:id/edit" element={<ProtectedRoute administratorOnly><UsuarioForm /></ProtectedRoute>} />
          {/* TRASLADOS */}
          <Route path="/traslados/:id" element={<TrasladoForm readOnly />} />
          <Route path="/traslados/new" element={<TrasladoForm />} />
          <Route path="/traslados/:id/edit" element={<TrasladoForm />} />

          {/* NOT FOUND */}
          <Route path="*" element={<NotFound />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
