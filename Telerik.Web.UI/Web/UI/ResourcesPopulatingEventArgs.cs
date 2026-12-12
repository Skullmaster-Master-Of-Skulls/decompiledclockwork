using System;
using System.ComponentModel;
using System.Net;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the <see cref="E:Telerik.Web.UI.RadScheduler.ResourcesPopulating" /> event of the <see cref="T:Telerik.Web.UI.RadScheduler" /> control.
	/// </summary>
	// Token: 0x02001A16 RID: 6678
	public class ResourcesPopulatingEventArgs : CancelEventArgs
	{
		/// <summary>
		/// Gets or sets the <see cref="T:Telerik.Web.UI.ISchedulerInfo">ISchedulerInfo</see> object
		/// that will be passed to the provider/web service.
		/// </summary>
		/// <value>
		/// The <see cref="T:Telerik.Web.UI.ISchedulerInfo">ISchedulerInfo</see> object
		/// that will be passed to the provider/web service.
		/// </value>
		/// <remarks>
		/// You can replace this object with your own implementation of
		/// <see cref="T:Telerik.Web.UI.ISchedulerInfo">ISchedulerInfo</see> in order
		/// to pass additional information to the provider/web service.
		/// </remarks>
		// Token: 0x17004DFE RID: 19966
		// (get) Token: 0x06010268 RID: 66152 RVA: 0x0039FAEE File Offset: 0x0039DCEE
		// (set) Token: 0x06010269 RID: 66153 RVA: 0x0039FAF6 File Offset: 0x0039DCF6
		public ISchedulerInfo SchedulerInfo { get; set; }

		/// <summary>
		/// Gets or sets the URI for the request that is about to be made by a RadScheduler.
		/// </summary>
		/// <value>
		/// The URI for the request that is about to be made by a RadScheduler;
		/// null (Nothing in Visual Basic) when web service binding is not used.
		/// </value>
		/// <remarks>
		/// This property contains the absolute URI for the request, as resolved
		/// by RadScheduler. You might need to modify this URI to accommodate for
		/// URL rewriters and other scenarios.
		/// </remarks>
		// Token: 0x17004DFF RID: 19967
		// (get) Token: 0x0601026A RID: 66154 RVA: 0x0039FAFF File Offset: 0x0039DCFF
		// (set) Token: 0x0601026B RID: 66155 RVA: 0x0039FB07 File Offset: 0x0039DD07
		public string ServicePath { get; set; }

		/// <summary>
		/// Gets a collection of header name/value pairs associated with the request.
		/// </summary>
		/// <value>
		/// A <see cref="T:System.Net.WebHeaderCollection">WebHeaderCollection</see> containing
		/// header name/value pairs associated with this request;
		/// null (Nothing in Visual Basic) when web service binding is not used.
		/// </value>
		/// <remarks>
		/// The Headers property contains a <see cref="T:System.Net.WebHeaderCollection">WebHeaderCollection</see>
		/// instance containing header information that RadScheduler sends with the request.
		/// </remarks>
		// Token: 0x17004E00 RID: 19968
		// (get) Token: 0x0601026C RID: 66156 RVA: 0x0039FB10 File Offset: 0x0039DD10
		// (set) Token: 0x0601026D RID: 66157 RVA: 0x0039FB18 File Offset: 0x0039DD18
		public WebHeaderCollection Headers { get; private set; }

		/// <summary>
		/// Gets or sets the network credentials that are sent to the host and used to authenticate the request.
		/// </summary>
		/// <value>
		/// An <see cref="T:System.Net.ICredentials">ICredentials</see> containing the authentication credentials for the request.
		/// The default is a null reference (Nothing in Visual Basic).
		/// </value>
		/// <remarks>
		/// Typically, you would set this property to the credentials of the client on whose behalf the request is made.
		/// </remarks>
		// Token: 0x17004E01 RID: 19969
		// (get) Token: 0x0601026E RID: 66158 RVA: 0x0039FB21 File Offset: 0x0039DD21
		// (set) Token: 0x0601026F RID: 66159 RVA: 0x0039FB29 File Offset: 0x0039DD29
		public ICredentials Credentials { get; set; }

		/// <summary>
		/// Gets or sets the proxy to be used to connect to the Web Service.
		/// </summary>
		/// <value>
		/// An <see cref="T:System.Net.IWebProxy">IWebProxy</see> instance.
		/// The default is a null reference (Nothing in Visual Basic).
		/// </value>
		// Token: 0x17004E02 RID: 19970
		// (get) Token: 0x06010270 RID: 66160 RVA: 0x0039FB32 File Offset: 0x0039DD32
		// (set) Token: 0x06010271 RID: 66161 RVA: 0x0039FB3A File Offset: 0x0039DD3A
		public IWebProxy Proxy { get; set; }

		// Token: 0x06010272 RID: 66162 RVA: 0x0039FB43 File Offset: 0x0039DD43
		public ResourcesPopulatingEventArgs(ISchedulerInfo schedulerInfo)
			: this(schedulerInfo, null, null)
		{
		}

		// Token: 0x06010273 RID: 66163 RVA: 0x0039FB4E File Offset: 0x0039DD4E
		public ResourcesPopulatingEventArgs(ISchedulerInfo schedulerInfo, string servicePath, WebHeaderCollection headers)
		{
			this.SchedulerInfo = schedulerInfo;
			this.ServicePath = servicePath;
			this.Headers = headers;
		}
	}
}
