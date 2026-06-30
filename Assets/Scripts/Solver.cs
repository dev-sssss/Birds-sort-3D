using System;
using System.Collections.Generic;
using System.Linq;

public static class Solver
{
    public static List<(int from, int to)> Solve(string[] stacks, int capacity = 4, int maxDepth = 10000)
    {
        var visited = new HashSet<string>();
        var q = new Queue<SolveNode>();
        string startKey = KeyOf(stacks);
        q.Enqueue(new SolveNode(stacks, new List<(int, int)>()));
        visited.Add(startKey);

        while (q.Count > 0)
        {
            var node = q.Dequeue();
            if (IsGoal(node.stacks, capacity)) return node.moves;
            if (node.moves.Count > 100) continue;
            int n = node.stacks.Length;
            for (int i = 0; i < n; i++)
            {
                var fromStack = ParseStack(node.stacks[i]);
                if (fromStack.Count == 0) continue;
                int top = fromStack.Last();
                for (int j = 0; j < n; j++)
                {
                    if (i == j) continue;
                    var toStack = ParseStack(node.stacks[j]);
                    if (toStack.Count >= capacity) continue;
                    var newStacks = (string[])node.stacks.Clone();
                    var newFrom = new List<int>(fromStack);
                    newFrom.RemoveAt(newFrom.Count - 1);
                    newStacks[i] = Join(newFrom);
                    var newTo = new List<int>(toStack) { top };
                    newStacks[j] = Join(newTo);
                    string key = KeyOf(newStacks);
                    if (visited.Contains(key)) continue;
                    visited.Add(key);
                    var newMoves = new List<(int, int)>(node.moves) { (i, j) };
                    q.Enqueue(new SolveNode(newStacks, newMoves));
                }
            }
            if (visited.Count > maxDepth) break;
        }
        return null;
    }

    static bool IsGoal(string[] stacks, int capacity)
    {
        foreach (var s in stacks)
        {
            if (string.IsNullOrEmpty(s)) continue;
            var arr = ParseStack(s);
            if (arr.Count != capacity) return false;
            int first = arr[0];
            for (int i = 1; i < arr.Count; i++) if (arr[i] != first) return false;
        }
        return true;
    }

    static string KeyOf(string[] stacks) => string.Join("|", stacks);
    static List<int> ParseStack(string s)
    {
        var res = new List<int>();
        if (string.IsNullOrEmpty(s)) return res;
        foreach (var token in s.Split(','))
            if (token.Length > 0) res.Add(int.Parse(token));
        return res;
    }
    static string Join(List<int> a) => a.Count == 0 ? "" : string.Join(",", a);

    class SolveNode
    {
        public string[] stacks;
        public List<(int, int)> moves;
        public SolveNode(string[] s, List<(int, int)> m) { stacks = s; moves = m; }
    }
}
