using System.Collections.Generic;
using UnityEngine;

namespace Fleets
{
    public class FleetManager
        : MonoBehaviour,
            IGamePlayEventListener<EventFleetCreated>,
            IGamePlayEventListener<EventJoinFleet>,
            IGamePlayEventListener<EventRequestFleetInfo>,
            IGamePlayEventListener<EventAttack>
    {
        Dictionary<IHittableObject, Fleet> fleetMembers;
        private List<Fleet> knownFleets;

        public void Start()
        {
            GameplayEventBus.Register<EventFleetCreated>(this);
            GameplayEventBus.Register<EventJoinFleet>(this);
            GameplayEventBus.Register<EventRequestFleetInfo>(this);
            GameplayEventBus.Register<EventAttack>(
                this,
                evt =>
                {
                    var info = evt.info;
                    return TryGetFleetOf(info.attacker, out Fleet aFleet)
                        && TryGetFleetOf(info.victim, out Fleet vFleet)
                        && aFleet != vFleet;
                }
            );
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

        private bool TryGetFleetOf(IHittableObject entity, out Fleet fleet)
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

        public void OnGameplayEvent(EventRequestFleetInfo gameplayEvent)
        {
            Fleet fleet;
            TryGetFleetOf(gameplayEvent.member, out fleet);
            gameplayEvent.callback.Invoke(fleet);
        }

        public void OnGameplayEvent(EventAttack gameplayEvent)
        {
            TryGetFleetOf(gameplayEvent.info.victim, out var vFleet);
            TryGetFleetOf(gameplayEvent.info.attacker, out var aFleet);
            vFleet.DeclareWar(aFleet);
        }
    }
}
