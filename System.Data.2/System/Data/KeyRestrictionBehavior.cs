using System;

namespace System.Data
{
	/// <summary>Identifies a list of connection string parameters identified by the <see langword="KeyRestrictions" /> property that are either allowed or not allowed.</summary>
	// Token: 0x02000097 RID: 151
	[Serializable]
	public enum KeyRestrictionBehavior
	{
		/// <summary>Default. Identifies the only additional connection string parameters that are allowed.</summary>
		// Token: 0x040002CD RID: 717
		AllowOnly,
		/// <summary>Identifies additional connection string parameters that are not allowed.</summary>
		// Token: 0x040002CE RID: 718
		PreventUsage
	}
}
