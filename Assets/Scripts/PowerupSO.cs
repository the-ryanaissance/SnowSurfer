using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Powerup", menuName = "PowerupSO")]
public class PowerupSO : ScriptableObject
{
    [SerializeField] string powerupType;
    [SerializeField] int powerupValueChange;
    [SerializeField] float duration;

    public string GetPowerupType() { 
         return powerupType;  
        }
    public int GetPowerupValueChange() {
        return powerupValueChange;
    }
    public float GetDuration() {
        return duration;
    }


}
