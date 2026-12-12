using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Widget
{
	// Token: 0x0200007B RID: 123
	public interface IPdfTextBoxField
	{
		/// <summary>
		/// Get or Set the back color of the field
		/// </summary>
		/// <value>A  object specifying the background color of field. </value>
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000395 RID: 917
		// (set) Token: 0x06000396 RID: 918
		PdfRGBColor BackColor { get; set; }

		/// <summary>
		/// Gets or Set the fore color of the field.
		/// </summary>
		/// <value>A  object specifying the background color of field.</value>
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000397 RID: 919
		// (set) Token: 0x06000398 RID: 920
		PdfRGBColor ForeColor { get; set; }

		/// <summary>
		/// Get or Set the text alignment in a text box.
		/// </summary>
		/// <value>A  enumeration member specifying the text alignment in a text box.</value>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000399 RID: 921
		// (set) Token: 0x0600039A RID: 922
		PdfTextAlignment TextAlignment { get; set; }

		/// <summary>
		/// Get or Set the HighLightMode of the Field.
		/// </summary>
		/// <value>A  enumeration member specifying the highlight mode in a text box.</value>
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600039B RID: 923
		// (set) Token: 0x0600039C RID: 924
		PdfHighlightMode HighlightMode { get; set; }

		/// <summary>
		/// Gets or Set value of the text box field.
		/// </summary>
		/// <value>A string value representing the value of the item. </value>
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600039D RID: 925
		// (set) Token: 0x0600039E RID: 926
		string Text { get; set; }

		/// <summary>
		/// Gets or set the default value of the field.
		/// </summary>
		/// <value>A string value representing the default value of the item. </value>
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600039F RID: 927
		// (set) Token: 0x060003A0 RID: 928
		string DefaultValue { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to check spelling.
		/// </summary>
		/// <value>True if the field content should be checked for spelling erorrs, false otherwise. Default is true.</value>
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060003A1 RID: 929
		// (set) Token: 0x060003A2 RID: 930
		bool SpellCheck { get; set; }

		/// <summary>
		/// Meaningful only if the MaxLength property is set and the Multiline, Password properties are false.
		/// If set, the field is automatically divided into as many equally spaced positions, or combs, 
		/// as the value of MaxLength, and the text is laid out into those combs.
		/// </summary>
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060003A3 RID: 931
		// (set) Token: 0x060003A4 RID: 932
		bool InsertSpaces { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this  is multiline.
		/// </summary>       
		/// <value>True if the field is multiline, false otherwise. Default is false.</value>
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060003A5 RID: 933
		// (set) Token: 0x060003A6 RID: 934
		bool Multiline { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this  is password field.
		/// </summary>
		/// <value>True if the field is a password field, false otherwise. Default is false.</value>
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060003A7 RID: 935
		// (set) Token: 0x060003A8 RID: 936
		bool Password { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this  is scrollable.
		/// </summary>
		/// <value>True if the field content can be scrolled, false otherwise. Default is true.</value>
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060003A9 RID: 937
		// (set) Token: 0x060003AA RID: 938
		bool Scrollable { get; set; }

		/// <summary>
		/// Gets or sets the maximum length of the field, in characters.
		/// </summary>
		/// <value>A positive integer value specifying the maximum number of characters that can be entered in the text edit field.</value>
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060003AB RID: 939
		// (set) Token: 0x060003AC RID: 940
		int MaxLength { get; set; }

		/// <summary>
		/// Gets the actions of the field.
		/// </summary>
		/// <value>The actions.</value>
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060003AD RID: 941
		PdfFieldActions Actions { get; }

		/// <summary>
		/// Gets or sets the bounds.
		/// </summary>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060003AE RID: 942
		// (set) Token: 0x060003AF RID: 943
		RectangleF Bounds { get; set; }

		/// <summary>
		/// Gets or sets the location.
		/// </summary>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060003B0 RID: 944
		// (set) Token: 0x060003B1 RID: 945
		PointF Location { get; set; }

		/// <summary>
		/// Gets or sets the size.
		/// </summary>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060003B2 RID: 946
		// (set) Token: 0x060003B3 RID: 947
		SizeF Size { get; set; }

		/// <summary>
		/// Gets or sets the color of the border.
		/// </summary>
		/// <value>The color of the border.</value>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060003B4 RID: 948
		// (set) Token: 0x060003B5 RID: 949
		PdfBorderStyle BorderStyle { get; set; }

		/// <summary>
		/// Gets or sets the color of the border.
		/// </summary>
		/// <value>The color of the border.</value>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060003B6 RID: 950
		// (set) Token: 0x060003B7 RID: 951
		PdfRGBColor BorderColor { get; set; }

		/// <summary>
		/// Gets or Sets the width of the border.
		/// </summary>
		/// <value>The width of the border.</value>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060003B8 RID: 952
		// (set) Token: 0x060003B9 RID: 953
		float BorderWidth { get; set; }

		/// <summary>
		/// Gets the font.
		/// </summary>
		/// <value>The font.</value>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060003BA RID: 954
		// (set) Token: 0x060003BB RID: 955
		PdfFontBase Font { get; set; }

		/// <summary>
		/// Gets a value indicating the visibility of the field.
		/// </summary>
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060003BC RID: 956
		bool Visible { get; }

		/// <summary>
		/// Gets the name of the field.
		/// </summary>
		/// <value>A string value specifying the name of the field.</value>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060003BD RID: 957
		string Name { get; }

		/// <summary>
		/// Gets or sets the mapping name to be used when exporting interactive form
		/// field data from the document.
		/// </summary>
		/// <value>A string value specifying the mapping name of the field. </value>        
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060003BE RID: 958
		// (set) Token: 0x060003BF RID: 959
		string MappingName { get; set; }

		/// <summary>
		/// Gets or sets the tool tip.
		/// </summary>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060003C0 RID: 960
		// (set) Token: 0x060003C1 RID: 961
		string ToolTip { get; set; }

		/// <summary>
		/// Gets the page.
		/// </summary>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060003C2 RID: 962
		PdfPageBase Page { get; }

		/// <summary>
		/// Gets or sets a value indicating whether [read only].
		/// </summary>
		/// <value>True if the field is read-only, false otherwise. Default is false.</value>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060003C3 RID: 963
		// (set) Token: 0x060003C4 RID: 964
		bool ReadOnly { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this  is required.
		/// </summary>
		/// <value>True if the field is required, false otherwise. Default is false.</value>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060003C5 RID: 965
		// (set) Token: 0x060003C6 RID: 966
		bool Required { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this  is export.
		/// </summary>
		/// <value><c>true</c> if export; otherwise, <c>false</c>.</value>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060003C7 RID: 967
		// (set) Token: 0x060003C8 RID: 968
		bool Export { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this  is flatten.
		/// </summary>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003C9 RID: 969
		// (set) Token: 0x060003CA RID: 970
		bool Flatten { get; set; }
	}
}
