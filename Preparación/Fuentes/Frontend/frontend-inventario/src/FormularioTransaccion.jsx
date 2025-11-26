import { useState } from 'react';

function FormularioTransaccion() {
  // Estado para guardar los datos del formulario
  const [formData, setFormData] = useState({
    productoId: '',
    cantidad: '',
    tipo: 'VENTA', // Por defecto es venta
    precioUnitario: '' // En un sistema real esto vendría de la BD, aquí lo ponemos manual por rapidez
  });

  // Función que se ejecuta cuando el usuario escribe en los inputs
  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  // Función para enviar la venta al Backend
  const handleSubmit = async (e) => {
    e.preventDefault(); // Evita que la página se recargue sola

    // Validación básica
    if (!formData.productoId || !formData.cantidad || !formData.precioUnitario) {
      alert("Por favor completa todos los campos");
      return;
    }

    try {
      // LLAMADA AL MICROSERVICIO DE TRANSACCIONES (Puerto 5266)
      const response = await fetch('http://localhost:5266/api/transacciones/registrar', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          productoId: Number.parseInt(formData.productoId),
          cantidad: Number.parseInt(formData.cantidad),
          tipo: formData.tipo,
          precioUnitario: Number.parseFloat(formData.precioUnitario)
        })
      });

      if (response.ok) {
        alert("¡Transacción Exitosa! El stock se ha actualizado.");
        window.location.reload(); // Recargamos la página para ver el cambio en la tabla
      } else {
        // Si hay error (ej: Stock insuficiente), mostramos el mensaje del backend
        const errorData = await response.text(); // Leemos el error como texto
        alert("Error: " + errorData);
      }

    } catch (error) {
      console.error("Error:", error);
      alert("Error de conexión con el servidor");
    }
  };

  return (
    <div style={{ border: "1px solid #ccc", padding: "20px", marginBottom: "20px", borderRadius: "8px", backgroundColor: "#f9f9f9" }}>
      <h3>Registrar Nueva Transacción</h3>
      <form onSubmit={handleSubmit} style={{ display: "flex", gap: "10px", alignItems: "flex-end", flexWrap: "wrap" }}>
        
        {/* Input ID Producto */}
        <div>
          <label>ID Producto:</label><br/>
          <input 
            type="number" 
            name="productoId" 
            value={formData.productoId} 
            onChange={handleChange} 
            style={{ padding: "5px" }} 
            placeholder="Ej: 1"
          />
        </div>

        {/* Input Cantidad */}
        <div>
          <label>Cantidad:</label><br/>
          <input 
            type="number" 
            name="cantidad" 
            value={formData.cantidad} 
            onChange={handleChange} 
            style={{ padding: "5px" }} 
            placeholder="Ej: 2"
          />
        </div>

        {/* Input Precio */}
        <div>
          <label>Precio Unitario:</label><br/>
          <input 
            type="number" 
            name="precioUnitario" 
            value={formData.precioUnitario} 
            onChange={handleChange} 
            style={{ padding: "5px" }} 
            placeholder="Ej: 1000"
          />
        </div>

        {/* Select Tipo */}
        <div>
          <label>Tipo:</label><br/>
          <select 
            name="tipo" 
            value={formData.tipo} 
            onChange={handleChange} 
            style={{ padding: "5px", height: "30px" }}
          >
            <option value="VENTA">VENTA (Resta Stock)</option>
            <option value="COMPRA">COMPRA (Suma Stock)</option>
          </select>
        </div>

        {/* Botón Enviar */}
        <button 
          type="submit" 
          style={{ padding: "8px 15px", backgroundColor: "#007bff", color: "white", border: "none", cursor: "pointer" }}
        >
          Procesar
        </button>

      </form>
    </div>
  );
}

export default FormularioTransaccion;