using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the resource population mode of a RadScheduler control when using Web Service data binding.
	/// </summary>
	// Token: 0x02001A1E RID: 6686
	public enum SchedulerResourcePopulationMode
	{
		/// <summary>
		/// In manual mode RadScheduler will not request resources from the Web Service.
		/// They can be populated from the code-behind of the ASP.NET page that hosts
		/// the RadScheduler control.
		/// </summary>
		/// <remarks>
		/// This mode is useful when server-side requests from the server are undesirable
		/// or forbidden (Medium Trust for example).
		/// </remarks>
		// Token: 0x04004927 RID: 18727
		Manual,
		/// <summary>
		/// The resources will be populated from the server by issuing a request to
		/// the Web Service.
		/// </summary>
		/// <remarks>
		/// The <see cref="E:Telerik.Web.UI.RadScheduler.ResourcesPopulating">ResourcesPopulating</see>
		/// event will be raised.
		/// </remarks>
		// Token: 0x04004928 RID: 18728
		ServerSide,
		/// <summary>
		/// The resources will be populated from the client by issuing a request to
		/// the Web Service.
		/// </summary>
		/// <remarks>
		/// The <see cref="P:Telerik.Web.UI.RadScheduler.OnClientResourcesPopulating">ResourcesPopulating</see>
		/// client-side event will be raised.
		/// <b>Grouped views are not supported in this mode.</b>
		/// </remarks>
		// Token: 0x04004929 RID: 18729
		ClientSide
	}
}
