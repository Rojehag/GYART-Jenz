using System;
using System.Runtime.InteropServices;
using Unity.Netcode;
using UnityEngine;

public class Timer : NetworkBehaviour
{
    float timer = 0;

    public NetworkVariable<bool> timerRunning = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
        );

    
    [SerializeField] private TMPro.TextMeshProUGUI timerText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
            
        
        
    }

    // Update is called once per frame
    void Update()
    {

        if (timerRunning.Value)
        {
            timer += Time.deltaTime;
            print(timer);
        }

     

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timer / 60);
            int seconds = Mathf.FloorToInt(timer % 60);

            print(minutes + ":" + seconds);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            print("Putting upp text");
        }
    }

   
}
