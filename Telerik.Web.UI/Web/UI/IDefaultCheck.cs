using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Promises a check for default state when implemented. Mainly used for JavaScript Convertable objects
	/// </summary>
	// Token: 0x02000004 RID: 4
	public interface IDefaultCheck
	{
		/// <summary>
		/// Specifies whether the implementing object has default values.
		/// </summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000F RID: 15
		bool IsDefault { get; }
	}
}
