using System;
using System.Text;

namespace LabKit.Audio
{
    public class CassieBuilder
    {
        private readonly StringBuilder _text = new();
        private bool _isHeld = false;
        private bool _isNoisy = true;
        private bool _isSubtitles = true;

        public bool IsHeld => _isHeld;
        public bool IsNoisy => _isNoisy;
        public bool IsSubtitles => _isSubtitles;

        public CassieBuilder AppendWord(string word)
        {
            if (_text.Length > 0) _text.Append(' ');
            _text.Append(word);
            return this;
        }

        public CassieBuilder AppendSentence(string sentence)
        {
            if (_text.Length > 0) _text.Append(' ');
            _text.Append(sentence);
            return this;
        }

        public CassieBuilder Pause(int quarterSeconds = 2)
        {
            for (int i = 0; i < quarterSeconds; i++)
            {
                if (_text.Length > 0) _text.Append(' ');
                _text.Append(".g3");
            }
            return this;
        }

        public CassieBuilder WithPitch(float pitch)
        {
            if (_text.Length > 0) _text.Append(' ');
            _text.Append($"pitch_{pitch:F1}");
            return this;
        }

        public CassieBuilder AppendCountdown(int fromNumber = 3)
        {
            for (int i = fromNumber; i >= 1; i--)
            {
                AppendWord(i.ToString());
                Pause(1);
            }
            return this;
        }

        public CassieBuilder AppendNato(string code)
        {
            foreach (char c in code.ToUpperInvariant())
            {
                string nato = c switch
                {
                    'A' => "ALPHA", 'B' => "BRAVO", 'C' => "CHARLIE", 'D' => "DELTA",
                    'E' => "ECHO", 'F' => "FOXTROT", 'G' => "GOLF", 'H' => "HOTEL",
                    'I' => "INDIA", 'J' => "JULIETT", 'K' => "KILO", 'L' => "LIMA",
                    'M' => "MIKE", 'N' => "NOVEMBER", 'O' => "OSCAR", 'P' => "PAPA",
                    'Q' => "QUEBEC", 'R' => "ROMEO", 'S' => "SIERRA", 'T' => "TANGO",
                    'U' => "UNIFORM", 'V' => "VICTOR", 'W' => "WHISKEY", 'X' => "XRAY",
                    'Y' => "YANKEE", 'Z' => "ZULU",
                    '0' => "0", '1' => "1", '2' => "2", '3' => "3", '4' => "4",
                    '5' => "5", '6' => "6", '7' => "7", '8' => "8", '9' => "9",
                    _ => string.Empty
                };

                if (!string.IsNullOrEmpty(nato))
                {
                    AppendWord(nato);
                }
            }
            return this;
        }

        public CassieBuilder SetHeld(bool held) { _isHeld = held; return this; }
        public CassieBuilder SetNoisy(bool noisy) { _isNoisy = noisy; return this; }
        public CassieBuilder SetSubtitles(bool subtitles) { _isSubtitles = subtitles; return this; }

        public string Build() => _text.ToString();

        public override string ToString() => Build();
    }
}
