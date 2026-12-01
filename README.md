# Interfaces Multimodales: Uso de componentes en Unity3D (Parte 1) - Interfaces Inteligentes

Se usan la cámara y el micrófono del ordenador como componentes de entrada en Unity, a través del paquete `UnityEngine`.

## 1. Sonido en la escena de los guerreros

Se reutiliza la escena de la práctica de delegados y eventos: el jugador controla un cubo y, al tocar a un guerrero de un tipo, los del otro tipo van a por su escudo. Se ha añadido un `AudioSource` a cada guerrero con un `AudioClip` asignado (sin *Play On Awake*).

En `ObservadorHumanoide` se comprueba la distancia al escudo en `FixedUpdate`. Cuando es menor que `distanciaLlegada`, el guerrero se detiene y se llama a `audioSource.Play()`. Un booleano `llegado` evita que el sonido se repita.

https://github.com/user-attachments/assets/22a5c771-39db-4844-9113-d8cad08f9339

## 2. Micrófono: grabar y reproducir

Escena en espacio abierto con una pantalla central (un `Quad`) y altavoces (cubos con un `AudioSource`). El script `Recorder` está en el objeto del altavoz.

- `Start()`: comprueba `Microphone.devices`, muestra el dispositivo por consola y lanza `Microphone.Start` (10 s, 44100 Hz, sin bucle), asignando el clip al `AudioSource`.
- Tecla **R**: reproduce por el altavoz lo grabado.
- Tecla **T**: detiene la grabación con `Microphone.End`.

https://github.com/user-attachments/assets/723a12cb-681c-43e3-872a-d4562857d64b

## 3. Cámara en la pantalla

El script `TV` va en el `Quad` de la pantalla. En `Start()` obtiene el material del `Renderer` y crea un `WebCamTexture` con la primera cámara disponible.

- Tecla **S**: asigna la `WebCamTexture` a la `mainTexture` del material y llama a `Play()`.
- Tecla **P**: detiene la captura con `Stop()`.

https://github.com/user-attachments/assets/2fabc075-4c07-4e00-afe5-4257ba67a80e

## 4. Nombre de la cámara en consola

Al iniciar se imprime con `Debug.Log` el nombre del dispositivo (`webcamTexture.deviceName`). También se comprueba antes que exista al menos una cámara.

<img width="798" height="62" alt="Screenshot 2026-12-01 004358" src="https://github.com/user-attachments/assets/182d30fc-f7bc-4d09-959a-3e145a52637f" />

## 5. Captura de fotogramas

Con la tecla **X** (`GetKeyDown`, solo con la cámara activa) se crea un `Texture2D` del tamaño del vídeo, se le copian los píxeles con `SetPixels(GetPixels())`, se confirma con `Apply()` y se guarda como PNG con `File.WriteAllBytes(savePath + captureCounter + ".png", snapshot.EncodeToPNG())`. El contador evita sobrescribir capturas y la textura temporal se libera con `Destroy`.

https://github.com/user-attachments/assets/60cea179-ed36-416b-8cec-d1e527001ed8

## Controles

| Tecla | Acción |
|-------|--------|
| R | Reproducir lo grabado por el micrófono |
| T | Detener la grabación del micrófono |
| S | Iniciar la cámara |
| P | Detener la cámara |
| X | Guardar un fotograma como PNG |

## Notas

- Se comprueba la disponibilidad de micrófonos y cámaras antes de usarlos, ya que puede haber varios o ninguno.
- La grabación del micrófono se limita a los primeros 10 segundos.
- Las capturas se guardan en `/Assets/Scripts/Microphone_Camera/Images/`.
