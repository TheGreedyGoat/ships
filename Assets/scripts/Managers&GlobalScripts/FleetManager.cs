using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Fleets
{
    public class FleetManager
        : MonoBehaviour,
            IGamePlayEventListener<EventFleetCreated>,
            IGamePlayEventListener<EventJoinFleet>,
            IGamePlayEventListener<RequestFleetInfo>,
            IGamePlayEventListener<EventAttack>,
            IGamePlayEventListener<EventPlayerSpawned>,
            IGamePlayEventListener<EventDisabled>,
            IGamePlayEventListener<RequestFleetStance>,
            IRequestable<FleetManager>
    {
        public FleetManager RequestInstance => this;

        // [SerializeField]
        Dictionary<IHittableObject, Fleet> fleetMembers;
        public List<IHittableObject> knownMembers =>
            fleetMembers?.Keys.ToList() ?? new();

        [SerializeField]
        private Fleet playerFleet;
        public Fleet PlayerfLeet => playerFleet;

        [SerializeField]
        private List<Fleet> knownFleets;

        void Awake()
        {
            knownFleets ??= new();
            knownFleets.Add(playerFleet);
            GameplayEventBus.Register<EventFleetCreated>(this);
            GameplayEventBus.Register<EventJoinFleet>(this);
            GameplayEventBus.Register<RequestFleetInfo>(this);
            GameplayEventBus.Register<EventAttack>(
                this,
                evt =>
                {
                    var info = evt.info;
                    return false;
                    return TryGetFleetOf(info.attacker, out Fleet aFleet)
                        && TryGetFleetOf(info.victim, out Fleet vFleet)
                        && aFleet != vFleet;
                }
            );
            GameplayEventBus.Register<EventDisabled>(this);

            DebugManager.Instance.EnableRegistrationLogForSingleAction(() =>
            {
                GameplayEventBus.Register<EventPlayerSpawned>(this);
            });
            GameplayEventBus.Register<SingleInstanceRequest<FleetManager>>(
                this
            );
        }

        public void Start()
        {
            print("Requesting player ship");
            new RequestPlayerShip(p =>
            {
                print("There it is");
                new EventJoinFleet(p.Ship.HP, playerFleet).Raise();
            }).Raise();
        }

        private void JoinFleet(IHittableObject entity, Fleet fleet)
        {
            fleetMembers ??= new();
            fleetMembers[entity] = fleet;
        }

        private void LeaveFleet(IHittableObject entity)
        {
            if (fleetMembers.TryGetValue(entity, out _))
            {
                fleetMembers.Remove(entity);
            }
        }

        public bool TryGetFleetOf(IHittableObject entity, out Fleet fleet)
        {
            return fleetMembers.TryGetValue(entity, out fleet);
        }

        //
        //  ######      ###    ##     ## ######## ########  ##          ###    ##    ##      ######## ##     ## ######## ##    ## ########  ######
        // ##    ##    ## ##   ###   ### ##       ##     ## ##         ## ##    ##  ##       ##       ##     ## ##       ###   ##    ##    ##    ##
        // ##         ##   ##  #### #### ##       ##     ## ##        ##   ##    ####        ##       ##     ## ##       ####  ##    ##    ##
        // ##   #### ##     ## ## ### ## ######   ########  ##       ##     ##    ##         ######   ##     ## ######   ## ## ##    ##     ######
        // ##    ##  ######### ##     ## ##       ##        ##       #########    ##         ##        ##   ##  ##       ##  ####    ##          ##
        // ##    ##  ##     ## ##     ## ##       ##        ##       ##     ##    ##         ##         ## ##   ##       ##   ###    ##    ##    ##
        //  ######   ##     ## ##     ## ######## ##        ######## ##     ##    ##         ########    ###    ######## ##    ##    ##     ######
        //

        public void OnGameplayEvent(EventFleetCreated gameplayEvent)
        {
            var fleet = gameplayEvent.NewFleet;
            knownFleets ??= new();
            knownFleets.Add(fleet);
        }

        public void OnGameplayEvent(EventJoinFleet gameplayEvent)
        {
            JoinFleet(gameplayEvent.joining, gameplayEvent.fleet);
        }

        public void OnGameplayEvent(RequestFleetInfo gameplayEvent)
        {
            Fleet fleet;
            TryGetFleetOf(gameplayEvent.member, out fleet);
            gameplayEvent.Respond(fleet);
        }

        public void OnGameplayEvent(EventAttack gameplayEvent)
        {
            // TryGetFleetOf(gameplayEvent.info.victim, out var vFleet);
            // TryGetFleetOf(gameplayEvent.info.attacker, out var aFleet);
            // vFleet.DeclareWar(aFleet);
        }

        public void OnGameplayEvent(EventPlayerSpawned gameplayEvent)
        {
            Debug.Log("Player spawn detected");
            new EventJoinFleet(
                gameplayEvent.Player.Ship.HP,
                playerFleet
            ).Raise();
        }

        public void OnGameplayEvent(EventDisabled gameplayEvent)
        {
            LeaveFleet(gameplayEvent.victim);
        }

        public void OnGameplayEvent(RequestFleetStance gameplayEvent)
        {
            Stance stance = Stance.Neutral;
            Fleet sFleet = null;
            Fleet oFleet = null;
            if (
                TryGetFleetOf(gameplayEvent.self, out sFleet)
                && TryGetFleetOf(gameplayEvent.other, out oFleet)
            )
            {
                if (sFleet == oFleet)
                    stance = Stance.Friendly;
                else if (sFleet.IsEnemy(oFleet))
                    stance = Stance.Enemy;
            }
            gameplayEvent.Respond(new(sFleet, oFleet, stance));
        }
    }
}
