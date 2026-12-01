# Partida y enemigos

Desde MenuScene, Play Game abre FinalGame. Usa WASD y el ratón para moverte y mirar, Shift izquierdo para correr, E para recoger chatarra, Esc para pausar y R para reiniciar. Entrega cinco piezas delante de la cabaña. Al ganar o perder, Main Menu vuelve al menú.

## Comportamientos

- **Eyeless Dog:** patrulla sin usar la vista. Investiga pasos cercanos y embiste al oír una carrera dentro de su radio o un paso a menos de 3.5 metros.
- **Nutcracker:** alterna patrulla y escaneo. Si ve movimiento al escanear, persigue y puede disparar a seis metros con línea de visión.
- **Bracken:** máquina de estados (acecho, retirada, furia). Busca un punto detrás del jugador. Ser visto provoca retirada; sostener la mirada 2.5 segundos acumula furia y activa una persecución de 6 segundos. Ataca a corta distancia con línea de visión.
- **Coil-Head:** percepción mediante proyección en la cámara y raycasts a varios puntos del cuerpo. Si cualquier punto es visible se detiene inmediatamente, incluida su velocidad residual. Al dejar de mirarlo persigue usando NavMesh. Las paredes y los troncos bloquean la mirada. Una vez alertado conserva al jugador como objetivo.
- **Thumper:** máquina de estados (patrulla, persecución, búsqueda), cono de visión de 140 grados y memoria de última posición vista durante 7 segundos. Acelera en rectas hasta 10 m/s y frena cuando el próximo segmento requiere un giro mayor a 25 grados. No detecta sonido.
- **Movimiento compartido:** NavMeshAgent con rutas recalculadas como máximo cada 0.15 segundos. La percepción se evalúa cada frame para que Coil-Head responda inmediatamente. Los actores usan la capa integrada Ignore Raycast para que los rayos de percepción no choquen con sus propios modelos; el escenario usa Default.

Los valores se pueden ajustar en los componentes del Inspector. `MonsterMotor.player` y `SandboxPlayer.View` están conectados en la escena. Esta es una implementación de prueba de las mecánicas, sin animaciones ni reproducción completa del juego original.

## Recursos y herramientas

`Assets/Mounstros/Thumper.fbx` se extrajo de las mallas Thumper y Thumper_tong del archivo Blender existente; conserva la pose evaluada como malla estática. `Tools/ExportThumper.py` documenta la exportación reproducible con Blender. No es necesario instalar Blender para abrir el FBX ya generado.

`Tools > Monsters > Create sandbox scene` construye la escena cuando todavía no existe. Se niega a sobrescribir una escena existente. Los modelos importados, escenas del menú y Build Settings no se modifican por este constructor.

Para validación automatizada, con Unity cerrado, ejecutar Unity con `-batchmode -projectPath <proyecto> -executeMethod MonsterSandboxValidation.Run -logFile Logs/monster-playmode.log` (sin `-quit` ni `-nographics`). El proceso termina al acabar; escribe resultados y capturas en Logs. Valida congelación/persecución de Coil-Head, oclusión, estados de Bracken, aceleración/giro/búsqueda de Thumper, daño y reinicio.
