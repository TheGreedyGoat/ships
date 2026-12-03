using Fleets;
using UnityCommunity.UnitySingleton;
using UnityEngine;

public class NPCSpawnManager : MonoSingleton<NPCSpawnManager>
{
    [SerializeField]
    private float minSpawnDistance = 100;

    [SerializeField]
    private float maxSpawnDistance = 500;

    [SerializeField]
    private ShipData data;

    [SerializeField]
    private ShipStatBlock stats;

    [SerializeField]
    private Ship prefab;

    public void SpawnAroundPlayer(Fleet fleet)
    {
        new RequestPlayerShip(s =>
        {
            SpawnNPC(GetRandomSpawnPosition(s.transform.position), fleet);
        }).Raise();
    }

    public Vector3 GetRandomSpawnPosition(Vector3 playerPosition)
    {
        float r = Random.Range(minSpawnDistance, maxSpawnDistance);
        float angle = Random.Range(0, MyUtility.TAU);

        return new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * r
            + playerPosition;
    }

    public void SpawnNPC(Vector3 position, Fleet fleet = null)
    {
        var ship = Instantiate(
            prefab,
            position,
            Quaternion.Euler(new(0, Random.Range(0, 360), 0))
        );
        ship.Stats = stats;
        ship.Data = data;
        ship.Bake();

        var npc = ship.gameObject.GetComponent<NPCCore>();
        npc.Setup();
        float rand = Random.Range(1000, 10000);
        ship.HP.Name = $"NPC {rand}";
        ship.gameObject.name = $"NPC {rand}";
        if (fleet == null)
        {
            fleet = new($"Fleet {rand}");
        }

        fleet.AddMember(ship.HP);
    }
}
