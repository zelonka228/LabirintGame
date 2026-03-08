class Player
{
    public int X = 0;
    public int Y = 0;

    public int MaxHP = 20;
    public int HP = 20;

    public int Damage = 4;
    public int CritChance = 20;

    public int Potions = 0;
    public int Gold = 0;

    public void Reset()
    {
        X = 0;
        Y = 0;

        MaxHP = 20;
        HP = 20;

        Damage = 4;
        CritChance = 20;

        Potions = 0;
        Gold = 0;
    }

    public void Heal()
    {
        if (Potions > 0)
        {
            HP = MaxHP;
            Potions--;
        }
    }
}