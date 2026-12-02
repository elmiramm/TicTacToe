namespace TicTacToe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char[,] board = new char[3,3];

            FillBoard(board);
            PrintBoard(board);

            char currentPlayer = 'X';

            string errorMessage = "";

            int movesCount = 0;

            while (true)
            {
                Console.Clear();
                PrintBoard(board);
                Console.WriteLine(errorMessage);


                Console.WriteLine($"Ход игрока {currentPlayer}");
                
                Console.Write("Введите номер строки от 1 до 3: ");
                int row = int.Parse(Console.ReadLine()) - 1;
                if (!InputIsCorrect(row, ref errorMessage)) continue;

                Console.Write("Введите номер столбца от 1 до 3: ");
                int col = int.Parse(Console.ReadLine()) - 1;
                if (!InputIsCorrect(col, ref errorMessage)) continue;

                if (board[row, col] == '.')
                {
                    movesCount++;
                    board[row, col] = currentPlayer;
                    if (!CheckWin(board, currentPlayer))
                    {
                        if (movesCount == 9)
                        {
                            Console.Clear();
                            PrintBoard(board);
                            Console.WriteLine($"Ничья!!!");
                            return;
                        }
                        else 
                        {
                            currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
                            errorMessage = "";
                        }
                    }
                    else
                    {
                        Console.Clear() ;
                        PrintBoard(board);
                        Console.WriteLine($"{currentPlayer} одержал победу!!!");
                        return;
                    }
                    
                } else 
                {
                    errorMessage = "Данная ячейка уже выбрана. Выберите другую";
                }

            }

        }

        static void FillBoard(char[,] board)
        {
            for(int i = 0; i < 3;  i++)
            {
                for(int j = 0; j < 3; j++)
                {
                    board[i, j] = '.';
                }
            }
        }
        static void PrintBoard(char[,] board)
        {
            string numberLine = "  1 2 3";
            Console.WriteLine(numberLine);
            
            for (int i = 0; i < 3; i++)
            {
                Console.Write($"{ i + 1 }");
                for(int j = 0; j < 3; j++)
                {
                    Console.Write(' ');
                    Console.Write(board[i,j]);
                }
                Console.WriteLine();
            }
        }
        static bool InputIsCorrect(int number, ref string errorMessage)
        {
            if (number > 2 || number < 0)
            {
                errorMessage = "Координаты должны быть от 1 до 3!";
                return false;
            }

            return true;
        }

        static bool CheckWin(char[,] board, char player)
        {
            for(int i = 0; i < 3; i++)
            {
                if (board[i, 0] == player && board[i, 1] == player && board[i, 2] == player) { return true; }
                if (board[0, i] == player && board[1, i] == player && board[2, i] == player) { return true; }
            }
            if(board[0, 0] == player && board[1, 1] == player && board[2, 2] == player) { return true; }
            if(board[0, 2] == player && board[1, 1] == player && board[2, 0] == player) { return true; }

            return false;

        }


    }
}
