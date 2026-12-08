using Assignment12_2;

Console.WriteLine("Assignment 12.2");
Console.WriteLine();
Console.WriteLine("Remove Linked List Elements");
Console.WriteLine("Builds a singly linked list from your numbers and removes every node with the value you choose.");
Console.WriteLine();
Console.WriteLine("Examples:");
ShowRemoved(new[] { 1, 2, 6, 3, 4, 5, 6 }, 6);
ShowRemoved(new int[] { }, 1);
ShowRemoved(new[] { 7, 7, 7, 7 }, 7);
Console.WriteLine();
Console.WriteLine("Enter numbers separated by commas, then the value to remove (q to quit):");

while (true) {
    Console.Write("List> ");
    string? line = Console.ReadLine();

    if ((line != null && line.Trim().ToLower() == "q") || line == "" || line == null) {
        break;
    }

    int[]? values = InputReader.ParseNumbers(line);
    if (values == null) {
        Console.WriteLine("Please enter whole numbers separated by commas. Example: 1,2,6,3,4,5,6.");
        continue;
    }

    Console.Write("Remove> ");
    string? valueLine = Console.ReadLine();

    if ((valueLine != null && valueLine.Trim().ToLower() == "q") || valueLine == "" || valueLine == null) {
        break;
    }

    if (!int.TryParse(valueLine, out int value)) {
        Console.WriteLine("Please enter one whole number to remove. Example: 6.");
        continue;
    }

    ShowRemoved(values, value);
}

static void ShowRemoved(int[] values, int value) {
    ListNode? head = LinkedListTools.Create(values);
    ListNode? newHead = ElementRemover.RemoveElements(head, value);
    Console.WriteLine($"\nInput  = {LinkedListTools.Format(head)}, val = {value}\n\nOutput = {LinkedListTools.Format(newHead)}");
}
