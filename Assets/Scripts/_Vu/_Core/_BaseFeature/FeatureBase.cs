using UnityEngine;


public abstract class FeatureBase<T>:MonoBehaviour where T:Entity<T>
{
    protected T Owner { get; private set; }

    public virtual void InitializeFeature(T owner)
    {
        Owner = owner;
    }

    public virtual void StartFeature() { }
    public virtual void UpdateFeature() { }
    public virtual void FixedUpdateFeature() { }
}

