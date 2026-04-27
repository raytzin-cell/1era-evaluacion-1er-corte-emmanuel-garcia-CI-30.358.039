def calcular_desviaciones(temperaturas)
If Not temperaturas
Return []

    n = len(temperaturas)
promedio = sum(temperaturas) / n

# Generamos el segundo vector con la diferencia respecto al promedio
errores = [temp - promedio for temp in temperaturas]
    
    Return errores

# Ejemplo de uso:
temps = [22.5, 24.0, 21.0, 23.5, 25.0]
resultado = calcular_desviaciones(temps)

print(f"Temperaturas: {temps}")
print(f"Promedio: {sum(temps)/len(temps)}")
print(f"Errores residuales: {resultado}")