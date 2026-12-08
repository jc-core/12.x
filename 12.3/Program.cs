using Assignment12_3;

Console.WriteLine("Assignment 12.3");
Console.WriteLine();
Console.WriteLine("Remove All Adjacent Duplicates In a String");
Console.WriteLine("Keeps removing two equal letters that sit next to each other until none are left.");
Console.WriteLine();
Console.WriteLine("Examples:");
ShowRemoved("abbaca");
ShowRemoved("azxxzy");
Console.WriteLine();
Console.WriteLine("Enter lowercase text (q to quit):");

while (true) {
    Console.Write("> ");
    string? line = Console.ReadLine();

    if ((line != null && line.Trim().ToLower() == "q") || line == "" || line == null) {
        break;
    }

    ShowRemoved(line.Trim());
}

static void ShowRemoved(string text) {
    Console.WriteLine($"\nInput  = \"{text}\"\n\nOutput = \"{DuplicateRemover.RemoveDuplicates(text)}\"");
}
