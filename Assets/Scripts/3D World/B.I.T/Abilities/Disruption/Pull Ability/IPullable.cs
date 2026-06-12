using UnityEngine;

public interface IPullable
{
    void Pull(Vector3 center, float force);
}