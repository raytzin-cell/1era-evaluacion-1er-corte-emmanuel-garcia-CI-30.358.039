def es_cuadrado_magico(matriz)
# 1. Calcular la referencia con la primera fila
suma_referencia = sum(matriz[0])

# 2. Verificar filas
For fila in matriz
        If sum(fila)!= suma_referencia
Return False

# 3. Verificar columnas
For j in range(3)
        suma_columna = matriz[0][j] + matriz[1][j] + matriz[2][j]
        If suma_columna!= suma_referencia
Return False

# 4. Verificar diagonales
diagonal_principal = matriz[0][0] + matriz[1][1] + matriz[2][2]
    diagonal_secundaria = matriz[0][2] + matriz[1][1] + matriz[2][0]
    
    If diagonal_principal!= suma_referencia Or diagonal_secundaria!= suma_referencia
Return False

Return True

# --- Prueba ---
cuadrado = [
    [8, 1, 6],
    [3, 5, 7],
    [4, 9, 2]
]

If es_cuadrado_magico(cuadrado)
print("¡Es un cuadrado mágico!")
Else
print("No es mágico.")