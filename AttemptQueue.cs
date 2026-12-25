static class AttemptQueue
{
    // Условие: README.md, пункт 1.
    public static List<int> DefenseOrder(List<int> teams, List<int> failFirst)
    {
       var result = new List<int>();
        if (teams == null || teams.Count == 0)
            return result;

        var failedSet = failFirst != null
            ? new HashSet<int>(failFirst)
            : new HashSet<int>();

        var queue = new Queue<int>(teams);
        var retried = new HashSet<int>();

        while (queue.Count > 0)
        {
            int team = queue.Dequeue();
            result.Add(team);

            if (failedSet.Contains(team) && retried.Add(team))
            {
                queue.Enqueue(team);
            }
        }

        return result;
    }
}
