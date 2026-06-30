using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public GameManager gm;
    public int speciesCount = 3;
    public int branchCount = 5; // includes working empty branches
    public int capacityPerBranch = 4;
    public int scrambleMoves = 200;

    public void GenerateLevel(int species, int branches, int scramble = 200)
    {
        speciesCount = species;
        branchCount = branches;
        // Clear existing
        foreach (var br in gm.branches) br.ClearAll();

        // Build solved stacks: place full stacks per species
        int stacksToUse = Mathf.Min(speciesCount, branchCount);
        for (int s = 0; s < stacksToUse; s++)
        {
            for (int k = 0; k < capacityPerBranch; k++)
            {
                var go = Instantiate(gm.birdPrefab, gm.branches[s].transform);
                var bird = go.GetComponent<Bird>();
                bird.SetSpecies(s, gm.speciesMaterials[s]);
                gm.branches[s].Push(bird);
            }
        }

        System.Random rng = new System.Random();
        for (int m = 0; m < scramble; m++)
        {
            int a = rng.Next(0, branchCount);
            int b = rng.Next(0, branchCount);
            if (a == b) continue;
            var from = gm.branches[a];
            var to = gm.branches[b];
            if (from.IsEmpty) continue;
            if (to.IsFull) continue;
            var bird = from.PopTop();
            bird.transform.SetParent(gm.movingBirdParent);
            to.Push(bird);
        }
    }
}
