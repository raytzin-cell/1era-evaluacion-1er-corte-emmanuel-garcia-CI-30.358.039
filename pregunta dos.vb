def auditar_codigos(lista_codigos) : 
    """
    Detecta duplicados en una lista de códigos y devuelve sus posiciones.
    :param lista_codigos: Lista con los códigos de producto.
    :return: Diccionario con los códigos duplicados como clave y sus índices como valor.
    """
    mapa_posiciones = {}

# Recorrido único: O(N)
For indice, codigo in enumerate(lista_codigos)
        If codigo Not In mapa_posiciones:
            mapa_posiciones[codigo] = []
        mapa_posiciones[codigo].append(indice)
    
    # Filtrar solo los elementos que aparecieron más de una vez
    duplicados = {code: indices for code, indices in mapa_posiciones.items() if len(indices) > 1}
    
    Return duplicados

# --- Ejemplo de uso ---
codigos = ["P-101", "P-102", "P-101", "P-103", "P-104", "P-102", "P-101"]

resultado = auditar_codigos(codigos)

If resultado
print("¡Alerta de duplicados encontrados!")
For codigo, posiciones in resultado.items()
        print(f"Código: {codigo} | Aparece en los índices: {posiciones}")
Else
print("No se encontraron códigos duplicados. Integridad verificada.")