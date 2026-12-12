using System;
using System.ComponentModel;

namespace System.Data
{
	/// <summary>Specifies the attributes of a property.</summary>
	// Token: 0x02000114 RID: 276
	[Flags]
	[Obsolete("PropertyAttributes has been deprecated.  http://go.microsoft.com/fwlink/?linkid=14202")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public enum PropertyAttributes
	{
		/// <summary>The property is not supported by the provider.</summary>
		// Token: 0x04000597 RID: 1431
		NotSupported = 0,
		/// <summary>The user must specify a value for this property before the data source is initialized.</summary>
		// Token: 0x04000598 RID: 1432
		Required = 1,
		/// <summary>The user does not need to specify a value for this property before the data source is initialized.</summary>
		// Token: 0x04000599 RID: 1433
		Optional = 2,
		/// <summary>The user can read the property.</summary>
		// Token: 0x0400059A RID: 1434
		Read = 512,
		/// <summary>The user can write to the property.</summary>
		// Token: 0x0400059B RID: 1435
		Write = 1024
	}
}
