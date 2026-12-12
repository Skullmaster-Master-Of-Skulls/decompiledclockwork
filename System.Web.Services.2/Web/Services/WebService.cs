using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.Services.Protocols;
using System.Web.SessionState;

namespace System.Web.Services
{
	/// <summary>Defines the optional base class for XML Web services, which provides direct access to common ASP.NET objects, such as application and session state.</summary>
	// Token: 0x0200000B RID: 11
	public class WebService : MarshalByValueComponent
	{
		/// <summary>Gets the application object for the current HTTP request.</summary>
		/// <returns>An <see cref="T:System.Web.HttpApplicationState" /> object.</returns>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002729 File Offset: 0x00000929
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Description("The ASP.NET application object for the current request.")]
		public HttpApplicationState Application
		{
			[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return this.Context.Application;
			}
		}

		/// <summary>Gets the ASP.NET <see cref="T:System.Web.HttpContext" /> for the current request, which encapsulates all HTTP-specific context used by the HTTP server to process Web requests.</summary>
		/// <returns>The ASP.NET <see cref="T:System.Web.HttpContext" /> for the current request.</returns>
		/// <exception cref="T:System.Exception">
		///         <paramref name="Context" /> is <see langword="null" />. </exception>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002736 File Offset: 0x00000936
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebServicesDescription("WebServiceContext")]
		public HttpContext Context
		{
			[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
				if (this.context == null)
				{
					this.context = HttpContext.Current;
				}
				if (this.context == null)
				{
					throw new InvalidOperationException(Res.GetString("WebMissingHelpContext"));
				}
				return this.context;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.SessionState.HttpSessionState" /> instance for the current request.</summary>
		/// <returns>An <see cref="T:System.Web.SessionState.HttpSessionState" /> representing the ASP.NET session state object for the current session.</returns>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000030 RID: 48 RVA: 0x0000276E File Offset: 0x0000096E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebServicesDescription("WebServiceSession")]
		public HttpSessionState Session
		{
			[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return this.Context.Session;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpServerUtility" /> for the current request.</summary>
		/// <returns>An <see cref="T:System.Web.HttpServerUtility" /> object.</returns>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000031 RID: 49 RVA: 0x0000277B File Offset: 0x0000097B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebServicesDescription("WebServiceServer")]
		public HttpServerUtility Server
		{
			[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return this.Context.Server;
			}
		}

		/// <summary>Gets the ASP.NET server <see cref="P:System.Web.HttpContext.User" /> object. Can be used to authenticate whether a user is authorized to execute the request.</summary>
		/// <returns>A <see cref="T:System.Security.Principal.IPrincipal" /> representing the ASP.NET server <see cref="P:System.Web.HttpContext.User" /> object.</returns>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002788 File Offset: 0x00000988
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebServicesDescription("WebServiceUser")]
		public IPrincipal User
		{
			[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return this.Context.User;
			}
		}

		/// <summary>Gets the version of the SOAP protocol used to make the SOAP request to the XML Web service.</summary>
		/// <returns>One of the <see cref="T:System.Web.Services.Protocols.SoapProtocolVersion" /> values. The default is <see cref="F:System.Web.Services.Protocols.SoapProtocolVersion.Default" />.</returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002798 File Offset: 0x00000998
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebServicesDescription("WebServiceSoapVersion")]
		[ComVisible(false)]
		public SoapProtocolVersion SoapVersion
		{
			[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				object obj = this.Context.Items[WebService.SoapVersionContextSlot];
				if (obj != null && obj is SoapProtocolVersion)
				{
					return (SoapProtocolVersion)obj;
				}
				return SoapProtocolVersion.Default;
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000027CE File Offset: 0x000009CE
		internal void SetContext(HttpContext context)
		{
			this.context = context;
		}

		// Token: 0x04000049 RID: 73
		private HttpContext context;

		// Token: 0x0400004A RID: 74
		internal static readonly string SoapVersionContextSlot = "WebServiceSoapVersion";
	}
}
