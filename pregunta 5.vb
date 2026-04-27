def simular_inventario(inventario, ventas) : 
    """
    Calcula el nuevo stock y genera una lista de alertas (índices) 
    para productos con stock agotado o negativo.
    """
    If len(inventario)!= len(ventas):
        raise ValueError("El tamaño de los vectores de inventario y ventas debe ser igual.")

nuevo_inventario = []
    alertas = []
    
    # Procesamiento en una sola pasada: O(N)
    For i in range(len(inventario))
        stock_resultante = inventario[i] - ventas[i]
        nuevo_inventario.append(stock_resultante)

# Generar alerta si el stock es <= 0
If stock_resultante <= 0
alertas.append(i)

Return nuevo_inventario, alertas

# --- Ejemplo de aplicación ---
# Inventario inicial: [10, 5, 20, 0, 8]
# Ventas del día:     [2, 6, 20, 0, 10]
inv = [10, 5, 20, 0, 8]
ventas = [2, 6, 20, 0, 10]

stock_final, alertas_criticas = simular_inventario(inv, ventas)

print(f"Stock final: {stock_final}")
print(f"Índices críticos (Alerta): {alertas_criticas}")

# Visualización para auditoría
For i in alertas_criticas
    print(f"¡ALERTA! El producto en el índice {i} está en niveles críticos: {stock_final[i]}")