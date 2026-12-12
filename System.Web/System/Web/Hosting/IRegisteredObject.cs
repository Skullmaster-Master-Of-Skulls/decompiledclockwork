using System;

namespace System.Web.Hosting
{
	/// <summary>Defines methods for objects that are managed by the hosting environment.</summary>
	// Token: 0x020007BB RID: 1979
	public interface IRegisteredObject
	{
		/// <summary>Requests a registered object to unregister.</summary>
		/// <param name="immediate">
		///       <see langword="true" /> to indicate the registered object should unregister from the hosting environment before returning; otherwise, <see langword="false" />.</param>
		// Token: 0x06005EF2 RID: 24306
		void Stop(bool immediate);
	}
}
