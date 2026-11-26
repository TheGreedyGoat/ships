using System;
using System.Collections.Generic;
using System.Linq;

namespace Fleets
{
    public class FleetManager
        : IGamePlayEventListener<EventFleetCreated>,
            IGamePlayEventListener<EventJoinFleet>,
            IGamePlayEventListener<EventRequestFleetInfo>
    {
        Dictionary<IHittableObject, Fleet> fleetMembers;
        private List<Fleet> knownFleets;

        public FleetManager()
        {
            GameplayEventBus.Register<EventFleetCreated>(this);
            GameplayEventBus.Register<EventJoinFleet>(this);
            GameplayEventBus.Register<EventRequestFleetInfo>(this);
        }

        private void JoinFleet(IHittableObject entity, Fleet fleet)
        {
            fleetMembers ??= new();
            fleetMembers[entity] = fleet;
        }

        private bool TryGetFleetOf(IHittableObject entity, out Fleet fleet)
        {
            return fleetMembers.TryGetValue(entity, out fleet);
        }

        private void LeaveFleet(IHittableObject entity)
        {
            if (fleetMembers.TryGetValue(entity, out _))
            {
                fleetMembers.Remove(entity);
            }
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
            knownFleets ??= new();
            knownFleets.Add(gameplayEvent.NewFleet);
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
    }

    public class EventJoinFleet : IGameplayEvent
    {
        public IHittableObject joining;
        public Fleet fleet;
    }

    public class EventRequestFleetInfo : IGameplayEvent
    {
        public IHittableObject member;
        public Action<Fleet> callback;
    }
}
