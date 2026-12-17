import { BrowserRouter, Route, Routes } from 'react-router-dom';
import { Layout } from './components/Layout';
import { ProtectedRoute } from './components/ProtectedRoute';
import { AuthProvider } from './context/AuthContext';
import { ArmadorPage } from './pages/ArmadorPage';
import { HomePage } from './pages/HomePage';
import { LoginPage } from './pages/LoginPage';
import { MisArmadosPage } from './pages/MisArmadosPage';
import { NotFoundPage } from './pages/NotFoundPage';
import { ProductoDetailPage } from './pages/ProductoDetailPage';
import { ProductoFormPage } from './pages/ProductoFormPage';
import { ProductosPage } from './pages/ProductosPage';
import { RegisterPage } from './pages/RegisterPage';

export function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <Routes>
          <Route element={<Layout />}>
            <Route path="/" element={<HomePage />} />
            <Route path="/productos" element={<ProductosPage />} />
            <Route path="/productos/:id" element={<ProductoDetailPage />} />
            <Route path="/login" element={<LoginPage />} />
            <Route path="/registro" element={<RegisterPage />} />

            <Route element={<ProtectedRoute />}>
              <Route path="/productos/nuevo" element={<ProductoFormPage />} />
              <Route path="/productos/:id/editar" element={<ProductoFormPage />} />
              <Route path="/armador" element={<MisArmadosPage />} />
              <Route path="/armador/:id" element={<ArmadorPage />} />
            </Route>

            <Route path="*" element={<NotFoundPage />} />
          </Route>
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
}

export default App;
