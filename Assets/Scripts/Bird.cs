using UnityEngine;

public class Bird : MonoBehaviour
{
    public int speciesId;
    public MeshRenderer rend;
    public Animator animator;

    void Reset()
    {
        rend = GetComponentInChildren<MeshRenderer>();
        animator = GetComponent<Animator>();
    }

    // Call to set visual appearance for the species
    public void SetSpecies(int id, Material mat)
    {
        speciesId = id;
        if (rend != null && mat != null) rend.material = mat;
    }

    public void PlayIdle()
    {
        if (animator != null) animator.Play("Idle");
    }

    public void PlayPickup()
    {
        if (animator != null) animator.SetTrigger("Pickup");
    }

    public void PlayPlace()
    {
        if (animator != null) animator.SetTrigger("Place");
    }
}
