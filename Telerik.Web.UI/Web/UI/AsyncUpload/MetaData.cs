using System;

namespace Telerik.Web.UI.AsyncUpload
{
	/// <summary>
	/// This Class gets or sets the name of
	/// the temporary file and the TypeName in the MetaData object.
	/// </summary>
	// Token: 0x020009A6 RID: 2470
	public class MetaData
	{
		/// <summary>
		/// Gets or sets the name of the temporary file.
		/// </summary>
		/// <value>The name of the temporary file.</value>
		// Token: 0x17001F0F RID: 7951
		// (get) Token: 0x06005E3F RID: 24127 RVA: 0x0011FC85 File Offset: 0x0011DE85
		// (set) Token: 0x06005E40 RID: 24128 RVA: 0x0011FC8D File Offset: 0x0011DE8D
		public string TempFileName { get; set; }

		/// <summary>
		/// Gets or sets the TypeName.
		/// </summary>
		/// <value>The TypeName.</value>
		// Token: 0x17001F10 RID: 7952
		// (get) Token: 0x06005E41 RID: 24129 RVA: 0x0011FC96 File Offset: 0x0011DE96
		// (set) Token: 0x06005E42 RID: 24130 RVA: 0x0011FC9E File Offset: 0x0011DE9E
		public string AsyncUploadTypeName { get; set; }
	}
}
