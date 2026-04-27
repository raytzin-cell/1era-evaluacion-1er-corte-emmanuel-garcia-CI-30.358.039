def multiplicar_matrices(A, B)
# 1. Obtener dimensiones
filas_A, cols_A = len(A), len(A[0])
    filas_B, cols_B = len(B), len(B[0])

    # 2. Validación de la condición de compatibilidad
If cols_A!= filas_B:
        raise ValueError(f"Error: Dimensiones incompatibles. A es {filas_A}x{cols_A} y B es {filas_B}x{cols_B}.")

    # 3. Inicializar matriz resultante (filas_A x cols_B) con ceros
    resultado = [[0 for _ in range(cols_B)] for _ in range(filas_A)]

    # 4. Algoritmo de multiplicación (Triple bucle)
    For i in range(filas_A):          # Recorre filas de A
        For j in range(cols_B):       # Recorre columnas de B
            For k in range(cols_A):   # Recorre elementos para el producto punto
                resultado[i][j] += A[i][k] * B[k][j]

    Return resultado

# --- Ejemplo de uso ---
A = [[1, 2], [3, 4]]
B = [[5, 6], [7, 8]]

Try
matriz_resultante = multiplicar_matrices(A, B)
print("Resultado de la multiplicación:")
For fila in matriz_resultante
        print(fila)
except ValueError As e
print(e)