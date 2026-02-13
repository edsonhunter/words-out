using System.Collections;
using System.Collections.Generic;
using Assets.GameJam_grupo_03.Scripts.Item;
using Photon.Pun;
using UnityEngine;

public class DestruidorDeLetras : MonoBehaviour
{
    private List<GameObject> paraDestruir;

    void Awake()
    {
        paraDestruir = new List<GameObject>();
    }

    void Start()
    {
        if (this.TryGetComponent<MeshRenderer>(out var mesh))
            mesh.enabled = false;
    }

    public void AdicionarDestrutivel(GameObject destruir)
    {
        paraDestruir.Add(destruir);
    }

    void OnTriggerEnter(Collider other)
    {
        if (paraDestruir.Contains(other.gameObject))
        {
            PhotonNetwork.Destroy(other.gameObject);
            // Destroy(other.gameObject);
        }
    }
}
