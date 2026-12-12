using System;
using System.Collections.Generic;
using System.util;
using iTextSharp.text.error_messages;

namespace iTextSharp.text
{
	/// <summary>
	/// If you are using True Type fonts, you can declare the paths of the different ttf- and ttc-files
	/// to this static class first and then create fonts in your code using one of the static getFont-method
	/// without having to enter a path as parameter.
	/// </summary>
	// Token: 0x020005FA RID: 1530
	public sealed class FontFactory
	{
		/// <summary> Creates new FontFactory </summary>
		// Token: 0x0600341F RID: 13343 RVA: 0x0014463B File Offset: 0x0014363B
		private FontFactory()
		{
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x00144643 File Offset: 0x00143643
		public static Font GetFont(string fontname, string encoding, bool embedded, float size, int style, BaseColor color)
		{
			return FontFactory.fontImp.GetFont(fontname, encoding, embedded, size, style, color);
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x00144657 File Offset: 0x00143657
		public static Font GetFont(string fontname, string encoding, bool embedded, float size, int style, BaseColor color, bool cached)
		{
			return FontFactory.fontImp.GetFont(fontname, encoding, embedded, size, style, color, cached);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="attributes">the attributes of a Font object</param>
		/// <returns>a Font object</returns>
		// Token: 0x06003422 RID: 13346 RVA: 0x0014466D File Offset: 0x0014366D
		public static Font GetFont(Properties attributes)
		{
			FontFactory.fontImp.DefaultEmbedding = FontFactory.defaultEmbedding;
			FontFactory.fontImp.DefaultEncoding = FontFactory.defaultEncoding;
			return FontFactory.fontImp.GetFont(attributes);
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
		// Token: 0x06003423 RID: 13347 RVA: 0x00144698 File Offset: 0x00143698
		public static Font GetFont(string fontname, string encoding, bool embedded, float size, int style)
		{
			return FontFactory.GetFont(fontname, encoding, embedded, size, style, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="encoding">the encoding of the font</param>
		/// <param name="embedded">true if the font is to be embedded in the PDF</param>
		/// <param name="size">the size of this font</param>
		/// <returns></returns>
		// Token: 0x06003424 RID: 13348 RVA: 0x001446A6 File Offset: 0x001436A6
		public static Font GetFont(string fontname, string encoding, bool embedded, float size)
		{
			return FontFactory.GetFont(fontname, encoding, embedded, size, -1, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="encoding">the encoding of the font</param>
		/// <param name="embedded">true if the font is to be embedded in the PDF</param>
		/// <returns>a Font object</returns>
		// Token: 0x06003425 RID: 13349 RVA: 0x001446B3 File Offset: 0x001436B3
		public static Font GetFont(string fontname, string encoding, bool embedded)
		{
			return FontFactory.GetFont(fontname, encoding, embedded, -1f, -1, null);
		}

		// Token: 0x06003426 RID: 13350 RVA: 0x001446C4 File Offset: 0x001436C4
		public static Font GetFont(string fontname, string encoding, float size, int style, BaseColor color)
		{
			return FontFactory.GetFont(fontname, encoding, FontFactory.defaultEmbedding, size, style, color);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="encoding">the encoding of the font</param>
		/// <param name="size">the size of this font</param>
		/// <param name="style">the style of this font</param>
		/// <returns>a Font object</returns>
		// Token: 0x06003427 RID: 13351 RVA: 0x001446D6 File Offset: 0x001436D6
		public static Font GetFont(string fontname, string encoding, float size, int style)
		{
			return FontFactory.GetFont(fontname, encoding, FontFactory.defaultEmbedding, size, style, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="encoding">the encoding of the font</param>
		/// <param name="size">the size of this font</param>
		/// <returns>a Font object</returns>
		// Token: 0x06003428 RID: 13352 RVA: 0x001446E7 File Offset: 0x001436E7
		public static Font GetFont(string fontname, string encoding, float size)
		{
			return FontFactory.GetFont(fontname, encoding, FontFactory.defaultEmbedding, size, -1, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="encoding">the encoding of the font</param>
		/// <returns>a Font object</returns>
		// Token: 0x06003429 RID: 13353 RVA: 0x001446F8 File Offset: 0x001436F8
		public static Font GetFont(string fontname, string encoding)
		{
			return FontFactory.GetFont(fontname, encoding, FontFactory.defaultEmbedding, -1f, -1, null);
		}

		// Token: 0x0600342A RID: 13354 RVA: 0x0014470D File Offset: 0x0014370D
		public static Font GetFont(string fontname, float size, int style, BaseColor color)
		{
			return FontFactory.GetFont(fontname, FontFactory.defaultEncoding, FontFactory.defaultEmbedding, size, style, color);
		}

		// Token: 0x0600342B RID: 13355 RVA: 0x00144722 File Offset: 0x00143722
		public static Font GetFont(string fontname, float size, BaseColor color)
		{
			return FontFactory.GetFont(fontname, FontFactory.defaultEncoding, FontFactory.defaultEmbedding, size, -1, color);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="size">the size of this font</param>
		/// <param name="style">the style of this font</param>
		/// <returns>a Font object</returns>
		// Token: 0x0600342C RID: 13356 RVA: 0x00144737 File Offset: 0x00143737
		public static Font GetFont(string fontname, float size, int style)
		{
			return FontFactory.GetFont(fontname, FontFactory.defaultEncoding, FontFactory.defaultEmbedding, size, style, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <param name="size">the size of this font</param>
		/// <returns>a Font object</returns>
		// Token: 0x0600342D RID: 13357 RVA: 0x0014474C File Offset: 0x0014374C
		public static Font GetFont(string fontname, float size)
		{
			return FontFactory.GetFont(fontname, FontFactory.defaultEncoding, FontFactory.defaultEmbedding, size, -1, null);
		}

		/// <summary>
		/// Constructs a Font-object.
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <returns>a Font object</returns>
		// Token: 0x0600342E RID: 13358 RVA: 0x00144761 File Offset: 0x00143761
		public static Font GetFont(string fontname)
		{
			return FontFactory.GetFont(fontname, FontFactory.defaultEncoding, FontFactory.defaultEmbedding, -1f, -1, null);
		}

		/// Register a font by giving explicitly the font family and name.
		/// @param familyName the font family
		/// @param fullName the font name
		/// @param path the font path
		// Token: 0x0600342F RID: 13359 RVA: 0x0014477A File Offset: 0x0014377A
		public void RegisterFamily(string familyName, string fullName, string path)
		{
			FontFactory.fontImp.RegisterFamily(familyName, fullName, path);
		}

		// Token: 0x06003430 RID: 13360 RVA: 0x0014478C File Offset: 0x0014378C
		public static void Register(Properties attributes)
		{
			string text = attributes.Remove("path");
			string text2 = attributes.Remove("alias");
			FontFactory.fontImp.Register(text, text2);
		}

		/// <summary>
		/// Register a ttf- or a ttc-file.
		/// </summary>
		/// <param name="path">the path to a ttf- or ttc-file</param>
		// Token: 0x06003431 RID: 13361 RVA: 0x001447BF File Offset: 0x001437BF
		public static void Register(string path)
		{
			FontFactory.Register(path, null);
		}

		/// <summary>
		/// Register a ttf- or a ttc-file and use an alias for the font contained in the ttf-file.
		/// </summary>
		/// <param name="path">the path to a ttf- or ttc-file</param>
		/// <param name="alias">the alias you want to use for the font</param>
		// Token: 0x06003432 RID: 13362 RVA: 0x001447C8 File Offset: 0x001437C8
		public static void Register(string path, string alias)
		{
			FontFactory.fontImp.Register(path, alias);
		}

		/// Register all the fonts in a directory.
		/// @param dir the directory
		/// @return the number of fonts registered
		// Token: 0x06003433 RID: 13363 RVA: 0x001447D6 File Offset: 0x001437D6
		public static int RegisterDirectory(string dir)
		{
			return FontFactory.fontImp.RegisterDirectory(dir);
		}

		// Token: 0x06003434 RID: 13364 RVA: 0x001447E3 File Offset: 0x001437E3
		public static int RegisterDirectory(string dir, bool scanSubdirectories)
		{
			return FontFactory.fontImp.RegisterDirectory(dir, scanSubdirectories);
		}

		/// Register fonts in some probable directories. It usually works in Windows,
		/// Linux and Solaris.
		/// @return the number of fonts registered
		// Token: 0x06003435 RID: 13365 RVA: 0x001447F1 File Offset: 0x001437F1
		public static int RegisterDirectories()
		{
			return FontFactory.fontImp.RegisterDirectories();
		}

		/// <summary>
		/// Gets a set of registered fontnames.
		/// </summary>
		/// <value>a set of registered fontnames</value>
		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06003436 RID: 13366 RVA: 0x001447FD File Offset: 0x001437FD
		public static ICollection<string> RegisteredFonts
		{
			get
			{
				return FontFactory.fontImp.RegisteredFonts;
			}
		}

		/// <summary>
		/// Gets a set of registered font families.
		/// </summary>
		/// <value>a set of registered font families</value>
		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06003437 RID: 13367 RVA: 0x00144809 File Offset: 0x00143809
		public static ICollection<string> RegisteredFamilies
		{
			get
			{
				return FontFactory.fontImp.RegisteredFamilies;
			}
		}

		/// <summary>
		/// Checks whether the given font is contained within the object
		/// </summary>
		/// <param name="fontname">the name of the font</param>
		/// <returns>true if font is contained within the object</returns>
		// Token: 0x06003438 RID: 13368 RVA: 0x00144815 File Offset: 0x00143815
		public static bool Contains(string fontname)
		{
			return FontFactory.fontImp.IsRegistered(fontname);
		}

		/// <summary>
		/// Checks if a certain font is registered.
		/// </summary>
		/// <param name="fontname">the name of the font that has to be checked</param>
		/// <returns>true if the font is found</returns>
		// Token: 0x06003439 RID: 13369 RVA: 0x00144822 File Offset: 0x00143822
		public static bool IsRegistered(string fontname)
		{
			return FontFactory.fontImp.IsRegistered(fontname);
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x0600343A RID: 13370 RVA: 0x0014482F File Offset: 0x0014382F
		public static string DefaultEncoding
		{
			get
			{
				return FontFactory.defaultEncoding;
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x0600343B RID: 13371 RVA: 0x00144836 File Offset: 0x00143836
		public static bool DefaultEmbedding
		{
			get
			{
				return FontFactory.defaultEmbedding;
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x0600343C RID: 13372 RVA: 0x0014483D File Offset: 0x0014383D
		// (set) Token: 0x0600343D RID: 13373 RVA: 0x00144844 File Offset: 0x00143844
		public static FontFactoryImp FontImp
		{
			get
			{
				return FontFactory.fontImp;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(MessageLocalization.GetComposedMessage("fontfactoryimp.cannot.be.null"));
				}
				FontFactory.fontImp = value;
			}
		}

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x0400231D RID: 8989
		public const string COURIER = "Courier";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x0400231E RID: 8990
		public const string COURIER_BOLD = "Courier-Bold";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x0400231F RID: 8991
		public const string COURIER_OBLIQUE = "Courier-Oblique";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x04002320 RID: 8992
		public const string COURIER_BOLDOBLIQUE = "Courier-BoldOblique";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x04002321 RID: 8993
		public const string HELVETICA = "Helvetica";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x04002322 RID: 8994
		public const string HELVETICA_BOLD = "Helvetica-Bold";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x04002323 RID: 8995
		public const string HELVETICA_OBLIQUE = "Helvetica-Oblique";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x04002324 RID: 8996
		public const string HELVETICA_BOLDOBLIQUE = "Helvetica-BoldOblique";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x04002325 RID: 8997
		public const string SYMBOL = "Symbol";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x04002326 RID: 8998
		public const string TIMES = "Times";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x04002327 RID: 8999
		public const string TIMES_ROMAN = "Times-Roman";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x04002328 RID: 9000
		public const string TIMES_BOLD = "Times-Bold";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x04002329 RID: 9001
		public const string TIMES_ITALIC = "Times-Italic";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x0400232A RID: 9002
		public const string TIMES_BOLDITALIC = "Times-BoldItalic";

		/// <summary> This is a possible value of a base 14 type 1 font </summary>
		// Token: 0x0400232B RID: 9003
		public const string ZAPFDINGBATS = "ZapfDingbats";

		// Token: 0x0400232C RID: 9004
		private static FontFactoryImp fontImp = new FontFactoryImp();

		/// <summary> This is the default encoding to use. </summary>
		// Token: 0x0400232D RID: 9005
		private static string defaultEncoding = "Cp1252";

		/// <summary> This is the default value of the <VAR>embedded</VAR> variable. </summary>
		// Token: 0x0400232E RID: 9006
		private static bool defaultEmbedding = false;
	}
}
