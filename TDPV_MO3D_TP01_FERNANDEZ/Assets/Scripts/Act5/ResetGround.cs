using UnityEngine;

public class ResetGround : MonoBehaviour
{
    [Header("Player Settings")]
    public Transform player;

    private Vector3 startPosition;
    private Rigidbody playerRb;
    private bool isResetting = false;


    private void Start()
    {
        if ( player == null )
        {
            Debug.LogError("ResetGround: no se asignó el Player.");
            return;
        }

        // Guarda la posición inicial del jugador.
        startPosition = player.position;

        // Obtiene su Rigidbody.
        playerRb = player.GetComponent<Rigidbody>();
    }


    private void OnTriggerEnter(Collider other)
    {
        if ( isResetting || player == null )
        {
            return;
        }

        // Comprueba si el objeto que entró es Rodolfo (player).
        if ( other.transform == player || other.transform.IsChildOf(player) )
        {
            ResetPlayer();
        }
    }


    private void ResetPlayer()
    {
        isResetting = true;

        // Detiene el movimiento del jugador.
        if ( playerRb != null )
        {
            playerRb.velocity = Vector3.zero;
            playerRb.angularVelocity = Vector3.zero;
        }

        // Devuelve al jugador a su posición inicial.
        player.position = startPosition;

        isResetting = false;
    }
}
