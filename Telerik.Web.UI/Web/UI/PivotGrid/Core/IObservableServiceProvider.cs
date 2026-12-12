using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// An <see cref="T:System.IServiceProvider" /> that supports change notification.
	/// </summary>
	// Token: 0x02000679 RID: 1657
	internal interface IObservableServiceProvider : IServiceProvider
	{
		/// <summary>
		/// Raised when new services are available or previously available services were lost.
		/// </summary>
		// Token: 0x140000A3 RID: 163
		// (add) Token: 0x06003C7C RID: 15484
		// (remove) Token: 0x06003C7D RID: 15485
		event EventHandler<EventArgs> ServicesChanged;
	}
}
