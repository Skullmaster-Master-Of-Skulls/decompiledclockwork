using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Fields
{
	// Token: 0x0200009D RID: 157
	public interface IPdfComboBoxField
	{
		/// <summary>
		/// Gets or sets a value indicating whether this  is editable.
		/// </summary>
		/// <value><c>true</c> if editable; otherwise, <c>false</c>.</value>
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000596 RID: 1430
		// (set) Token: 0x06000597 RID: 1431
		bool Editable { get; set; }

		/// <summary>
		/// Gets or sets the first selected item in the list. 
		/// </summary>
		/// <value>The index of the selected item.</value>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000598 RID: 1432
		// (set) Token: 0x06000599 RID: 1433
		int SelectedIndex { get; set; }

		/// <summary>
		/// Gets or sets the value of the first selected item in the list.
		/// </summary>
		/// <value>The selected value.</value>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600059A RID: 1434
		// (set) Token: 0x0600059B RID: 1435
		string SelectedValue { get; set; }

		/// <summary>
		/// Gets the first selected item in the list.
		/// </summary>
		/// <value>The selected item.</value>
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600059C RID: 1436
		PdfListFieldItem SelectedItem { get; }

		/// <summary>
		/// Gets or sets the bounds.
		/// </summary>
		/// <value>The bounds.</value>
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600059D RID: 1437
		// (set) Token: 0x0600059E RID: 1438
		RectangleF Bounds { get; set; }

		/// <summary>
		/// Gets or sets the location.
		/// </summary>
		/// <value>The location.</value>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600059F RID: 1439
		// (set) Token: 0x060005A0 RID: 1440
		PointF Location { get; set; }

		/// <summary>
		/// Gets or sets the size.
		/// </summary>
		/// <value>The size.</value>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060005A1 RID: 1441
		// (set) Token: 0x060005A2 RID: 1442
		SizeF Size { get; set; }

		/// <summary>
		/// Gets or sets the color of the border.
		/// </summary>
		/// <value>The color of the border.</value>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060005A3 RID: 1443
		// (set) Token: 0x060005A4 RID: 1444
		PdfRGBColor BorderColor { get; set; }

		/// <summary>
		/// Gets or sets the color of the background.
		/// </summary>
		/// <value>The color of the background.</value>
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060005A5 RID: 1445
		// (set) Token: 0x060005A6 RID: 1446
		PdfRGBColor BackColor { get; set; }

		/// <summary>
		/// Gets or sets the color of the text.
		/// </summary>
		/// <value>The color of the text.</value>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060005A7 RID: 1447
		// (set) Token: 0x060005A8 RID: 1448
		PdfRGBColor ForeColor { get; set; }

		/// <summary>
		/// Gets or sets the width of the border.
		/// </summary>
		/// <value>The width of the border.</value>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060005A9 RID: 1449
		// (set) Token: 0x060005AA RID: 1450
		float BorderWidth { get; set; }

		/// <summary>
		/// Gets or sets the highlighting mode.
		/// </summary>
		/// <value>The highlighting mode.</value>
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060005AB RID: 1451
		// (set) Token: 0x060005AC RID: 1452
		PdfHighlightMode HighlightMode { get; set; }

		/// <summary>
		/// Gets or sets the font.
		/// </summary>
		/// <value>The font.</value>
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060005AD RID: 1453
		// (set) Token: 0x060005AE RID: 1454
		PdfFontBase Font { get; set; }

		/// <summary>
		/// Gets or sets the text alignment.
		/// </summary>
		/// <value>The text alignment.</value>
		/// <remarks>This property is meaningful for fields containing variable text only.
		/// </remarks>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060005AF RID: 1455
		// (set) Token: 0x060005B0 RID: 1456
		PdfTextAlignment TextAlignment { get; set; }

		/// <summary>
		/// Gets the actions of the field.
		/// </summary>
		/// <value>The actions.</value>
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060005B1 RID: 1457
		PdfFieldActions Actions { get; }

		/// <summary>
		/// Gets or sets the border style.
		/// </summary>
		/// <value>The border style.</value>
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060005B2 RID: 1458
		// (set) Token: 0x060005B3 RID: 1459
		PdfBorderStyle BorderStyle { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this  is visible.
		/// </summary>
		/// <value><c>true</c> if visible; otherwise, <c>false</c>.</value>
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060005B4 RID: 1460
		// (set) Token: 0x060005B5 RID: 1461
		bool Visible { get; set; }

		/// <summary>
		/// Gets the name.
		/// </summary>
		/// <value>The name.</value>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060005B6 RID: 1462
		string Name { get; }

		/// <summary>
		/// Gets the form.
		/// </summary>
		/// <value>The form.</value>
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060005B7 RID: 1463
		PdfForm Form { get; }

		/// <summary>
		/// Gets or sets the mapping name to be used when exporting interactive form 
		/// field data from the document.
		/// </summary>
		/// <value>The mapping name.</value>
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060005B8 RID: 1464
		// (set) Token: 0x060005B9 RID: 1465
		string MappingName { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this  is export.
		/// </summary>
		/// <value><c>true</c> if export; otherwise, <c>false</c>.</value>
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060005BA RID: 1466
		// (set) Token: 0x060005BB RID: 1467
		bool Export { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether [read only].
		/// </summary>
		/// <value> if the field is read only, set to <c>true</c>.</value>
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060005BC RID: 1468
		// (set) Token: 0x060005BD RID: 1469
		bool ReadOnly { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this  is required.
		/// </summary>
		/// <value><c>true</c> if required; otherwise, <c>false</c>.</value>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060005BE RID: 1470
		// (set) Token: 0x060005BF RID: 1471
		bool Required { get; set; }

		/// <summary>
		/// Gets or sets the tool tip.
		/// </summary>
		/// <value>The tool tip.</value>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060005C0 RID: 1472
		// (set) Token: 0x060005C1 RID: 1473
		string ToolTip { get; set; }

		/// <summary>
		/// Gets the page.
		/// </summary>
		/// <value>The page.</value>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060005C2 RID: 1474
		PdfPageBase Page { get; }

		/// <summary>
		/// Gets or sets a value indicating whether this  is flatten.
		/// </summary>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060005C3 RID: 1475
		// (set) Token: 0x060005C4 RID: 1476
		bool Flatten { get; set; }
	}
}
