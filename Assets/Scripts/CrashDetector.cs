using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour

{
    [SerializeField] float crashDelay = 1f;
    [SerializeField] ParticleSystem crashParticles;

    PlayerController playerController;

   

    void Update()
    {
      playerController =  FindFirstObjectByType<PlayerController>();
    }

    void OnTriggerEnter2D(Collider2D collision){

        int layerIndex = LayerMask.NameToLayer("Floor");

        

        if(collision.gameObject.layer == layerIndex ){
            crashParticles.Play();
            playerController.DisableControls();
         
            Invoke("ReloadScene", crashDelay);


        }
        


    }

    void ReloadScene(){
        SceneManager.LoadScene(0);


    }
}
