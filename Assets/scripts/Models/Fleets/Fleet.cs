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

        private HashSet<Fleet> enemies;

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

        public void DeclareWar(Fleet other)
        {
            enemies.Add(other);
        }

        public void DeclarePeace(Fleet other)
        {
            enemies.Remove(other);
        }

        public bool IsEnemy(Fleet other) => enemies.Contains(other);
    }
}
