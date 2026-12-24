using System.Text;

namespace ALS.Core
{
    public static class SceneTitles
    {
        private const string ChapterPrefix = "Ch";
        private const string ChapterWord = "CHAPTER ";

        public static string For(string scene)
        {
            var split = scene.IndexOf('_');
            if (split < 0 || !scene.StartsWith(ChapterPrefix, System.StringComparison.Ordinal))
            {
                return Spaced(scene);
            }

            var number = scene.Substring(ChapterPrefix.Length, split - ChapterPrefix.Length);
            return ChapterWord + number + ": " + Spaced(scene.Substring(split + 1));
        }

        public static bool TrySplitLabel(string label, out string chapter, out string place)
        {
            var split = label.IndexOf(' ');
            var isChapter =
                split > ChapterPrefix.Length
                && label.StartsWith(ChapterPrefix, System.StringComparison.Ordinal)
                && char.IsDigit(label[ChapterPrefix.Length]);
            var number = isChapter ? label.Substring(ChapterPrefix.Length, split - ChapterPrefix.Length) : string.Empty;
            chapter = ChapterWord + number;
            place = label.Substring(split + 1).ToUpperInvariant();
            return isChapter;
        }

        private static string Spaced(string name)
        {
            var words = new StringBuilder(name.Length * 2);
            for (var index = 0; index < name.Length; index++)
            {
                if (index > 0 && char.IsUpper(name[index]))
                {
                    words.Append(' ');
                }

                words.Append(char.ToUpperInvariant(name[index]));
            }

            return words.ToString();
        }
    }
}
