using Assignment12_1;

Console.WriteLine("Assignment 12.1");

while (true) {
    Console.WriteLine();
    Console.WriteLine("1. Ransom Note");
    Console.WriteLine("2. Palindrome Linked List");
    Console.Write("> ");
    string? choice = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(choice) || choice.Trim().ToLower() == "q") {
        break;
    }

    if (choice.Trim() == "1") {
        RunRansomMenu();
    }
    else if (choice.Trim() == "2") {
        RunPalindromeMenu();
    }
    else {
        Console.WriteLine("Please choose an option.");
    }
}

static void RunRansomMenu() {
    Console.WriteLine();
    Console.WriteLine("Ransom Note");
    Console.WriteLine("Checks if the ransom note can be made from the letters of the magazine, using each letter once.");
    Console.WriteLine();
    Console.WriteLine("Examples:");
    ShowRansom("a", "b");
    ShowRansom("aa", "ab");
    ShowRansom("aa", "aab");
    Console.WriteLine();
    Console.WriteLine("Enter lowercase text (q to return):");

    while (true) {
        Console.Write("Ransom note> ");
        string? ransomNote = Console.ReadLine();

        if ((ransomNote != null && ransomNote.Trim().ToLower() == "q") || ransomNote == "" || ransomNote == null) {
            Console.Clear();
            return;
        }

        Console.Write("Magazine> ");
        string? magazine = Console.ReadLine();

        if ((magazine != null && magazine.Trim().ToLower() == "q") || magazine == "" || magazine == null) {
            Console.Clear();
            return;
        }

        ShowRansom(ransomNote.Trim(), magazine.Trim());
    }
}

static void RunPalindromeMenu() {
    Console.WriteLine();
    Console.WriteLine("Palindrome Linked List");
    Console.WriteLine("Builds a singly linked list from your numbers and checks if it reads the same both ways.");
    Console.WriteLine();
    Console.WriteLine("Examples:");
    ShowPalindrome(new[] { 1, 2, 2, 1 });
    ShowPalindrome(new[] { 1, 2 });
    Console.WriteLine();
    Console.WriteLine("Enter numbers separated by commas (q to return):");

    while (true) {
        Console.Write("Numbers> ");
        string? line = Console.ReadLine();

        if ((line != null && line.Trim().ToLower() == "q") || line == "" || line == null) {
            Console.Clear();
            return;
        }

        int[]? values = InputReader.ParseNumbers(line);
        if (values == null) {
            Console.WriteLine("Please enter whole numbers separated by commas. Example: 1,2,2,1.");
            continue;
        }

        if (values.Length == 0) {
            Console.WriteLine("Please enter at least one number.");
            continue;
        }

        ShowPalindrome(values);
    }
}

static void ShowRansom(string ransomNote, string magazine) {
    string result = RansomNote.CanConstruct(ransomNote, magazine) ? "true" : "false";
    Console.WriteLine($"\nInput  = ransomNote \"{ransomNote}\", magazine \"{magazine}\"\n\nOutput = {result}");
}

static void ShowPalindrome(int[] values) {
    ListNode? head = LinkedListTools.Create(values);
    string result = PalindromeChecker.IsPalindrome(head) ? "true" : "false";
    Console.WriteLine($"\nInput  = {LinkedListTools.Format(head)}\n\nOutput = {result}");
}
