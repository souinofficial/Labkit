namespace LabKit.Provider
{
    public interface ILabKitProvider<TKey, TValue>
    {
        bool TryGet(TKey key, out TValue? value);
        void Register(TKey key, TValue value);
        bool Unregister(TKey key);
    }
}
