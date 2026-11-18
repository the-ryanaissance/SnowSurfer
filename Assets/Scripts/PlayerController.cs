using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueAmount = 1000f; 
 
    InputAction moveAction; 
    Rigidbody2D rigidbodyPlayer; 
    
    void Start()
    {
        
        moveAction = InputSystem.actions.FindAction("Move");
        rigidbodyPlayer = GetComponent<Rigidbody2D>();
    }

     
    void Update()
    {

        //move action is of type vector 2 (x,y) for up-down and left-right
        Vector2 moveVector; 

        moveVector = moveAction.ReadValue<Vector2>(); 


        print(moveVector); 

        if(moveVector.x<0){

            rigidbodyPlayer.AddTorque(torqueAmount);


        }

        else if(moveVector.x>0){

            rigidbodyPlayer.AddTorque(-torqueAmount);


        }


        


    }
}
