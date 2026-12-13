import { useState, useEffect } from 'react';
import axios from 'axios';

export default function App() {
  const [token, setToken] = useState(localStorage.getItem('token') || null);
  const [user, setUser] = useState(localStorage.getItem('user') || null);
  const [rol, setRol] = useState(localStorage.getItem('rol') || null);
  
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  // Estados para los KPIs
  const [kpiContratos, setKpiContratos] = useState(null);
  const [kpiOcupacion, setKpiOcupacion] = useState(null);
  const [kpiCumplimiento, setKpiCumplimiento] = useState(null);

  useEffect(() => {
    if (token) {
      const config = { headers: { Authorization: `Bearer ${token}` } };
      
      axios.get('http://localhost:5292/api/kpi/contratos-por-vencer', config)
        .then(res => setKpiContratos(res.data.total))
        .catch(err => console.error("Error KPI Contratos", err));

      axios.get('http://localhost:5292/api/kpi/ocupacion-cuadrillas', config)
        .then(res => setKpiOcupacion(res.data.porcentaje.toFixed(2)))
        .catch(err => console.error("Error KPI Ocupacion", err));

      axios.get('http://localhost:5292/api/kpi/cumplimiento-ordenes', config)
        .then(res => setKpiCumplimiento(res.data.porcentaje.toFixed(2)))
        .catch(err => console.error("Error KPI Cumplimiento", err));
    }
  }, [token]);

  const handleLogin = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const res = await axios.post('http://localhost:5292/api/auth/login', {
        identificador: username,
        password: password
      });
      
      localStorage.setItem('token', res.data.token);
      localStorage.setItem('user', res.data.username);
      localStorage.setItem('rol', res.data.rol);
      
      setToken(res.data.token);
      setUser(res.data.username);
      setRol(res.data.rol);
    } catch (err) {
      setError('Credenciales incorrectas o usuario inactivo.');
    } finally {
      setLoading(false);
    }
  };

  const handleLogout = () => {
    localStorage.clear();
    setToken(null);
    setUser(null);
    setRol(null);
  };

  // --- VISTA 1: LOGIN ---
  if (!token) {
    return (
      <div className="min-h-screen flex items-center justify-center p-4 bg-nexogris">
        <div className="bg-white p-8 rounded-lg shadow-xl w-full max-w-md border-t-8 border-nexoverde">
          <h1 className="text-3xl font-bold text-nexoazul text-center mb-2">NexoHogar</h1>
          <p className="text-center text-gray-500 mb-8">Soluciones Técnicas Residenciales</p>
          
          <form onSubmit={handleLogin}>
            <div className="mb-4">
              <label className="block text-sm font-medium text-gray-700">Usuario</label>
              <input 
                type="text" 
                className="mt-1 w-full border p-2 rounded focus:ring-nexoverde focus:border-nexoverde outline-none"
                placeholder="admin o empleado"
                value={username}
                onChange={(e) => setUsername(e.target.value)}
                required
              />
            </div>
            <div className="mb-6">
              <label className="block text-sm font-medium text-gray-700">Contraseña</label>
              <input 
                type="password" 
                className="mt-1 w-full border p-2 rounded focus:ring-nexoverde focus:border-nexoverde outline-none"
                placeholder="••••••••"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
              />
            </div>
            
            {error && (
              <div className="bg-red-100 border border-red-400 text-red-700 px-4 py-2 rounded mb-4 text-sm text-center">
                {error}
              </div>
            )}

            <button 
              type="submit" 
              disabled={loading}
              className="w-full bg-nexoverde text-white font-bold py-3 rounded hover:bg-teal-700 transition disabled:opacity-50"
            >
              {loading ? 'Ingresando...' : 'Iniciar Sesión'}
            </button>
          </form>
        </div>
      </div>
    );
  }

  // --- VISTA 2: PANEL DASHBOARD ---
  return (
    <div className="min-h-screen bg-nexogris">
      {/* NAVBAR */}
      <nav className="bg-nexoazul border-b-4 border-nexoverde p-4 flex justify-between items-center shadow-md">
        <h1 className="text-xl font-bold text-white tracking-wider">NexoHogar</h1>
        
        <div className="flex items-center gap-4">
          <span className={`px-3 py-1 rounded-full text-xs font-bold uppercase tracking-wide ${rol === 'Admin' ? 'bg-nexonaranja text-nexoazul' : 'bg-nexoverde text-white'}`}>
            Rol: {rol}
          </span>
          <span className="text-gray-300 text-sm hidden sm:block">Usuario: {user}</span>
          <button onClick={handleLogout} className="text-white hover:text-nexonaranja transition text-sm font-semibold ml-4 border border-gray-600 px-3 py-1 rounded hover:border-nexonaranja">
            Cerrar Sesión
          </button>
        </div>
      </nav>

      {/* CONTENIDO */}
      <div className="p-6 max-w-6xl mx-auto">
        <div className="mb-8">
          <h2 className="text-2xl font-bold text-nexoazul">Panel de Control Operativo</h2>
          <p className="text-gray-500 text-sm mt-1">Indicadores clave de gestión (KPIs) en tiempo real</p>
        </div>
        
        {/* KPI CARDS */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
          <div className="bg-white p-6 rounded-lg shadow border-l-4 border-nexonaranja">
            <p className="text-gray-500 text-sm font-semibold mb-2 uppercase tracking-wide">Contratos por Vencer</p>
            <p className="text-4xl font-bold text-nexoazul">{kpiContratos !== null ? kpiContratos : '...'}</p>
            <p className="text-xs text-gray-400 mt-3">Contratos con menos de 30 días de vigencia.</p>
          </div>
          
          <div className="bg-white p-6 rounded-lg shadow border-l-4 border-nexoverde">
            <p className="text-gray-500 text-sm font-semibold mb-2 uppercase tracking-wide">Ocupación Cuadrillas</p>
            <p className="text-4xl font-bold text-nexoazul">{kpiOcupacion !== null ? `${kpiOcupacion}%` : '...'}</p>
            <p className="text-xs text-gray-400 mt-3">Porcentaje de cuadrillas asignadas a servicios.</p>
          </div>
          
          <div className="bg-white p-6 rounded-lg shadow border-l-4 border-nexoazul">
            <p className="text-gray-500 text-sm font-semibold mb-2 uppercase tracking-wide">Cumplimiento Órdenes</p>
            <p className="text-4xl font-bold text-nexoazul">{kpiCumplimiento !== null ? `${kpiCumplimiento}%` : '...'}</p>
            <p className="text-xs text-gray-400 mt-3">Órdenes finalizadas dentro del tiempo estimado.</p>
          </div>
        </div>

        {/* MENSAJE SEGUN ROL */}
        <div className="bg-white p-6 rounded-lg shadow">
          <h3 className="text-lg font-bold text-nexoazul mb-4">Nivel de Acceso</h3>
          {rol === 'Admin' ? (
            <div className="bg-orange-50 border border-orange-200 p-5 rounded text-orange-900">
              <p className="font-bold text-lg mb-2">Perfil: Administrador</p>
              <p className="text-sm">Tienes permisos completos para consultar, crear y <b>eliminar</b> registros en el sistema.</p>
            </div>
          ) : (
            <div className="bg-teal-50 border border-teal-200 p-5 rounded text-teal-900">
              <p className="font-bold text-lg mb-2">Perfil: Empleado</p>
              <p className="text-sm">Tienes permisos para consultar y crear registros. Las operaciones de <b>eliminación están restringidas</b>.</p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}