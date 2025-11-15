using USPG_PII_PilasYColas_Ejercicio1;
using USPG_PII_PilasYColas_Ejercicio1.Stack;

namespace UndoSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Sistema de Deshacer Cambios (Stack) ---");
            var undoStack = new LinkedStack<Accion>();

            Console.WriteLine("Simulando 5 acciones...");
            undoStack.Push(new Accion("Insertar", "Escribió 'Hola'"));
            undoStack.Push(new Accion("Formato", "Puso el texto en negrita"));
            Thread.Sleep(500);
            undoStack.Push(new Accion("Insertar", "Añadió un párrafo nuevo"));
            Thread.Sleep(500);
            undoStack.Push(new Accion("Borrar", "Eliminó la palabra 'Hola'"));
            Thread.Sleep(500);
            undoStack.Push(new Accion("Formato", "Cambió la fuente a Arial"));

            Console.WriteLine($"Total de acciones en el historial: {undoStack.Count}");

            Console.WriteLine("\nÚltima acción registrada (Peek):");
            Console.WriteLine($"> {undoStack.Peek()}");

            Console.WriteLine("\nDeshaciendo 3 acciones (Pop)...");
            Console.WriteLine($"Deshecho: {undoStack.Pop()}");
            Console.WriteLine($"Deshecho: {undoStack.Pop()}");
            Console.WriteLine($"Deshecho: {undoStack.Pop()}");

            Console.WriteLine($"\nAcciones restantes para deshacer: {undoStack.Count}");

            Console.WriteLine("\nSiguiente acción para deshacer (Peek):");
            Console.WriteLine($"> {undoStack.Peek()}");
        }
    }
}