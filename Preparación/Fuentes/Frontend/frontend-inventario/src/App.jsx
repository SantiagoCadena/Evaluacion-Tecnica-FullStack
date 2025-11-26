// Importamos el componente que acabamos de crear
import ListaProductos from './ListaProductos';
import FormularioTransaccion from './FormularioTransaccion';
import ListaTransacciones from './ListaTransacciones';

function App() {
  return (
    <div style={{ padding: "20px", fontFamily: "Arial, sans-serif" }}>
      <h1>Sistema de Inventario (Microservicios)</h1>
      <hr />
      
      {/* 1. Primero mostramos el formulario para operar */}
      <FormularioTransaccion />
      
      {/* 2. Luego mostramos la tabla para ver resultados */}
      <ListaProductos />

      {/* 3. Aquí mostramos el historial */}
      <ListaTransacciones />
      
    </div>
  )
}

export default App