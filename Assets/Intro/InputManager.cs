using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private InputAction move;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DefaultInputs controls = new DefaultInputs();
        move = controls.Game.Movement;
        move.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = move.ReadValue<Vector2>();

        transform.position += new Vector3(input.x, 0, input.y )* Time.deltaTime * 3;
    }
}
