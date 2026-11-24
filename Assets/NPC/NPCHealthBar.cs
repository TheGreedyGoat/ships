using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCHealthBar : MonoBehaviour
{
    [SerializeField]
    float refDist = 10f;

    [SerializeField]
    float refScale = 0.01f;
    Camera cam;

    [SerializeField]
    Image image;

    public String Policy = "";
    public String Goal = "";
    public String Action = "";

    [SerializeField]
    TextMeshProUGUI debugTextDisplay;
    public HitPoints HP;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        float dist = Vector3.Distance(
            cam.transform.position,
            transform.position
        );
        transform.localScale = Vector3.one * refScale * dist / refDist;

        transform.rotation = Quaternion.LookRotation(
            transform.position - cam.transform.position
        );

        image.fillAmount = HP.Current / HP.Max;

        debugTextDisplay.text =
            $"Policy: {Policy}\nGoal: {Goal}\nAction:{Action}";
    }
}
