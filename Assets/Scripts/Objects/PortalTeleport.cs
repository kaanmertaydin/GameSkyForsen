using UnityEngine;

public class PortalTeleport : MonoBehaviour
{
    public void TeleportPlayer()
    {
        ArenaManager.Instance.StartArena();
    }

}
