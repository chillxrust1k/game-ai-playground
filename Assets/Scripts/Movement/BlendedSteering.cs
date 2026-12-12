using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameAI.Movement
{
    /// <summary>
    /// Weighted sum of several behaviours. Put it first on the agent and disable
    /// the blended behaviours, so that the agent does not run them on its own.
    /// </summary>
    public class BlendedSteering : AgentBehaviour
    {
        [Serializable]
        public struct Entry
        {
            public AgentBehaviour behaviour;
            public float weight;
        }

        public List<Entry> behaviours = new List<Entry>();

        public void Add(AgentBehaviour behaviour, float weight)
        {
            behaviour.enabled = false;
            behaviours.Add(new Entry { behaviour = behaviour, weight = weight });
        }

        public override SteeringOutput GetSteering()
        {
            var result = new SteeringOutput();
            foreach (Entry e in behaviours)
            {
                if (e.behaviour == null) continue;
                result += e.behaviour.GetSteering() * e.weight;
            }
            result.linear = Vector3.ClampMagnitude(result.linear, agent.maxAcceleration);
            result.angular = Mathf.Clamp(result.angular, -agent.maxAngularAcceleration, agent.maxAngularAcceleration);
            return result;
        }
    }
}
