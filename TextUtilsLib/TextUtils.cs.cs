namespace TextUtilsLib;

public static class TextUtils
{
    /// <summary>
    /// 反轉指定字串中的字元順序。
    /// </summary>
    /// <param name="text">要反轉的字串。</param>
    /// <returns>字元順序反轉後的字串。</returns>
    /// <exception cref="ArgumentNullException">當 <paramref name="text"/> 為 <see langword="null"/> 時擲回。</exception>
    public static string ReverseString(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        char[] characters = text.ToCharArray();
        Array.Reverse(characters);
        return new string(characters);
    }

    /// <summary>
    /// 判斷指定字串是否為回文，並忽略英文字母大小寫及非英數字元。
    /// </summary>
    /// <param name="text">要判斷是否為回文的字串。</param>
    /// <returns>若忽略大小寫及非英數字元後，字串正反讀相同則為 <see langword="true"/>；否則為 <see langword="false"/>。</returns>
    /// <exception cref="ArgumentNullException">當 <paramref name="text"/> 為 <see langword="null"/> 時擲回。</exception>
    public static bool IsPalindrome(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        int left = 0;
        int right = text.Length - 1;
        while (left < right)
        {
            while (left < right && !char.IsLetterOrDigit(text[left]))
            {
                left++;
            }

            while (left < right && !char.IsLetterOrDigit(text[right]))
            {
                right--;
            }

            if (char.ToLowerInvariant(text[left]) != char.ToLowerInvariant(text[right]))
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }

}       