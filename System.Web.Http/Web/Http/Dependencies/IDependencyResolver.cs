using System;

namespace System.Web.Http.Dependencies
{
	/// <summary>Represents a dependency injection container.</summary>
	// Token: 0x02000119 RID: 281
	public interface IDependencyResolver : IDependencyScope, IDisposable
	{
		/// <summary> Starts a resolution scope. </summary>
		/// <returns>The dependency scope.</returns>
		// Token: 0x060006CD RID: 1741
		IDependencyScope BeginScope();
	}
}
