using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    InputAction moveAction; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {

        //move action is of type vector 2 (x,y) for up-down and left-right
        Vector2 moveVector; 

        moveVector = moveAction.ReadValue<Vector2>(); 
        print(moveVector); 
    }
}
