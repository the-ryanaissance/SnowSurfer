using UnityEngine;

public class PowerupManager : MonoBehaviour
{

    [SerializeField] PowerupSO powerup;
    PlayerController playerController;

    void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Player");

        if(collision.gameObject.layer == layerIndex ){
            playerController = FindFirstObjectByType<PlayerController>();

            playerController.ActivatePowerup(powerup);
        }
    }


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
