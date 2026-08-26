using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;

namespace LabKit.World
{
    public class RoomModificationPlan
    {
        public string RoomId { get; }
        public RoomLightDescriptor? Lighting { get; set; }
        public List<RoomPropDescriptor> Props { get; } = new();

        public RoomModificationPlan(string roomId)
        {
            RoomId = roomId;
        }

        public RoomModificationPlan SetLighting(RoomLightDescriptor light)
        {
            Lighting = light;
            return this;
        }

        public RoomModificationPlan AddProp(RoomPropDescriptor prop)
        {
            Props.Add(prop);
            return this;
        }
    }

    public class RoomDecorator
    {
        private static RoomDecorator? _instance;
        public static RoomDecorator Instance => _instance ??= new RoomDecorator();

        private readonly ConcurrentDictionary<string, RoomModificationPlan> _plans = new();

        public void RegisterPlan(RoomModificationPlan plan)
        {
            _plans[plan.RoomId] = plan;
        }

        public bool TryGetPlan(string roomId, out RoomModificationPlan? plan)
        {
            return _plans.TryGetValue(roomId, out plan);
        }

        public void RemovePlan(string roomId)
        {
            _plans.TryRemove(roomId, out _);
        }

        public void Clear()
        {
            _plans.Clear();
        }
    }
}
