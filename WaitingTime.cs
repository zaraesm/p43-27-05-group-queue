static class WaitingTime
{
    // Условие: README.md, пункт 3.
    public static int LastFinish(List<int> arrivals, int length)
    {
      if (arrivals == null || arrivals.Count == 0) 
        return 0;
      int time = 0;
        foreach (int arrival in arrivals)
        {
            int start = Math.Max(time, arrival);
            time = start + length;
        }

        return time;
    }

    // Условие: README.md, пункт 4.
    public static int LongestWait(List<int> arrivals, int length)
    {
        if (arrivals == null || arrivals.Count == 0)
        return 0;

        int time = 0;
        int maxWait = 0;

        foreach (int arrival in arrivals)
        {
            int start = Math.Max(time, arrival);
            int wait = start - arrival;
            if (wait > maxWait)
                maxWait = wait;

            time = start + length;
        }

        return maxWait;
    }
}
