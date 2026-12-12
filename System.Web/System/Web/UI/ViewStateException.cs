using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web.UI
{
	/// <summary>Represents the exception that is thrown when the view state cannot be loaded or validated. This class cannot be inherited.</summary>
	// Token: 0x0200032A RID: 810
	[Serializable]
	public sealed class ViewStateException : Exception, ISerializable
	{
		/// <summary>Gets debugging information about the HTTP request that resulted in a view-state exception.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the formatted message with information about the exception.</returns>
		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060025C2 RID: 9666 RVA: 0x0007C6B0 File Offset: 0x0007A8B0
		public override string Message
		{
			get
			{
				return this._message;
			}
		}

		/// <summary>Gets the IP address of the HTTP request that resulted in a view-state exception.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the remote IP address of the client.</returns>
		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x0007C6B8 File Offset: 0x0007A8B8
		public string RemoteAddress
		{
			get
			{
				return this._remoteAddr;
			}
		}

		/// <summary>Gets the port number of the HTTP request that resulted in a view-state exception.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the remote port number.</returns>
		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x060025C4 RID: 9668 RVA: 0x0007C6C0 File Offset: 0x0007A8C0
		public string RemotePort
		{
			get
			{
				return this._remotePort;
			}
		}

		/// <summary>Gets the browser type of the HTTP request that resulted in a view-state exception.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the user agent, which is typically the browser type.</returns>
		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x060025C5 RID: 9669 RVA: 0x0007C6C8 File Offset: 0x0007A8C8
		public string UserAgent
		{
			get
			{
				return this._userAgent;
			}
		}

		/// <summary>Gets the contents of the view-state string that, when read, caused the view-state exception.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the view-state values that caused the view-state exception.</returns>
		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x060025C6 RID: 9670 RVA: 0x0007C6D0 File Offset: 0x0007A8D0
		public string PersistedState
		{
			get
			{
				return this._persistedState;
			}
		}

		/// <summary>Gets the URL of the page that linked to the page where the view-state exception occurred.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the HTTP referrer.</returns>
		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x060025C7 RID: 9671 RVA: 0x0007C6D8 File Offset: 0x0007A8D8
		public string Referer
		{
			get
			{
				return this._referer;
			}
		}

		/// <summary>Gets the path of the HTTP request that resulted in a view-state exception.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the path from the request.</returns>
		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x060025C8 RID: 9672 RVA: 0x0007C6E0 File Offset: 0x0007A8E0
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		/// <summary>Gets a value indicating whether the client is currently connected to the server.</summary>
		/// <returns>
		///     <see langword="true" /> if the client is still connected to the server; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x060025C9 RID: 9673 RVA: 0x0007C6E8 File Offset: 0x0007A8E8
		public bool IsConnected
		{
			get
			{
				return this._isConnected;
			}
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x0007C6F0 File Offset: 0x0007A8F0
		private ViewStateException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ViewStateException" /> class. </summary>
		// Token: 0x060025CB RID: 9675 RVA: 0x0007C701 File Offset: 0x0007A901
		public ViewStateException()
		{
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x0007C701 File Offset: 0x0007A901
		private ViewStateException(string message)
		{
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x0007C701 File Offset: 0x0007A901
		private ViewStateException(string message, Exception e)
		{
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x0007C710 File Offset: 0x0007A910
		private ViewStateException(Exception innerException, string persistedState)
			: base(null, innerException)
		{
			this.Initialize(persistedState);
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x0007C728 File Offset: 0x0007A928
		private void Initialize(string persistedState)
		{
			this._persistedState = persistedState;
			HttpContext httpContext = HttpContext.Current;
			HttpRequest httpRequest = ((httpContext != null) ? httpContext.Request : null);
			HttpResponse httpResponse = ((httpContext != null) ? httpContext.Response : null);
			if (httpRequest == null || httpResponse == null || !HttpRuntime.HasAspNetHostingPermission(AspNetHostingPermissionLevel.Low))
			{
				this._message = this.ShortMessage;
				return;
			}
			this._isConnected = httpResponse.IsClientConnected;
			this._remoteAddr = httpRequest.ServerVariables["REMOTE_ADDR"];
			this._remotePort = httpRequest.ServerVariables["REMOTE_PORT"];
			this._userAgent = httpRequest.ServerVariables["HTTP_USER_AGENT"];
			this._referer = httpRequest.ServerVariables["HTTP_REFERER"];
			this._path = httpRequest.ServerVariables["PATH_INFO"];
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n\tClient IP: {0}\r\n\tPort: {1}\r\n\tReferer: {2}\r\n\tPath: {3}\r\n\tUser-Agent: {4}\r\n\tViewState: {5}", new object[] { this._remoteAddr, this._remotePort, this._referer, this._path, this._userAgent, this._persistedState });
			this._message = SR.GetString("ViewState_InvalidViewStatePlus", new object[] { text });
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ViewStateException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data. </param>
		/// <param name="context">The contextual information about the source or destination. </param>
		// Token: 0x060025D0 RID: 9680 RVA: 0x0007C85B File Offset: 0x0007AA5B
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x060025D1 RID: 9681 RVA: 0x0007C865 File Offset: 0x0007AA65
		internal string ShortMessage
		{
			get
			{
				return "ViewState_InvalidViewState";
			}
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x0007C86C File Offset: 0x0007AA6C
		private static string GetCorrectErrorPageMessage(ViewStateException vse, string message)
		{
			if (!vse.IsConnected)
			{
				return SR.GetString("ViewState_ClientDisconnected");
			}
			return SR.GetString(message);
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x0007C888 File Offset: 0x0007AA88
		private static void ThrowError(Exception inner, string persistedState, string errorPageMessage, bool macValidationError)
		{
			ViewStateException ex = new ViewStateException(inner, persistedState);
			ex._macValidationError = macValidationError;
			HttpException ex2 = new HttpException(ViewStateException.GetCorrectErrorPageMessage(ex, errorPageMessage), ex);
			ex2.SetFormatter(new UseLastUnhandledErrorFormatter(ex2));
			throw ex2;
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x0007C8BF File Offset: 0x0007AABF
		internal static void ThrowMacValidationError(Exception inner, string persistedState)
		{
			ViewStateException.ThrowError(inner, persistedState, "ViewState_AuthenticationFailed", true);
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x0007C8CE File Offset: 0x0007AACE
		internal static void ThrowViewStateError(Exception inner, string persistedState)
		{
			ViewStateException.ThrowError(inner, persistedState, "Invalid_ControlState", false);
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x0007C8E0 File Offset: 0x0007AAE0
		internal static bool IsMacValidationException(Exception e)
		{
			while (e != null)
			{
				ViewStateException ex = e as ViewStateException;
				if (ex != null && ex._macValidationError)
				{
					return true;
				}
				e = e.InnerException;
			}
			return false;
		}

		// Token: 0x04001D91 RID: 7569
		private const string _format = "\r\n\tClient IP: {0}\r\n\tPort: {1}\r\n\tReferer: {2}\r\n\tPath: {3}\r\n\tUser-Agent: {4}\r\n\tViewState: {5}";

		// Token: 0x04001D92 RID: 7570
		private bool _isConnected = true;

		// Token: 0x04001D93 RID: 7571
		private string _remoteAddr;

		// Token: 0x04001D94 RID: 7572
		private string _remotePort;

		// Token: 0x04001D95 RID: 7573
		private string _userAgent;

		// Token: 0x04001D96 RID: 7574
		private string _persistedState;

		// Token: 0x04001D97 RID: 7575
		private string _referer;

		// Token: 0x04001D98 RID: 7576
		private string _path;

		// Token: 0x04001D99 RID: 7577
		private string _message;

		// Token: 0x04001D9A RID: 7578
		internal bool _macValidationError;
	}
}
