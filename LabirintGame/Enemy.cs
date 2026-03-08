class Enemy
{
    public int HP;
    public int Damage;

    public Enemy(int playerHP, int playerDamage)
    {
        Random r = new Random();

        HP = r.Next(playerHP / 2, playerHP);
        Damage = r.Next(playerDamage - 1, playerDamage + 2);

        if (Damage < 1)
            Damage = 1;
    }
}