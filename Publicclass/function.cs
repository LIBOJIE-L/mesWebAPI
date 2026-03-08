namespace WebApplication1.Publicclass
{
    public class function
    {
        /// <summary>
        /// 校验目标字符串是否与基准字符串匹配
        /// 规则：前缀相同、后缀相同、总长度相同（*代表任意字符）
        /// </summary>
        /// <param name="pattern">基准字符串（含*）</param>
        /// <param name="target">目标字符串</param>
        /// <returns>匹配返回true，否则返回false</returns>
        public static bool IsMatch(string pattern, string target)
        {
            // 基础非空校验
            if (string.IsNullOrEmpty(pattern) || string.IsNullOrEmpty(target))
                return false;

            // 1. 长度必须完全一致
            if (pattern.Length != target.Length)
                return false;

            // 2. 提取基准字符串的前缀（*之前的部分）
            int firstAsteriskIndex = pattern.IndexOf('*');
            string prefix = firstAsteriskIndex > 0
                ? pattern.Substring(0, firstAsteriskIndex)
                : string.Empty;

            // 3. 提取基准字符串的后缀（最后一个*之后的部分）
            int lastAsteriskIndex = pattern.LastIndexOf('*');
            string suffix = lastAsteriskIndex < pattern.Length - 1
                ? pattern.Substring(lastAsteriskIndex + 1)
                : string.Empty;

            // 4. 校验前缀是否匹配
            if (!target.StartsWith(prefix))
                return false;

            // 5. 校验后缀是否匹配
            if (!target.EndsWith(suffix))
                return false;

            // 所有条件都满足
            return true;
        }

    }
}
