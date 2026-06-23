using System;
using UnityEngine;
using UnityEngine.InputSystem;


[CreateAssetMenu(fileName = "InputManager_SO", menuName = "InputManager_SO")]
public class InputManager_SO : ScriptableObject {
    
    InputSystem_Actions myControls;

    public event Action OnJump;
    public event Action<Vector2> OnMove;
    public event Action OnInventory;
    

    void OnEnable()
    {
        myControls = new InputSystem_Actions();
        myControls.Player.Enable();
        myControls.Player.Move.performed += Move;
        myControls.Player.Move.canceled += Move;
        myControls.Player.Jump.started += Jump;
    }

    private void Inventory(InputAction.CallbackContext context)
    {
        OnInventory?.Invoke();
    }

    void OnDisable()
    {
        myControls.Player.Move.performed -= Move;
        myControls.Player.Move.canceled -= Move;
        myControls.Player.Jump.started -= Jump;
        myControls.Player.Disable();
    }
    private void Move(InputAction.CallbackContext ctx)
    {
        //Debug.Log("Se mueve en : " + ctx.ReadValue<Vector2>());
        OnMove?.Invoke(ctx.ReadValue<Vector2>());
    }

    private void Jump(InputAction.CallbackContext context)
    {
        //Debug.Log("SALTANDO");
        OnJump?.Invoke();
    }

}

