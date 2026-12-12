using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x0200026B RID: 619
	internal sealed class CssTextWriter : TextWriter
	{
		// Token: 0x06001D5E RID: 7518 RVA: 0x0005F704 File Offset: 0x0005D904
		static CssTextWriter()
		{
			CssTextWriter.RegisterAttribute("background-color", HtmlTextWriterStyle.BackgroundColor);
			CssTextWriter.RegisterAttribute("background-image", HtmlTextWriterStyle.BackgroundImage, true, true);
			CssTextWriter.RegisterAttribute("border-collapse", HtmlTextWriterStyle.BorderCollapse);
			CssTextWriter.RegisterAttribute("border-color", HtmlTextWriterStyle.BorderColor);
			CssTextWriter.RegisterAttribute("border-style", HtmlTextWriterStyle.BorderStyle);
			CssTextWriter.RegisterAttribute("border-width", HtmlTextWriterStyle.BorderWidth);
			CssTextWriter.RegisterAttribute("color", HtmlTextWriterStyle.Color);
			CssTextWriter.RegisterAttribute("cursor", HtmlTextWriterStyle.Cursor);
			CssTextWriter.RegisterAttribute("direction", HtmlTextWriterStyle.Direction);
			CssTextWriter.RegisterAttribute("display", HtmlTextWriterStyle.Display);
			CssTextWriter.RegisterAttribute("filter", HtmlTextWriterStyle.Filter);
			CssTextWriter.RegisterAttribute("font-family", HtmlTextWriterStyle.FontFamily, true);
			CssTextWriter.RegisterAttribute("font-size", HtmlTextWriterStyle.FontSize);
			CssTextWriter.RegisterAttribute("font-style", HtmlTextWriterStyle.FontStyle);
			CssTextWriter.RegisterAttribute("font-variant", HtmlTextWriterStyle.FontVariant);
			CssTextWriter.RegisterAttribute("font-weight", HtmlTextWriterStyle.FontWeight);
			CssTextWriter.RegisterAttribute("height", HtmlTextWriterStyle.Height);
			CssTextWriter.RegisterAttribute("left", HtmlTextWriterStyle.Left);
			CssTextWriter.RegisterAttribute("list-style-image", HtmlTextWriterStyle.ListStyleImage, true, true);
			CssTextWriter.RegisterAttribute("list-style-type", HtmlTextWriterStyle.ListStyleType);
			CssTextWriter.RegisterAttribute("margin", HtmlTextWriterStyle.Margin);
			CssTextWriter.RegisterAttribute("margin-bottom", HtmlTextWriterStyle.MarginBottom);
			CssTextWriter.RegisterAttribute("margin-left", HtmlTextWriterStyle.MarginLeft);
			CssTextWriter.RegisterAttribute("margin-right", HtmlTextWriterStyle.MarginRight);
			CssTextWriter.RegisterAttribute("margin-top", HtmlTextWriterStyle.MarginTop);
			CssTextWriter.RegisterAttribute("overflow-x", HtmlTextWriterStyle.OverflowX);
			CssTextWriter.RegisterAttribute("overflow-y", HtmlTextWriterStyle.OverflowY);
			CssTextWriter.RegisterAttribute("overflow", HtmlTextWriterStyle.Overflow);
			CssTextWriter.RegisterAttribute("padding", HtmlTextWriterStyle.Padding);
			CssTextWriter.RegisterAttribute("padding-bottom", HtmlTextWriterStyle.PaddingBottom);
			CssTextWriter.RegisterAttribute("padding-left", HtmlTextWriterStyle.PaddingLeft);
			CssTextWriter.RegisterAttribute("padding-right", HtmlTextWriterStyle.PaddingRight);
			CssTextWriter.RegisterAttribute("padding-top", HtmlTextWriterStyle.PaddingTop);
			CssTextWriter.RegisterAttribute("position", HtmlTextWriterStyle.Position);
			CssTextWriter.RegisterAttribute("text-align", HtmlTextWriterStyle.TextAlign);
			CssTextWriter.RegisterAttribute("text-decoration", HtmlTextWriterStyle.TextDecoration);
			CssTextWriter.RegisterAttribute("text-overflow", HtmlTextWriterStyle.TextOverflow);
			CssTextWriter.RegisterAttribute("top", HtmlTextWriterStyle.Top);
			CssTextWriter.RegisterAttribute("vertical-align", HtmlTextWriterStyle.VerticalAlign);
			CssTextWriter.RegisterAttribute("visibility", HtmlTextWriterStyle.Visibility);
			CssTextWriter.RegisterAttribute("width", HtmlTextWriterStyle.Width);
			CssTextWriter.RegisterAttribute("white-space", HtmlTextWriterStyle.WhiteSpace);
			CssTextWriter.RegisterAttribute("z-index", HtmlTextWriterStyle.ZIndex);
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x0005F929 File Offset: 0x0005DB29
		public CssTextWriter(TextWriter writer)
		{
			this._writer = writer;
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x0005F938 File Offset: 0x0005DB38
		public override Encoding Encoding
		{
			get
			{
				return this._writer.Encoding;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001D61 RID: 7521 RVA: 0x0005F945 File Offset: 0x0005DB45
		// (set) Token: 0x06001D62 RID: 7522 RVA: 0x0005F952 File Offset: 0x0005DB52
		public override string NewLine
		{
			get
			{
				return this._writer.NewLine;
			}
			set
			{
				this._writer.NewLine = value;
			}
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x0005F960 File Offset: 0x0005DB60
		public override void Close()
		{
			this._writer.Close();
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x0005F96D File Offset: 0x0005DB6D
		public override void Flush()
		{
			this._writer.Flush();
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x0005F97C File Offset: 0x0005DB7C
		public static HtmlTextWriterStyle GetStyleKey(string styleName)
		{
			if (!string.IsNullOrEmpty(styleName))
			{
				object obj = CssTextWriter.attrKeyLookupTable[styleName.ToLower(CultureInfo.InvariantCulture)];
				if (obj != null)
				{
					return (HtmlTextWriterStyle)obj;
				}
			}
			return (HtmlTextWriterStyle)(-1);
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x0005F9B2 File Offset: 0x0005DBB2
		public static string GetStyleName(HtmlTextWriterStyle styleKey)
		{
			if (styleKey >= HtmlTextWriterStyle.BackgroundColor && styleKey < (HtmlTextWriterStyle)CssTextWriter.attrNameLookupArray.Length)
			{
				return CssTextWriter.attrNameLookupArray[(int)styleKey].name;
			}
			return string.Empty;
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x0005F9D8 File Offset: 0x0005DBD8
		public static bool IsStyleEncoded(HtmlTextWriterStyle styleKey)
		{
			return styleKey < HtmlTextWriterStyle.BackgroundColor || styleKey >= (HtmlTextWriterStyle)CssTextWriter.attrNameLookupArray.Length || CssTextWriter.attrNameLookupArray[(int)styleKey].encode;
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x0005F9FA File Offset: 0x0005DBFA
		internal static void RegisterAttribute(string name, HtmlTextWriterStyle key)
		{
			CssTextWriter.RegisterAttribute(name, key, false, false);
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x0005FA05 File Offset: 0x0005DC05
		internal static void RegisterAttribute(string name, HtmlTextWriterStyle key, bool encode)
		{
			CssTextWriter.RegisterAttribute(name, key, encode, false);
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x0005FA10 File Offset: 0x0005DC10
		internal static void RegisterAttribute(string name, HtmlTextWriterStyle key, bool encode, bool isUrl)
		{
			string text = name.ToLower(CultureInfo.InvariantCulture);
			CssTextWriter.attrKeyLookupTable.Add(text, key);
			if (key < (HtmlTextWriterStyle)CssTextWriter.attrNameLookupArray.Length)
			{
				CssTextWriter.attrNameLookupArray[(int)key] = new CssTextWriter.AttributeInformation(name, encode, isUrl);
			}
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x0005FA57 File Offset: 0x0005DC57
		public override void Write(string s)
		{
			this._writer.Write(s);
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x0005FA65 File Offset: 0x0005DC65
		public override void Write(bool value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x0005FA73 File Offset: 0x0005DC73
		public override void Write(char value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x0005FA81 File Offset: 0x0005DC81
		public override void Write(char[] buffer)
		{
			this._writer.Write(buffer);
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x0005FA8F File Offset: 0x0005DC8F
		public override void Write(char[] buffer, int index, int count)
		{
			this._writer.Write(buffer, index, count);
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x0005FA9F File Offset: 0x0005DC9F
		public override void Write(double value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x0005FAAD File Offset: 0x0005DCAD
		public override void Write(float value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x0005FABB File Offset: 0x0005DCBB
		public override void Write(int value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x0005FAC9 File Offset: 0x0005DCC9
		public override void Write(long value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x0005FAD7 File Offset: 0x0005DCD7
		public override void Write(object value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x0005FAE5 File Offset: 0x0005DCE5
		public override void Write(string format, object arg0)
		{
			this._writer.Write(format, arg0);
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0005FAF4 File Offset: 0x0005DCF4
		public override void Write(string format, object arg0, object arg1)
		{
			this._writer.Write(format, arg0, arg1);
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x0005FB04 File Offset: 0x0005DD04
		public override void Write(string format, params object[] arg)
		{
			this._writer.Write(format, arg);
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x0005FB13 File Offset: 0x0005DD13
		public void WriteAttribute(string name, string value)
		{
			CssTextWriter.WriteAttribute(this._writer, CssTextWriter.GetStyleKey(name), name, value);
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x0005FB28 File Offset: 0x0005DD28
		public void WriteAttribute(HtmlTextWriterStyle key, string value)
		{
			CssTextWriter.WriteAttribute(this._writer, key, CssTextWriter.GetStyleName(key), value);
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x0005FB40 File Offset: 0x0005DD40
		private static void WriteAttribute(TextWriter writer, HtmlTextWriterStyle key, string name, string value)
		{
			writer.Write(name);
			writer.Write(':');
			bool flag = false;
			if (key != (HtmlTextWriterStyle)(-1))
			{
				flag = CssTextWriter.attrNameLookupArray[(int)key].isUrl;
			}
			if (!flag)
			{
				writer.Write(value);
			}
			else
			{
				CssTextWriter.WriteUrlAttribute(writer, value);
			}
			writer.Write(';');
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x0005FB90 File Offset: 0x0005DD90
		internal static void WriteAttributes(TextWriter writer, RenderStyle[] styles, int count)
		{
			for (int i = 0; i < count; i++)
			{
				RenderStyle renderStyle = styles[i];
				CssTextWriter.WriteAttribute(writer, renderStyle.key, renderStyle.name, renderStyle.value);
			}
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x0005FBC9 File Offset: 0x0005DDC9
		public void WriteBeginCssRule(string selector)
		{
			this._writer.Write(selector);
			this._writer.Write(" { ");
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x0005FBE7 File Offset: 0x0005DDE7
		public void WriteEndCssRule()
		{
			this._writer.WriteLine(" }");
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x0005FBF9 File Offset: 0x0005DDF9
		public override void WriteLine(string s)
		{
			this._writer.WriteLine(s);
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x0005FC07 File Offset: 0x0005DE07
		public override void WriteLine()
		{
			this._writer.WriteLine();
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x0005FC14 File Offset: 0x0005DE14
		public override void WriteLine(bool value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x0005FC22 File Offset: 0x0005DE22
		public override void WriteLine(char value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x0005FC30 File Offset: 0x0005DE30
		public override void WriteLine(char[] buffer)
		{
			this._writer.WriteLine(buffer);
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x0005FC3E File Offset: 0x0005DE3E
		public override void WriteLine(char[] buffer, int index, int count)
		{
			this._writer.WriteLine(buffer, index, count);
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x0005FC4E File Offset: 0x0005DE4E
		public override void WriteLine(double value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x0005FC5C File Offset: 0x0005DE5C
		public override void WriteLine(float value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x0005FC6A File Offset: 0x0005DE6A
		public override void WriteLine(int value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x0005FC78 File Offset: 0x0005DE78
		public override void WriteLine(long value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x0005FC86 File Offset: 0x0005DE86
		public override void WriteLine(object value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x0005FC94 File Offset: 0x0005DE94
		public override void WriteLine(string format, object arg0)
		{
			this._writer.WriteLine(format, arg0);
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x0005FCA3 File Offset: 0x0005DEA3
		public override void WriteLine(string format, object arg0, object arg1)
		{
			this._writer.WriteLine(format, arg0, arg1);
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x0005FCB3 File Offset: 0x0005DEB3
		public override void WriteLine(string format, params object[] arg)
		{
			this._writer.WriteLine(format, arg);
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x0005FCC2 File Offset: 0x0005DEC2
		public override void WriteLine(uint value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x0005FCD0 File Offset: 0x0005DED0
		internal static void WriteUrlAttribute(TextWriter writer, string url)
		{
			string text = url;
			char[] array = new char[] { '\'', '"' };
			char? c = null;
			if (StringUtil.StringStartsWith(url, "url("))
			{
				int num = 4;
				int num2 = url.Length - 4;
				if (StringUtil.StringEndsWith(url, ')'))
				{
					num2--;
				}
				text = url.Substring(num, num2).Trim();
			}
			foreach (char c2 in array)
			{
				if (StringUtil.StringStartsWith(text, c2) && StringUtil.StringEndsWith(text, c2))
				{
					text = text.Trim(new char[] { c2 });
					c = new char?(c2);
					break;
				}
			}
			writer.Write("url(");
			if (c != null)
			{
				writer.Write(c);
			}
			writer.Write(HttpUtility.UrlPathEncode(text));
			if (c != null)
			{
				writer.Write(c);
			}
			writer.Write(")");
		}

		// Token: 0x04001953 RID: 6483
		private TextWriter _writer;

		// Token: 0x04001954 RID: 6484
		private static Hashtable attrKeyLookupTable = new Hashtable(43);

		// Token: 0x04001955 RID: 6485
		private static CssTextWriter.AttributeInformation[] attrNameLookupArray = new CssTextWriter.AttributeInformation[43];

		// Token: 0x02000963 RID: 2403
		private struct AttributeInformation
		{
			// Token: 0x060069E5 RID: 27109 RVA: 0x001786BE File Offset: 0x001768BE
			public AttributeInformation(string name, bool encode, bool isUrl)
			{
				this.name = name;
				this.encode = encode;
				this.isUrl = isUrl;
			}

			// Token: 0x04003838 RID: 14392
			public string name;

			// Token: 0x04003839 RID: 14393
			public bool isUrl;

			// Token: 0x0400383A RID: 14394
			public bool encode;
		}
	}
}
