using System;

namespace Spire.Pdf.Graphics.Images.Metafiles
{
	/// <summary>
	/// Represents pen flags.
	/// </summary>
	// Token: 0x02000E44 RID: 3652
	[Flags]
	internal enum PenFlags
	{
		/// <summary>
		/// Pen just with color set.
		/// </summary>
		// Token: 0x04005738 RID: 22328
		Default = 0,
		/// <summary>
		/// Transformation set. (20-... - float )
		/// </summary>
		// Token: 0x04005739 RID: 22329
		Transform = 1,
		/// <summary>
		/// StartCap set. ( 20 - int )
		/// </summary>
		// Token: 0x0400573A RID: 22330
		StartCap = 2,
		/// <summary>
		/// EndCap set. ( 20 - int )
		/// </summary>
		// Token: 0x0400573B RID: 22331
		EndCap = 4,
		/// <summary>
		/// LineJoin set. ( 20 - int )
		/// </summary>
		// Token: 0x0400573C RID: 22332
		LineJoin = 8,
		/// <summary>
		/// MiterLimit set. ( 20 - float )
		/// </summary>
		// Token: 0x0400573D RID: 22333
		MiterLimit = 16,
		/// <summary>
		/// Pen has DashStyle defined.
		/// </summary>
		// Token: 0x0400573E RID: 22334
		DashStyle = 32,
		/// <summary>
		/// DashCap set. ( 20 - int )
		/// </summary>
		// Token: 0x0400573F RID: 22335
		DashCap = 64,
		/// <summary>
		/// DashOffset is defined. (20 - float)
		/// </summary>
		// Token: 0x04005740 RID: 22336
		DashOffset = 128,
		/// <summary>
		/// DashPattern is defined. (20 - int: numArray; 24-... - float: DashPattern )
		/// </summary>
		// Token: 0x04005741 RID: 22337
		DashPattern = 256,
		/// <summary>
		/// Alignment set. (20 - int )
		/// </summary>
		// Token: 0x04005742 RID: 22338
		Alignment = 512,
		/// <summary>
		/// CompoundArray set. (20 - int: numArray; 24-... - float: compoundArray )
		/// </summary>
		// Token: 0x04005743 RID: 22339
		CompoundArray = 1024,
		/// <summary>
		/// The pen uses a custom start cap.
		/// </summary>
		// Token: 0x04005744 RID: 22340
		CustomStartCap = 2048,
		/// <summary>
		/// The pen uses a custom end cap.
		/// </summary>
		// Token: 0x04005745 RID: 22341
		CustomEndCap = 4096
	}
}
