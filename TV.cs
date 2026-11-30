using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TV: MonoBehaviour
{
    //Declaración de variables: Material, WebCamTexture y String para almacenar el path del directorio donde almacenar las imágenes.
    private Material tvMaterial;

    private WebCamTexture webcamTexture;
    
    private string savePath = "C:/Users/miche/Documents/4ING_INFORMATICA/II/Unity/Delegados, Eventos/Assets/Scripts/Microphone_Camera/Images/";
    int captureCounter = 1;
    // Start is called before the first frame update
    void Start()
    {
        //Inicializar el material al que posteriormente se asignará cada imagen-frame de la cámara. 
        // Es necesario obtener el Renderer del objeto sobre el que se pinta, y acceder a su material.
        tvMaterial = GetComponent<Renderer>().material;

        // Comprobar qué cámaras hay antes de usarlas (puede haber varias o ninguna)
        WebCamDevice[] dispositivos = WebCamTexture.devices;
        if (dispositivos.Length == 0)
        {
            Debug.LogError("No hay cámaras disponibles");
            enabled = false;
            return;
        }

        //Usar el constructor de WebCamTexture para inicializar una variable de ese tipo.
        webcamTexture = new WebCamTexture(dispositivos[0].name);
        Debug.Log("Cámara: " + dispositivos[0].name);
    }
 
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            //Asignar a la mainTexture del material lo que capta la cámara. La captura se inicia con nombrevariable_webcamtexture.Start()
            tvMaterial.mainTexture = webcamTexture;
            webcamTexture.Play();
        }
        if (Input.GetKeyDown(KeyCode.P)) 
        {
            //parar la captura de video
            webcamTexture.Stop();
        }
        if (Input.GetKeyDown(KeyCode.X) && webcamTexture.isPlaying) 
        {
            //Tomar fotogramas
            Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
            snapshot.SetPixels (webcamTexture.GetPixels());
            snapshot.Apply();
            System.IO.File.WriteAllBytes(savePath + captureCounter.ToString() +".png", snapshot.EncodeToPNG());
            captureCounter++;
            Destroy(snapshot);
        }
    }

    // Liberar la cámara al cerrar la escena
    void OnDestroy()
    {
        if (webcamTexture != null) webcamTexture.Stop();
    }
}