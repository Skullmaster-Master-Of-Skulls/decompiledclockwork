using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	/// <summary>Provides support for root-level designer view technologies.</summary>
	// Token: 0x020005F3 RID: 1523
	[ComVisible(true)]
	public interface IRootDesigner : IDesigner, IDisposable
	{
		/// <summary>Gets the set of technologies that this designer can support for its display.</summary>
		/// <returns>An array of supported <see cref="T:System.ComponentModel.Design.ViewTechnology" /> values.</returns>
		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x0600382B RID: 14379
		ViewTechnology[] SupportedTechnologies { get; }

		/// <summary>Gets a view object for the specified view technology.</summary>
		/// <param name="technology">A <see cref="T:System.ComponentModel.Design.ViewTechnology" /> that indicates a particular view technology.</param>
		/// <returns>An object that represents the view for this designer.</returns>
		/// <exception cref="T:System.ArgumentException">The specified view technology is not supported or does not exist.</exception>
		// Token: 0x0600382C RID: 14380
		object GetView(ViewTechnology technology);
	}
}
