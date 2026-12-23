using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardInput : MonoBehaviour
{
    public Corgi corgi;

    public PoopPlacer poop;
    public void Update()
    {
       // get the buttons pressed
       Keyboard keyboard = Keyboard.current;

       if (keyboard.wKey.isPressed)
       {
           // move the corgi
           corgi.MoveManually(Vector2.up);
       }
       if (keyboard.sKey.isPressed)
       {
           // move the corgi
           corgi.MoveManually(Vector2.down);
       }
       if (keyboard.aKey.isPressed)
       {
           // move the corgi
           corgi.MoveManually(Vector2.left);
       }
       if (keyboard.dKey.isPressed)
       {
           // move the corgi
           corgi.MoveManually(Vector2.right);
       }

       if (keyboard.spaceKey.wasPressedThisFrame)
       {
           poop.Place(corgi.GetPosition());
       }

    }
}
