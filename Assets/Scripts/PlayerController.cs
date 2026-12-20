using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueAmount = 1700f; 

    [SerializeField] float baseSpeed = 200f;
    [SerializeField] float boostSpeed = 450f;

    [SerializeField]  ParticleSystem powerupParicles;

 
    InputAction moveAction; 
    Rigidbody2D rigidbodyPlayer; 
    SurfaceEffector2D surfaceEffector2d;
    Vector2 moveVector;
    ScoreManager scoreManager;

    bool canControlPlayer = true;
    float previousRotation;
    float totalRotation;
    int activePowerups = 0;
  


    
    
    void Start()
    {
        
        moveAction = InputSystem.actions.FindAction("Move");
        rigidbodyPlayer = GetComponent<Rigidbody2D>();
        surfaceEffector2d = FindAnyObjectByType<SurfaceEffector2D>();
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }

     
    void Update()
    {
        if(canControlPlayer){
            RotatePlayer();
            BoostPlayer();
            CalculateFlips();
        }



        
    }

    void RotatePlayer(){

       
        //move action is of type vector 2 (x,y) for up-down and left-right
         

        moveVector = moveAction.ReadValue<Vector2>(); 


        //print(moveVector); 

        if(moveVector.x<0){

            rigidbodyPlayer.AddTorque(torqueAmount);


        }

        else if(moveVector.x>0){

            rigidbodyPlayer.AddTorque(-torqueAmount);


        }

    }

    void BoostPlayer(){

        if(moveVector.y>0){

            surfaceEffector2d.speed = boostSpeed;

    

        }

        else {

            surfaceEffector2d.speed = baseSpeed;


        }


    }

    public void DisableControls(){

        canControlPlayer = false;

    }


    void CalculateFlips()
    {
        float currentRotation = transform.rotation.eulerAngles.z;

        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);
        // getting difference between previous and current rotation

        if(totalRotation >= 340f || totalRotation <= -340f){
            //340 for leniency towards the player not having to do a perfect flip
            

            totalRotation = 0f;
            scoreManager.AddScore(100); // 100 points for each flip
   
        } 
        
        previousRotation = currentRotation;
    

    }

    public void ActivatePowerup(PowerupSO powerup)
    {
        powerupParicles.Play();
        activePowerups += 1;

        if (powerup.GetPowerupType() == "speed")
        {
            baseSpeed += powerup.GetPowerupValueChange();
            boostSpeed += powerup.GetPowerupValueChange();
        }

        else if (powerup.GetPowerupType() == "torque")
        {
            torqueAmount += powerup.GetPowerupValueChange();
        }

    }

    public void DeactivatePowerup(PowerupSO powerup)
    {

        activePowerups -= 1;

        if(activePowerups == 0){
            powerupParicles.Stop();
        }
        if (powerup.GetPowerupType() == "speed")
        {
            baseSpeed -= powerup.GetPowerupValueChange();
            boostSpeed -= powerup.GetPowerupValueChange();
        }

        else if (powerup.GetPowerupType() == "torque")
        {
            torqueAmount -= powerup.GetPowerupValueChange();
        }

    }


}
