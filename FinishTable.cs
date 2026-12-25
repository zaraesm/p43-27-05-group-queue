static class FinishTable
{
    // Условие: README.md, пункт 2.
    public static Dictionary<int, int> FinishTimes(List<int> attempts, int length)
    {
      var result = new Dictionary<int, int>();
        if (attempts == null || attempts.Count == 0)
            return result;

        int time = 0;
        foreach (int team in attempts)
        {
            time += length;
            result[team] = time;
        }

        return result;
    }
}
