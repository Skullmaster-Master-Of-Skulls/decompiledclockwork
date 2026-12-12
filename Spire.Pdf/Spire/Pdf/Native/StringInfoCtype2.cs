using System;

namespace Spire.Pdf.Native
{
	// Token: 0x02000140 RID: 320
	internal enum StringInfoCtype2 : ushort
	{
		/// <summary>
		/// Left to right
		/// </summary>
		// Token: 0x0400097D RID: 2429
		C2_LEFTTORIGHT = 1,
		/// <summary>
		/// Right to left
		/// </summary>
		// Token: 0x0400097E RID: 2430
		C2_RIGHTTOLEFT,
		/// <summary>
		/// European number, European digit
		/// </summary>
		// Token: 0x0400097F RID: 2431
		C2_EUROPENUMBER,
		/// <summary>
		/// European numeric separator
		/// </summary>
		// Token: 0x04000980 RID: 2432
		C2_EUROPESEPARATOR,
		/// <summary>
		/// European numeric terminator
		/// </summary>
		// Token: 0x04000981 RID: 2433
		C2_EUROPETERMINATOR,
		/// <summary>
		/// Arabic number
		/// </summary>
		// Token: 0x04000982 RID: 2434
		C2_ARABICNUMBER,
		/// <summary>
		/// Common numeric separator
		/// </summary>
		// Token: 0x04000983 RID: 2435
		C2_COMMONSEPARATOR,
		/// <summary>
		/// Block separator
		/// </summary>
		// Token: 0x04000984 RID: 2436
		C2_BLOCKSEPARATOR,
		/// <summary>
		/// Segment separator
		/// </summary>
		// Token: 0x04000985 RID: 2437
		C2_SEGMENTSEPARATOR,
		/// <summary>
		/// White space
		/// </summary>
		// Token: 0x04000986 RID: 2438
		C2_WHITESPACE,
		/// <summary>
		/// Other neutrals
		/// </summary>
		// Token: 0x04000987 RID: 2439
		C2_OTHERNEUTRAL,
		/// <summary>
		/// No implicit directionality (for example, control codes)
		/// </summary>
		// Token: 0x04000988 RID: 2440
		C2_NOTAPPLICABLE = 0
	}
}
