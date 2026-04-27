def transponer_matriz(matriz)
# Obtenemos las dimensiones originales
n = len(matriz)      # Filas
    m = len(matriz[0])   # Columnas
    
    # Creamos una matriz vacía de dimensiones M x N (invertidas)
    # Inicializamos con ceros
    transpuesta = [[0 for _ in range(n)] for _ in range(m)]
    
    # Lógica de transposición
    For i in range(n)
        For j in range(m):
            # El elemento en fila i, col j pasa a fila j, col i
            transpuesta[j][i] = matriz[i][j]
            
    Return transpuesta

# --- Ejemplo ---
original = [
    [1, 2, 3],
    [4, 5, 6]
]
# Resultado esperado: 3 filas, 2 columnas

resultado = transponer_matriz(original)
For fila in resultado
    print(fila)