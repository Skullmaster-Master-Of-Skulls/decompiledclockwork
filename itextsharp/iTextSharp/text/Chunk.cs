using System;
using System.Collections.Generic;
using System.Text;
using iTextSharp.text.error_messages;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;

namespace iTextSharp.text
{
	/// <summary>
	/// This is the smallest significant part of text that can be added to a document.
	/// </summary>
	/// <remarks>
	/// Most elements can be divided in one or more Chunks.
	/// A chunk is a string with a certain Font.
	/// all other layoutparameters should be defined in the object to which
	/// this chunk of text is added.
	/// </remarks>
	/// <example>
	/// <code>
	/// <strong>Chunk chunk = new Chunk("Hello world", FontFactory.GetFont(FontFactory.COURIER, 20, Font.ITALIC, new Color(255, 0, 0)));</strong>
	/// document.Add(chunk);
	/// </code>
	/// </example>
	// Token: 0x020000F4 RID: 244
	public class Chunk : IElement
	{
		// Token: 0x06000979 RID: 2425 RVA: 0x00031FF3 File Offset: 0x00030FF3
		static Chunk()
		{
			Chunk.NEXTPAGE.SetNewPage();
		}

		/// <summary>
		/// Empty constructor.
		/// </summary>
		/// <overloads>
		/// Has six overloads.
		/// </overloads>
		// Token: 0x0600097A RID: 2426 RVA: 0x0003201E File Offset: 0x0003101E
		public Chunk()
		{
			this.content = new StringBuilder();
			this.font = new Font();
		}

		/// A <CODE>Chunk</CODE> copy constructor.
		/// @param ck the <CODE>Chunk</CODE> to be copied
		// Token: 0x0600097B RID: 2427 RVA: 0x0003203C File Offset: 0x0003103C
		public Chunk(Chunk ck)
		{
			if (ck.content != null)
			{
				this.content = new StringBuilder(ck.content.ToString());
			}
			if (ck.font != null)
			{
				this.font = new Font(ck.font);
			}
			if (ck.attributes != null)
			{
				this.attributes = new Dictionary<string, object>(ck.attributes);
			}
		}

		/// <summary>
		/// Constructs a chunk of text with a certain content and a certain Font.
		/// </summary>
		/// <param name="content">the content</param>
		/// <param name="font">the font</param>
		// Token: 0x0600097C RID: 2428 RVA: 0x0003209F File Offset: 0x0003109F
		public Chunk(string content, Font font)
		{
			this.content = new StringBuilder(content);
			this.font = font;
		}

		/// <summary>
		/// Constructs a chunk of text with a certain content, without specifying a Font.
		/// </summary>
		/// <param name="content">the content</param>
		// Token: 0x0600097D RID: 2429 RVA: 0x000320BA File Offset: 0x000310BA
		public Chunk(string content)
			: this(content, new Font())
		{
		}

		/// Constructs a chunk of text with a char and a certain <CODE>Font</CODE>.
		///
		/// @param    c        the content
		/// @param    font        the font
		// Token: 0x0600097E RID: 2430 RVA: 0x000320C8 File Offset: 0x000310C8
		public Chunk(char c, Font font)
		{
			this.content = new StringBuilder();
			this.content.Append(c);
			this.font = font;
		}

		/// Constructs a chunk of text with a char, without specifying a <CODE>Font</CODE>.
		///
		/// @param    c        the content
		// Token: 0x0600097F RID: 2431 RVA: 0x000320EF File Offset: 0x000310EF
		public Chunk(char c)
			: this(c, new Font())
		{
		}

		/// <summary>
		/// Constructs a chunk containing an Image.
		/// </summary>
		/// <param name="image">the image</param>
		/// <param name="offsetX">the image offset in the x direction</param>
		/// <param name="offsetY">the image offset in the y direction</param>
		// Token: 0x06000980 RID: 2432 RVA: 0x00032100 File Offset: 0x00031100
		public Chunk(Image image, float offsetX, float offsetY)
			: this("￼", new Font())
		{
			Image instance = Image.GetInstance(image);
			instance.SetAbsolutePosition(float.NaN, float.NaN);
			this.SetAttribute("IMAGE", new object[] { instance, offsetX, offsetY, false });
		}

		/// Creates a separator Chunk.
		/// Note that separator chunks can't be used in combination with tab chunks!
		/// @param   separator   the drawInterface to use to draw the separator.
		/// @since   2.1.2
		// Token: 0x06000981 RID: 2433 RVA: 0x00032167 File Offset: 0x00031167
		public Chunk(IDrawInterface separator)
			: this(separator, false)
		{
		}

		/// Creates a separator Chunk.
		/// Note that separator chunks can't be used in combination with tab chunks!
		/// @param   separator   the drawInterface to use to draw the separator.
		/// @param   vertical    true if this is a vertical separator
		/// @since   2.1.2
		// Token: 0x06000982 RID: 2434 RVA: 0x00032174 File Offset: 0x00031174
		public Chunk(IDrawInterface separator, bool vertical)
			: this("￼", new Font())
		{
			this.SetAttribute("SEPARATOR", new object[] { separator, vertical });
		}

		/// Creates a tab Chunk.
		/// Note that separator chunks can't be used in combination with tab chunks!
		/// @param   separator   the drawInterface to use to draw the tab.
		/// @param   tabPosition an X coordinate that will be used as start position for the next Chunk.
		/// @since   2.1.2
		// Token: 0x06000983 RID: 2435 RVA: 0x000321B2 File Offset: 0x000311B2
		public Chunk(IDrawInterface separator, float tabPosition)
			: this(separator, tabPosition, false)
		{
		}

		/// Creates a tab Chunk.
		/// Note that separator chunks can't be used in combination with tab chunks!
		/// @param   separator   the drawInterface to use to draw the tab.
		/// @param   tabPosition an X coordinate that will be used as start position for the next Chunk.
		/// @param   newline     if true, a newline will be added if the tabPosition has already been reached.
		/// @since   2.1.2
		// Token: 0x06000984 RID: 2436 RVA: 0x000321C0 File Offset: 0x000311C0
		public Chunk(IDrawInterface separator, float tabPosition, bool newline)
			: this("￼", new Font())
		{
			if (tabPosition < 0f)
			{
				throw new ArgumentException(MessageLocalization.GetComposedMessage("a.tab.position.may.not.be.lower.than.0.yours.is.1", tabPosition));
			}
			this.SetAttribute("TAB", new object[] { separator, tabPosition, newline, 0 });
		}

		/// <summary>
		/// Constructs a chunk containing an Image.
		/// </summary>
		/// <param name="image">the image</param>
		/// <param name="offsetX">the image offset in the x direction</param>
		/// <param name="offsetY">the image offset in the y direction</param>
		/// <param name="changeLeading">true if the leading has to be adapted to the image</param>
		// Token: 0x06000985 RID: 2437 RVA: 0x00032230 File Offset: 0x00031230
		public Chunk(Image image, float offsetX, float offsetY, bool changeLeading)
			: this("￼", new Font())
		{
			this.SetAttribute("IMAGE", new object[] { image, offsetX, offsetY, changeLeading });
		}

		/// <summary>
		/// Processes the element by adding it (or the different parts) to an
		/// IElementListener.
		/// </summary>
		/// <param name="listener">an IElementListener</param>
		/// <returns>true if the element was processed successfully</returns>
		// Token: 0x06000986 RID: 2438 RVA: 0x00032284 File Offset: 0x00031284
		public bool Process(IElementListener listener)
		{
			bool flag;
			try
			{
				flag = listener.Add(this);
			}
			catch (DocumentException)
			{
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Gets the type of the text element.
		/// </summary>
		/// <value>a type</value>
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x000322B4 File Offset: 0x000312B4
		public int Type
		{
			get
			{
				return 10;
			}
		}

		/// <summary>
		/// Gets all the chunks in this element.
		/// </summary>
		/// <value>an ArrayList</value>
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x000322B8 File Offset: 0x000312B8
		public List<Chunk> Chunks
		{
			get
			{
				return new List<Chunk> { this };
			}
		}

		/// <summary>
		/// appends some text to this Chunk.
		/// </summary>
		/// <param name="str">a string</param>
		/// <returns>a StringBuilder</returns>
		// Token: 0x06000989 RID: 2441 RVA: 0x000322D3 File Offset: 0x000312D3
		public StringBuilder Append(string str)
		{
			return this.content.Append(str);
		}

		/// <summary>
		/// Get/set the font of this Chunk.
		/// </summary>
		/// <value>a Font</value>
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x000322E1 File Offset: 0x000312E1
		// (set) Token: 0x0600098B RID: 2443 RVA: 0x000322E9 File Offset: 0x000312E9
		public virtual Font Font
		{
			get
			{
				return this.font;
			}
			set
			{
				this.font = value;
			}
		}

		/// <summary>
		/// Returns the content of this Chunk.
		/// </summary>
		/// <value>a string</value>
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x000322F2 File Offset: 0x000312F2
		public virtual string Content
		{
			get
			{
				return this.content.ToString();
			}
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x000322FF File Offset: 0x000312FF
		public override string ToString()
		{
			return this.content.ToString();
		}

		/// <summary>
		/// Checks is this Chunk is empty.
		/// </summary>
		/// <returns>false if the Chunk contains other characters than space.</returns>
		// Token: 0x0600098E RID: 2446 RVA: 0x0003230C File Offset: 0x0003130C
		public virtual bool IsEmpty()
		{
			return this.content.ToString().Trim().Length == 0 && this.content.ToString().IndexOf("\n") == -1 && this.attributes == null;
		}

		/// Gets the width of the Chunk in points.
		/// @return a width in points
		// Token: 0x0600098F RID: 2447 RVA: 0x00032348 File Offset: 0x00031348
		public float GetWidthPoint()
		{
			if (this.GetImage() != null)
			{
				return this.GetImage().ScaledWidth;
			}
			return this.font.GetCalculatedBaseFont(true).GetWidthPoint(this.Content, this.font.CalculatedSize) * this.HorizontalScaling;
		}

		/// <summary>
		/// Checks the attributes of this Chunk.
		/// </summary>
		/// <returns>false if there aren't any.</returns>
		// Token: 0x06000990 RID: 2448 RVA: 0x00032387 File Offset: 0x00031387
		public bool HasAttributes()
		{
			return this.attributes != null;
		}

		/// <summary>
		/// Gets the attributes for this Chunk.
		/// </summary>
		/// <remarks>
		/// It may be null.
		/// </remarks>
		/// <value>a Hashtable</value>
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x00032395 File Offset: 0x00031395
		// (set) Token: 0x06000992 RID: 2450 RVA: 0x0003239D File Offset: 0x0003139D
		public Dictionary<string, object> Attributes
		{
			get
			{
				return this.attributes;
			}
			set
			{
				this.attributes = value;
			}
		}

		/// <summary>
		/// Sets an arbitrary attribute.
		/// </summary>
		/// <param name="name">the key for the attribute</param>
		/// <param name="obj">the value of the attribute</param>
		/// <returns>this Chunk</returns>
		// Token: 0x06000993 RID: 2451 RVA: 0x000323A6 File Offset: 0x000313A6
		private Chunk SetAttribute(string name, object obj)
		{
			if (this.attributes == null)
			{
				this.attributes = new Dictionary<string, object>();
			}
			this.attributes[name] = obj;
			return this;
		}

		/// Sets the text horizontal scaling. A value of 1 is normal and a value of 0.5f
		/// shrinks the text to half it's width.
		/// @param scale the horizontal scaling factor
		/// @return this <CODE>Chunk</CODE>
		// Token: 0x06000994 RID: 2452 RVA: 0x000323C9 File Offset: 0x000313C9
		public Chunk SetHorizontalScaling(float scale)
		{
			return this.SetAttribute("HSCALE", scale);
		}

		/// Gets the horizontal scaling.
		/// @return a percentage in float
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x000323DC File Offset: 0x000313DC
		public float HorizontalScaling
		{
			get
			{
				if (this.attributes != null && this.attributes.ContainsKey("HSCALE"))
				{
					return (float)this.attributes["HSCALE"];
				}
				return 1f;
			}
		}

		/// Sets an horizontal line that can be an underline or a strikethrough.
		/// Actually, the line can be anywhere vertically and has always the
		/// <CODE>Chunk</CODE> width. Multiple call to this method will
		/// produce multiple lines.
		/// @param thickness the absolute thickness of the line
		/// @param yPosition the absolute y position relative to the baseline
		/// @return this <CODE>Chunk</CODE>
		// Token: 0x06000996 RID: 2454 RVA: 0x00032413 File Offset: 0x00031413
		public Chunk SetUnderline(float thickness, float yPosition)
		{
			return this.SetUnderline(null, thickness, 0f, yPosition, 0f, 0);
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0003242C File Offset: 0x0003142C
		public Chunk SetUnderline(BaseColor color, float thickness, float thicknessMul, float yPosition, float yPositionMul, int cap)
		{
			if (this.attributes == null)
			{
				this.attributes = new Dictionary<string, object>();
			}
			object[] array = new object[]
			{
				color,
				new float[]
				{
					thickness,
					thicknessMul,
					yPosition,
					yPositionMul,
					(float)cap
				}
			};
			object[][] array2 = null;
			if (this.attributes.ContainsKey("UNDERLINE"))
			{
				array2 = (object[][])this.attributes["UNDERLINE"];
			}
			object[][] array3 = Utilities.AddToArray(array2, array);
			return this.SetAttribute("UNDERLINE", array3);
		}

		/// <summary>
		/// Sets the text displacement relative to the baseline. Positive values rise the text,
		/// negative values lower the text.
		/// </summary>
		/// <remarks>
		/// It can be used to implement sub/basescript.
		/// </remarks>
		/// <param name="rise">the displacement in points</param>
		/// <returns>this Chunk</returns>
		// Token: 0x06000998 RID: 2456 RVA: 0x000324C1 File Offset: 0x000314C1
		public Chunk SetTextRise(float rise)
		{
			return this.SetAttribute("SUBSUPSCRIPT", rise);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x000324D4 File Offset: 0x000314D4
		public float GetTextRise()
		{
			if (this.attributes != null && this.attributes.ContainsKey("SUBSUPSCRIPT"))
			{
				return (float)this.attributes["SUBSUPSCRIPT"];
			}
			return 0f;
		}

		/// Skews the text to simulate italic and other effects.
		/// Try <CODE>alpha=0</CODE> and <CODE>beta=12</CODE>.
		/// @param alpha the first angle in degrees
		/// @param beta the second angle in degrees
		/// @return this <CODE>Chunk</CODE>
		// Token: 0x0600099A RID: 2458 RVA: 0x0003250C File Offset: 0x0003150C
		public Chunk SetSkew(float alpha, float beta)
		{
			alpha = (float)Math.Tan((double)alpha * 3.141592653589793 / 180.0);
			beta = (float)Math.Tan((double)beta * 3.141592653589793 / 180.0);
			return this.SetAttribute("SKEW", new float[] { alpha, beta });
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00032570 File Offset: 0x00031570
		public Chunk SetBackground(BaseColor color)
		{
			return this.SetBackground(color, 0f, 0f, 0f, 0f);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00032590 File Offset: 0x00031590
		public Chunk SetBackground(BaseColor color, float extraLeft, float extraBottom, float extraRight, float extraTop)
		{
			return this.SetAttribute("BACKGROUND", new object[]
			{
				color,
				new float[] { extraLeft, extraBottom, extraRight, extraTop }
			});
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x000325D4 File Offset: 0x000315D4
		public Chunk SetTextRenderMode(int mode, float strokeWidth, BaseColor strokeColor)
		{
			return this.SetAttribute("TEXTRENDERMODE", new object[] { mode, strokeWidth, strokeColor });
		}

		/// <summary>
		/// Sets the split characters.
		/// </summary>
		/// <param name="splitCharacter">the SplitCharacter interface</param>
		/// <returns>this Chunk</returns>
		// Token: 0x0600099E RID: 2462 RVA: 0x0003260A File Offset: 0x0003160A
		public Chunk SetSplitCharacter(ISplitCharacter splitCharacter)
		{
			return this.SetAttribute("SPLITCHARACTER", splitCharacter);
		}

		/// <summary>
		/// sets the hyphenation engine to this Chunk.
		/// </summary>
		/// <param name="hyphenation">the hyphenation engine</param>
		/// <returns>this Chunk</returns>
		// Token: 0x0600099F RID: 2463 RVA: 0x00032618 File Offset: 0x00031618
		public Chunk SetHyphenation(IHyphenationEvent hyphenation)
		{
			return this.SetAttribute("HYPHENATION", hyphenation);
		}

		/// <summary>
		/// Sets a goto for a remote destination for this Chunk.
		/// </summary>
		/// <param name="filename">the file name of the destination document</param>
		/// <param name="name">the name of the destination to go to</param>
		/// <returns>this Chunk</returns>
		// Token: 0x060009A0 RID: 2464 RVA: 0x00032628 File Offset: 0x00031628
		public Chunk SetRemoteGoto(string filename, string name)
		{
			return this.SetAttribute("REMOTEGOTO", new object[] { filename, name });
		}

		/// <summary>
		/// Sets a goto for a remote destination for this Chunk.
		/// </summary>
		/// <param name="filename">the file name of the destination document</param>
		/// <param name="page">the page of the destination to go to. First page is 1</param>
		/// <returns>this Chunk</returns>
		// Token: 0x060009A1 RID: 2465 RVA: 0x00032650 File Offset: 0x00031650
		public Chunk SetRemoteGoto(string filename, int page)
		{
			return this.SetAttribute("REMOTEGOTO", new object[] { filename, page });
		}

		/// <summary>
		/// Sets a local goto for this Chunk.
		/// </summary>
		/// <remarks>
		/// There must be a local destination matching the name.
		/// </remarks>
		/// <param name="name">the name of the destination to go to</param>
		/// <returns>this Chunk</returns>
		// Token: 0x060009A2 RID: 2466 RVA: 0x0003267D File Offset: 0x0003167D
		public Chunk SetLocalGoto(string name)
		{
			return this.SetAttribute("LOCALGOTO", name);
		}

		/// <summary>
		/// Sets a local destination for this Chunk.
		/// </summary>
		/// <param name="name">the name for this destination</param>
		/// <returns>this Chunk</returns>
		// Token: 0x060009A3 RID: 2467 RVA: 0x0003268B File Offset: 0x0003168B
		public Chunk SetLocalDestination(string name)
		{
			return this.SetAttribute("LOCALDESTINATION", name);
		}

		/// <summary>
		/// Sets the generic tag Chunk.
		/// </summary>
		/// <remarks>
		/// The text for this tag can be retrieved with PdfPageEvent.
		/// </remarks>
		/// <param name="text">the text for the tag</param>
		/// <returns>this Chunk</returns>
		// Token: 0x060009A4 RID: 2468 RVA: 0x00032699 File Offset: 0x00031699
		public Chunk SetGenericTag(string text)
		{
			return this.SetAttribute("GENERICTAG", text);
		}

		/// <summary>
		/// Returns the image.
		/// </summary>
		/// <value>an Image</value>
		// Token: 0x060009A5 RID: 2469 RVA: 0x000326A7 File Offset: 0x000316A7
		public Image GetImage()
		{
			if (this.attributes != null && this.attributes.ContainsKey("IMAGE"))
			{
				return (Image)((object[])this.attributes["IMAGE"])[0];
			}
			return null;
		}

		/// <summary>
		/// Checks if a given tag corresponds with this object.
		/// </summary>
		/// <param name="tag">the given tag</param>
		/// <returns>true if the tag corresponds</returns>
		// Token: 0x060009A6 RID: 2470 RVA: 0x000326E1 File Offset: 0x000316E1
		public static bool IsTag(string tag)
		{
			return "chunk".Equals(tag);
		}

		/// <summary>
		/// Sets an action for this Chunk.
		/// </summary>
		/// <param name="action">the action</param>
		/// <returns>this Chunk</returns>
		// Token: 0x060009A7 RID: 2471 RVA: 0x000326EE File Offset: 0x000316EE
		public Chunk SetAction(PdfAction action)
		{
			return this.SetAttribute("ACTION", action);
		}

		/// <summary>
		/// Sets an anchor for this Chunk.
		/// </summary>
		/// <param name="url">the Uri to link to</param>
		/// <returns>this Chunk</returns>
		// Token: 0x060009A8 RID: 2472 RVA: 0x000326FC File Offset: 0x000316FC
		public Chunk SetAnchor(Uri url)
		{
			return this.SetAttribute("ACTION", new PdfAction(url));
		}

		/// <summary>
		/// Sets an anchor for this Chunk.
		/// </summary>
		/// <param name="url">the url to link to</param>
		/// <returns>this Chunk</returns>
		// Token: 0x060009A9 RID: 2473 RVA: 0x0003270F File Offset: 0x0003170F
		public Chunk SetAnchor(string url)
		{
			return this.SetAttribute("ACTION", new PdfAction(url));
		}

		/// <summary>
		/// Sets a new page tag.
		/// </summary>
		/// <returns>this Chunk</returns>
		// Token: 0x060009AA RID: 2474 RVA: 0x00032722 File Offset: 0x00031722
		public Chunk SetNewPage()
		{
			return this.SetAttribute("NEWPAGE", null);
		}

		/// <summary>
		/// Sets a generic annotation to this Chunk.
		/// </summary>
		/// <param name="annotation">the annotation</param>
		/// <returns>this Chunk</returns>
		// Token: 0x060009AB RID: 2475 RVA: 0x00032730 File Offset: 0x00031730
		public Chunk SetAnnotation(PdfAnnotation annotation)
		{
			return this.SetAttribute("PDFANNOTATION", annotation);
		}

		/// @see com.lowagie.text.Element#isContent()
		/// @since   iText 2.0.8
		// Token: 0x060009AC RID: 2476 RVA: 0x0003273E File Offset: 0x0003173E
		public bool IsContent()
		{
			return true;
		}

		/// @see com.lowagie.text.Element#isNestable()
		/// @since   iText 2.0.8
		// Token: 0x060009AD RID: 2477 RVA: 0x00032741 File Offset: 0x00031741
		public bool IsNestable()
		{
			return true;
		}

		/// Returns the hyphenation (if present).
		/// @param    hyphenation a HyphenationEvent instance
		/// @since    2.1.2
		// Token: 0x060009AE RID: 2478 RVA: 0x00032744 File Offset: 0x00031744
		public IHyphenationEvent GetHyphenation()
		{
			if (this.attributes != null && this.attributes.ContainsKey("HYPHENATION"))
			{
				return (IHyphenationEvent)this.attributes["HYPHENATION"];
			}
			return null;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00032777 File Offset: 0x00031777
		public Chunk SetCharacterSpacing(float charSpace)
		{
			return this.SetAttribute("CHAR_SPACING", charSpace);
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0003278A File Offset: 0x0003178A
		public float GetCharacterSpacing()
		{
			if (this.attributes != null && this.attributes.ContainsKey("CHAR_SPACING"))
			{
				return (float)this.attributes["CHAR_SPACING"];
			}
			return 0f;
		}

		/// The character stand in for an image or a separator. 
		// Token: 0x040007E3 RID: 2019
		public const string OBJECT_REPLACEMENT_CHARACTER = "￼";

		/// Key for drawInterface of the Separator.
		/// @since   2.1.2
		// Token: 0x040007E4 RID: 2020
		public const string SEPARATOR = "SEPARATOR";

		/// Key for drawInterface of the tab.
		/// @since   2.1.2
		// Token: 0x040007E5 RID: 2021
		public const string TAB = "TAB";

		/// Key for text horizontal scaling. 
		// Token: 0x040007E6 RID: 2022
		public const string HSCALE = "HSCALE";

		/// <summary> Key for underline. </summary>
		// Token: 0x040007E7 RID: 2023
		public const string UNDERLINE = "UNDERLINE";

		/// <summary> Key for sub/basescript. </summary>
		// Token: 0x040007E8 RID: 2024
		public const string SUBSUPSCRIPT = "SUBSUPSCRIPT";

		/// <summary> Key for text skewing. </summary>
		// Token: 0x040007E9 RID: 2025
		public const string SKEW = "SKEW";

		/// <summary> Key for background. </summary>
		// Token: 0x040007EA RID: 2026
		public const string BACKGROUND = "BACKGROUND";

		/// <summary> Key for text rendering mode.</summary>
		// Token: 0x040007EB RID: 2027
		public const string TEXTRENDERMODE = "TEXTRENDERMODE";

		/// <summary> Key for split character. </summary>
		// Token: 0x040007EC RID: 2028
		public const string SPLITCHARACTER = "SPLITCHARACTER";

		/// <summary> Key for hyphenation. </summary>
		// Token: 0x040007ED RID: 2029
		public const string HYPHENATION = "HYPHENATION";

		/// <summary> Key for remote goto. </summary>
		// Token: 0x040007EE RID: 2030
		public const string REMOTEGOTO = "REMOTEGOTO";

		/// <summary> Key for local goto. </summary>
		// Token: 0x040007EF RID: 2031
		public const string LOCALGOTO = "LOCALGOTO";

		/// <summary> Key for local destination. </summary>
		// Token: 0x040007F0 RID: 2032
		public const string LOCALDESTINATION = "LOCALDESTINATION";

		/// <summary> Key for generic tag. </summary>
		// Token: 0x040007F1 RID: 2033
		public const string GENERICTAG = "GENERICTAG";

		/// <summary> Key for image. </summary>
		// Token: 0x040007F2 RID: 2034
		public const string IMAGE = "IMAGE";

		/// <summary> Key for Action. </summary>
		// Token: 0x040007F3 RID: 2035
		public const string ACTION = "ACTION";

		/// <summary> Key for newpage. </summary>
		// Token: 0x040007F4 RID: 2036
		public const string NEWPAGE = "NEWPAGE";

		/// <summary> Key for annotation. </summary>
		// Token: 0x040007F5 RID: 2037
		public const string PDFANNOTATION = "PDFANNOTATION";

		/// <summary> Key for color. </summary>
		// Token: 0x040007F6 RID: 2038
		public const string COLOR = "COLOR";

		/// <summary> Key for encoding. </summary>
		// Token: 0x040007F7 RID: 2039
		public const string ENCODING = "ENCODING";

		// Token: 0x040007F8 RID: 2040
		public const string CHAR_SPACING = "CHAR_SPACING";

		/// <summary> This is a Chunk containing a newline. </summary>
		// Token: 0x040007F9 RID: 2041
		public static readonly Chunk NEWLINE = new Chunk("\n");

		/// This is a Chunk containing a newpage. 
		// Token: 0x040007FA RID: 2042
		public static readonly Chunk NEXTPAGE = new Chunk("");

		/// <summary> This is the content of this chunk of text. </summary>
		// Token: 0x040007FB RID: 2043
		protected StringBuilder content;

		/// <summary> This is the Font of this chunk of text. </summary>
		// Token: 0x040007FC RID: 2044
		protected Font font;

		/// <summary> Contains some of the attributes for this Chunk. </summary>
		// Token: 0x040007FD RID: 2045
		protected Dictionary<string, object> attributes;
	}
}
