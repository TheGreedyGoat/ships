using System;
using System.Collections.Generic;
using UnityEngine;

namespace Fleets
{
    /// <summary>
    /// WIP
    /// A Fleet acts as the "Team" a member belongs to.
    /// member within one fleet will not attack each other and fleets have different stances between each other
    /// </summary>
    [Serializable]
    public class Fleet
    {
        [SerializeField]
        private String name;
        public String Name => name;

        private List<Fleet> enemies;

        /// <summary>
        /// WIP
        /// A Fleet acts as the "Team" a member belongs to.
        /// members within one fleet will not attack each other and fleets have different stances between each other
        /// </summary>
        public Fleet(String name)
        {
            this.name = name;
            enemies = new();
            GameplayEventBus.Raise(new EventFleetCreated() { NewFleet = this });
        }

        /// <summary>
        /// Make a ship join the Fleet. Does nothing, if the ship already has a fleet.
        /// To switch the fleet it has to leave the old one first
        /// </summary>
        /// <param name="entity"></param>
        public void AddMember(IFleetMember entity)
        {
            if (entity.Fleet != null)
            {
                return;
            }
        }

        /// <summary>
        /// Remove a Member from this fleet
        /// </summary>
        /// <param name="entity"> The hittable to remove</param>
        public void RemoveMember(IFleetMember entity)
        {
            if (entity.Fleet != this)
            {
                Debug.Log(
                    $"Hittable {entity} is not a part of fleet {name} and therefore cannot leave it. Obviously."
                );
                return;
            }
            entity.Fleet = null;
        }

        // public bool IsMember(IFleetMember entity) { }
    }
}
