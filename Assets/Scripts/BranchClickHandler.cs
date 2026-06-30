using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider))]
public class BranchClickHandler : MonoBehaviour, IPointerClickHandler
{
    public Branch branch;

    void Reset()
    {
        branch = GetComponent<Branch>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (GameManager.Instance != null && branch != null)
        {
            GameManager.Instance.OnBranchTapped(branch);
        }
    }
}
