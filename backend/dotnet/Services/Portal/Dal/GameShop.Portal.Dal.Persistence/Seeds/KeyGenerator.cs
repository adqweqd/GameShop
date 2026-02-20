namespace GameShop.Portal.Dal.Persistence.Seeds;

public static class KeyGenerator
{
    private static readonly Random Rnd = new();

    public static string Generate()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        string Block() =>
            new string(Enumerable.Range(0, 5)
                .Select(_ => chars[Rnd.Next(chars.Length)])
                .ToArray());

        return $"{Block()}-{Block()}-{Block()}";
    }
}
