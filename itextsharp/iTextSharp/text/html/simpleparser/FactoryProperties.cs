using System;
using System.Collections.Generic;
using System.Globalization;
using System.util;
using iTextSharp.text.pdf;

namespace iTextSharp.text.html.simpleparser
{
	/// @author  psoares
	// Token: 0x02000066 RID: 102
	public class FactoryProperties
	{
		// Token: 0x0600034E RID: 846 RVA: 0x00010EE4 File Offset: 0x0000FEE4
		public Chunk CreateChunk(string text, ChainedProperties props)
		{
			Font font = this.GetFont(props);
			float num = font.Size;
			num /= 2f;
			Chunk chunk = new Chunk(text, font);
			if (props.HasProperty("sub"))
			{
				chunk.SetTextRise(-num);
			}
			else if (props.HasProperty("sup"))
			{
				chunk.SetTextRise(num);
			}
			chunk.SetHyphenation(FactoryProperties.GetHyphenation(props));
			return chunk;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00010F4C File Offset: 0x0000FF4C
		private static void SetParagraphLeading(Paragraph p, string leading)
		{
			if (leading == null)
			{
				p.SetLeading(0f, 1.5f);
				return;
			}
			try
			{
				StringTokenizer stringTokenizer = new StringTokenizer(leading, " ,");
				string text = stringTokenizer.NextToken();
				float num = float.Parse(text, NumberFormatInfo.InvariantInfo);
				if (!stringTokenizer.HasMoreTokens())
				{
					p.SetLeading(num, 0f);
				}
				else
				{
					text = stringTokenizer.NextToken();
					float num2 = float.Parse(text, NumberFormatInfo.InvariantInfo);
					p.SetLeading(num, num2);
				}
			}
			catch
			{
				p.SetLeading(0f, 1.5f);
			}
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00010FE4 File Offset: 0x0000FFE4
		public static void CreateParagraph(Paragraph p, ChainedProperties props)
		{
			string text = props["align"];
			if (text != null)
			{
				if (Util.EqualsIgnoreCase(text, "center"))
				{
					p.Alignment = 1;
				}
				else if (Util.EqualsIgnoreCase(text, "right"))
				{
					p.Alignment = 2;
				}
				else if (Util.EqualsIgnoreCase(text, "justify"))
				{
					p.Alignment = 3;
				}
			}
			p.Hyphenation = FactoryProperties.GetHyphenation(props);
			FactoryProperties.SetParagraphLeading(p, props["leading"]);
			text = props["before"];
			if (text != null)
			{
				try
				{
					p.SpacingBefore = float.Parse(text, NumberFormatInfo.InvariantInfo);
				}
				catch
				{
				}
			}
			text = props["after"];
			if (text != null)
			{
				try
				{
					p.SpacingAfter = float.Parse(text, NumberFormatInfo.InvariantInfo);
				}
				catch
				{
				}
			}
			text = props["extraparaspace"];
			if (text != null)
			{
				try
				{
					p.ExtraParagraphSpace = float.Parse(text, NumberFormatInfo.InvariantInfo);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x000110F4 File Offset: 0x000100F4
		public static Paragraph CreateParagraph(ChainedProperties props)
		{
			Paragraph paragraph = new Paragraph();
			FactoryProperties.CreateParagraph(paragraph, props);
			return paragraph;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00011110 File Offset: 0x00010110
		public static ListItem CreateListItem(ChainedProperties props)
		{
			ListItem listItem = new ListItem();
			FactoryProperties.CreateParagraph(listItem, props);
			return listItem;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0001112C File Offset: 0x0001012C
		public Font GetFont(ChainedProperties props)
		{
			string text = props["face"];
			if (text != null)
			{
				StringTokenizer stringTokenizer = new StringTokenizer(text, ",");
				while (stringTokenizer.HasMoreTokens())
				{
					text = stringTokenizer.NextToken().Trim();
					if (text.StartsWith("\""))
					{
						text = text.Substring(1);
					}
					if (text.EndsWith("\""))
					{
						text = text.Substring(0, text.Length - 1);
					}
					if (this.fontImp.IsRegistered(text))
					{
						break;
					}
				}
			}
			int num = 0;
			if (props.HasProperty("i"))
			{
				num |= 2;
			}
			if (props.HasProperty("b"))
			{
				num |= 1;
			}
			if (props.HasProperty("u"))
			{
				num |= 4;
			}
			if (props.HasProperty("s"))
			{
				num |= 8;
			}
			string text2 = props["size"];
			float num2 = 12f;
			if (text2 != null)
			{
				num2 = float.Parse(text2, NumberFormatInfo.InvariantInfo);
			}
			BaseColor baseColor = Markup.DecodeColor(props["color"]);
			string text3 = props["encoding"];
			if (text3 == null)
			{
				text3 = "Cp1252";
			}
			return this.fontImp.GetFont(text, text3, true, num2, num, baseColor);
		}

		/// Gets a HyphenationEvent based on the hyphenation entry in ChainedProperties.
		/// @param    props   ChainedProperties
		/// @return   a HyphenationEvent
		/// @since    2.1.2
		// Token: 0x06000354 RID: 852 RVA: 0x00011251 File Offset: 0x00010251
		public static IHyphenationEvent GetHyphenation(ChainedProperties props)
		{
			return FactoryProperties.GetHyphenation(props["hyphenation"]);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00011263 File Offset: 0x00010263
		public static IHyphenationEvent GetHyphenation(Dictionary<string, string> props)
		{
			if (props.ContainsKey("hyphenation"))
			{
				return FactoryProperties.GetHyphenation(props["hyphenation"]);
			}
			return null;
		}

		/// Gets a HyphenationEvent based on a String.
		/// For instance "en_UK,3,2" returns new HyphenationAuto("en", "UK", 3, 2);
		/// @param    a String, for instance "en_UK,2,2"
		/// @return   a HyphenationEvent
		/// @since    2.1.2
		// Token: 0x06000356 RID: 854 RVA: 0x00011284 File Offset: 0x00010284
		public static IHyphenationEvent GetHyphenation(string s)
		{
			if (s == null || s.Length == 0)
			{
				return null;
			}
			string text = s;
			string text2 = null;
			int num = 2;
			int num2 = 2;
			int num3 = s.IndexOf('_');
			if (num3 == -1)
			{
				return new HyphenationAuto(text, text2, num, num2);
			}
			text = s.Substring(0, num3);
			text2 = s.Substring(num3 + 1);
			num3 = text2.IndexOf(',');
			if (num3 == -1)
			{
				return new HyphenationAuto(text, text2, num, num2);
			}
			s = text2.Substring(num3 + 1);
			text2 = text2.Substring(0, num3);
			num3 = s.IndexOf(',');
			if (num3 == -1)
			{
				num = int.Parse(s);
			}
			else
			{
				num = int.Parse(s.Substring(0, num3));
				num2 = int.Parse(s.Substring(num3 + 1));
			}
			return new HyphenationAuto(text, text2, num, num2);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00011344 File Offset: 0x00010344
		public static void InsertStyle(Dictionary<string, string> h)
		{
			string text;
			if (!h.TryGetValue("style", out text))
			{
				return;
			}
			Properties properties = Markup.ParseAttributes(text);
			foreach (string text2 in properties.Keys)
			{
				if (text2.Equals("font-family"))
				{
					h["face"] = properties[text2];
				}
				else if (text2.Equals("font-size"))
				{
					h["size"] = Markup.ParseLength(properties[text2]).ToString(NumberFormatInfo.InvariantInfo) + "pt";
				}
				else if (text2.Equals("font-style"))
				{
					string text3 = properties[text2].Trim().ToLower(CultureInfo.InvariantCulture);
					if (text3.Equals("italic") || text3.Equals("oblique"))
					{
						h["i"] = null;
					}
				}
				else if (text2.Equals("font-weight"))
				{
					string text4 = properties[text2].Trim().ToLower(CultureInfo.InvariantCulture);
					if (text4.Equals("bold") || text4.Equals("700") || text4.Equals("800") || text4.Equals("900"))
					{
						h["b"] = null;
					}
				}
				else if (text2.Equals("text-decoration"))
				{
					string text5 = properties[text2].Trim().ToLower(CultureInfo.InvariantCulture);
					if (text5.Equals("underline"))
					{
						h["u"] = null;
					}
				}
				else if (text2.Equals("color"))
				{
					BaseColor baseColor = Markup.DecodeColor(properties[text2]);
					if (baseColor != null)
					{
						string text6 = "#" + (baseColor.ToArgb() & 16777215).ToString("X06", NumberFormatInfo.InvariantInfo);
						h["color"] = text6;
					}
				}
				else if (text2.Equals("line-height"))
				{
					string text7 = properties[text2].Trim();
					float num = Markup.ParseLength(properties[text2]);
					if (text7.EndsWith("%"))
					{
						h["leading"] = "0," + (num / 100f).ToString(NumberFormatInfo.InvariantInfo);
					}
					else if (Util.EqualsIgnoreCase("normal", text7))
					{
						h["leading"] = "0,1.5";
					}
					else
					{
						h["leading"] = num.ToString(NumberFormatInfo.InvariantInfo) + ",0";
					}
				}
				else if (text2.Equals("text-align"))
				{
					string text8 = properties[text2].Trim().ToLower(CultureInfo.InvariantCulture);
					h["align"] = text8;
				}
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00011668 File Offset: 0x00010668
		public static void InsertStyle(Dictionary<string, string> h, ChainedProperties cprops)
		{
			string text;
			if (!h.TryGetValue("style", out text))
			{
				return;
			}
			Properties properties = Markup.ParseAttributes(text);
			foreach (string text2 in properties.Keys)
			{
				if (text2.Equals("font-family"))
				{
					h["face"] = properties[text2];
				}
				else if (text2.Equals("font-size"))
				{
					float num = Markup.ParseLength(cprops["size"], 12f);
					if (num <= 0f)
					{
						num = 12f;
					}
					h["size"] = Markup.ParseLength(properties[text2], num).ToString(NumberFormatInfo.InvariantInfo) + "pt";
				}
				else if (text2.Equals("font-style"))
				{
					string text3 = properties[text2].Trim().ToLower(CultureInfo.InvariantCulture);
					if (text3.Equals("italic") || text3.Equals("oblique"))
					{
						h["i"] = null;
					}
				}
				else if (text2.Equals("font-weight"))
				{
					string text4 = properties[text2].Trim().ToLower(CultureInfo.InvariantCulture);
					if (text4.Equals("bold") || text4.Equals("700") || text4.Equals("800") || text4.Equals("900"))
					{
						h["b"] = null;
					}
				}
				else if (text2.Equals("text-decoration"))
				{
					string text5 = properties[text2].Trim().ToLower(CultureInfo.InvariantCulture);
					if (text5.Equals("underline"))
					{
						h["u"] = null;
					}
				}
				else if (text2.Equals("color"))
				{
					BaseColor baseColor = Markup.DecodeColor(properties[text2]);
					if (baseColor != null)
					{
						string text6 = "#" + (baseColor.ToArgb() & 16777215).ToString("X06", NumberFormatInfo.InvariantInfo);
						h["color"] = text6;
					}
				}
				else if (text2.Equals("line-height"))
				{
					string text7 = properties[text2].Trim();
					float num2 = Markup.ParseLength(cprops["size"], 12f);
					if (num2 <= 0f)
					{
						num2 = 12f;
					}
					float num3 = Markup.ParseLength(properties[text2], num2);
					if (text7.EndsWith("%"))
					{
						h["leading"] = "0," + (num3 / 100f).ToString(NumberFormatInfo.InvariantInfo);
					}
					else if (Util.EqualsIgnoreCase("normal", text7))
					{
						h["leading"] = "0,1.5";
					}
					else
					{
						h["leading"] = num3.ToString(NumberFormatInfo.InvariantInfo) + ",0";
					}
				}
				else if (text2.Equals("text-align"))
				{
					string text8 = properties[text2].Trim().ToLower(CultureInfo.InvariantCulture);
					h["align"] = text8;
				}
				else if (text2.Equals("padding-left"))
				{
					string text9 = properties[text2].Trim().ToLower(CultureInfo.InvariantCulture);
					h["indent"] = text9;
				}
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00011A14 File Offset: 0x00010A14
		// (set) Token: 0x0600035A RID: 858 RVA: 0x00011A1C File Offset: 0x00010A1C
		public IFontProvider FontImp
		{
			get
			{
				return this.fontImp;
			}
			set
			{
				this.fontImp = value;
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00011A28 File Offset: 0x00010A28
		static FactoryProperties()
		{
			FactoryProperties.followTags["i"] = "i";
			FactoryProperties.followTags["b"] = "b";
			FactoryProperties.followTags["u"] = "u";
			FactoryProperties.followTags["sub"] = "sub";
			FactoryProperties.followTags["sup"] = "sup";
			FactoryProperties.followTags["em"] = "i";
			FactoryProperties.followTags["strong"] = "b";
			FactoryProperties.followTags["s"] = "s";
			FactoryProperties.followTags["strike"] = "s";
		}

		// Token: 0x040001BE RID: 446
		private IFontProvider fontImp = FontFactory.FontImp;

		// Token: 0x040001BF RID: 447
		public static Dictionary<string, string> followTags = new Dictionary<string, string>();
	}
}
