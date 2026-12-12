using System;

namespace System.Web.UI
{
	/// <summary>Specifies the HTML styles available to an <see cref="T:System.Web.UI.HtmlTextWriter" /> or <see cref="T:System.Web.UI.Html32TextWriter" /> object output stream.</summary>
	// Token: 0x02000294 RID: 660
	public enum HtmlTextWriterStyle
	{
		/// <summary>Specifies the HTML <see langword="backgroundcolor" /> style.</summary>
		// Token: 0x04001A22 RID: 6690
		BackgroundColor,
		/// <summary>Specifies the HTML <see langword="backgroundimage" /> style.</summary>
		// Token: 0x04001A23 RID: 6691
		BackgroundImage,
		/// <summary>Specifies the HTML <see langword="bordercollapse" /> style.</summary>
		// Token: 0x04001A24 RID: 6692
		BorderCollapse,
		/// <summary>Specifies the HTML <see langword="bordercolor" /> style.</summary>
		// Token: 0x04001A25 RID: 6693
		BorderColor,
		/// <summary>Specifies the HTML <see langword="borderstyle" /> style.</summary>
		// Token: 0x04001A26 RID: 6694
		BorderStyle,
		/// <summary>Specifies the HTML <see langword="borderwidth" /> style.</summary>
		// Token: 0x04001A27 RID: 6695
		BorderWidth,
		/// <summary>Specifies the HTML <see langword="color" /> style.</summary>
		// Token: 0x04001A28 RID: 6696
		Color,
		/// <summary>Specifies the HTML <see langword="fontfamily" /> style.</summary>
		// Token: 0x04001A29 RID: 6697
		FontFamily,
		/// <summary>Specifies the HTML <see langword="fontsize" /> style.</summary>
		// Token: 0x04001A2A RID: 6698
		FontSize,
		/// <summary>Specifies the HTML <see langword="fontstyle" /> style.</summary>
		// Token: 0x04001A2B RID: 6699
		FontStyle,
		/// <summary>Specifies the HTML <see langword="fontheight" /> style.</summary>
		// Token: 0x04001A2C RID: 6700
		FontWeight,
		/// <summary>Specifies the HTML <see langword="height" /> style.</summary>
		// Token: 0x04001A2D RID: 6701
		Height,
		/// <summary>Specifies the HTML <see langword="textdecoration" /> style.</summary>
		// Token: 0x04001A2E RID: 6702
		TextDecoration,
		/// <summary>Specifies the HTML <see langword="width" /> style.</summary>
		// Token: 0x04001A2F RID: 6703
		Width,
		/// <summary>Specifies the HTML <see langword="liststyleimage" /> style.</summary>
		// Token: 0x04001A30 RID: 6704
		ListStyleImage,
		/// <summary>Specifies the HTML <see langword="liststyletype" /> style.</summary>
		// Token: 0x04001A31 RID: 6705
		ListStyleType,
		/// <summary>Specifies the HTML <see langword="cursor" /> style.</summary>
		// Token: 0x04001A32 RID: 6706
		Cursor,
		/// <summary>Specifies the HTML <see langword="direction" /> style.</summary>
		// Token: 0x04001A33 RID: 6707
		Direction,
		/// <summary>Specifies the HTML <see langword="display" /> style.</summary>
		// Token: 0x04001A34 RID: 6708
		Display,
		/// <summary>Specifies the HTML <see langword="filter" /> style.</summary>
		// Token: 0x04001A35 RID: 6709
		Filter,
		/// <summary>Specifies the HTML <see langword="fontvariant" /> style.</summary>
		// Token: 0x04001A36 RID: 6710
		FontVariant,
		/// <summary>Specifies the HTML <see langword="left" /> style.</summary>
		// Token: 0x04001A37 RID: 6711
		Left,
		/// <summary>Specifies the HTML <see langword="margin" /> style.</summary>
		// Token: 0x04001A38 RID: 6712
		Margin,
		/// <summary>Specifies the HTML <see langword="marginbottom" /> style.</summary>
		// Token: 0x04001A39 RID: 6713
		MarginBottom,
		/// <summary>Specifies the HTML <see langword="marginleft" /> style.</summary>
		// Token: 0x04001A3A RID: 6714
		MarginLeft,
		/// <summary>Specifies the HTML <see langword="marginright" /> style.</summary>
		// Token: 0x04001A3B RID: 6715
		MarginRight,
		/// <summary>Specifies the HTML <see langword="margintop" /> style.</summary>
		// Token: 0x04001A3C RID: 6716
		MarginTop,
		/// <summary>Specifies the HTML <see langword="overflow" /> style.</summary>
		// Token: 0x04001A3D RID: 6717
		Overflow,
		/// <summary>Specifies the HTML <see langword="overflowx" /> style.</summary>
		// Token: 0x04001A3E RID: 6718
		OverflowX,
		/// <summary>Specifies the HTML <see langword="overflowy" /> style.</summary>
		// Token: 0x04001A3F RID: 6719
		OverflowY,
		/// <summary>Specifies the HTML <see langword="padding" /> style.</summary>
		// Token: 0x04001A40 RID: 6720
		Padding,
		/// <summary>Specifies the HTML <see langword="paddingbottom" /> style.</summary>
		// Token: 0x04001A41 RID: 6721
		PaddingBottom,
		/// <summary>Specifies the HTML <see langword="paddingleft" /> style.</summary>
		// Token: 0x04001A42 RID: 6722
		PaddingLeft,
		/// <summary>Specifies the HTML <see langword="paddingright" /> style.</summary>
		// Token: 0x04001A43 RID: 6723
		PaddingRight,
		/// <summary>Specifies the HTML <see langword="paddingtop" /> style.</summary>
		// Token: 0x04001A44 RID: 6724
		PaddingTop,
		/// <summary>Specifies the HTML <see langword="position" /> style.</summary>
		// Token: 0x04001A45 RID: 6725
		Position,
		/// <summary>Specifies the HTML <see langword="textalign" /> style.</summary>
		// Token: 0x04001A46 RID: 6726
		TextAlign,
		/// <summary>Specifies the HTML <see langword="verticalalign" /> style.</summary>
		// Token: 0x04001A47 RID: 6727
		VerticalAlign,
		/// <summary>Specifies the HTML <see langword="textoverflow" /> style.</summary>
		// Token: 0x04001A48 RID: 6728
		TextOverflow,
		/// <summary>Specifies the HTML <see langword="top" /> style.</summary>
		// Token: 0x04001A49 RID: 6729
		Top,
		/// <summary>Specifies the HTML <see langword="visibility" /> style.</summary>
		// Token: 0x04001A4A RID: 6730
		Visibility,
		/// <summary>Specifies the HTML <see langword="whitespace" /> style.</summary>
		// Token: 0x04001A4B RID: 6731
		WhiteSpace,
		/// <summary>Specifies the HTML <see langword="zindex" /> style.</summary>
		// Token: 0x04001A4C RID: 6732
		ZIndex
	}
}
