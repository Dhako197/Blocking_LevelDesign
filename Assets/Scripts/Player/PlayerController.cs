using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance{get; private set;}
    
    private bool hasPowerUp = false;
    [SerializeField] private GameObject oldWeaponPrefab;
    [SerializeField] private GameObject newWeaponPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
    }


    public bool HavePowerUp()
    {
        return hasPowerUp;
    }

    public void GetPowerUp()
    {
        oldWeaponPrefab.SetActive(false);
        newWeaponPrefab.SetActive(true);
        hasPowerUp = true;
    }
}
