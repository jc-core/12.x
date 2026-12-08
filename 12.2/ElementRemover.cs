namespace Assignment12_2;

public static class ElementRemover {
    public static ListNode? RemoveElements(ListNode? head, int value) {
        return LinkedListTools.Create(LinkedListTools.ToList(head).Where(listValue => listValue != value));
    }
}
