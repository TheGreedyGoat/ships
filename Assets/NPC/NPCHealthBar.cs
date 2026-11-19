using UnityEngine;
using UnityEngine.UI;

public class NPCHealthBar : MonoBehaviour
{
    Camera cam;

    [SerializeField]
    Image image;

    public HitPoints HP;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        transform.rotation = Quaternion.LookRotation(
            transform.position - cam.transform.position
        );

        image.fillAmount = HP.Current / HP.max;
    }
}
