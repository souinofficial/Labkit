using System;
using System.Text;

namespace LabKit.UI
{
    public class TextMeshProBuilder
    {
        private readonly StringBuilder _builder;

        public TextMeshProBuilder()
        {
            _builder = new StringBuilder(256);
        }

        public TextMeshProBuilder(int capacity)
        {
            _builder = new StringBuilder(capacity);
        }

        public TextMeshProBuilder WithVOffset(float pixels, Action<TextMeshProBuilder> inner)
        {
            _builder.Append($"<voffset={pixels:F1}px>");
            inner(this);
            _builder.Append("</voffset>");
            return this;
        }

        public TextMeshProBuilder WithAlign(string alignment, Action<TextMeshProBuilder> inner)
        {
            _builder.Append($"<align={alignment}>");
            inner(this);
            _builder.Append("</align>");
            return this;
        }

        public TextMeshProBuilder WithPos(float pixels, Action<TextMeshProBuilder> inner)
        {
            _builder.Append($"<pos={pixels:F1}px>");
            inner(this);
            _builder.Append("</pos>");
            return this;
        }

        public TextMeshProBuilder WithSize(int size, Action<TextMeshProBuilder> inner)
        {
            _builder.Append($"<size={size}>");
            inner(this);
            _builder.Append("</size>");
            return this;
        }

        public TextMeshProBuilder WithColor(string colorHexOrName, Action<TextMeshProBuilder> inner)
        {
            _builder.Append($"<color={colorHexOrName}>");
            inner(this);
            _builder.Append("</color>");
            return this;
        }

        public TextMeshProBuilder WithAlpha(string alphaHex, Action<TextMeshProBuilder> inner)
        {
            _builder.Append($"<alpha={alphaHex}>");
            inner(this);
            _builder.Append("</alpha>");
            return this;
        }

        public TextMeshProBuilder WithLineHeight(int lineHeightPercent, Action<TextMeshProBuilder> inner)
        {
            _builder.Append($"<line-height={lineHeightPercent}%>");
            inner(this);
            _builder.Append("</line-height>");
            return this;
        }

        public TextMeshProBuilder Append(string text)
        {
            _builder.Append(text);
            return this;
        }

        public TextMeshProBuilder AppendLine(string? text = null)
        {
            if (text != null)
            {
                _builder.AppendLine(text);
            }
            else
            {
                _builder.AppendLine();
            }
            return this;
        }

        public override string ToString()
        {
            return _builder.ToString();
        }

        public static string Build(Action<TextMeshProBuilder> configure)
        {
            var b = new TextMeshProBuilder();
            configure(b);
            return b.ToString();
        }
    }
}
