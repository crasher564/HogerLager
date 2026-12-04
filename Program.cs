namespace HogerLager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("welcome to higher or lower");
            card gueen = new card();
            List<card> deck = gueen.Initialiseer();
            bool stop = false;
            bool stop_all = false;
            while (stop_all != true)
            {
                List<card> shuffeld_deck = deck.OrderBy(_ => Guid.NewGuid()).ToList();
                int score = 0;
                stop = false;
                for (int i = 0; i <= shuffeld_deck.Count; i++)
                {
                    if (stop == true)
                    {
                        Console.WriteLine("game over :3");
                        break;
                    }
                    {
                        card current_card = shuffeld_deck[i];
                        card next_card = shuffeld_deck[i + 1];
                        string full_card = current_card.Printcard();
                        string next_full_card = next_card.Printcard();
                        if (i == 0)
                        {
                            Console.WriteLine(full_card);
                        }
                        Console.WriteLine("is the next card higher or lower?");
                        string guess = Console.ReadLine();
                        if (guess.ToUpper() == "FUCK" || guess.ToUpper() == "BITCH" ||
                            guess.ToUpper() == "CUNT" || guess.ToUpper() == "ASSHOLE" ||
                            guess.ToUpper() == "MOTHERFUCKER" || guess.ToUpper() == "FUCK YOU"|| 
                            guess.ToUpper() == "")
                        {
                            stop = true;
                            stop_all = true;
                            break;
                        }
                        while (true)
                        {
                            if (guess.ToUpper() == "HIGHER" && next_card.Value >= current_card.Value || guess.ToUpper() == "H" && next_card.Value >= current_card.Value
                                   || guess.ToUpper() == "LOWER" && next_card.Value <= current_card.Value || guess.ToUpper() == "L" && next_card.Value <= current_card.Value)
                            {
                                Console.WriteLine(next_full_card);
                                score++;
                                Console.WriteLine("wow good job you now have 1 extra point :3");
                                break;
                            }
                            else if (guess.ToUpper() == "HIGHER" && next_card.Value <= current_card.Value || guess.ToUpper() == "H" && next_card.Value <= current_card.Value
                                    || guess.ToUpper() == "LOWER" && next_card.Value >= current_card.Value || guess.ToUpper() == "L" && next_card.Value >= current_card.Value)
                            {
                                Console.WriteLine(next_full_card);
                                stop = true;
                                break;
                            }
                            else
                            {
                                Console.WriteLine("try something real lmao :3");
                                guess = Console.ReadLine();
                            }
                        }

                    }
                }
                Console.WriteLine($"wow you suck, only {score} points :3");
                while (stop_all == false)
                {
                    Console.WriteLine("would you like to retry");
                    string retry = Console.ReadLine();
                        if (retry.ToUpper() == "YES" || retry.ToUpper() == "Y")
                        {
                            break;
                        }
                        else if (retry.ToUpper() == "NO" || retry.ToUpper() == "N")
                        {
                            Console.WriteLine("well womp womp your staying :3");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("try something real lmao :3");
                            retry = Console.ReadLine();
                        }
                    }
            }
        }
    }
}
