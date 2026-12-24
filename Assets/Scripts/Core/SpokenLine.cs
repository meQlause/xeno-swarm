namespace ALS.Core
{
    public readonly struct SpokenLine
    {
        private const char SpeakerStart = '[';
        private const char SpeakerEnd = ']';

        private SpokenLine(string speaker, string text)
        {
            Speaker = speaker;
            Text = text;
        }

        public string Speaker { get; }

        public string Text { get; }

        public static SpokenLine Parse(string line, string narrator)
        {
            var end = line.Length > 0 && line[0] == SpeakerStart ? line.IndexOf(SpeakerEnd) : -1;
            return end < 0
                ? new SpokenLine(narrator, line)
                : new SpokenLine(line.Substring(1, end - 1), line.Substring(end + 1).TrimStart());
        }
    }
}
