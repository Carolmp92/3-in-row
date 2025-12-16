namespace Proyecto;

using System;

class Program
{
    //Matriz 3x3 que representa el tablero del juego
    static char[,] tablero = new char[3, 3];
    //Variable que guarda el jugador actual (X u o)
    static char jugadorActual = 'X';

    static void Main()
    {
        InicializarTablero();
        
        //Bucle principal del juego (Mantiene el juego activo hasta que haya un ganador o empate)
        while (true)
        {
            Console.Clear(); //Limpia la pantalla para mostrar el tablero actualizado
            MostrarTablero(); //Muestra el tablero

            //Indica de quién es el turno
            Console.WriteLine($"Turno del jugador {jugadorActual}");
            //Pide la fila al usuario
            Console.Write("Fila (0-2): ");
            int fila = int.Parse(Console.ReadLine());  //Entrada de datos del jugador

            //Pide la columna al usuario
            Console.Write("Columna (0-2): ");
            int columna = int.Parse(Console.ReadLine()); 
           
            //Comprueba si el movimiento es válido
            if (MovimientoValido(fila, columna))
            {
                tablero[fila, columna] = jugadorActual; 
                //Comprobar si hay ganador
                if (HayGanador())
                {
                    Console.Clear();
                    MostrarTablero();
                    Console.WriteLine($"¡Jugador {jugadorActual} gana!");
                    break;
                } 
                //Mostrar si hay empate
                if (TableroLleno())
                {
                    Console.Clear();
                    MostrarTablero();
                    Console.WriteLine("¡Empate!");
                    break;
                }
 
                //Cmbiar de jugador
                CambiarJugador();
            }
            //Movimiento inválido
            else
            {
                Console.WriteLine("Movimiento inválido. Pulsa una tecla...");
                Console.ReadKey();
            }
        }
    }
 //Recorre la matriz y pone espacios vacíos
    static void InicializarTablero()
    {
        for (int i = 0; i < 3; i++)
        for (int j = 0; j < 3; j++)
            tablero[i, j] = ' ';
    }
 //Dibuja el tablero en consola con líneas y separadores
    static void MostrarTablero()
    {
        Console.WriteLine("  0   1   2");
        for (int i = 0; i < 3; i++)
        {
            Console.Write(i + " ");
            for (int j = 0; j < 3; j++)
            {
                Console.Write(tablero[i, j]);
                if (j < 2) Console.Write(" | ");
            }

            Console.WriteLine();
            if (i < 2) Console.WriteLine(" ---+---+---");
        }
    }
//Comprueba si el movimiento es valido
    static bool MovimientoValido(int fila, int columna)
    {
        return fila >= 0 && fila < 3 &&
               columna >= 0 && columna < 3 &&
               tablero[fila, columna] == ' ';
    }
//Comprueba si el jugador actual ha ganado
    static bool HayGanador()
    {
        //Comprueba filas y columnas
        for (int i = 0; i < 3; i++)
        {
            //Filas
            if (tablero[i, 0] == jugadorActual &&
                tablero[i, 1] == jugadorActual &&
                tablero[i, 2] == jugadorActual)
                return true;
            //Columnas

            if (tablero[0, i] == jugadorActual &&
                tablero[1, i] == jugadorActual &&
                tablero[2, i] == jugadorActual)
                return true;
        }
         //Diagonal principal
        if (tablero[0, 0] == jugadorActual &&
            tablero[1, 1] == jugadorActual &&
            tablero[2, 2] == jugadorActual)
            return true;
        //Diagonal secundaria
        if (tablero[0, 2] == jugadorActual &&
            tablero[1, 1] == jugadorActual &&
            tablero[2, 0] == jugadorActual)
            return true;

        return false;
    }
 //Comprueba si el tablero está lleno
    static bool TableroLleno()
    {
        foreach (char c in tablero)
            if (c == ' ')
                return false;  //Aún hay casillas libres
        return true;    //No quedan casillas
    }
   //Cambia el turno entre X y O
    static void CambiarJugador()
    {
        jugadorActual = jugadorActual == 'X' ? 'O' : 'X';
    }
}

	

