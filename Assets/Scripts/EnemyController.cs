using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //lo que quiero que haya dentro de la máquina de estados:
    enum EnemyStates {Waiting, Attack}
    
    //máquina de estados
    private EnemyStates _EnemyStates;
    
    //Movimiento
    [SerializeField] private float speed;
    
    //Varios necesarios
    private Rigidbody rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    void Update()
    {
        
    }
}
