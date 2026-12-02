using UnityEngine;

public class PowerupManager : MonoBehaviour
{

    [SerializeField] PowerupSO powerup;
    PlayerController playerController;

    SpriteRenderer spriteRenderer;

    float timeLeft; 



    void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Player");

        if(collision.gameObject.layer == layerIndex && spriteRenderer.enabled) {
   

            playerController.ActivatePowerup(powerup);
            spriteRenderer.enabled = false;
        }
    }


    void Start()
    {
            playerController = FindFirstObjectByType<PlayerController>();
 
            
            spriteRenderer = GetComponent<SpriteRenderer>();

            timeLeft = powerup.GetDuration(); 
    }

    // Update is called once per frame
    void Update()
    {
        CountDownTimer();
    }

    void CountDownTimer()
    {
        if (spriteRenderer.enabled)
        {

            if(timeLeft > 0)
            {
             timeLeft -= Time.deltaTime;
                if(timeLeft <= 0)
                {
                    playerController.DeactivatePowerup(powerup);
                }
             
            }

        }

    }
}
