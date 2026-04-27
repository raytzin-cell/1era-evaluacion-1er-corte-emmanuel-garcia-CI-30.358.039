import random

def criba_estable(vector)
# Usamos listas de comprensión para mantener la estabilidad
pares = [x for x in vector if x % 2 == 0]
    impares = [x for x in vector if x % 2 != 0]
    
    # Unimos ambos resultados
    Return pares + impares

# Generación del vector de 20 enteros aleatorios
datos = [random.randint(1, 100) for _ in range(20)]

print(f"Vector original: {datos}")
resultado = criba_estable(datos)
print(f"Vector particionado: {resultado}")