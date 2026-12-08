namespace Assignment12_3;

public static class DuplicateRemover {
    public static string RemoveDuplicates(string text) {
        List<char> kept = new();

        foreach (char letter in text) {
            if (kept.Count > 0 && kept[^1] == letter) {
                kept.RemoveAt(kept.Count - 1);
            }
            else {
                kept.Add(letter);
            }
        }

        return string.Concat(kept);
    }
}
