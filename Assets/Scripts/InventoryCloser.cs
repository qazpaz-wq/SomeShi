using UnityEngine;

public class InventoryCloser : MonoBehaviour
{
    [SerializeField] private PlayerController controller;
    [SerializeField] private GameObject ItemBar;

    // Update is called once per frame
    void Update()
    {
       ItemBar.SetActive(controller.enabled); 
    }
}
