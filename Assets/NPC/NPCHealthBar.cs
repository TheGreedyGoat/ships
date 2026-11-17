using UnityEngine;
using UnityEngine.UI;

public class NPCHealthBar : MonoBehaviour
{
    Camera cam;

    [SerializeField]
    Image image;

    void Start()
    {
        cam = Camera.main;
    }

    public void UpdateHealth(float maxHP, float currentHP)
    {
        image.fillAmount = currentHP / maxHP;
    }

    void Update()
    {
        transform.rotation = Quaternion.LookRotation(
            transform.position - cam.transform.position
        );
    }
}
