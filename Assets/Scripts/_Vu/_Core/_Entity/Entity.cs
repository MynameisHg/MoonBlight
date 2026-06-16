using System;
using System.Collections.Generic;
using UnityEngine;


public abstract class Entity<T> : MonoBehaviour where T : Entity<T>
{
    public StateMachine<T> StateMachine { get; private set; }
    private readonly Dictionary<Type, FeatureBase<T>> featureMap = new();

    private void Awake()
    {
        if (this is not T typedEntity)
            throw new System.InvalidOperationException($"{GetType().Name} must inherit Entity<{GetType().Name}>.");

        StateMachine = new StateMachine<T>(typedEntity);
        InitializeFeatures(typedEntity);
        OnAwake();
        RegisterStates();
    }

    private void Start()
    {
        foreach (var feature in featureMap.Values)
        {
            feature.StartFeature();
        }
        OnStart();
    }

    private void Update()
    {
        foreach (var feature in featureMap.Values)
        {
            feature.UpdateFeature();
        }

        OnUpdate();
        StateMachine.Update();
    }

    private void FixedUpdate()
    {
        foreach (var feature in featureMap.Values)
        {
            feature.FixedUpdateFeature();
        }
        OnFixedUpdate();
        StateMachine.FixedUpdate();
    }
    private void InitializeFeatures(T typedEntity)
    {
        var features = GetComponents<FeatureBase<T>>();
        foreach (var feature in features)
        {
            feature.InitializeFeature(typedEntity);
            featureMap[feature.GetType()] = feature;
        }
    }


    public TFeature GetFeature<TFeature>() where TFeature : FeatureBase<T>
    {
        if (featureMap.TryGetValue(typeof(TFeature), out var feature))
        {
            return (TFeature)feature;
        }

        return null;
    }
    public bool HasFeature<TFeature>() where TFeature : FeatureBase<T>
    {
        return featureMap.ContainsKey(typeof(TFeature));
    }
    protected virtual void OnAwake() { }
    protected virtual void RegisterStates() { }
    protected virtual void OnStart() { }
    protected virtual void OnUpdate() { }
    protected virtual void OnFixedUpdate() { }
}
