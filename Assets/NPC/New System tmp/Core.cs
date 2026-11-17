using UnityEngine;

public class Core : MonoBehaviour
{
    float yawGain = 0.5f;

    Ship ship => GetComponent<Ship>();

    Behaviour2 Behaviour => GetComponent<Behaviour2>();

    public NPCHealthBar HealthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Setup<BehaviourType>()
        where BehaviourType : NPCBehaviour
    {
        gameObject.AddComponent<BehaviourType>();

        HealthBar = Instantiate(
            GlobalValues.Instance.healthbarAsset,
            transform.position + (ship.Data.DeckHeight + 10) * Vector3.up,
            Quaternion.identity,
            transform
        );
        HealthBar.UpdateHealth(
            ship.stats.MaxHP,
            ship.Condition.CurrentHitpoints
        );
    }

    void Update()
    {
        HealthBar.UpdateHealth(
            ship.stats.MaxHP,
            ship.Condition.CurrentHitpoints
        );
    }

    public void UnassignNPC()
    {
        if (Behaviour != null)
        {
            ObjectDestroyer.Destroy(Behaviour);
        }
        ObjectDestroyer.Destroy(this);
    }

    void ShowPreaim(Transform target)
    {
        if (target == null || target.GetComponent<Rigidbody>() == null)
            return;
        // Debug.DrawLine(
        //     transform.position,
        //     PreAim.PredictPreaimPosition(
        //         transform,
        //         target,
        //         target.GetComponent<Rigidbody>().linearVelocity,
        //         ship.CannonStats.CannonBallSpeed,
        //         5
        //     ),
        //     Color.green
        // );
    }
}
