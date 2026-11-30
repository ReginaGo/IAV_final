# Cambios locales — IA de Enemigos, Pausa y HUD

Resumen de los cambios agregados en esta rama. **Nota:** No se modificó `MonsterMotor.cs` ni los scripts base del equipo para evitar conflictos al hacer merge.

## Qué se agregó / modificó

### 1. Nutcracker (`NutCrackerAI.cs`)
* **Estados (FSM):** `Patrol`, `Scan` y `Attack`.
* **Escaneo (`Scan`):** Cada `10s` se detiene, emite sonido, prende la `Spot Light` y gira durante `3.5s`.
* **Detección por movimiento:** Solo entra en `Attack` si estás dentro de su cono horizontal (`140°`) **y** te mueves (`> 0.02m`). Si te quedas quieta dentro de la luz roja, no ataca.
* **Combate (`Attack`):** Persigue a velocidad `4.3`, dispara a `<= 6m` con línea de visión despejada (`50` de daño, sonido de disparo y `1.8s` de cooldown) y abandona la persecución si te alejas `> 12m` o rompes línea de visión por `2.5s`.

### 2. Eyeless Dog (`EyelessDogAI.cs`)
* **Detección 100% auditiva:** Ignora visión (`SeesPlayer`) y escucha eventos de `NoiseEmission` dentro de su `hearingRange`.
* **Estados (FSM):**
  * `Patrol`: Patrulla alrededor de su punto de origen (`Home`).
  * `Investigate`: Se dirige hacia el origen del sonido detectado durante `4s`.
  * `Attack`: Si escucha ruido fuerte o a corta distancia, embiste rápido (`7.0`) hacia la última posición escuchada.

### 3. Menú de Pausa y HUD (`PauseMenu.cs` & `PlayerHUD.cs`)
* **Pausa con `ESC`:** Congela el tiempo (`Time.timeScale = 0`), pausa el audio, libera el cursor y desactiva temporalmente el control de cámara del jugador para poder dar clic en **Resume** o **Main Menu** sin conflictos de mouse.
* **HUD estilo cámara vieja:** Marco en las 4 esquinas, barra de salud (`HP`) y contador de ítems recolectados (`SCRAP: X / 5`).

## Cómo probarlo en Unity
1. Abre la escena principal y verifica en el **Inspector** del **Nutcracker** que tenga asignados:
   * `Scan Light` (la `Spot Light` hija con `Range` igual al `detectionRange` del motor).
   * Clips de audio en `Sonido Escaneo` y `Sonido Disparo` (con componente `AudioSource` en el objeto).
2. Verifica que exista un **`PauseManager`** con `PauseMenu.cs` apuntando al `PausePanel`, al script de control del jugador y al nombre exacto de la escena `MainMenu`.
3. Presiona **Play** y prueba quedarte quieta bajo la luz roja del Nutcracker, hacer ruido cerca del Eyeless Dog y pausar con `ESC`.