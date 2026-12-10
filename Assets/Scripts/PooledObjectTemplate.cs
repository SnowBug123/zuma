using UnityEngine;

public abstract class PooledObjectTemplate : MonoBehaviour
{
    public void ActivateObject(Vector3 position)
    {
        transform.position = position;

        gameObject.SetActive(true);

        OnActivated();
    }

    public void DeactivateObject()
    {
        OnDeactivating();

        gameObject.SetActive(false);
    }

    protected virtual void OnActivated()
    {
    }

    protected virtual void OnDeactivating()
    {
    }
}