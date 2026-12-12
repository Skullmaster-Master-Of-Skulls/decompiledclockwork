using System;

namespace System.Web.UI
{
	/// <summary>Specifies the HTML attributes that an <see cref="T:System.Web.UI.HtmlTextWriter" /> or <see cref="T:System.Web.UI.Html32TextWriter" /> object writes to the opening tag of an HTML element when a Web request is processed.</summary>
	// Token: 0x02000293 RID: 659
	public enum HtmlTextWriterAttribute
	{
		/// <summary>Specifies that the HTML <see langword="accesskey" /> attribute be written to the tag. </summary>
		// Token: 0x040019EB RID: 6635
		Accesskey,
		/// <summary>Specifies that the HTML <see langword="align" /> attribute be written to the tag. </summary>
		// Token: 0x040019EC RID: 6636
		Align,
		/// <summary>Specifies that the HTML <see langword="alt" /> attribute be written to the tag.</summary>
		// Token: 0x040019ED RID: 6637
		Alt,
		/// <summary>Specifies that the HTML <see langword="background" /> attribute be written to the tag.</summary>
		// Token: 0x040019EE RID: 6638
		Background,
		/// <summary>Specifies that the HTML <see langword="bgcolor" /> attribute be written to the tag.</summary>
		// Token: 0x040019EF RID: 6639
		Bgcolor,
		/// <summary>Specifies that the HTML <see langword="border" /> attribute be written to the tag.</summary>
		// Token: 0x040019F0 RID: 6640
		Border,
		/// <summary>Specifies that the HTML <see langword="bordercolor" /> attribute be written to the tag.</summary>
		// Token: 0x040019F1 RID: 6641
		Bordercolor,
		/// <summary>Specifies that the HTML <see langword="cellpadding" /> attribute be written to the tag.</summary>
		// Token: 0x040019F2 RID: 6642
		Cellpadding,
		/// <summary>Specifies that the HTML <see langword="cellspacing" /> attribute be written to the tag.</summary>
		// Token: 0x040019F3 RID: 6643
		Cellspacing,
		/// <summary>Specifies that the HTML <see langword="checked" /> attribute be written to the tag.</summary>
		// Token: 0x040019F4 RID: 6644
		Checked,
		/// <summary>Specifies that the HTML <see langword="class" /> attribute be written to the tag.</summary>
		// Token: 0x040019F5 RID: 6645
		Class,
		/// <summary>Specifies that the HTML <see langword="cols" /> attribute be written to the tag.</summary>
		// Token: 0x040019F6 RID: 6646
		Cols,
		/// <summary>Specifies that the HTML <see langword="colspan" /> attribute be written to the tag.</summary>
		// Token: 0x040019F7 RID: 6647
		Colspan,
		/// <summary>Specifies that the HTML <see langword="disabled" /> attribute be written to the tag.</summary>
		// Token: 0x040019F8 RID: 6648
		Disabled,
		/// <summary>Specifies that the HTML <see langword="for" /> attribute be written to the tag.</summary>
		// Token: 0x040019F9 RID: 6649
		For,
		/// <summary>Specifies that the HTML <see langword="height" /> attribute be written to the tag.</summary>
		// Token: 0x040019FA RID: 6650
		Height,
		/// <summary>Specifies that the HTML <see langword="href" /> attribute be written to the tag.</summary>
		// Token: 0x040019FB RID: 6651
		Href,
		/// <summary>Specifies that the HTML <see langword="id" /> attribute be written to the tag.</summary>
		// Token: 0x040019FC RID: 6652
		Id,
		/// <summary>Specifies that the HTML <see langword="maxlength" /> attribute be written to the tag.</summary>
		// Token: 0x040019FD RID: 6653
		Maxlength,
		/// <summary>Specifies that the HTML <see langword="multiple" /> attribute be written to the tag.</summary>
		// Token: 0x040019FE RID: 6654
		Multiple,
		/// <summary>Specifies that the HTML <see langword="name" /> attribute be written to the tag.</summary>
		// Token: 0x040019FF RID: 6655
		Name,
		/// <summary>Specifies that the HTML <see langword="nowrap" /> attribute be written to the tag.</summary>
		// Token: 0x04001A00 RID: 6656
		Nowrap,
		/// <summary>Specifies that the HTML <see langword="onchange" /> attribute be written to the tag.</summary>
		// Token: 0x04001A01 RID: 6657
		Onchange,
		/// <summary>Specifies that the HTML <see langword="onclick" /> attribute be written to the tag.</summary>
		// Token: 0x04001A02 RID: 6658
		Onclick,
		/// <summary>Specifies that the HTML <see langword="readonly" /> attribute be written to the tag.</summary>
		// Token: 0x04001A03 RID: 6659
		ReadOnly,
		/// <summary>Specifies that the HTML <see langword="rows" /> attribute be written to the tag.</summary>
		// Token: 0x04001A04 RID: 6660
		Rows,
		/// <summary>Specifies that the HTML <see langword="rowspan" /> attribute be written to the tag.</summary>
		// Token: 0x04001A05 RID: 6661
		Rowspan,
		/// <summary>Specifies that the HTML <see langword="rules" /> attribute be written to the tag.</summary>
		// Token: 0x04001A06 RID: 6662
		Rules,
		/// <summary>Specifies that the HTML <see langword="selected" /> attribute be written to the tag.</summary>
		// Token: 0x04001A07 RID: 6663
		Selected,
		/// <summary>Specifies that the HTML <see langword="size" /> attribute be written to the tag.</summary>
		// Token: 0x04001A08 RID: 6664
		Size,
		/// <summary>Specifies that the HTML <see langword="src" /> attribute be written to the tag.</summary>
		// Token: 0x04001A09 RID: 6665
		Src,
		/// <summary>Specifies that the HTML <see langword="style" /> attribute be written to the tag.</summary>
		// Token: 0x04001A0A RID: 6666
		Style,
		/// <summary>Specifies that the HTML <see langword="tabindex" /> attribute be written to the tag.</summary>
		// Token: 0x04001A0B RID: 6667
		Tabindex,
		/// <summary>Specifies that the HTML <see langword="target" /> attribute be written to the tag.</summary>
		// Token: 0x04001A0C RID: 6668
		Target,
		/// <summary>Specifies that the HTML <see langword="title" /> attribute be written to the tag.</summary>
		// Token: 0x04001A0D RID: 6669
		Title,
		/// <summary>Specifies that the HTML <see langword="type" /> attribute be written to the tag.</summary>
		// Token: 0x04001A0E RID: 6670
		Type,
		/// <summary>Specifies that the HTML <see langword="valign" /> attribute be written to the tag.</summary>
		// Token: 0x04001A0F RID: 6671
		Valign,
		/// <summary>Specifies that the HTML <see langword="value" /> attribute be written to the tag.</summary>
		// Token: 0x04001A10 RID: 6672
		Value,
		/// <summary>Specifies that the HTML <see langword="width" /> attribute be written to the tag.</summary>
		// Token: 0x04001A11 RID: 6673
		Width,
		/// <summary>Specifies that the HTML <see langword="wrap" /> attribute be written to the tag.</summary>
		// Token: 0x04001A12 RID: 6674
		Wrap,
		/// <summary>Specifies that the HTML <see langword="abbr" /> attribute be written to the tag.</summary>
		// Token: 0x04001A13 RID: 6675
		Abbr,
		/// <summary>Specifies that the HTML <see langword="autocomplete" /> attribute be written to the tag.</summary>
		// Token: 0x04001A14 RID: 6676
		AutoComplete,
		/// <summary>Specifies that the HTML <see langword="axis" /> attribute be written to the tag.</summary>
		// Token: 0x04001A15 RID: 6677
		Axis,
		/// <summary>Specifies that the HTML <see langword="content" /> attribute be written to the tag.</summary>
		// Token: 0x04001A16 RID: 6678
		Content,
		/// <summary>Specifies that the HTML <see langword="coords" /> attribute be written to the tag.</summary>
		// Token: 0x04001A17 RID: 6679
		Coords,
		/// <summary>Specifies that the HTML <see langword="designerregion" /> attribute be written to the tag.</summary>
		// Token: 0x04001A18 RID: 6680
		DesignerRegion,
		/// <summary>Specifies that the HTML <see langword="dir" /> attribute be written to the tag.</summary>
		// Token: 0x04001A19 RID: 6681
		Dir,
		/// <summary>Specifies that the HTML <see langword="headers" /> attribute be written to the tag.</summary>
		// Token: 0x04001A1A RID: 6682
		Headers,
		/// <summary>Specifies that the HTML <see langword="longdesc" /> attribute be written to the tag.</summary>
		// Token: 0x04001A1B RID: 6683
		Longdesc,
		/// <summary>Specifies that the HTML <see langword="rel" /> attribute be written to the tag.</summary>
		// Token: 0x04001A1C RID: 6684
		Rel,
		/// <summary>Specifies that the HTML <see langword="scope" /> attribute be written to the tag.</summary>
		// Token: 0x04001A1D RID: 6685
		Scope,
		/// <summary>Specifies that the HTML <see langword="shape" /> attribute be written to the tag.</summary>
		// Token: 0x04001A1E RID: 6686
		Shape,
		/// <summary>Specifies that the HTML <see langword="usemap" /> attribute be written to the tag.</summary>
		// Token: 0x04001A1F RID: 6687
		Usemap,
		/// <summary>Specifies that the HTML <see langword="vcardname" /> attribute be written to the tag.</summary>
		// Token: 0x04001A20 RID: 6688
		VCardName
	}
}
