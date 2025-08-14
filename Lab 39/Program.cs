using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_39
{
    internal class SeatGrid
    {
        private List<string> students;
        private List<(string, string)> friendships;
        private List<(string, string)> flaggedPairs;

        public SeatGrid(List<string> students, List<(string, string)> friendships, List<(string, string)> flaggedPairs)
        {
            this.students = students;
            this.friendships = friendships;
            this.flaggedPairs = flaggedPairs;
        }

        public void RandomizeSeating(int rows, int cols)
        {
            Random rand = new Random();
            var randomizedStudents = students.OrderBy(s => rand.Next()).ToList();
            var seatingArrangement = new string[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (randomizedStudents.Count > 0)
                    {
                        seatingArrangement[i, j] = randomizedStudents.First();
                        randomizedStudents.RemoveAt(0);
                    }
                }
            }

            PrintSeatingArrangement(seatingArrangement);
        }

        private void PrintSeatingArrangement(string[,] seatingArrangement)
        {
            for (int i = 0; i < seatingArrangement.GetLength(0); i++)
            {
                for (int j = 0; j < seatingArrangement.GetLength(1); j++)
                {
                    Console.Write(seatingArrangement[i, j] + "\t");
                }
                Console.WriteLine();
            }

        }

        private static void Main(string[] args)
        {
            List<string> students = new List<string> { "Alice", "Bob", "Charlie", "David", "Eve" };
            List<(string, string)> friendships = new List<(string, string)> { ("Alice", "Bob") };
            List<(string, string)> flaggedPairs = new List<(string, string)> { ("Charlie", "David") };

            SeatGrid seatGrid = new SeatGrid(students, friendships, flaggedPairs);
            seatGrid.RandomizeSeating(2, 3);
        }
    }
}
