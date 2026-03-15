using System;
using UnityEngine;

public class PowerUpScript : MonoBehaviour
{
   public GameObject[] enemiesActivate;
   public GameObject[]objectsToDesactivate;
   public Bloomcontroller Bloomcontroller;
   private void OnTriggerEnter(Collider other)
   {
      if (other.CompareTag("Player"))
      {
         PlayerController.Instance.GetPowerUp();
         Bloomcontroller.ActivateBloom();
         gameObject.SetActive(false);
         ActivateObjects();
      }
   }

   private void ActivateObjects()
   {
      foreach (GameObject go in enemiesActivate)
      {
         go.SetActive(true);
      }
      
      foreach (GameObject go in objectsToDesactivate)
      {
         go.SetActive(false);
      }
   }
}
