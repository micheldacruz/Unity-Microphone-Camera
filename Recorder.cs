using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Recorder : MonoBehaviour
{
    //Declaración de una variable de tipo AudioSource para usar en el código
    private AudioSource audioSource;
    private string dispositivo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Recuperar el componente AudioSource que se agrega a los altavoces, se asigna a la variable de este tipo declarada anteriormente.
        audioSource = GetComponent<AudioSource>();

        // recuperar la lista de micrófonos disponibles en el sistema y verificar si hay alguno disponible
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No hay micrófonos disponibles");
            enabled = false;
            return;
        }

        dispositivo = Microphone.devices[0];
        Debug.Log("Micrófono: " + dispositivo);
        audioSource.clip = Microphone.Start(dispositivo, false, 10, 44100);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            //Reproducir el clip que se ha vinculado al AudioSource
            audioSource.Stop();
            audioSource.Play();
        }

        //En cada frame verificar si el usuario ha decidido parar el micrófono
        if (Input.GetKeyDown(KeyCode.S))
        {
            Microphone.End(dispositivo);
        }
    }
}
