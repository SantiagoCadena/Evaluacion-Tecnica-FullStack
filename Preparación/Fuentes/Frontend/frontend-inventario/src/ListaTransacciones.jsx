import { useState, useEffect } from 'react';

function ListaTransacciones() {
  const [transacciones, setTransacciones] = useState([]);

  useEffect(() => {
    const obtenerTransacciones = async () => {
      try {
        // OJO: Usamos el puerto 5266 (ApiTransacciones)
        const respuesta = await fetch('http://localhost:5266/api/transacciones');
        const datos = await respuesta.json();
        setTransacciones(datos);
      } catch (error) {
        console.error("Error cargando transacciones:", error);
      }
    };
    obtenerTransacciones();
  }, []);

  return (
    <div style={{ marginTop: "30px" }}>
      <h2>Historial de Transacciones</h2>
      <table border="1" style={{ width: "100%", textAlign: "left", borderCollapse: "collapse" }}>
        <thead>
          <tr style={{ backgroundColor: "#e0e0e0" }}>
            <th>Fecha</th>
            <th>Tipo</th>
            <th>Producto ID</th>
            <th>Cantidad</th>
            <th>Total</th>
          </tr>
        </thead>
        <tbody>
          {transacciones.map((t) => (
            <tr key={t.id}>
              {/* Formateamos la fecha para que se lea bien */}
              <td>{new Date(t.fecha).toLocaleString()}</td>
              <td style={{ color: t.tipo === 'VENTA' ? 'blue' : 'green' }}>{t.tipo}</td>
              <td>{t.productoId}</td>
              <td>{t.cantidad}</td>
              <td>${t.precioTotal}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default ListaTransacciones;