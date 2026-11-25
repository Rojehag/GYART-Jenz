using System;
using System.Runtime.InteropServices;
using TMPro;
using Unity.Netcode;
using UnityEngine;


public class Timer : NetworkBehaviour
{
    public NetworkVariable<float> timer = new NetworkVariable<float>(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public NetworkVariable<bool> timerRunning = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    [SerializeField] private TextMeshProUGUI timerText;

    void Start()
    {
        timerText.text = "Bajen har bara 1 sm guld!";
    }

    void Update()
    {
        // Endast servern får skriva till NetworkVariable
        if (IsServer && timerRunning.Value)
        {
            timer.Value += Time.deltaTime;
        }

        // Alla (både server och klienter) uppdaterar sin egen UI-text
        // FloorToInt förhindrar att tiden avrundas uppåt i förtid
        //print(timer.Value);
        int minutes = Mathf.FloorToInt(timer.Value / 60f);
        int seconds = Mathf.FloorToInt(timer.Value % 60f);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}

