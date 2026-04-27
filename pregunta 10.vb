def analizar_diagonales(matriz)
n = len(matriz)
suma_principal = 0
suma_secundaria = 0

# Recorrido único: O(N)
For i in range(n)
        suma_principal += matriz[i][i]
        suma_secundaria += matriz[i][n - 1 - i]
        
    print(f"Suma Diagonal Principal: {suma_principal}")
print(f"Suma Diagonal Secundaria: {suma_secundaria}")

# Comparación
If suma_principal > suma_secundaria
print("La Diagonal Principal es mayor.")
    elif suma_secundaria > suma_principal
        print("La Diagonal Secundaria es mayor.")
Else
print("Ambas diagonales son iguales.")

# --- Ejemplo de uso ---
matriz = [
    [10, 2, 3],
    [4, 5, 6],
    [7, 8, 9]
]

analizar_diagonales(matriz)