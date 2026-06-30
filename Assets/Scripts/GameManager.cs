using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Branch[] branches;
    public GameObject birdPrefab; // used to instantiate birds at start
    public Transform movingBirdParent;
    public float moveDuration = 0.40f;
    public AnimationCurve arcCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Branch selectedBranch;
    private Bird pickedBird;
    private Stack<string> undoStack = new Stack<string>();
    public Material[] speciesMaterials;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;
    }

    void Start()
    {
        // LevelGenerator will call GenerateLevel
    }

    public void OnBranchTapped(Branch b)
    {
        if (pickedBird == null)
        {
            // pick
            if (!b.IsEmpty)
            {
                SaveUndoState();
                pickedBird = b.PopTop();
                pickedBird.transform.SetParent(movingBirdParent);
                pickedBird.PlayPickup();
                selectedBranch = b;
            }
            else
            {
                // feedback: nothing to pick
            }
        }
        else
        {
            // place attempt
            if (b.IsFull)
            {
                // invalid placement feedback
                return;
            }

            StartCoroutine(AnimateMoveToBranch(pickedBird, selectedBranch, b));
            pickedBird = null;
            selectedBranch = null;
        }
    }

    IEnumerator AnimateMoveToBranch(Bird moving, Branch from, Branch to)
    {
        Vector3 start = moving.transform.position;
        int targetIndex = to.Count; // will be new top index
        Transform targetPerch = to.perchPositions[Mathf.Clamp(targetIndex, 0, to.perchPositions.Count - 1)];
        Vector3 end = to.transform.TransformPoint(targetPerch.localPosition);
        float elapsed = 0f;
        float duration = moveDuration;

        // simple lift animation (non-physics)
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = arcCurve.Evaluate(Mathf.Clamp01(elapsed / duration));
            float height = Mathf.Sin(Mathf.PI * t) * 0.5f;
            moving.transform.position = Vector3.Lerp(start, end, t) + Vector3.up * height;
            yield return null;
        }

        moving.transform.position = end;
        to.Push(moving);
        moving.PlayPlace();
        CheckWinCondition();
    }

    void SaveUndoState()
    {
        undoStack.Push(SerializeState());
    }

    public void Undo()
    {
        if (undoStack.Count == 0) return;
        string state = undoStack.Pop();
        DeserializeState(state);
    }

    string SerializeState()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (var br in branches)
        {
            var arr = br.GetSpeciesStack();
            for (int i = 0; i < arr.Length; i++)
            {
                sb.Append(arr[i]);
                if (i < arr.Length - 1) sb.Append(",");
            }
            sb.Append("|");
        }
        return sb.ToString();
    }

    void DeserializeState(string s)
    {
        foreach (var br in branches) br.ClearAll();
        string[] parts = s.Split('|');
        for (int i = 0; i < Mathf.Min(parts.Length, branches.Length); i++)
        {
            string p = parts[i];
            if (string.IsNullOrEmpty(p)) continue;
            string[] nums = p.Split(',');
            for (int j = 0; j < nums.Length; j++)
            {
                if (string.IsNullOrEmpty(nums[j])) continue;
                int id = int.Parse(nums[j]);
                var go = Instantiate(birdPrefab, branches[i].transform);
                var bird = go.GetComponent<Bird>();
                bird.SetSpecies(id, speciesMaterials[id]);
                branches[i].Push(bird);
            }
        }
    }

    void CheckWinCondition()
    {
        foreach (var br in branches)
        {
            if (br.IsEmpty) continue;
            if (!br.IsFull) return;
            var arr = br.GetSpeciesStack();
            int first = arr[0];
            for (int i = 1; i < arr.Length; i++) if (arr[i] != first) return;
        }
        Debug.Log("LEVEL WON");
        // TODO: trigger celebration UI/animation
    }

    // Utility to build a string[] state for solver usage
    public string[] GetStateForSolver()
    {
        string[] stacks = new string[branches.Length];
        for (int i = 0; i < branches.Length; i++)
        {
            var arr = branches[i].GetSpeciesStack();
            if (arr.Length == 0) stacks[i] = "";
            else stacks[i] = string.Join(",", System.Array.ConvertAll(arr, x => x.ToString()));
        }
        return stacks;
    }

    // Request a hint using the solver (runs synchronously here; for heavy cases run in a Task)
    public (int from, int to)? RequestHint(int searchLimit = 20000)
    {
        var state = GetStateForSolver();
        var moves = Solver.Solve(state, 4, searchLimit);
        if (moves == null || moves.Count == 0) return null;
        return moves[0];
    }

    public void RestartLevel()
    {
        if (undoStack.Count == 0) return; // no saved state => could regenerate
        string start = undoStack.ToArray()[undoStack.Count - 1];
        DeserializeState(start);
    }
}
