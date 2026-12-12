using System;

namespace Telerik.Pdf.Gdi
{
	/// <summary>
	///     The PANOSE structure describes the PANOSE font-classification values 
	///     for a TrueType font. These characteristics are then used to associate 
	///     the font with other fonts of similar appearance but different names. 
	/// </summary>
	// Token: 0x0200163D RID: 5693
	internal struct Panose
	{
		// Token: 0x04003EC1 RID: 16065
		public byte bFamilyType;

		// Token: 0x04003EC2 RID: 16066
		public byte bSerifStyle;

		// Token: 0x04003EC3 RID: 16067
		public byte bWeight;

		// Token: 0x04003EC4 RID: 16068
		public byte bProportion;

		// Token: 0x04003EC5 RID: 16069
		public byte bContrast;

		// Token: 0x04003EC6 RID: 16070
		public byte bStrokeVariation;

		// Token: 0x04003EC7 RID: 16071
		public byte bArmStyle;

		// Token: 0x04003EC8 RID: 16072
		public byte bLetterform;

		// Token: 0x04003EC9 RID: 16073
		public byte bMidline;

		// Token: 0x04003ECA RID: 16074
		public byte bXHeight;
	}
}
