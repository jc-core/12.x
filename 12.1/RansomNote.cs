namespace Assignment12_1;

public static class RansomNote {
    public static bool CanConstruct(string ransomNote, string magazine) {
        List<char> magazineLetters = magazine.ToList();
        return ransomNote.All(letter => magazineLetters.Remove(letter));
    }
}
