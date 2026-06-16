using UnityEngine;


public abstract class ObserverBase<T> : FeatureBase<T> where T : Entity<T>
{
   
    public sealed override void StartFeature() => OnStartObserver();
    public sealed override void UpdateFeature() => OnUpdateObserver();
    public sealed override void FixedUpdateFeature() { } 


    protected virtual void OnStartObserver() { }
    protected virtual void OnUpdateObserver() { }
    protected virtual void OnDestroyObserver() { }

    private void OnDestroy()
    {
        OnDestroyObserver();
    }
}