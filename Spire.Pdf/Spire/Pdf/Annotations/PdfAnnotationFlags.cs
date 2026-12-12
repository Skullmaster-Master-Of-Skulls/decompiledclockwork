using System;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Specifies the enumeration of the annotation flags.
	/// </summary>
	// Token: 0x020000E2 RID: 226
	[Flags]
	public enum PdfAnnotationFlags
	{
		/// <summary>
		/// Default value.
		/// </summary>
		// Token: 0x04000749 RID: 1865
		Default = 0,
		/// <summary>
		/// Annotation flag's key.
		/// </summary>
		// Token: 0x0400074A RID: 1866
		Invisible = 1,
		/// <summary>
		/// Annotation flag's key.
		/// </summary>
		// Token: 0x0400074B RID: 1867
		Hidden = 2,
		/// <summary>
		/// Annotation flag's key.
		/// </summary>
		// Token: 0x0400074C RID: 1868
		Print = 4,
		/// <summary>
		/// Annotation flag's key.
		/// </summary>
		// Token: 0x0400074D RID: 1869
		NoZoom = 8,
		/// <summary>
		/// Annotation flag's key.
		/// </summary>
		// Token: 0x0400074E RID: 1870
		NoRotate = 16,
		/// <summary>
		/// Annotation flag's key.
		/// </summary>
		// Token: 0x0400074F RID: 1871
		NoView = 32,
		/// <summary>
		/// Annotation flag's key.
		/// </summary>
		// Token: 0x04000750 RID: 1872
		ReadOnly = 64,
		/// <summary>
		/// Annotation flag's key.
		/// </summary>
		// Token: 0x04000751 RID: 1873
		Locked = 128,
		/// <summary>
		/// Annotation flag's key.
		/// </summary>
		// Token: 0x04000752 RID: 1874
		ToggleNoView = 256
	}
}
