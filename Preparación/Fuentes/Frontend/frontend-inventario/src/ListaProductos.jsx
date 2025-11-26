// Importamos los "Hooks" de React.
// useState: Para guardar datos (como variables).
// useEffect: Para ejecutar código automático al cargar la página.
import { useState, useEffect } from 'react';

function ListaProductos() {
  // 1. ESTADO (Variables)
  // 'productos' es la variable donde guardaremos la lista.
  // 'setProductos' es la función mágica para actualizar esa variable y redibujar la pantalla.
  const [productos, setProductos] = useState([]);

    // EFECTO (Carga inicial)
  // Esto le dice a React: "Apenas aparezca este componente en pantalla, ejecuta obtenerProductos".
  useEffect(() => {
        // PASO CLAVE: Definimos la función DENTRO del efecto.
        // Esto evita que React se confunda con el orden de las cosas.
    // 2. LÓGICA (La llamada al Backend)
    const obtenerProductos = async () => {
        try {
        // Usamos fetch para llamar a tu API (El Bodeguero).
        // ¡OJO! Asegúrate de que el puerto 5042 sea el correcto (donde corre tu ApiProductos).
        const respuesta = await fetch('http://localhost:5042/api/productos');
        
        // Convertimos la respuesta de texto a JSON (objetos de JavaScript).
        const datos = await respuesta.json();
        
        // Guardamos los datos en el estado. React detectará esto y actualizará la tabla automáticamente.
        setProductos(datos);
        } catch (error) {
        console.error("Error conectando al backend:", error);
        alert("Error: No se pudo conectar con el Backend. ¿Está encendido?");
        }
    };
    // La llamamos ahí mismo
    obtenerProductos();
  }, []); // El array vacío [] asegura que esto solo pase UNA vez al cargar.

  // 4. VISTA (El HTML que se ve en pantalla)
  return (
    <div>
      <h2>Inventario Actual</h2>
      {/* Tabla simple para mostrar datos */}
      <table border="1" style={{ width: "100%", textAlign: "left", borderCollapse: "collapse" }}>
        <thead>
          <tr style={{ backgroundColor: "#f2f2f2" }}>
            <th>ID</th>
            <th>Nombre</th>
            <th>Categoría</th>
            <th>Precio</th>
            <th>Stock</th>
          </tr>
        </thead>
        <tbody>
          {/* Aquí ocurre la magia: .map recorre la lista de productos y crea una fila <tr> por cada uno */}
          {productos.map((producto) => (
            <tr key={producto.id}>
              <td>{producto.id}</td>
              <td>{producto.nombre}</td>
              <td>{producto.categoria}</td>
              <td>${producto.precio}</td>
              {/* Pintamos el stock de rojo si hay menos de 5 unidades */}
              <td style={{ color: producto.stock < 5 ? 'red' : 'green', fontWeight: 'bold' }}>
                {producto.stock}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

// Exportamos el componente para que pueda ser usado en otros archivos
export default ListaProductos;