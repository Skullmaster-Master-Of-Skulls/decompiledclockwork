using System;
using System.Security.Principal;
using System.Web.Hosting;
using System.Web.Security;

namespace System.Web.Management
{
	/// <summary>Provides information about the current Web request.</summary>
	// Token: 0x0200019B RID: 411
	public sealed class WebRequestInformation
	{
		// Token: 0x060015C6 RID: 5574 RVA: 0x00042F8C File Offset: 0x0004118C
		internal WebRequestInformation()
		{
			InternalSecurityPermissions.ControlPrincipal.Assert();
			HttpContext httpContext = HttpContext.Current;
			HttpRequest httpRequest = null;
			if (httpContext != null)
			{
				bool hideRequestResponse = httpContext.HideRequestResponse;
				httpContext.HideRequestResponse = false;
				httpRequest = httpContext.Request;
				httpContext.HideRequestResponse = hideRequestResponse;
				this._iprincipal = httpContext.User;
				if (this._iprincipal is WindowsPrincipal && this._iprincipal != WindowsAuthenticationModule.AnonymousPrincipal && httpContext.WorkerRequest is IIS7WorkerRequest)
				{
					WindowsIdentity windowsIdentity = this._iprincipal.Identity as WindowsIdentity;
					if (windowsIdentity != null)
					{
						this._iprincipal = new WindowsPrincipal(new WindowsIdentity(windowsIdentity.Token, windowsIdentity.AuthenticationType));
					}
				}
			}
			else
			{
				this._iprincipal = null;
			}
			if (httpRequest == null)
			{
				this._requestUrl = string.Empty;
				this._requestPath = string.Empty;
				this._userHostAddress = string.Empty;
			}
			else
			{
				this._requestUrl = httpRequest.UrlInternal;
				this._requestPath = httpRequest.Path;
				this._userHostAddress = httpRequest.UserHostAddress;
			}
			this._accountName = WindowsIdentity.GetCurrent().Name;
		}

		/// <summary>Gets the logical path of the request.</summary>
		/// <returns>The logical path of the request.</returns>
		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x060015C7 RID: 5575 RVA: 0x00043099 File Offset: 0x00041299
		public string RequestUrl
		{
			get
			{
				return this._requestUrl;
			}
		}

		/// <summary>Gets the physical path of the Web request.</summary>
		/// <returns>The physical path of the request.</returns>
		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x000430A1 File Offset: 0x000412A1
		public string RequestPath
		{
			get
			{
				return this._requestPath;
			}
		}

		/// <summary>Gets the instance of the managed-code principal associated with the Web request.</summary>
		/// <returns>The <see cref="T:System.Security.Principal.IPrincipal" /> instance that is associated with the request event.</returns>
		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x000430A9 File Offset: 0x000412A9
		public IPrincipal Principal
		{
			get
			{
				return this._iprincipal;
			}
		}

		/// <summary>Gets the user host address. </summary>
		/// <returns>The user host address.</returns>
		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x000430B1 File Offset: 0x000412B1
		public string UserHostAddress
		{
			get
			{
				return this._userHostAddress;
			}
		}

		/// <summary>Gets a string that represents the Windows logon name of the user on whose behalf the code is being run.</summary>
		/// <returns>The Windows logon name of the user on whose behalf the code is being run.</returns>
		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x000430B9 File Offset: 0x000412B9
		public string ThreadAccountName
		{
			get
			{
				return this._accountName;
			}
		}

		/// <summary>Formats the Web-request information.</summary>
		/// <param name="formatter">The <see cref="T:System.Web.Management.WebEventFormatter" /> that contains the tab and indentation settings used to format the Web health event information.</param>
		// Token: 0x060015CC RID: 5580 RVA: 0x000430C4 File Offset: 0x000412C4
		public void FormatToString(WebEventFormatter formatter)
		{
			string text;
			string text2;
			bool flag;
			if (this.Principal == null)
			{
				text = string.Empty;
				text2 = string.Empty;
				flag = false;
			}
			else
			{
				IIdentity identity = this.Principal.Identity;
				text = identity.Name;
				flag = identity.IsAuthenticated;
				text2 = identity.AuthenticationType;
			}
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_request_url", this.RequestUrl));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_request_path", this.RequestPath));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_user_host_address", this.UserHostAddress));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_user", text));
			if (flag)
			{
				formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_is_authenticated"));
			}
			else
			{
				formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_is_not_authenticated"));
			}
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_authentication_type", text2));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_thread_account_name", this.ThreadAccountName));
		}

		// Token: 0x04001651 RID: 5713
		private string _requestUrl;

		// Token: 0x04001652 RID: 5714
		private string _requestPath;

		// Token: 0x04001653 RID: 5715
		private IPrincipal _iprincipal;

		// Token: 0x04001654 RID: 5716
		private string _userHostAddress;

		// Token: 0x04001655 RID: 5717
		private string _accountName;
	}
}
