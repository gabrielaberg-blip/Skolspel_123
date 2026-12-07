using UnityEngine;
using UnityEngine.InputSystem;

public class Doordevice : MonoBehaviour
{

    [SerializeField] private InputActionReference controls;
    [SerializeField] private LayerMask mask;
    


    void Update()
    {
        bool input = controls.action.WasPressedThisFrame();
         if(input && Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 3f, mask))
         {
            Destroy(hit.transform.gameObject);
            Debug.Log("träff");
         }
    }
}