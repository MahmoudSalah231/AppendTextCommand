namespace AppendTextCommand
    {
    internal class Program
        {
        static void Main(string[] args)
            {
            while(true)
                {
                Execute();
                }

            }
        static AppendCommand AppendedText = new AppendCommand();
        static void Execute()
            {

            Console.WriteLine("Select [Add], [Undo], [Redo], [Exit] . >>");
            var command = Console.ReadLine();
            switch(command.ToLower())
                {
                case "add":
                    {
                    Console.WriteLine("Enter text to append:");
                    var textToAppend = Console.ReadLine();
                    AppendedText.AppendText(textToAppend);
                    }
                break;
                case "undo":
                    {
                    AppendedText.UndoCommand();
                    }
                break;
                case "redo":
                    {
                    AppendedText.RedoCommand();
                    }
                break;
                case "exit":
                    {
                    Environment.Exit(0);
                    }
                break;

                default:
                    {
                    Console.WriteLine("Invalid Command !");
                    }
                break;
                }

            }
        }
    }
