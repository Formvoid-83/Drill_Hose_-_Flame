using System;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;


[CreateAssetMenu(fileName = "InputManager_SO", menuName = "InputManager_SO")]
public class InputManager_SO : ScriptableObject {
    
    InputSystem_Actions myControls;

    public event Action OnJump;
    public event Action<Vector2> OnMove;
    public event Action OnSpin;
    

    void OnEnable()
    {
        myControls = new InputSystem_Actions();
        myControls.Player.Enable();
        myControls.Player.Move.performed += Move;
        myControls.Player.Move.canceled += Move;
        myControls.Player.Jump.started += Jump;
        myControls.Player.Jump.started += Spin;
    }


    void OnDisable()
    {
        myControls.Player.Move.performed -= Move;
        myControls.Player.Move.canceled -= Move;
        myControls.Player.Jump.started -= Jump;
        myControls.Player.Jump.started -= Spin;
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
    private void Spin(InputAction.CallbackContext ctx)
    {
        OnSpin?.Invoke();
    }

}

