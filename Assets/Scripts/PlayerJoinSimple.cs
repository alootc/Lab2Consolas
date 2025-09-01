// PlayerJoinSimple.cs
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJoinSimple : MonoBehaviour
{
    [System.Serializable]
    public class TankPair
    {
        public TankBodyController bodyController;
        public TankTurretController turretController;
    }

    public PlayerInputManager pim;
    public TankPair[] pairs;   // Asignar pares de tanques en el inspector
    private int nextPairIndex = 0;
    private bool assignBodyNext = true;

    private void Awake()
    {
        if (pim == null) pim = GetComponent<PlayerInputManager>();
    }

    // Llamado cuando un nuevo PlayerInput se une (configurar en PlayerInputManager)
    public void OnPlayerJoined(PlayerInput pi)
    {
        if (pairs.Length == 0) return;

        TankPair pair = pairs[nextPairIndex];
        if (assignBodyNext)
        {
            // Vincular este PlayerInput al body
            pair.bodyController.playerInput = pi;
            pi.gameObject.name = "PI_Body_" + nextPairIndex;
            assignBodyNext = false;
        }
        else
        {
            // Vincular este PlayerInput a la torreta
            pair.turretController.playerInput = pi;
            pi.gameObject.name = "PI_Turret_" + nextPairIndex;
            assignBodyNext = true;

            // Pasar al siguiente tanque cuando ya asignamos cuerpo+torreta
            nextPairIndex = (nextPairIndex + 1) % pairs.Length;
        }

        // Opcional: desactivar el PlayerInput visual (solo queremos el dispositivo)
        pi.transform.SetParent(this.transform, false);
    }
}
