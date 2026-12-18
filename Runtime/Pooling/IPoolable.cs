namespace AkbarJahangir.MobileToolkit.Pooling
{
    /// <summary>Optional callbacks for pooled objects (reset health, restart particles, etc.).</summary>
    public interface IPoolable
    {
        void OnSpawned();
        void OnDespawned();
    }
}
