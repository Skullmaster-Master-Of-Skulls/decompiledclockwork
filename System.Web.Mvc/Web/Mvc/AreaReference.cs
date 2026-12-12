using System;

namespace System.Web.Mvc
{
	/// <summary>Controls interpretation of a controller name when constructing a <see cref="T:System.Web.Mvc.RemoteAttribute" />.</summary>
	// Token: 0x0200002E RID: 46
	public enum AreaReference
	{
		/// <summary>Find the controller in the current area.</summary>
		// Token: 0x0400003D RID: 61
		UseCurrent,
		/// <summary>Find the controller in the root area.</summary>
		// Token: 0x0400003E RID: 62
		UseRoot
	}
}
