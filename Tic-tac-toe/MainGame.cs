using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tic_tac_toe
{
    internal class MainGame
    {
        private string[] _fields;

        public byte _turnPlayer = 2;

        public MainGame()
        {
            _fields = new string[] { "1", "2", "3", "4", "5", "6", "7", "8", "9" };
        }

        public void PrintFields()
        {
            foreach (var field in _fields.Select((x, i) => (i + 1) % 3 == 0 ? $"{x}\n---------\n" : $"{x} | "))
            {
                Console.Write(field);
            }
        }

        public void SwitchField(string position)
        {
            if (int.TryParse(position, out int number_position))
            {
                if (number_position < 1 || number_position > 9)
                { Console.WriteLine("Введён неверный диапазон");
                    return;
                }
                if (_fields[number_position - 1] == "O" || _fields[number_position - 1] == "X")
                {
                    Console.WriteLine("Введенная клека уже занята");
                    return;
                }
                _fields[number_position - 1] = _turnPlayer == 1 ? "X" : "O";
            }
            else { Console.WriteLine("Введено не число"); }
        }

        public void SwitchPlayerTurn()
        {
            if (_turnPlayer == 1) _turnPlayer = 2;
            else _turnPlayer = 1;
        }

        public bool StatusGame()
        {
            bool IsWin = false;
            for (int i = 0; i < 9; i += 3)
            {
                IsWin = _fields[i] == _fields[i + 1] && _fields[i] == _fields[i + 2];

                if (IsWin)
                {
                    Console.WriteLine($"Победил игрок {_turnPlayer}");
                    return true;
                }
            }
            for (int i = 0; i < 3; i ++)
            {
                IsWin = _fields[i] == _fields[i + 3] && _fields[i] == _fields[i + 6];

                if (IsWin)
                {
                    Console.WriteLine($"Победил игрок {_turnPlayer}");
                    return true;
                }
            }
            IsWin = _fields[0] == _fields[4] && _fields[0] == _fields[8];
            IsWin = _fields[2] == _fields[4] && _fields[2] == _fields[6] || IsWin;

            if (IsWin)
            {
                Console.WriteLine($"Победил игрок {_turnPlayer}");
                return true;
            }
            if (_fields.ToList().Count(x => x == "O" || x == "X") == 9)
            {
                Console.WriteLine("Ничья");
                return true;
            }
            return false;
        }
    }
}
