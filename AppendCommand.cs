using System.Text;

namespace AppendTextCommand
    {
    internal class AppendCommand
        {
        private Stack<String> Undo = new Stack<string>();
        private Stack<String> Redo = new Stack<string>();
        private StringBuilder sb = new StringBuilder();

        public void AppendText(string text)
            {
            sb.Append(text);
            Undo.Push(text);
            Console.WriteLine($"the current text is: {sb.ToString()}");
            Console.WriteLine("\n=============================\n");
            }
        public void UndoCommand()
            {
            if(Undo.TryPop(out var lastText))
                {
                Redo.Push(lastText);
                sb.Length -= lastText.Length;
                Console.WriteLine($"the current text is: {sb.ToString()}");
                Console.WriteLine("\n=============================\n");
                }
            else
                Console.WriteLine("the Text already empty !");
            }
        public void RedoCommand()
            {
            if(Redo.TryPop(out var redoText))
                {
                sb.Append(redoText);
                Undo.Push(redoText);
                Console.WriteLine($"the current text is: {sb.ToString()}");
                }
            else
                Console.WriteLine("No actions to redo !");

            }
        }
    }
