using System;

namespace System.Web.Http.Description
{
	/// <summary> Describes where the parameter come from. </summary>
	// Token: 0x020000C0 RID: 192
	public enum ApiParameterSource
	{
		/// <summary>The parameter come from Uri.</summary>
		// Token: 0x0400014D RID: 333
		FromUri,
		/// <summary>The parameter come from Body.</summary>
		// Token: 0x0400014E RID: 334
		FromBody,
		/// <summary>The location is unknown.</summary>
		// Token: 0x0400014F RID: 335
		Unknown
	}
}
