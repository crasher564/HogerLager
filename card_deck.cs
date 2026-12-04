using System;
using System.Collections.Generic;
using System.Text;

namespace HogerLager
{
    public class card
    {
        public int Value;
        public string Colour;
        public string Suit;
        public string Name;
        public card(string name,int value, string colour, string suit)
        {
            Name = name;
            Value = value;
            Suit = suit;
            Colour = colour;
        }
        public card()
        {
            Name = "" ;
            Value = 0 ;
            Suit = "" ;
            Colour = "" ;
        }
        public List<card> Initialiseer()
        {
            card spades_2 = new card("2 of spades",2, "spades", "black");
            card spades_3 = new card("3 of spades",3, "spades", "black");
            card spades_4 = new card("4 of spades",4, "spades", "black");
            card spades_5 = new card("5 0f spades",5, "spades", "black");
            card spades_6 = new card("6 0f spades", 6, "spades", "black");
            card spades_7 = new card("7 0f spades", 7, "spades", "black");
            card spades_8 = new card("8 0f spades", 8, "spades", "black");
            card spades_9 = new card("9 0f spades", 9, "spades", "black");
            card spades_10 = new card("10 0f spades", 10, "spades", "black");
            card spades_jack = new card("jack 0f spades", 11, "spades", "black");
            card spades_king = new card("king 0f spades", 12, "spades", "black");
            card spades_queen = new card("queen 0f spades", 13, "spades", "black");
            card spades_ace = new card("ace of spades", 14, "spades", "black");
            card clubs_2 = new card("2 0f clubs", 2, "clubs", "black");
            card clubs_3 = new card("3 0f clubs", 3, "clubs", "black");
            card clubs_4 = new card("4 0f clubs", 4, "clubs", "black");
            card clubs_5 = new card("5 0f clubs", 5, "clubs", "black");
            card clubs_6 = new card("6 0f clubs", 6, "clubs", "black");
            card clubs_7 = new card("7 0f clubs", 7, "clubs", "black");
            card clubs_8 = new card("8 0f clubs", 8, "clubs", "black");
            card clubs_9 = new card("9 0f clubs", 9, "clubs", "black");
            card clubs_10 = new card("10 0f clubs", 10, "clubs", "black");
            card clubs_jack = new card("jack 0f clubs", 11, "clubs", "black");
            card clubs_king = new card("king 0f clubs", 12, "clubs", "black");
            card clubs_queen = new card("queen 0f clubs", 13, "clubs", "black");
            card clubs_ace = new card("ace 0f clubs", 14, "clubs", "black");
            card hearts_2 = new card("2 0f hearts", 2, "hearts", "red");
            card hearts_3 = new card("3 0f hearts", 3, "hearts", "red");
            card hearts_4 = new card("4 0f hearts", 4, "hearts", "red");
            card hearts_5 = new card("5 0f hearts", 5, "hearts", "red");
            card hearts_6 = new card("6 0f hearts", 6, "hearts", "red");
            card hearts_7 = new card("7 0f hearts", 7, "hearts", "red");
            card hearts_8 = new card("8 0f hearts", 8, "hearts", "red");
            card hearts_9 = new card("9 0f hearts", 9, "hearts", "red");
            card hearts_10 = new card("10 0f hearts", 10, "hearts", "red");
            card hearts_jack = new card("jack 0f hearts", 11, "hearts", "red");
            card hearts_king = new card("king 0f hearts", 12, "hearts", "red");
            card hearts_queen = new card("queen 0f hearts", 13, "hearts", "red");
            card hearts_ace = new card("ace 0f hearts", 14, "hearts", "red");
            card diamonds_2 = new card("2 0f diamonds", 2, "diamonds", "red");
            card diamonds_3 = new card("3 0f diamonds", 3, "diamonds", "red");
            card diamonds_4 = new card("4 0f diamonds", 4, "diamonds", "red");
            card diamonds_5 = new card("5 0f diamonds", 5, "diamonds", "red");
            card diamonds_6 = new card("6 0f diamonds", 6, "diamonds", "red");
            card diamonds_7 = new card("7 0f diamonds", 7, "diamonds", "red");
            card diamonds_8 = new card("8 0f diamonds", 8, "diamonds", "red");
            card diamonds_9 = new card("9 0f diamonds", 9, "diamonds", "red");
            card diamonds_10 = new card("10 0f diamonds", 10, "diamonds", "red");
            card diamonds_jack = new card("jack 0f diamonds", 11, "diamonds", "red");
            card diamonds_king = new card("king 0f diamonds", 12, "diamonds", "red");
            card diamonds_queen = new card("queen 0f diamonds", 13, "diamonds", "red");
            card diamonds_ace = new card("ace 0f diamonds", 14, "diamonds", "red");
            List<card> deck = new List<card>();
            deck.Add(spades_2);
            deck.Add(spades_3);
            deck.Add(spades_4);
            deck.Add(spades_5);
            deck.Add(spades_6);
            deck.Add(spades_7);
            deck.Add(spades_8);
            deck.Add(spades_9);
            deck.Add(spades_10);
            deck.Add(spades_jack);
            deck.Add(spades_king);
            deck.Add(spades_queen);
            deck.Add(spades_ace);
            deck.Add(clubs_2);
            deck.Add(clubs_3);
            deck.Add(clubs_4);
            deck.Add(clubs_5);
            deck.Add(clubs_6);
            deck.Add(clubs_7);
            deck.Add(clubs_8);
            deck.Add(clubs_9);
            deck.Add(clubs_10);
            deck.Add(clubs_jack);
            deck.Add(clubs_king);
            deck.Add(clubs_queen);
            deck.Add(clubs_ace);
            deck.Add(hearts_2);
            deck.Add(hearts_3);
            deck.Add(hearts_4);
            deck.Add(hearts_5);
            deck.Add(hearts_6);
            deck.Add(hearts_7);
            deck.Add(hearts_8);
            deck.Add(hearts_9);
            deck.Add(hearts_10);
            deck.Add(hearts_jack);
            deck.Add(hearts_king);
            deck.Add(hearts_queen);
            deck.Add(hearts_ace);
            deck.Add(diamonds_2);
            deck.Add(diamonds_3);
            deck.Add(diamonds_4);
            deck.Add(diamonds_5);
            deck.Add(diamonds_6);
            deck.Add(diamonds_7);
            deck.Add(diamonds_8);
            deck.Add(diamonds_9);
            deck.Add(diamonds_10);
            deck.Add(diamonds_jack);
            deck.Add(diamonds_king);
            deck.Add(diamonds_queen);
            deck.Add(diamonds_ace);

            return deck;
        }

        public string Printcard()
        {
            return $" {this.Name} ({this.Value}) ({this.Colour}) ({this.Suit})";
        }
        public int Printvalue()
        {
            return this.Value;
        }
    }
}
