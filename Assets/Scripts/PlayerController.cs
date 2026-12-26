using UnityEngine;

public class PlayerController : MonoBehaviour
{
    //Movement
    [SerializeField] private float speed;
    
    //Varios necesarios
    private Rigidbody rb;
    
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        //variables locales para referirme a la dirección.
        float directionX = Input.GetAxisRaw("Horizontal");
        float directionZ = Input.GetAxisRaw("Vertical");
        
        //Hay que normalizarlo para que no vaya + rápido en diagonal. (Hasta un 41% + rápido)
        Vector3 movement = new Vector3(directionX, 0, directionZ).normalized;
        
        
        //Cojo el linearVelocity, el Vector3 y multiplico la velocidad * el float para que me de un valor.
        rb.linearVelocity = new Vector3(movement.x * speed, rb.linearVelocity.y, movement.z* speed);
        
        
    }
}
