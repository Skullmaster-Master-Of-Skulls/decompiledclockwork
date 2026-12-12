using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.util;
using iTextSharp.text.html;
using iTextSharp.text.pdf;

namespace iTextSharp.text
{
	/// <summary>
	/// If you are using True Type fonts, you can declare the paths of the different ttf- and ttc-files
	/// to this class first and then create fonts in your code using one of the getFont method
	/// without having to enter a path as parameter.
	/// </summary>
	// Token: 0x020004F5 RID: 1269
	public class FontFactoryImp : IFontProvider
	{
		/// <summary> Creates new FontFactory </summary>
		// Token: 0x06002B57 RID: 11095 RVA: 0x0010641C File Offset: 0x0010541C
		public FontFactoryImp()
		{
			this.trueTypeFonts.Add("Courier".ToLower(CultureInfo.InvariantCulture), "Courier");
			this.trueTypeFonts.Add("Courier-Bold".ToLower(CultureInfo.InvariantCulture), "Courier-Bold");
			this.trueTypeFonts.Add("Courier-Oblique".ToLower(CultureInfo.InvariantCulture), "Courier-Oblique");
			this.trueTypeFonts.Add("Courier-BoldOblique".ToLower(CultureInfo.InvariantCulture), "Courier-BoldOblique");
			this.trueTypeFonts.Add("Helvetica".ToLower(CultureInfo.InvariantCulture), "Helvetica");
			this.trueTypeFonts.Add("Helvetica-Bold".ToLower(CultureInfo.InvariantCulture), "Helvetica-Bold");
			this.trueTypeFonts.Add("Helvetica-Oblique".ToLower(CultureInfo.InvariantCulture), "Helvetica-Oblique");
			this.trueTypeFonts.Add("Helvetica-BoldOblique".ToLower(CultureInfo.InvariantCulture), "Helvetica-BoldOblique");
			this.trueTypeFonts.Add("Symbol".ToLower(CultureInfo.InvariantCulture), "Symbol");
			this.trueTypeFonts.Add("Times-Roman".ToLower(CultureInfo.InvariantCulture), "Times-Roman");
			this.trueTypeFonts.Add("Times-Bold".ToLower(CultureInfo.InvariantCulture), "Times-Bold");
			this.trueTypeFonts.Add("Times-Italic".ToLower(CultureInfo.InvariantCulture), "Times-Italic");
			this.trueTypeFonts.Add("Times-BoldItalic".ToLower(CultureInfo.InvariantCulture), "Times-BoldItalic");
			this.trueTypeFonts.Add("ZapfDingbats".ToLower(CultureInfo.InvariantCulture), "ZapfDingbats");
			List<string> list = new List<string>();
			list.Add("Courier");
			list.Add("Courier-Bold");
			list.Add("Courier-Oblique");
			list.Add("Courier-BoldOblique");
			this.fontFamilies["Courier".ToLower(CultureInfo.InvariantCulture)] = list;
			list = new List<string>();
			list.Add("Helvetica");
			list.Add("Helvetica-Bold");
			list.Add("Helvetica-Oblique");
			list.Add("Helvetica-BoldOblique");
			this.fontFamilies["Helvetica".ToLower(CultureInfo.InvariantCulture)] = list;
			list = new List<string>();
			list.Add("Symbol");
			this.fontFamilies["Symbol".ToLower(CultureInfo.InvariantCulture)] = list;
			list = new List<string>();
			list.Add("Times-Roman");
			list.Add("Times-Bold");
			list.Add("Times-Italic");
			list.Add("Times-BoldItalic");
			this.fontFamilies["Times".ToLower(CultureInfo.InvariantCulture)] = list;
			this.fontFamilies["Times-Roman".ToLower(CultureInfo.InvariantCulture)] = list;
			list = new List<string>();
			list.Add("ZapfDingbats");
			this.fontFamilies["ZapfDingbats".ToLower(CultureInfo.InvariantCulture)] = list;
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x0010675C File Offset: 0x0010575C
		public virtual Font GetFont(string fontname, string encoding, bool embedded, float size, int style, BaseColor color)
		{
			return this.GetFont(fontname, encoding, embedded, size, style, color, true);
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x00106770 File Offset: 0x00105770
		public virtual Font GetFont(string fontname, string encoding, bool embedded, float size, int style, BaseColor color, bool cached)
		{
			if (fontname == null)
			{
				return new Font(Font.FontFamily.UNDEFINED, size, style, color);
			}
			string text = fontname.ToLower(CultureInfo.InvariantCulture);
			List<string> list;
			this.fontFamilies.TryGetValue(text, out list);
			if (list != null)
			{
				int num = 0;
				bool flag = false;
				int num2 = ((style == -1) ? 0 : style);
				foreach (string text2 in list)
				{
					string text3 = text2.ToLower(CultureInfo.InvariantCulture);
					num = 0;
					if (text3.ToLower(CultureInfo.InvariantCulture).IndexOf("bold") != -1)
					{
						num |= 1;
					}
					if (text3.ToLower(CultureInfo.InvariantCulture).IndexOf("italic") != -1 || text3.ToLower(CultureInfo.InvariantCulture).IndexOf("oblique") != -1)
					{
						num |= 2;
					}
					if ((num2 & 3) == num)
					{
						fontname = text2;
						flag = true;
						break;
					}
				}
				if (style != -1 && flag)
				{
					style &= ~num;
				}
			}
			BaseFont baseFont = null;
			try
			{
				try
				{
					baseFont = BaseFont.CreateFont(fontname, encoding, embedded, cached, null, null, true);
				}
				catch (DocumentException)
				{
				}
				if (baseFont == null)
				{
					this.trueTypeFonts.TryGetValue(fontname.ToLower(CultureInfo.InvariantCulture), out fontname);
					if (fontname == null)
					{
						return new Font(Font.FontFamily.UNDEFINED, size, style, color);
					}
					baseFont = BaseFont.CreateFont(fontname, encoding, embedded, cached, null, null);
				}
			}
			catch (DocumentException ex)
			{
				throw ex;
			}
			catch (IOException)
			{
				return new Font(Font.FontFamily.UNDEFINED, size, style, color);
			}
			catch
			{
				return new Font(Font.FontFamily.UNDEFINED, size, style, color);
			}
			return new Font(baseFont, size, style, color);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="attributes">the attributes of a Font object</param>
		/// <returns>a Font object</returns>
		// Token: 0x06002B5A RID: 11098 RVA: 0x0010693C File Offset: 0x0010593C
		public virtual Font GetFont(Properties attributes)
		{
			string text = null;
			string text2 = this.defaultEncoding;
			bool flag = this.defaultEmbedding;
			float num = -1f;
			int num2 = 0;
			BaseColor baseColor = null;
			string text3 = attributes["style"];
			if (text3 != null && text3.Length > 0)
			{
				Properties properties = Markup.ParseAttributes(text3);
				if (properties.Count == 0)
				{
					attributes.Add("style", text3);
				}
				else
				{
					text = properties["font-family"];
					if (text != null)
					{
						while (text.IndexOf(',') != -1)
						{
							string text4 = text.Substring(0, text.IndexOf(','));
							if (this.IsRegistered(text4))
							{
								text = text4;
							}
							else
							{
								text = text.Substring(text.IndexOf(',') + 1);
							}
						}
					}
					if ((text3 = properties["font-size"]) != null)
					{
						num = Markup.ParseLength(text3);
					}
					if ((text3 = properties["font-weight"]) != null)
					{
						num2 |= Font.GetStyleValue(text3);
					}
					if ((text3 = properties["font-style"]) != null)
					{
						num2 |= Font.GetStyleValue(text3);
					}
					if ((text3 = properties["color"]) != null)
					{
						baseColor = Markup.DecodeColor(text3);
					}
					attributes.AddAll(properties);
				}
			}
			if ((text3 = attributes["encoding"]) != null)
			{
				text2 = text3;
			}
			if ("true".Equals(attributes["embedded"]))
			{
				flag = true;
			}
			if ((text3 = attributes["font"]) != null)
			{
				text = text3;
			}
			if ((text3 = attributes["size"]) != null)
			{
				num = float.Parse(text3, NumberFormatInfo.InvariantInfo);
			}
			if ((text3 = attributes["style"]) != null)
			{
				num2 |= Font.GetStyleValue(text3);
			}
			if ((text3 = attributes["fontstyle"]) != null)
			{
				num2 |= Font.GetStyleValue(text3);
			}
			string text5 = attributes["red"];
			string text6 = attributes["green"];
			string text7 = attributes["blue"];
			if (text5 != null || text6 != null || text7 != null)
			{
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				if (text5 != null)
				{
					num3 = int.Parse(text5);
				}
				if (text6 != null)
				{
					num4 = int.Parse(text6);
				}
				if (text7 != null)
				{
					num5 = int.Parse(text7);
				}
				baseColor = new BaseColor(num3, num4, num5);
			}
			else if ((text3 = attributes["color"]) != null)
			{
				baseColor = Markup.DecodeColor(text3);
			}
			if (text == null)
			{
				return this.GetFont(null, text2, flag, num, num2, baseColor);
			}
			return this.GetFont(text, text2, flag, num, num2, baseColor);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="encoding">the encoding of the font</param>
		/// <param name="embedded">true if the font is to be embedded in the PDF</param>
		/// <param name="size">the size of this font</param>
		/// <param name="style">the style of this font</param>
		/// <returns>a Font object</returns>
		// Token: 0x06002B5B RID: 11099 RVA: 0x00106BAC File Offset: 0x00105BAC
		public Font GetFont(string fontname, string encoding, bool embedded, float size, int style)
		{
			return this.GetFont(fontname, encoding, embedded, size, style, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="encoding">the encoding of the font</param>
		/// <param name="embedded">true if the font is to be embedded in the PDF</param>
		/// <param name="size">the size of this font</param>
		/// <returns></returns>
		// Token: 0x06002B5C RID: 11100 RVA: 0x00106BBC File Offset: 0x00105BBC
		public virtual Font GetFont(string fontname, string encoding, bool embedded, float size)
		{
			return this.GetFont(fontname, encoding, embedded, size, -1, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="encoding">the encoding of the font</param>
		/// <param name="embedded">true if the font is to be embedded in the PDF</param>
		/// <returns>a Font object</returns>
		// Token: 0x06002B5D RID: 11101 RVA: 0x00106BCB File Offset: 0x00105BCB
		public virtual Font GetFont(string fontname, string encoding, bool embedded)
		{
			return this.GetFont(fontname, encoding, embedded, -1f, -1, null);
		}

		// Token: 0x06002B5E RID: 11102 RVA: 0x00106BDD File Offset: 0x00105BDD
		public virtual Font GetFont(string fontname, string encoding, float size, int style, BaseColor color)
		{
			return this.GetFont(fontname, encoding, this.defaultEmbedding, size, style, color);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="encoding">the encoding of the font</param>
		/// <param name="size">the size of this font</param>
		/// <param name="style">the style of this font</param>
		/// <returns>a Font object</returns>
		// Token: 0x06002B5F RID: 11103 RVA: 0x00106BF2 File Offset: 0x00105BF2
		public virtual Font GetFont(string fontname, string encoding, float size, int style)
		{
			return this.GetFont(fontname, encoding, this.defaultEmbedding, size, style, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="encoding">the encoding of the font</param>
		/// <param name="size">the size of this font</param>
		/// <returns>a Font object</returns>
		// Token: 0x06002B60 RID: 11104 RVA: 0x00106C06 File Offset: 0x00105C06
		public virtual Font GetFont(string fontname, string encoding, float size)
		{
			return this.GetFont(fontname, encoding, this.defaultEmbedding, size, -1, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="encoding">the encoding of the font</param>
		/// <returns>a Font object</returns>
		// Token: 0x06002B61 RID: 11105 RVA: 0x00106C19 File Offset: 0x00105C19
		public virtual Font GetFont(string fontname, string encoding)
		{
			return this.GetFont(fontname, encoding, this.defaultEmbedding, -1f, -1, null);
		}

		// Token: 0x06002B62 RID: 11106 RVA: 0x00106C30 File Offset: 0x00105C30
		public virtual Font GetFont(string fontname, float size, int style, BaseColor color)
		{
			return this.GetFont(fontname, this.defaultEncoding, this.defaultEmbedding, size, style, color);
		}

		// Token: 0x06002B63 RID: 11107 RVA: 0x00106C49 File Offset: 0x00105C49
		public virtual Font GetFont(string fontname, float size, BaseColor color)
		{
			return this.GetFont(fontname, this.defaultEncoding, this.defaultEmbedding, size, -1, color);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="size">the size of this font</param>
		/// <param name="style">the style of this font</param>
		/// <returns>a Font object</returns>
		// Token: 0x06002B64 RID: 11108 RVA: 0x00106C61 File Offset: 0x00105C61
		public virtual Font GetFont(string fontname, float size, int style)
		{
			return this.GetFont(fontname, this.defaultEncoding, this.defaultEmbedding, size, style, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="size">the size of this font</param>
		/// <returns>a Font object</returns>
		// Token: 0x06002B65 RID: 11109 RVA: 0x00106C79 File Offset: 0x00105C79
		public virtual Font GetFont(string fontname, float size)
		{
			return this.GetFont(fontname, this.defaultEncoding, this.defaultEmbedding, size, -1, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <returns>a Font object</returns>
		// Token: 0x06002B66 RID: 11110 RVA: 0x00106C91 File Offset: 0x00105C91
		public virtual Font GetFont(string fontname)
		{
			return this.GetFont(fontname, this.defaultEncoding, this.defaultEmbedding, -1f, -1, null);
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x00106CB0 File Offset: 0x00105CB0
		public virtual void Register(Properties attributes)
		{
			string text = attributes.Remove("path");
			string text2 = attributes.Remove("alias");
			this.Register(text, text2);
		}

		/// Register a font by giving explicitly the font family and name.
		/// @param familyName the font family
		/// @param fullName the font name
		/// @param path the font path
		// Token: 0x06002B68 RID: 11112 RVA: 0x00106CE0 File Offset: 0x00105CE0
		public void RegisterFamily(string familyName, string fullName, string path)
		{
			if (path != null)
			{
				this.trueTypeFonts[fullName] = path;
			}
			List<string> list;
			this.fontFamilies.TryGetValue(familyName, out list);
			if (list == null)
			{
				list = new List<string>();
				list.Add(fullName);
				this.fontFamilies[familyName] = list;
				return;
			}
			int length = fullName.Length;
			bool flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Length >= length)
				{
					list.Insert(i, fullName);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(fullName);
			}
		}

		/// <summary>
		/// Register a ttf- or a ttc-file.
		/// </summary>
		/// <param name="path">the path to a ttf- or ttc-file</param>
		// Token: 0x06002B69 RID: 11113 RVA: 0x00106D69 File Offset: 0x00105D69
		public virtual void Register(string path)
		{
			this.Register(path, null);
		}

		/// <summary>
		/// Register a ttf- or a ttc-file and use an alias for the font contained in the ttf-file.
		/// </summary>
		/// <param name="path">the path to a ttf- or ttc-file</param>
		/// <param name="alias">the alias you want to use for the font</param>
		// Token: 0x06002B6A RID: 11114 RVA: 0x00106D74 File Offset: 0x00105D74
		public virtual void Register(string path, string alias)
		{
			try
			{
				if (path.ToLower(CultureInfo.InvariantCulture).EndsWith(".ttf") || path.ToLower(CultureInfo.InvariantCulture).EndsWith(".otf") || path.ToLower(CultureInfo.InvariantCulture).IndexOf(".ttc,") > 0)
				{
					object[] allFontNames = BaseFont.GetAllFontNames(path, "Cp1252", null);
					this.trueTypeFonts[((string)allFontNames[0]).ToLower(CultureInfo.InvariantCulture)] = path;
					if (alias != null)
					{
						this.trueTypeFonts[alias.ToLower(CultureInfo.InvariantCulture)] = path;
					}
					string[][] array = (string[][])allFontNames[2];
					for (int i = 0; i < array.Length; i++)
					{
						this.trueTypeFonts[array[i][3].ToLower(CultureInfo.InvariantCulture)] = path;
					}
					string text = null;
					array = (string[][])allFontNames[1];
					for (int j = 0; j < FontFactoryImp.TTFamilyOrder.Length; j += 3)
					{
						foreach (string[] array3 in array)
						{
							if (FontFactoryImp.TTFamilyOrder[j].Equals(array3[0]) && FontFactoryImp.TTFamilyOrder[j + 1].Equals(array3[1]) && FontFactoryImp.TTFamilyOrder[j + 2].Equals(array3[2]))
							{
								text = array3[3].ToLower(CultureInfo.InvariantCulture);
								j = FontFactoryImp.TTFamilyOrder.Length;
								break;
							}
						}
					}
					if (text != null)
					{
						string text2 = "";
						array = (string[][])allFontNames[2];
						foreach (string[] array5 in array)
						{
							for (int m = 0; m < FontFactoryImp.TTFamilyOrder.Length; m += 3)
							{
								if (FontFactoryImp.TTFamilyOrder[m].Equals(array5[0]) && FontFactoryImp.TTFamilyOrder[m + 1].Equals(array5[1]) && FontFactoryImp.TTFamilyOrder[m + 2].Equals(array5[2]))
								{
									string text3 = array5[3];
									if (!text3.Equals(text2))
									{
										text2 = text3;
										this.RegisterFamily(text, text3, null);
										break;
									}
								}
							}
						}
					}
				}
				else if (path.ToLower(CultureInfo.InvariantCulture).EndsWith(".ttc"))
				{
					string[] array6 = BaseFont.EnumerateTTCNames(path);
					for (int n = 0; n < array6.Length; n++)
					{
						this.Register(path + "," + n);
					}
				}
				else if (path.ToLower(CultureInfo.InvariantCulture).EndsWith(".afm") || path.ToLower(CultureInfo.InvariantCulture).EndsWith(".pfm"))
				{
					BaseFont baseFont = BaseFont.CreateFont(path, "Cp1252", false);
					string text4 = baseFont.FullFontName[0][3].ToLower(CultureInfo.InvariantCulture);
					string text5 = baseFont.FamilyFontName[0][3].ToLower(CultureInfo.InvariantCulture);
					string text6 = baseFont.PostscriptFontName.ToLower(CultureInfo.InvariantCulture);
					this.RegisterFamily(text5, text4, null);
					this.trueTypeFonts[text6] = path;
					this.trueTypeFonts[text4] = path;
				}
			}
			catch (DocumentException ex)
			{
				throw ex;
			}
			catch (IOException ex2)
			{
				throw ex2;
			}
		}

		/// Register all the fonts in a directory.
		/// @param dir the directory
		/// @return the number of fonts registered
		// Token: 0x06002B6B RID: 11115 RVA: 0x001070C0 File Offset: 0x001060C0
		public virtual int RegisterDirectory(string dir)
		{
			return this.RegisterDirectory(dir, false);
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x001070CC File Offset: 0x001060CC
		public int RegisterDirectory(string dir, bool scanSubdirectories)
		{
			int num = 0;
			try
			{
				if (!Directory.Exists(dir))
				{
					return 0;
				}
				string[] files = Directory.GetFiles(dir);
				if (files == null)
				{
					return 0;
				}
				for (int i = 0; i < files.Length; i++)
				{
					try
					{
						if (Directory.Exists(files[i]))
						{
							if (scanSubdirectories)
							{
								num += this.RegisterDirectory(Path.GetFullPath(files[i]), true);
							}
						}
						else
						{
							string fullPath = Path.GetFullPath(files[i]);
							string text = ((fullPath.Length < 4) ? null : fullPath.Substring(fullPath.Length - 4).ToLower(CultureInfo.InvariantCulture));
							if (".afm".Equals(text) || ".pfm".Equals(text))
							{
								string text2 = fullPath.Substring(0, fullPath.Length - 4) + ".pfb";
								if (File.Exists(text2))
								{
									this.Register(fullPath, null);
									num++;
								}
							}
							else if (".ttf".Equals(text) || ".otf".Equals(text) || ".ttc".Equals(text))
							{
								this.Register(fullPath, null);
								num++;
							}
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			return num;
		}

		/// Register fonts in some probable directories. It usually works in Windows,
		/// Linux and Solaris.
		/// @return the number of fonts registered
		// Token: 0x06002B6D RID: 11117 RVA: 0x00107230 File Offset: 0x00106230
		public virtual int RegisterDirectories()
		{
			string text = Path.Combine(Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.System)), "Fonts");
			return this.RegisterDirectory(text);
		}

		/// <summary>
		/// Gets a set of registered fontnames.
		/// </summary>
		/// <value>a set of registered fontnames</value>
		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06002B6E RID: 11118 RVA: 0x0010725B File Offset: 0x0010625B
		public virtual ICollection<string> RegisteredFonts
		{
			get
			{
				return this.trueTypeFonts.Keys;
			}
		}

		/// <summary>
		/// Gets a set of registered font families.
		/// </summary>
		/// <value>a set of registered font families</value>
		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06002B6F RID: 11119 RVA: 0x00107268 File Offset: 0x00106268
		public virtual ICollection<string> RegisteredFamilies
		{
			get
			{
				return this.fontFamilies.Keys;
			}
		}

		/// <summary>
		/// Checks if a certain font is registered.
		/// </summary>
		/// <param name="fontname">the name of the font that has to be checked</param>
		/// <returns>true if the font is found</returns>
		// Token: 0x06002B70 RID: 11120 RVA: 0x00107275 File Offset: 0x00106275
		public virtual bool IsRegistered(string fontname)
		{
			return this.trueTypeFonts.ContainsKey(fontname.ToLower(CultureInfo.InvariantCulture));
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06002B71 RID: 11121 RVA: 0x0010728D File Offset: 0x0010628D
		// (set) Token: 0x06002B72 RID: 11122 RVA: 0x00107295 File Offset: 0x00106295
		public virtual string DefaultEncoding
		{
			get
			{
				return this.defaultEncoding;
			}
			set
			{
				this.defaultEncoding = value;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06002B73 RID: 11123 RVA: 0x0010729E File Offset: 0x0010629E
		// (set) Token: 0x06002B74 RID: 11124 RVA: 0x001072A6 File Offset: 0x001062A6
		public virtual bool DefaultEmbedding
		{
			get
			{
				return this.defaultEmbedding;
			}
			set
			{
				this.defaultEmbedding = value;
			}
		}

		/// <summary> This is a map of postscriptfontnames of True Type fonts and the path of their ttf- or ttc-file. </summary>
		// Token: 0x04001E23 RID: 7715
		private Dictionary<string, string> trueTypeFonts = new Dictionary<string, string>();

		// Token: 0x04001E24 RID: 7716
		private static string[] TTFamilyOrder = new string[]
		{
			"3", "1", "1033", "3", "0", "1033", "1", "0", "0", "0",
			"3", "0"
		};

		/// <summary> This is a map of fontfamilies. </summary>
		// Token: 0x04001E25 RID: 7717
		private Dictionary<string, List<string>> fontFamilies = new Dictionary<string, List<string>>();

		/// <summary> This is the default encoding to use. </summary>
		// Token: 0x04001E26 RID: 7718
		private string defaultEncoding = "Cp1252";

		/// <summary> This is the default value of the <VAR>embedded</VAR> variable. </summary>
		// Token: 0x04001E27 RID: 7719
		private bool defaultEmbedding;
	}
}
