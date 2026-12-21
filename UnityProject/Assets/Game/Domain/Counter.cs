namespace Valley.Domain
{
    public static class Counter
    {
        public static int Next(int value) => value == int.MaxValue ? value : value + 1;
    }
}
