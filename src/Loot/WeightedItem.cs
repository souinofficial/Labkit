namespace LabKit.Loot
{
    public class WeightedItem<T>
    {
        public T Value { get; set; }
        public float Weight { get; set; }

        public WeightedItem(T value, float weight)
        {
            Value = value;
            Weight = weight > 0 ? weight : 0.0001f;
        }
    }
}
