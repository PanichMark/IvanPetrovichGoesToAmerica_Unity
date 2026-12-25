using System.Collections.Generic;
using UnityEngine;

public class WaterObject : MonoBehaviour, IElectroShockable
{
    private List<IElectroShockable> objects = new List<IElectroShockable>();

    private void OnTriggerEnter(Collider other)
    {
        IElectroShockable electroShockable = GetElectroShockable(other);
        if (electroShockable != null && electroShockable != this && !objects.Contains(electroShockable))
        {
            objects.Add(electroShockable);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        IElectroShockable electroShockable = GetElectroShockable(other);
        if (electroShockable != null)
        {
            objects.Remove(electroShockable);
        }
    }

    public void Electrify(float damage)
    {
        foreach (IElectroShockable electroShockable in objects)
        {
            electroShockable.Electrify(damage);
        }
    }

    private static IElectroShockable GetElectroShockable(Collider collider)
    {
        MonoBehaviour[] components = collider.GetComponentsInParent<MonoBehaviour>();
        foreach (MonoBehaviour component in components)
        {
            if (component is IElectroShockable electroShockable)
            {
                return electroShockable;
            }
        }

        return null;
    }
}
