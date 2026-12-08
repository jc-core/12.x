namespace Assignment12_1;

public static class PalindromeChecker {
    public static bool IsPalindrome(ListNode? head) {
        return LinkedListTools.Format(head) == LinkedListTools.Format(LinkedListTools.Reverse(head));
    }
}
