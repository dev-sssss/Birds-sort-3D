using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Branch : MonoBehaviour
{
    public int capacity = 4;
    [Tooltip("Perch transforms from bottom (index 0) to top (index capacity-1)")]
    public List<Transform> perchPositions = new List<Transform>();

    private List<Bird> birds = new List<Bird>();

    public bool IsFull => birds.Count >= capacity;
    public bool IsEmpty => birds.Count == 0;
    public int Count => birds.Count;

    // Return the top bird (or null)
    public Bird PeekTop()
    {
        if (birds.Count == 0) return null;
        return birds[birds.Count - 1];
    }

    public Bird PopTop()
    {
        if (birds.Count == 0) return null;
        var b = birds[birds.Count - 1];
        birds.RemoveAt(birds.Count - 1);
        return b;
    }

    // place bird and set parent/position
    public void Push(Bird b)
    {
        if (IsFull) return;
        birds.Add(b);
        UpdateBirdTransform(b, birds.Count - 1);
    }

    public void UpdateBirdTransform(Bird b, int index)
    {
        int posIndex = Mathf.Clamp(index, 0, perchPositions.Count - 1);
        var t = perchPositions[posIndex];
        b.transform.SetParent(this.transform);
        b.transform.localPosition = t.localPosition;
        b.transform.localRotation = t.localRotation;
    }

    public int[] GetSpeciesStack()
    {
        int[] arr = new int[birds.Count];
        for (int i = 0; i < birds.Count; i++) arr[i] = birds[i].speciesId;
        return arr;
    }

    public void ClearAll()
    {
        // destroy or detach bird GameObjects so they can be pooled
        foreach (var b in birds)
        {
            if (b != null) Destroy(b.gameObject);
        }
        birds.Clear();
    }
}
