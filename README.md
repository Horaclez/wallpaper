# LiteWall 3D — Motor de Fondos 3D Low-Poly para Windows

Un reemplazo ultraligero en **C# WPF (.NET 8)** inspirado en Wallpaper Engine, diseñado para consumir mínima memoria RAM (~25–35 MB) y pausarse automáticamente cuando abres aplicaciones maximizadas o juegos.

## Qué incluye
- **4 escenarios 3D procedurales** generados por matemáticas en tiempo real (sin archivos pesados ni texturas externas):
  1. **Isla Zen Low-Poly:** Isla flotante con cristal luminoso, árboles geométricos, piedras orbitales y nubes.
  2. **Océano Geométrico:** Malla de agua low-poly ondulante con montañas y horizonte solar/lunar.
  3. **Monolitos Orbitales:** Núcleo icosaédrico con anillos cinéticos, satélites y campo de estrellas 3D.
  4. **Jardín de Cristales:** Prismas hexagonales sobre pedestal con partículas flotantes.
- **Anclaje real al escritorio:** Se inserta detrás de los íconos de Windows (`Progman` / `WorkerW`) sin ocupar espacio en la barra de tareas.
- **Auto-pausa inteligente:** Detecta ventanas maximizadas o en pantalla completa y detiene el renderizado (0 % CPU/GPU) hasta que vuelvas al escritorio.
- **Ciclo Día / Tarde / Noche** automático según la hora real o fijado manualmente, más efecto de paralaje con el cursor.

## Compilar en GitHub Actions (sin instalar nada)
1. Sube el contenido de esta carpeta a un repositorio en GitHub.
2. En la pestaña **Actions** se compilarán automáticamente dos ejecutables:
   - `LiteWall3D-Ligero.exe` (~2 MB, usa el .NET 8 integrado de Windows).
   - `LiteWall3D-Portable.exe` (todo-en-uno listo para ejecutar sin dependencias).
