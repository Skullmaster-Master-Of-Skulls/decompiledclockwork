using System;

namespace System.Web.Util
{
	/// <summary>Provides the interface for implementing factories for Web objects.</summary>
	// Token: 0x02000206 RID: 518
	public interface IWebObjectFactory
	{
		/// <summary>Creates a new <see cref="T:System.Web.Util.IWebObjectFactory" /> instance.</summary>
		/// <returns>A new <see cref="T:System.Web.Util.IWebObjectFactory" /></returns>
		// Token: 0x0600197C RID: 6524
		object CreateInstance();
	}
}
