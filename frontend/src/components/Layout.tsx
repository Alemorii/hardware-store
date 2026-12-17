import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export function Layout() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = async () => {
    await logout();
    navigate('/login');
  };

  const navLinkClass = ({ isActive }: { isActive: boolean }) =>
    `px-2.5 py-1 text-xs font-mono uppercase tracking-wider border transition-colors ${
      isActive
        ? 'border-emerald-500 bg-emerald-500/15 text-emerald-300'
        : 'border-transparent text-zinc-400 hover:text-emerald-300 hover:border-zinc-700'
    }`;

  return (
    <div className="min-h-screen flex flex-col bg-zinc-950 text-zinc-100">
      <header className="sticky top-0 z-30 border-b border-zinc-800 bg-zinc-950/95 backdrop-blur">
        <div className="max-w-6xl mx-auto px-4 h-14 flex items-center justify-between gap-4">
          <div className="flex items-center gap-6">
            <Link to="/" className="font-mono font-bold tracking-tight text-emerald-400 flex items-center gap-2">
              <span className="px-1.5 py-0.5 text-xs bg-emerald-500/15 border border-emerald-500/40">SYS</span>
              <span>MAKEPC</span>
            </Link>
            <nav className="flex items-center gap-1 sm:gap-2">
              <NavLink to="/" end className={navLinkClass}>
                Inicio
              </NavLink>
              <NavLink to="/productos" className={navLinkClass}>
                Catálogo
              </NavLink>
              <NavLink to="/armador" className={navLinkClass}>
                Armador
              </NavLink>
              {user && (
                <NavLink to="/productos/nuevo" className={navLinkClass}>
                  + Producto
                </NavLink>
              )}
            </nav>
          </div>

          <div className="flex items-center gap-3">
            {user ? (
              <>
                <span className="hidden sm:inline text-xs font-mono text-zinc-400">
                  {user.email}
                </span>
                <button
                  type="button"
                  onClick={handleLogout}
                  className="px-2.5 py-1 text-xs font-mono uppercase border border-zinc-700 text-zinc-300 hover:border-red-500/60 hover:text-red-300 transition-colors cursor-pointer"
                >
                  Salir
                </button>
              </>
            ) : (
              <>
                <Link
                  to="/login"
                  className="px-2.5 py-1 text-xs font-mono uppercase border border-zinc-700 text-zinc-300 hover:border-emerald-500 hover:text-emerald-300 transition-colors"
                >
                  Login
                </Link>
                <Link
                  to="/registro"
                  className="px-2.5 py-1 text-xs font-mono uppercase bg-emerald-500/20 border border-emerald-500/60 text-emerald-300 hover:bg-emerald-500/30 transition-colors"
                >
                  Registro
                </Link>
              </>
            )}
          </div>
        </div>
      </header>

      <main className="flex-1 max-w-6xl w-full mx-auto px-4 py-6">
        <Outlet />
      </main>

      <footer className="border-t border-zinc-800 bg-zinc-950 py-4">
        <div className="max-w-6xl mx-auto px-4 flex flex-wrap items-center justify-between gap-2 text-xs font-mono text-zinc-500">
          <span>MAKEPC // KERNEL_BUILD_SYS v1.0</span>
          <span>ASP.NET Core 8 + PostgreSQL + React</span>
        </div>
      </footer>
    </div>
  );
}
