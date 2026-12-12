using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the collapse mode of a splitbar
	/// </summary>
	// Token: 0x02000FC2 RID: 4034
	public enum SplitBarCollapseMode
	{
		/// <summary>
		/// No collapse is available
		/// </summary>
		/// <value>1</value>
		// Token: 0x04002C14 RID: 11284
		None = 1,
		/// <summary>
		/// Forward collapse availalbe only
		/// </summary>
		/// <value>2</value>
		// Token: 0x04002C15 RID: 11285
		Forward,
		/// <summary>
		/// Backward collapse availalbe only
		/// </summary>
		/// <value>3</value>
		// Token: 0x04002C16 RID: 11286
		Backward,
		/// <summary>
		/// Both - forward and backward collapse available
		/// </summary>
		/// <value>4</value>
		// Token: 0x04002C17 RID: 11287
		Both
	}
}
