dedef filtrar_matriz(matriz, umbral) : 
    """
    Recibe una matriz y un umbral. 
    Devuelve una nueva matriz con valores <= umbral reemplazados por 0.
    """
    # Usamos una lista de comprensión anidada para una sintaxis elegante y eficiente
    matriz_filtrada = [
        [valor if valor > umbral else 0 for valor in fila] 
        For fila in matriz
    ]
    
    Return matriz_filtrada

# --- Ejemplo de aplicación (Contabilidad) ---
# Matriz de saldos (representando una hoja de cálculo)
datos_contables = [
    [1500, 20, 5000],
    [10, 300, 15],
    [4500, 50, 100]
]

umbral_minimo = 200

resultado = filtrar_matriz(datos_contables, umbral_minimo)

print("Matriz Original:")
For fila in datos_contables: print(fila)

print(f"\nMatriz Filtrada (umbral > {umbral_minimo}):")
For fila in resultado: print(fila)