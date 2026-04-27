def invertir_in_place(vector)
n = len(vector)
# Solo necesitamos iterar hasta la mitad del vector
For i in range(n // 2)
        # Índice del elemento opuesto
        j = n - 1 - i
        
        # Intercambio (Swap) usando desempaquetado de tuplas de Python
        vector[i], vector[j] = vector[j], vector[i]
    
    Return vector

# --- Ejemplo de uso ---
datos = [10, 20, 30, 40, 50]
print(f"Original: {datos}")

invertir_in_place(datos)
print(f"Invertido: {datos}")