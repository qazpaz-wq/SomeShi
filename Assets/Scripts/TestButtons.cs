using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TestButtons : MonoBehaviour
{

    [SerializeField] private InputActionAsset map;
    private InputAction Reload;
    private InputAction DevMenu;

    private float ReloadPress;
    private float DevMenuPress;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Reload = map.FindActionMap("Dev").FindAction("ReloadScene");
        DevMenu = map.FindActionMap("Dev").FindAction("DevMenu");
    }

    // Update is called once per frame
    void Update()
    {
        ReloadPress = Reload.ReadValue<float>();
        DevMenuPress = DevMenu.ReadValue<float>();

        if(ReloadPress == 1f) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
