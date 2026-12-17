import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export function RegisterPage() {
  const { register } = useAuth();
  const navigate = useNavigate();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);

    if (password.length < 6) {
      setError('La contraseña debe tener al menos 6 caracteres.');
      return;
    }

    setSubmitting(true);
    try {
      await register(email.trim(), password);
      navigate('/armador');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al registrar la cuenta.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="max-w-md mx-auto mt-8 bg-zinc-900 border border-zinc-800 p-6">
      <div className="mb-5 border-b border-zinc-800 pb-3">
        <span className="text-xs font-mono text-purple-400 uppercase">// NEW_OPERATOR</span>
        <h1 className="text-xl font-mono font-bold text-zinc-100 mt-1">Crear cuenta</h1>
      </div>

      {error && (
        <div role="alert" className="mb-4 p-3 bg-red-500/10 border border-red-500/50 text-red-300 text-xs font-mono">
          [ERR] {error}
        </div>
      )}

      <form onSubmit={handleSubmit} className="space-y-4">
        <div>
          <label htmlFor="reg-email" className="block text-xs font-mono text-zinc-400 uppercase mb-1">
            Email
          </label>
          <input
            id="reg-email"
            type="email"
            required
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            placeholder="usuario@makepc.dev"
            className="w-full px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
          />
        </div>

        <div>
          <label htmlFor="reg-password" className="block text-xs font-mono text-zinc-400 uppercase mb-1">
            Contraseña (mín. 6 caracteres, con número)
          </label>
          <input
            id="reg-password"
            type="password"
            required
            minLength={6}
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            placeholder="••••••"
            className="w-full px-3 py-2 bg-zinc-950 border border-zinc-700 text-sm text-zinc-100 focus:outline-none focus:border-emerald-500"
          />
        </div>

        <button
          type="submit"
          disabled={submitting}
          className="w-full py-2.5 px-4 font-mono text-sm uppercase bg-emerald-500/20 border border-emerald-500 text-emerald-300 hover:bg-emerald-500/30 disabled:opacity-50 disabled:cursor-not-allowed cursor-pointer transition-colors"
        >
          {submitting ? '[CREANDO_CUENTA...]' : '> Registrarme'}
        </button>
      </form>

      <p className="mt-4 text-xs font-mono text-zinc-400 text-center">
        ¿Ya tenés cuenta?{' '}
        <Link to="/login" className="text-emerald-400 hover:underline">
          Iniciar sesión
        </Link>
      </p>
    </div>
  );
}
