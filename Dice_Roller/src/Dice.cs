namespace Dice_Roller;

class Dice
{
    public static void Roll_Dice()
    {
        int full_roll = 0;
        for (int i = 0; i < Program.options.num_of_dice ; i++)
        {
            int roll = Random.Shared.Next(1, Program.options.DiceValue + 1);
            if (Program.options.is_Verbose == true)
            {
                Console.WriteLine("Debug : dé " + (i + 1) + " : " + roll);
            }
            full_roll = full_roll + roll;
        }
        full_roll = full_roll + Program.options.Modifiers;
        if (Program.options.Modifiers == 0)
        {
            Console.WriteLine("Résultat : " + full_roll);
            return;
        }
        else
        {
            Console.WriteLine("Résultat : " + (full_roll - Program.options.Modifiers) + " + " + Program.options.Modifiers + " = " + full_roll);
        } 
    }

    public static void Roll_Carac()
    {
        int[] caraks = new int[6];
        for (int i = 0; i < caraks.Length ; i++) {
            int[] rolls = new int[4];
            for (int j = 0 ; j < 4 ; j++)
            {
                int roll = Random.Shared.Next(1 , 7);
                rolls[j] = roll;
                if (Program.options.is_Verbose == true)
                {
                    Console.WriteLine("Debug : caractéristique " + (i + 1) + ", dé " + (j + 1) + " : " + roll);
                }
            }

            Array.Sort(rolls);
            Array.Reverse(rolls);
            caraks[i] = rolls[0] + rolls[1] + rolls[2] + Program.options.Modifiers;
            if (Program.options.is_Verbose == true) {
                Console.WriteLine("Debug : caractéristique " + (i + 1) + " : " + caraks[i]);
            }
        }
        Array.Sort(caraks);
        Array.Reverse(caraks);
        for (int i = 0; i < caraks.Length; i++)
        {
            int bonus = (int)Math.Floor((caraks[i] - 10) / 2.0);
            string formattedBonus = bonus >= 0 ? "+" + bonus : bonus.ToString();
            Console.WriteLine("Caractéristique " + (i + 1) + " : " + caraks[i] + " (modificateur : " + formattedBonus + ")");
        }
    }
}