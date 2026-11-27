
# Delivery Routes System

## 1. Descripción del proyecto

Esto es una app que por medio de la actividad final de la unidad que esta hecha
en C# y .NET que permite calcular y optimizar rutas de recogida
y entrega de paquetes dentro de una ciudad.

El proyecto en si fue desarrollado como solución al taller académico
de Archivos Planos y Grafos.

La aplicación representa la ciudad mediante un grafo dirigido
y ponderado, utilizando las ubicaciones como vértices y las
calles como aristas. El peso de cada arista corresponde a la
distancia en metros entre dos ubicaciones.

Este sistema busca reducir la distancia total del recorrido,
garantizando que todos los paquetes sean recogidos antes de
ser entregados y respetando el sentido de circulación de
cada calle.

## 2. Objetivos

### Objetivo general

Desarrollar un sistema que permita generar rutas válidas y
eficientes para la recogida y entrega de paquetes mediante
estructuras de datos, grafos y algoritmos de optimización.

### Objetivos específicos

- Leer y validar información almacenada en archivos planos.
- Representar una ciudad mediante un grafo dirigido y ponderado.
- Implementar el algoritmo de Dijkstra.
- Calcular las distancias mínimas entre ubicaciones.
- Garantizar la precedencia entre recogidas y entregas.
- Reducir la distancia total mediante estrategias heurísticas.
- Mostrar los recorridos, las acciones y las estadísticas.
- Verificar que la distancia total coincida con la suma
  de todos los tramos.

## 3. Tecnologías utilizadas

- C#.
- .NET.
- Visual Studio Code.
- Git.
- GitHub.
- PowerShell para las pruebas automatizadas.
- Archivos planos TXT.
- Markdown para la documentación.

## 4. Estructura del proyecto

    DeliveryRoutes/
    |
    |-- Backend/
    |   |-- CityFile.cs
    |   |-- Edge.cs
    |   |-- Graph.cs
    |   |-- Package.cs
    |   |-- PackageFile.cs
    |   |-- RoutePlanner.cs
    |   |-- RouterPrinter.cs
    |   |-- ShortestPaths.cs
    |   |-- Stop.cs
    |   
    |
    |-- Tests/
    |-- city.txt
    |-- packages.txt
    |-- city_mini.txt
    |-- packages_mini.txt
    |-- Program.cs
    |-- DeliveryRoutes.csproj
    |-- .gitignore
    |-- README.md
    |--(Archivos de prueba duplicados)

## 5. Responsabilidad de los archivos

| Archivo | Responsabilidad |
|---|---|
| Edge.cs | Representa una arista con origen, destino y peso. |
| Graph.cs | Administra los vértices y las listas de adyacencia. |
| CityFile.cs | Lee y valida el archivo de calles. |
| Package.cs | Representa un paquete y sus ubicaciones. |
| PackageFile.cs | Lee y valida las tareas de los paquetes. |
| Stop.cs | Representa una acción de recogida o entrega. |
| ShortestPaths.cs | Implementa Dijkstra y reconstruye caminos. |
| RoutePlanner.cs | Genera, optimiza y valida las rutas. |
| RoutePrinter.cs | Presenta las paradas, caminos y distancias. |
| Program.cs | Coordina la ejecución de la aplicación. |
| Tests/ | Contiene los archivos y scripts de pruebas. |

## 6. Requisitos de ejecución

Para ejecutar el proyecto es necesario tener instalado:

- El SDK de .NET compatible con el proyecto.
- Una terminal de comandos.
- Git, si se desea clonar el repositorio.

Visual Studio Code es el editor utilizado durante el desarrollo,
pero no es obligatorio para ejecutar la aplicación.

Para comprobar la instalación de .NET:

```bash
dotnet --version
```

## 7. Compilación y ejecución

Desde la carpeta principal del proyecto, ejecutar:

```bash
dotnet restore
dotnet build
```

### 7.1. Ejecución del caso original

```bash
dotnet run -- city.txt packages.txt D
```

Los argumentos corresponden a:

1. Archivo que contiene las calles de la ciudad.
2. Archivo que contiene las tareas de los paquetes.
3. Ubicación inicial del repartidor.

### 7.2. Ejecución del ejemplo pequeño

```bash
dotnet run -- city_mini.txt packages_mini.txt A
```

### 7.3. Ejecución interactiva

```bash
dotnet run
```

En este modo, el programa solicita los nombres de los archivos
y la ubicación inicial mediante la consola.

## 8. Formato de los archivos planos

### 8.1. Archivo de calles

Cada línea contiene cuatro campos:

    from,to,distance_in_meters,direction

Ejemplo:

    A,B,300,TwoWay
    B,C,100,TwoWay
    C,D,200,OneWay

El valor TwoWay representa una calle de doble sentido.
El valor OneWay representa una calle de un solo sentido.

Las distancias se expresan en metros.

### 8.2. Archivo de paquetes

Cada línea contiene tres campos:

    location,action,package

Ejemplo:

    C,Pickup,1
    G,Delivery,1

Pickup representa la recogida de un paquete y Delivery
representa su entrega.

Cada paquete debe tener exactamente una recogida y una entrega.

El orden de las líneas del archivo no determina el orden
en el que se deben ejecutar las tareas.

## 9. Representación de la ciudad

La ciudad se representa mediante un grafo dirigido y ponderado.

Cada ubicación corresponde a un vértice y cada conexión
entre ubicaciones corresponde a una arista.

Para almacenar las conexiones se utiliza una lista de adyacencia
implementada mediante un diccionario.

Las calles de doble sentido generan dos aristas dirigidas,
mientras que las calles de un solo sentido generan únicamente
una arista.

El caso original contiene:

- 100 ubicaciones.
- 142 calles.
- 112 calles de doble sentido.
- 30 calles de un solo sentido.
- 254 aristas dirigidas.
- 30 paquetes.
- 60 acciones de recogida y entrega.

Esta representación permite respetar las restricciones
de circulación durante el cálculo de las rutas.

## 10. Algoritmo de Dijkstra

El algoritmo de Dijkstra se utiliza para encontrar el camino
de menor distancia desde una ubicación de origen hasta
las demás ubicaciones del grafo.

La implementación utiliza PriorityQueue para seleccionar
la ubicación pendiente con menor distancia acumulada.

Durante la ejecución se almacenan:

- Las distancias mínimas conocidas.
- Los vértices anteriores de cada camino.
- Las ubicaciones pendientes de procesamiento.

Cuando se encuentra un camino más corto hacia un vértice,
se actualiza su distancia y su predecesor.

Los predecesores permiten reconstruir el camino completo
entre dos ubicaciones.

También se utiliza una caché de resultados para evitar
ejecutar Dijkstra repetidamente desde un mismo origen.

Como el grafo es dirigido, la distancia entre dos ubicaciones
no necesariamente es igual en ambos sentidos.

## 11. Estrategia utilizada para ordenar las paradas

Para resolver el problema se decidió combinar diferentes
estrategias heurísticas.

La finalidad es encontrar una ruta de buena calidad en un
tiempo razonable, sin necesidad de evaluar todas las
combinaciones posibles.

### 11.1. Vecino más cercano

La primera estrategia consiste en seleccionar la ubicación
más cercana que tenga una tarea disponible.

Una recogida está disponible cuando el paquete todavía
no ha sido recogido.

Una entrega está disponible únicamente cuando el paquete
correspondiente ya fue recogido.

Al llegar a una ubicación, se realizan las tareas disponibles
que corresponden a ese punto.

Esta estrategia permite construir rápidamente una primera
ruta válida.

Sin embargo, seleccionar siempre la ubicación más cercana
no garantiza que el recorrido completo sea el más corto.

En el caso original, esta estrategia produce una distancia
de 40.52 km.

### 11.2. Inserción de paquetes

La segunda estrategia consiste en insertar las acciones de
recogida y entrega de cada paquete dentro de una ruta.

Se evalúan diferentes posiciones para ambas acciones,
calculando cuánto aumenta la distancia total.

La posición seleccionada es aquella que produce el menor
incremento de distancia entre las alternativas evaluadas.

Durante este proceso se garantiza que la recogida siempre
aparezca antes de la entrega correspondiente.

### 11.3. Reubicación de paquetes

Una vez construida una ruta, se intenta mejorar su distancia
mediante la reubicación de paquetes completos.

Para ello, se retiran temporalmente las dos acciones de
un paquete y se buscan nuevas posiciones para insertarlas.

Si la nueva ruta es válida y tiene una distancia inferior,
se conserva la modificación.

### 11.4. Reubicación de acciones individuales

También se evalúa la posibilidad de mover una acción
individual a otra posición dentro de la ruta.

La modificación únicamente se acepta cuando:

- La nueva ruta es válida.
- Se conserva la precedencia de recogida y entrega.
- La distancia total disminuye.

Estas mejoras se repiten mientras se encuentren
alternativas que reduzcan la distancia.

### 11.5. Reinicios

Para evitar depender exclusivamente de una única solución
inicial, se generan diferentes órdenes de inserción.

Cada solución se somete nuevamente a los procesos
de optimización.

Al finalizar, se selecciona la ruta válida de menor distancia
entre todas las soluciones encontradas.

Se utiliza una semilla fija para que los experimentos sean
reproducibles bajo la misma configuración.

La combinación de estas estrategias permitió reducir
la distancia del caso original de 40.52 km a 30.38 km.

## 12. ¿Por qué no utilice fuerza bruta?

No se utiliza fuerza bruta porque la cantidad de combinaciones
crece de manera factorial al aumentar el número de paquetes.

El caso original contiene 30 paquetes, lo que representa
60 acciones diferentes.

Si se intentaran evaluar todas las permutaciones de las
60 acciones, existirían inicialmente 60! posibilidades.

Incluso descartando las combinaciones que entregan un
paquete antes de recogerlo, la cantidad de órdenes posibles
continúa siendo extremadamente grande.

Evaluar todas estas alternativas sería computacionalmente
impráctico para el tamaño del problema.

Por esta razón, se utilizan estrategias heurísticas que
permiten encontrar soluciones válidas y eficientes
sin recorrer todo el espacio de búsqueda.

Estas estrategias no garantizan encontrar el óptimo global,
pero permiten obtener resultados de buena calidad en
un tiempo razonable.

## 13. Validaciones implementadas

El programa incorpora validaciones para detectar:

- Archivos inexistentes.
- Cantidad incorrecta de campos.
- Distancias negativas, nulas o inválidas.
- Sentidos de circulación incorrectos.
- Calles duplicadas.
- Ubicaciones inexistentes.
- Acciones desconocidas.
- Identificadores de paquetes inválidos.
- Recogidas duplicadas.
- Entregas duplicadas.
- Recogidas o entregas faltantes.
- Posiciones iniciales inexistentes.
- Ubicaciones inalcanzables.
- Rutas que incumplen el orden de recogida y entrega.

Los errores de formato incluyen el archivo y el número
de línea correspondiente cuando procede.

## 14. Verificación de la ruta

Antes de presentar el resultado, se comprueba que:

- Todos los paquetes sean recogidos.
- Todos los paquetes sean entregados.
- Ningún paquete se entregue antes de ser recogido.
- Las acciones correspondan a las ubicaciones correctas.
- Los caminos respeten el sentido de las calles.
- La distancia total coincida con la suma de los tramos.

La clase RoutePrinter reconstruye los caminos y suma
los pesos de las aristas recorridas.

Posteriormente, compara esta suma con la distancia
calculada por RoutePlanner.

En la ejecución registrada del caso original, ambas
distancias fueron iguales a 30380 metros.

## 15. Resultados obtenidos

### 15.1. Caso original


### 15.1. Caso original

| Indicador | Resultado |
|---|---:|
| Ubicaciones | 100 |
| Calles | 142 |
| Paquetes | 30 |
| Acciones realizadas | 60 |
| Paradas agrupadas | 45 |
| Distancia voraz | 40.52 km |
| Primera ruta optimizada | 31.59 km |
| Ruta optimizada final | 30.38 km |
| Distancia ahorrada | 10.14 km |
| Porcentaje de mejora | 25.02 % |
| Tiempo de optimización | 9583 ms |
| Diferencia entre distancias | 0 m |
| Ruta válida | Sí |

El tiempo corresponde a una ejecución concreta y puede
variar dependiendo del equipo.


### 15.2. Caso pequeño


### 15.2. Caso pequeño

| Indicador | Resultado |
|---|---:|
| Ubicaciones | 7 |
| Calles | 7 |
| Paquetes | 3 |
| Acciones realizadas | 6 |
| Paradas agrupadas | 5 |
| Distancia voraz | 2.64 km |
| Distancia optimizada | 2.44 km |
| Distancia ahorrada | 0.20 km |
| Porcentaje de mejora | 7.58 % |
| Tiempo de optimización | 37 ms |
| Diferencia entre distancias | 0 m |
| Ruta válida | Sí |

El resultado coincide con la distancia de referencia
del ejemplo pequeño presentado en el taller.


## 16. Comparación con las referencias del taller

| Estrategia | Distancia |
|---|---:|
| Vecino más cercano del profesor | 40.52 km |
| Vecino más cercano del proyecto | 40.52 km |
| Primera optimización del proyecto | 31.59 km |
| Ruta optimizada del profesor | 30.38 km |
| Ruta optimizada del proyecto | 30.38 km |

La ruta obtenida iguala la referencia optimizada del profesor.

Además, se encuentra por debajo del límite de 32.00 km
establecido para alcanzar la puntuación máxima ordinaria
del criterio de calidad de la ruta.

## 17. Pruebas automatizadas

El proyecto contempla una carpeta Tests con archivos
diseñados para evaluar casos válidos e inválidos.

Para ejecutar el conjunto de pruebas desde PowerShell:

```powershell
.\Tests\RunTests.ps1

O se puede usar 

powershell -ExecutionPolicy Bypass -File ".\Tests\RunTests.ps1"
```

Las pruebas permiten comprobar el funcionamiento de los
cargadores, las validaciones y la detección de errores.

Sin ningun error encontrado en esta verificacion/auditoria de los archivos

## 18. Salida completa del caso original

```text
========================================
        DELIVERY ROUTES SYSTEM
========================================


Calculando ruta...

Posición inicial: D
Paquetes: 30   Ubicaciones: 100   Calles: 142 (30 de un solo sentido)

1. En D (0 m): recoger paquete 18.

2. Ir de D a AR (1110 m): recoger paquete 20.
   Camino: D -> BT -> P -> CB -> AD -> AR

3. Ir de AR a BB (150 m): recoger paquete 16.
   Camino: AR -> BB

4. Ir de BB a AJ (400 m): recoger paquetes 23 y 26.
   Camino: BB -> AJ

5. Ir de AJ a BE (1660 m): recoger paquete 7.
   Camino: AJ -> BB -> AR -> AD -> CB -> P -> BT -> BE

6. Ir de BE a X (490 m): recoger paquete 12.
   Camino: BE -> E -> X

7. Ir de X a BU (560 m): recoger paquetes 8 y 28.
   Camino: X -> B -> BU

8. Ir de BU a CN (430 m): recoger paquetes 1, 2 y 3.
   Camino: BU -> CN

9. Ir de CN a CS (1780 m): recoger paquete 19.
   Camino: CN -> BU -> AM -> AK -> AX -> AQ -> BS -> CS

10. Ir de CS a BS (310 m): recoger paquete 25.
   Camino: CS -> BS

11. Ir de BS a CR (520 m): entregar paquete 20.
   Camino: BS -> CT -> CR

12. Ir de CR a CH (680 m): recoger paquete 10.
   Camino: CR -> BO -> CJ -> CH

13. Ir de CH a CU (1050 m): recoger paquete 15.
   Camino: CH -> CJ -> CV -> BX -> CU

14. Ir de CU a CV (360 m): entregar paquete 28.
   Camino: CU -> CV

15. Ir de CV a M (700 m): entregar paquete 1.
   Camino: CV -> W -> CM -> M

16. Ir de M a AE (430 m): entregar paquete 26.
   Camino: M -> CM -> AE

17. Ir de AE a AP (370 m): recoger paquete 5.
   Camino: AE -> AP

18. Ir de AP a AM (390 m): recoger paquete 30.
   Camino: AP -> AM

19. Ir de AM a AX (270 m): recoger paquete 17.
   Camino: AM -> AK -> AX

20. Ir de AX a BV (630 m): entregar paquete 19.
   Camino: AX -> F -> BV

21. Ir de BV a AB (470 m): recoger paquete 4.
   Camino: BV -> AB

22. Ir de AB a BW (2360 m): entregar paquete 30.
   Camino: AB -> BV -> F -> AX -> S -> K -> N -> BW

23. Ir de BW a CL (270 m): recoger paquete 14.
   Camino: BW -> CL

24. Ir de CL a R (360 m): recoger paquetes 6 y 21.
   Camino: CL -> R

25. Ir de R a BN (810 m): entregar paquete 7.
   Camino: R -> CL -> BN

26. Ir de BN a AI (1130 m): recoger paquete 24.
   Camino: BN -> Y -> AV -> CG -> AI

27. Ir de AI a AO (170 m): entregar paquete 3 y recoger paquete 11.
   Camino: AI -> AO

28. Ir de AO a BM (720 m): entregar paquetes 2 y 10.
   Camino: AO -> AI -> AS -> BM

29. Ir de BM a BI (1750 m): recoger paquete 13.
   Camino: BM -> AS -> BH -> BL -> CO -> BI

30. Ir de BI a BY (990 m): entregar paquete 16.
   Camino: BI -> CO -> AZ -> V -> O -> BY

31. Ir de BY a Q (390 m): recoger paquetes 22 y 29.
   Camino: BY -> Q

32. Ir de Q a AA (1450 m): entregar paquete 12.
   Camino: Q -> BJ -> CI -> Z -> AA

33. Ir de AA a AC (900 m): entregar paquete 17.
   Camino: AA -> Z -> CI -> AC

34. Ir de AC a CD (130 m): entregar paquete 25.
   Camino: AC -> CD

35. Ir de CD a BF (710 m): entregar paquetes 18 y 23.
   Camino: CD -> BA -> AG -> BF

36. Ir de BF a AP (760 m): entregar paquetes 11 y 22.
   Camino: BF -> X -> B -> AP

37. Ir de AP a AT (350 m): entregar paquetes 14 y 15 y recoger paquete 27.
   Camino: AP -> AT

38. Ir de AT a AQ (200 m): entregar paquete 6 y recoger paquete 9.
   Camino: AT -> AQ

39. Ir de AQ a CT (350 m): entregar paquete 4.
   Camino: AQ -> BS -> CT

40. Ir de CT a T (1420 m): entregar paquetes 24 y 27.
   Camino: CT -> BK -> CV -> W -> CF -> T

41. Ir de T a BE (440 m): entregar paquete 21.
   Camino: T -> BE

42. Ir de BE a CP (460 m): entregar paquete 9.
   Camino: BE -> BT -> CP

43. Ir de CP a AD (670 m): entregar paquetes 5 y 13.
   Camino: CP -> BT -> P -> CB -> AD

44. Ir de AD a AR (280 m): entregar paquete 8.
   Camino: AD -> AR

45. Ir de AR a AJ (550 m): entregar paquete 29.
   Camino: AR -> BB -> AJ

Verificación de distancias:
Suma de los tramos: 30380 m
Distancia del planificador: 30380 m
Diferencia: 0 m
Verificación correcta.

Todos los paquetes fueron recogidos y entregados.
Recorrido total: 30.38 km

========================================
       ESTADÍSTICAS DE OPTIMIZACIÓN
========================================
Ruta válida: Sí
Acciones realizadas: 60
Distancia voraz: 40.52 km
Distancia optimizada: 30.38 km
Distancia ahorrada: 10.14 km
Mejora: 25.02%
Tiempo de optimización: 9760 ms
========================================
```

## 19. Salida completa del ejemplo pequeño

```text
========================================
        DELIVERY ROUTES SYSTEM
========================================


Calculando ruta...

Posición inicial: A
Paquetes: 3   Ubicaciones: 7   Calles: 7 (1 de un solo sentido)

1. Ir de A a E (550 m): recoger paquete 2.
   Camino: A -> B -> E

2. Ir de E a C (350 m): recoger paquete 1.
   Camino: E -> B -> C

3. Ir de C a D (200 m): entregar paquete 2.
   Camino: C -> D

4. Ir de D a G (520 m): entregar paquete 1 y recoger paquete 3.
   Camino: D -> F -> G

5. Ir de G a A (820 m): entregar paquete 3.
   Camino: G -> F -> E -> B -> A

Verificación de distancias:
Suma de los tramos: 2440 m
Distancia del planificador: 2440 m
Diferencia: 0 m
Verificación correcta.

Todos los paquetes fueron recogidos y entregados.
Recorrido total: 2.44 km

========================================
       ESTADÍSTICAS DE OPTIMIZACIÓN
========================================
Ruta válida: Sí
Acciones realizadas: 6
Distancia voraz: 2.64 km
Distancia optimizada: 2.44 km
Distancia ahorrada: 0.20 km
Mejora: 7.58%
Tiempo de optimización: 40 ms
========================================
```

## 20. Conclusiones

El desarrollo de este proyecto permitió aplicar conceptos
de programación orientada a objetos, archivos planos,
estructuras de datos, grafos y algoritmos de optimización.

La representación de la ciudad mediante un grafo dirigido
permitió respetar las restricciones de circulación,
mientras que el algoritmo de Dijkstra facilitó el cálculo
de los caminos de menor distancia.

La estrategia de vecino más cercano permitió construir
una solución inicial válida, pero la incorporación de
inserciones, reubicaciones y reinicios permitió mejorar
considerablemente el resultado.

En el caso original se obtuvo una reducción de 10.14 km,
equivalente al 25.02 % respecto a la estrategia voraz.

Finalmente, las validaciones incorporadas permiten
detectar inconsistencias en los archivos y comprobar
la validez de los recorridos.

El proyecto demuestra que es posible resolver problemas
de planificación de rutas mediante estrategias heurísticas,
obteniendo soluciones eficientes sin evaluar todas las
combinaciones posibles.

