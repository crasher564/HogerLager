using System.Collections;
using System.Reflection;
using MySqlConnector;

namespace HogerLager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\u001b[3m welcome to higher or lower");
            Card gueen = new Card();
            List<Card> deck = gueen.Initialiseer();
            bool stop = false;
            bool stop_all = false;
            while (stop_all != true)
            {
                List<Card> shuffeld_deck = deck.OrderBy(_ => Guid.NewGuid()).ToList();
                stop = false;
                int score = 0;
                int i = 0;
                for ( i = 0; i < shuffeld_deck.Count; i++)
                {
                    if (stop == true)
                    {
                        Console.Write(" game over");
                        break;
                    }
                    {
                        Card current_Card = shuffeld_deck[i];
                        Card next_Card = shuffeld_deck[i + 1];
                        string full_Card = current_Card.Printcard();
                        string next_full_Card = next_Card.Printcard();
                        if (i == 0)
                        {
                            Console.WriteLine(full_Card);
                        }
                        Console.WriteLine(" is the next Card higher or lower?");
                        string guess = Console.ReadLine();
                        while (true)
                        {
                            if (guess.ToUpper() == "FUCK" || guess.ToUpper() == "BITCH" ||
                            guess.ToUpper() == "CUNT" || guess.ToUpper() == "ASSHOLE" ||
                            guess.ToUpper() == "MOTHERFUCKER" || guess.ToUpper() == "FUCK YOU" ||
                            guess.ToUpper() == "")
                            {
                                Console.WriteLine(" swearing ins't nice :3");
                                stop = true;
                                stop_all = true;
                                break;
                            }
                            if (guess.ToUpper() == "HIGHER" && next_Card.Value == current_Card.Value || guess.ToUpper() == "H" && next_Card.Value == current_Card.Value
                              || guess.ToUpper() == "LOWER" && next_Card.Value == current_Card.Value || guess.ToUpper() == "L" && next_Card.Value == current_Card.Value)
                            {
                                if (current_Card.Colour == next_Card.Colour)
                                {
                                    Console.WriteLine(next_full_Card);
                                    Console.WriteLine(" wow you got lucky X2 points");
                                    score = score * 2;
                                    break; 
                                }
                                else
                                {
                                    Console.WriteLine(next_full_Card);
                                    Console.WriteLine(" same value. +6 points");
                                    score = score + 6;
                                    break;
                                }
                            }
                            else if (guess.ToUpper() == "HIGHER" && next_Card.Value > current_Card.Value || guess.ToUpper() == "H" && next_Card.Value > current_Card.Value
                                   || guess.ToUpper() == "LOWER" && next_Card.Value < current_Card.Value || guess.ToUpper() == "L" && next_Card.Value < current_Card.Value)
                            {
                                if (current_Card.Suit == next_Card.Suit )
                                {
                                    Console.WriteLine(next_full_Card);
                                    Console.WriteLine(" same suit, +4 points");
                                    score = score + 4;
                                    break;
                                }
                                else if (current_Card.Colour == next_Card.Colour)
                                {
                                    Console.WriteLine(next_full_Card);
                                    Console.WriteLine(" same colour, +2 points");
                                    score = score + 2;
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine(next_full_Card);
                                    Console.WriteLine(" +1 point");
                                    score++;
                                    break;
                                }
                            }
                            else if (guess.ToUpper() == "HIGHER" && next_Card.Value < current_Card.Value || guess.ToUpper() == "H" && next_Card.Value < current_Card.Value
                                   || guess.ToUpper() == "LOWER" && next_Card.Value > current_Card.Value || guess.ToUpper() == "L" && next_Card.Value > current_Card.Value)
                            {
                                Console.WriteLine(next_full_Card);
                                stop = true;
                                break;
                            }
                            else
                            {
                                Console.WriteLine(" try something real lmao :3");
                                guess = Console.ReadLine();
                            }
                        }

                    }
                }
                Console.WriteLine($" you got {score} points" +
                    $" and got to card {i +1}");
                while (stop_all == false)
                {
                    Console.WriteLine(" would you like to retry");
                    string retry = Console.ReadLine();
                        if (retry.ToUpper() == "YES" || retry.ToUpper() == "Y")
                        {
                        Console.Clear();
                            break;
                        }
                        else if (retry.ToUpper() == "NO" || retry.ToUpper() == "N")
                        {
                        Console.WriteLine("what is your name");
                        string spelernaam = Console.ReadLine();
                        string connectionString = "Server=127.0.0.1;Database=hogerlager;User=root;Password=Broekpolder22@;";
                        using (var connectie = new MySqlConnection(connectionString))
                        {
                            connectie.Open();
                            string insert_results = "INSERT INTO resultaten (spelernaam, score, gespeeld_op)VALUES(@naam, @score, @datum); ";
                            using (var command = new MySqlCommand(insert_results, connectie))
                            {
                                command.Parameters.AddWithValue("@naam", spelernaam);
                                command.Parameters.AddWithValue("@score", score);
                                command.Parameters.AddWithValue("@datum", DateTime.Now);
                                command.ExecuteNonQuery();
                            }
                            string get_all_results = "SELECT spelernaam, score FROM resultaten ORDER BY score DESC LIMIT 5; ";
                            using (var command = new MySqlCommand(get_all_results, connectie))
                            using (var reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    Console.WriteLine(reader.GetString("spelernaam") + ": " +
                                    reader.GetInt32("score") + " at" +
                                    reader.GetString("datum"));
                                }
                            }
                        }
                        Console.ReadLine();
                        Console.WriteLine("goodbye");
                            stop = true;
                            stop_all = true;
                            break;
                        }
                        else
                        {
                            Console.WriteLine(" wrong input");
                        }
                    }
            }
        }
    }
}
