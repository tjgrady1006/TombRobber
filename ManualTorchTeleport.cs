using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManualTorchTeleport : MonoBehaviour
{
    public Transform Torch;
    public Transform Spawn;
    public void Respawn()
    {
        Torch.position = Spawn.position;
    }
}
