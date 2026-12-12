using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.util;

namespace iTextSharp.text.html
{
	/// <summary>
	/// A class that contains all the possible tagnames and their attributes.
	/// </summary>
	// Token: 0x020004F4 RID: 1268
	public class Markup
	{
		// Token: 0x06002B50 RID: 11088 RVA: 0x0010609C File Offset: 0x0010509C
		static Markup()
		{
			Markup.sizes["xx-small"] = 4f;
			Markup.sizes["x-small"] = 6f;
			Markup.sizes["small"] = 8f;
			Markup.sizes["medium"] = 10f;
			Markup.sizes["large"] = 13f;
			Markup.sizes["x-large"] = 18f;
			Markup.sizes["xx-large"] = 26f;
		}

		/// <summary>
		/// Parses a length.
		/// </summary>
		/// <param name="str">a length in the form of an optional + or -, followed by a number and a unit.</param>
		/// <returns>a float</returns>
		// Token: 0x06002B51 RID: 11089 RVA: 0x0010613F File Offset: 0x0010513F
		public static float ParseLength(string str)
		{
			return Markup.ParseLength(str, 12f);
		}

		/// New method contributed by: Lubos Strapko
		///
		/// @since 2.1.3
		// Token: 0x06002B52 RID: 11090 RVA: 0x0010614C File Offset: 0x0010514C
		public static float ParseLength(string str, float actualFontSize)
		{
			if (str == null)
			{
				return 0f;
			}
			float num;
			if (Markup.sizes.TryGetValue(str.ToLowerInvariant(), out num))
			{
				return num;
			}
			int num2 = 0;
			int length = str.Length;
			for (bool flag = true; flag && num2 < length; flag = false)
			{
				switch (str[num2])
				{
				case '+':
				case '-':
				case '.':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
					num2++;
					continue;
				}
			}
			if (num2 == 0)
			{
				return 0f;
			}
			if (num2 == length)
			{
				return float.Parse(str, NumberFormatInfo.InvariantInfo);
			}
			float num3 = float.Parse(str.Substring(0, num2), NumberFormatInfo.InvariantInfo);
			str = str.Substring(num2);
			if (str.StartsWith("in"))
			{
				return num3 * 72f;
			}
			if (str.StartsWith("cm"))
			{
				return num3 / 2.54f * 72f;
			}
			if (str.StartsWith("mm"))
			{
				return num3 / 25.4f * 72f;
			}
			if (str.StartsWith("pc"))
			{
				return num3 * 12f;
			}
			if (str.StartsWith("em"))
			{
				return num3 * actualFontSize;
			}
			if (str.StartsWith("ex"))
			{
				return num3 * actualFontSize / 2f;
			}
			return num3;
		}

		/// <summary>
		/// Converts a <CODE>Color</CODE> into a HTML representation of this <CODE>Color</CODE>.
		/// </summary>
		/// <param name="color">the <CODE>Color</CODE> that has to be converted.</param>
		/// <returns>the HTML representation of this <CODE>Color</CODE></returns>
		// Token: 0x06002B53 RID: 11091 RVA: 0x001062AC File Offset: 0x001052AC
		public static BaseColor DecodeColor(string s)
		{
			if (s == null)
			{
				return null;
			}
			s = s.ToLower(CultureInfo.InvariantCulture).Trim();
			try
			{
				return WebColors.GetRGBColor(s);
			}
			catch
			{
			}
			return null;
		}

		/// <summary>
		/// This method parses a string with attributes and returns a Properties object.
		/// </summary>
		/// <param name="str">a string of this form: 'key1="value1"; key2="value2";... keyN="valueN" '</param>
		/// <returns>a Properties object</returns>
		// Token: 0x06002B54 RID: 11092 RVA: 0x001062F0 File Offset: 0x001052F0
		public static Properties ParseAttributes(string str)
		{
			Properties properties = new Properties();
			if (str == null)
			{
				return properties;
			}
			StringTokenizer stringTokenizer = new StringTokenizer(str, ";");
			while (stringTokenizer.HasMoreTokens())
			{
				StringTokenizer stringTokenizer2 = new StringTokenizer(stringTokenizer.NextToken(), ":");
				if (stringTokenizer2.HasMoreTokens())
				{
					string text = stringTokenizer2.NextToken().Trim().Trim();
					if (stringTokenizer2.HasMoreTokens())
					{
						string text2 = stringTokenizer2.NextToken().Trim();
						if (text2.StartsWith("\""))
						{
							text2 = text2.Substring(1);
						}
						if (text2.EndsWith("\""))
						{
							text2 = text2.Substring(0, text2.Length - 1);
						}
						properties.Add(text.ToLower(CultureInfo.InvariantCulture), text2);
					}
				}
			}
			return properties;
		}

		/// Removes the comments sections of a String.
		///
		/// @param string
		///            the original String
		/// @param startComment
		///            the String that marks the start of a Comment section
		/// @param endComment
		///            the String that marks the end of a Comment section.
		/// @return the String stripped of its comment section
		// Token: 0x06002B55 RID: 11093 RVA: 0x001063B0 File Offset: 0x001053B0
		public static string RemoveComment(string str, string startComment, string endComment)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int length = endComment.Length;
			for (int i = str.IndexOf(startComment, num); i > -1; i = str.IndexOf(startComment, num))
			{
				stringBuilder.Append(str.Substring(num, i - num));
				num = str.IndexOf(endComment, i) + length;
			}
			stringBuilder.Append(str.Substring(num));
			return stringBuilder.ToString();
		}

		/// the key for any tag 
		// Token: 0x04001DE0 RID: 7648
		public const string ITEXT_TAG = "tag";

		/// the markup for the body part of a file 
		// Token: 0x04001DE1 RID: 7649
		public const string HTML_TAG_BODY = "body";

		/// The DIV tag. 
		// Token: 0x04001DE2 RID: 7650
		public const string HTML_TAG_DIV = "div";

		/// This is a possible HTML-tag. 
		// Token: 0x04001DE3 RID: 7651
		public const string HTML_TAG_LINK = "link";

		/// The SPAN tag. 
		// Token: 0x04001DE4 RID: 7652
		public const string HTML_TAG_SPAN = "span";

		/// the height attribute. 
		// Token: 0x04001DE5 RID: 7653
		public const string HTML_ATTR_HEIGHT = "height";

		/// the hyperlink reference attribute. 
		// Token: 0x04001DE6 RID: 7654
		public const string HTML_ATTR_HREF = "href";

		/// This is a possible HTML attribute for the LINK tag. 
		// Token: 0x04001DE7 RID: 7655
		public const string HTML_ATTR_REL = "rel";

		/// This is used for inline css style information 
		// Token: 0x04001DE8 RID: 7656
		public const string HTML_ATTR_STYLE = "style";

		/// This is a possible HTML attribute for the LINK tag. 
		// Token: 0x04001DE9 RID: 7657
		public const string HTML_ATTR_TYPE = "type";

		/// This is a possible HTML attribute. 
		// Token: 0x04001DEA RID: 7658
		public const string HTML_ATTR_STYLESHEET = "stylesheet";

		/// the width attribute. 
		// Token: 0x04001DEB RID: 7659
		public const string HTML_ATTR_WIDTH = "width";

		/// attribute for specifying externally defined CSS class 
		// Token: 0x04001DEC RID: 7660
		public const string HTML_ATTR_CSS_CLASS = "class";

		/// The ID attribute. 
		// Token: 0x04001DED RID: 7661
		public const string HTML_ATTR_CSS_ID = "id";

		/// This is a possible value for the language attribute (SCRIPT tag). 
		// Token: 0x04001DEE RID: 7662
		public const string HTML_VALUE_JAVASCRIPT = "text/javascript";

		/// This is a possible HTML attribute for the LINK tag. 
		// Token: 0x04001DEF RID: 7663
		public const string HTML_VALUE_CSS = "text/css";

		/// the CSS tag for background color 
		// Token: 0x04001DF0 RID: 7664
		public const string CSS_KEY_BGCOLOR = "background-color";

		/// the CSS tag for text color 
		// Token: 0x04001DF1 RID: 7665
		public const string CSS_KEY_COLOR = "color";

		/// CSS key that indicate the way something has to be displayed 
		// Token: 0x04001DF2 RID: 7666
		public const string CSS_KEY_DISPLAY = "display";

		/// the CSS tag for the font family 
		// Token: 0x04001DF3 RID: 7667
		public const string CSS_KEY_FONTFAMILY = "font-family";

		/// the CSS tag for the font size 
		// Token: 0x04001DF4 RID: 7668
		public const string CSS_KEY_FONTSIZE = "font-size";

		/// the CSS tag for the font style 
		// Token: 0x04001DF5 RID: 7669
		public const string CSS_KEY_FONTSTYLE = "font-style";

		/// the CSS tag for the font weight 
		// Token: 0x04001DF6 RID: 7670
		public const string CSS_KEY_FONTWEIGHT = "font-weight";

		/// the CSS tag for text decorations 
		// Token: 0x04001DF7 RID: 7671
		public const string CSS_KEY_LINEHEIGHT = "line-height";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001DF8 RID: 7672
		public const string CSS_KEY_MARGIN = "margin";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001DF9 RID: 7673
		public const string CSS_KEY_MARGINLEFT = "margin-left";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001DFA RID: 7674
		public const string CSS_KEY_MARGINRIGHT = "margin-right";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001DFB RID: 7675
		public const string CSS_KEY_MARGINTOP = "margin-top";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001DFC RID: 7676
		public const string CSS_KEY_MARGINBOTTOM = "margin-bottom";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001DFD RID: 7677
		public const string CSS_KEY_PADDING = "padding";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001DFE RID: 7678
		public const string CSS_KEY_PADDINGLEFT = "padding-left";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001DFF RID: 7679
		public const string CSS_KEY_PADDINGRIGHT = "padding-right";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001E00 RID: 7680
		public const string CSS_KEY_PADDINGTOP = "padding-top";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001E01 RID: 7681
		public const string CSS_KEY_PADDINGBOTTOM = "padding-bottom";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001E02 RID: 7682
		public const string CSS_KEY_BORDERCOLOR = "border-color";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001E03 RID: 7683
		public const string CSS_KEY_BORDERWIDTH = "border-width";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001E04 RID: 7684
		public const string CSS_KEY_BORDERWIDTHLEFT = "border-left-width";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001E05 RID: 7685
		public const string CSS_KEY_BORDERWIDTHRIGHT = "border-right-width";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001E06 RID: 7686
		public const string CSS_KEY_BORDERWIDTHTOP = "border-top-width";

		/// the CSS tag for the margin of an object 
		// Token: 0x04001E07 RID: 7687
		public const string CSS_KEY_BORDERWIDTHBOTTOM = "border-bottom-width";

		/// the CSS tag for adding a page break when the document is printed 
		// Token: 0x04001E08 RID: 7688
		public const string CSS_KEY_PAGE_BREAK_AFTER = "page-break-after";

		/// the CSS tag for adding a page break when the document is printed 
		// Token: 0x04001E09 RID: 7689
		public const string CSS_KEY_PAGE_BREAK_BEFORE = "page-break-before";

		/// the CSS tag for the horizontal alignment of an object 
		// Token: 0x04001E0A RID: 7690
		public const string CSS_KEY_TEXTALIGN = "text-align";

		/// the CSS tag for text decorations 
		// Token: 0x04001E0B RID: 7691
		public const string CSS_KEY_TEXTDECORATION = "text-decoration";

		/// the CSS tag for text decorations 
		// Token: 0x04001E0C RID: 7692
		public const string CSS_KEY_VERTICALALIGN = "vertical-align";

		/// the CSS tag for the visibility of objects 
		// Token: 0x04001E0D RID: 7693
		public const string CSS_KEY_VISIBILITY = "visibility";

		/// value for the CSS tag for adding a page break when the document is printed 
		// Token: 0x04001E0E RID: 7694
		public const string CSS_VALUE_ALWAYS = "always";

		/// A possible value for the DISPLAY key 
		// Token: 0x04001E0F RID: 7695
		public const string CSS_VALUE_BLOCK = "block";

		/// a CSS value for text font weight 
		// Token: 0x04001E10 RID: 7696
		public const string CSS_VALUE_BOLD = "bold";

		/// the value if you want to hide objects. 
		// Token: 0x04001E11 RID: 7697
		public const string CSS_VALUE_HIDDEN = "hidden";

		/// A possible value for the DISPLAY key 
		// Token: 0x04001E12 RID: 7698
		public const string CSS_VALUE_INLINE = "inline";

		/// a CSS value for text font style 
		// Token: 0x04001E13 RID: 7699
		public const string CSS_VALUE_ITALIC = "italic";

		/// a CSS value for text decoration 
		// Token: 0x04001E14 RID: 7700
		public const string CSS_VALUE_LINETHROUGH = "line-through";

		/// A possible value for the DISPLAY key 
		// Token: 0x04001E15 RID: 7701
		public const string CSS_VALUE_LISTITEM = "list-item";

		/// a CSS value 
		// Token: 0x04001E16 RID: 7702
		public const string CSS_VALUE_NONE = "none";

		/// a CSS value 
		// Token: 0x04001E17 RID: 7703
		public const string CSS_VALUE_NORMAL = "normal";

		/// a CSS value for text font style 
		// Token: 0x04001E18 RID: 7704
		public const string CSS_VALUE_OBLIQUE = "oblique";

		/// A possible value for the DISPLAY key 
		// Token: 0x04001E19 RID: 7705
		public const string CSS_VALUE_TABLE = "table";

		/// A possible value for the DISPLAY key 
		// Token: 0x04001E1A RID: 7706
		public const string CSS_VALUE_TABLEROW = "table-row";

		/// A possible value for the DISPLAY key 
		// Token: 0x04001E1B RID: 7707
		public const string CSS_VALUE_TABLECELL = "table-cell";

		/// the CSS value for a horizontal alignment of an object 
		// Token: 0x04001E1C RID: 7708
		public const string CSS_VALUE_TEXTALIGNLEFT = "left";

		/// the CSS value for a horizontal alignment of an object 
		// Token: 0x04001E1D RID: 7709
		public const string CSS_VALUE_TEXTALIGNRIGHT = "right";

		/// the CSS value for a horizontal alignment of an object 
		// Token: 0x04001E1E RID: 7710
		public const string CSS_VALUE_TEXTALIGNCENTER = "center";

		/// the CSS value for a horizontal alignment of an object 
		// Token: 0x04001E1F RID: 7711
		public const string CSS_VALUE_TEXTALIGNJUSTIFY = "justify";

		/// a CSS value for text decoration 
		// Token: 0x04001E20 RID: 7712
		public const string CSS_VALUE_UNDERLINE = "underline";

		/// a default value for font-size 
		/// @since 2.1.3
		// Token: 0x04001E21 RID: 7713
		public const float DEFAULT_FONT_SIZE = 12f;

		// Token: 0x04001E22 RID: 7714
		private static Dictionary<string, float> sizes = new Dictionary<string, float>();
	}
}
