using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	/// <summary>Provides a simple implementation of the <see cref="T:System.Web.HttpWorkerRequest" /> abstract class that can be used to host ASP.NET applications outside an Internet Information Services (IIS) application. You can employ <see langword="SimpleWorkerRequest" /> directly or extend it.</summary>
	// Token: 0x020007E9 RID: 2025
	[ComVisible(false)]
	public class SimpleWorkerRequest : HttpWorkerRequest
	{
		// Token: 0x0600608E RID: 24718 RVA: 0x0014D7C0 File Offset: 0x0014B9C0
		private void ExtractPagePathInfo()
		{
			int num = this._page.IndexOf('/');
			if (num >= 0)
			{
				this._pathInfo = this._page.Substring(num);
				this._page = this._page.Substring(0, num);
			}
		}

		// Token: 0x0600608F RID: 24719 RVA: 0x0014D804 File Offset: 0x0014BA04
		private string GetPathInternal(bool includePathInfo)
		{
			string text = (this._appVirtPath.Equals("/") ? ("/" + this._page) : (this._appVirtPath + "/" + this._page));
			if (includePathInfo && this._pathInfo != null)
			{
				return text + this._pathInfo;
			}
			return text;
		}

		/// <summary>Returns the virtual path to the requested URI.</summary>
		/// <returns>The path to the requested URI.</returns>
		// Token: 0x06006090 RID: 24720 RVA: 0x0014D865 File Offset: 0x0014BA65
		public override string GetUriPath()
		{
			return this.GetPathInternal(true);
		}

		/// <summary>Returns the query string specified in the request URL.</summary>
		/// <returns>The request query string.</returns>
		// Token: 0x06006091 RID: 24721 RVA: 0x0014D86E File Offset: 0x0014BA6E
		public override string GetQueryString()
		{
			return this._queryString;
		}

		/// <summary>Returns the URL path contained in the header with the query string appended.</summary>
		/// <returns>The raw URL path of the request header.The returned URL is not normalized. Using the URL for access control, or security-sensitive decisions can expose your application to canonicalization security vulnerabilities.</returns>
		// Token: 0x06006092 RID: 24722 RVA: 0x0014D878 File Offset: 0x0014BA78
		public override string GetRawUrl()
		{
			string queryString = this.GetQueryString();
			if (!string.IsNullOrEmpty(queryString))
			{
				return this.GetPathInternal(true) + "?" + queryString;
			}
			return this.GetPathInternal(true);
		}

		/// <summary>Returns the HTTP request verb.</summary>
		/// <returns>The HTTP verb for this request.</returns>
		// Token: 0x06006093 RID: 24723 RVA: 0x0014D8AE File Offset: 0x0014BAAE
		public override string GetHttpVerbName()
		{
			return "GET";
		}

		/// <summary>Returns the HTTP version string of the request (for example, "HTTP/1.1").</summary>
		/// <returns>The HTTP version string returned in the request header.</returns>
		// Token: 0x06006094 RID: 24724 RVA: 0x0014D8B5 File Offset: 0x0014BAB5
		public override string GetHttpVersion()
		{
			return "HTTP/1.0";
		}

		/// <summary>Returns the IP address of the client.</summary>
		/// <returns>The client's IP address.</returns>
		// Token: 0x06006095 RID: 24725 RVA: 0x0014D8BC File Offset: 0x0014BABC
		public override string GetRemoteAddress()
		{
			return "127.0.0.1";
		}

		/// <summary>Returns the client's port number.</summary>
		/// <returns>The client's port number.</returns>
		// Token: 0x06006096 RID: 24726 RVA: 0x00007722 File Offset: 0x00005922
		public override int GetRemotePort()
		{
			return 0;
		}

		/// <summary>Returns the server IP address of the interface on which the request was received.</summary>
		/// <returns>The server IP address of the interface on which the request was received.</returns>
		// Token: 0x06006097 RID: 24727 RVA: 0x0014D8BC File Offset: 0x0014BABC
		public override string GetLocalAddress()
		{
			return "127.0.0.1";
		}

		/// <summary>Returns the port number on which the request was received.</summary>
		/// <returns>The server port number on which the request was received.</returns>
		// Token: 0x06006098 RID: 24728 RVA: 0x00031AFA File Offset: 0x0002FCFA
		public override int GetLocalPort()
		{
			return 80;
		}

		/// <summary>Returns the client's impersonation token.</summary>
		/// <returns>A value representing the client's impersonation token. The default is <see cref="F:System.IntPtr.Zero" />.</returns>
		// Token: 0x06006099 RID: 24729 RVA: 0x0002E582 File Offset: 0x0002C782
		public override IntPtr GetUserToken()
		{
			return IntPtr.Zero;
		}

		/// <summary>Returns the physical path to the requested URI.</summary>
		/// <returns>The physical path to the requested URI.</returns>
		// Token: 0x0600609A RID: 24730 RVA: 0x0014D8C3 File Offset: 0x0014BAC3
		public override string GetFilePath()
		{
			return this.GetPathInternal(false);
		}

		/// <summary>Returns the physical file path to the requested URI (and translates it from virtual path to physical path: for example, "/proj1/page.aspx" to "c:\dir\page.aspx") </summary>
		/// <returns>The translated physical file path to the requested URI.</returns>
		// Token: 0x0600609B RID: 24731 RVA: 0x0014D8CC File Offset: 0x0014BACC
		public override string GetFilePathTranslated()
		{
			string text = this._appPhysPath + this._page.Replace('/', '\\');
			InternalSecurityPermissions.PathDiscovery(text).Demand();
			return text;
		}

		/// <summary>Returns additional path information for a resource with a URL extension. That is, for the path /virdir/page.html/tail, the return value is /tail.</summary>
		/// <returns>Additional path information for a resource.</returns>
		// Token: 0x0600609C RID: 24732 RVA: 0x0014D900 File Offset: 0x0014BB00
		public override string GetPathInfo()
		{
			if (this._pathInfo == null)
			{
				return string.Empty;
			}
			return this._pathInfo;
		}

		/// <summary>Returns the virtual path to the currently executing server application.</summary>
		/// <returns>The virtual path of the current application.</returns>
		// Token: 0x0600609D RID: 24733 RVA: 0x0014D916 File Offset: 0x0014BB16
		public override string GetAppPath()
		{
			return this._appVirtPath;
		}

		/// <summary>Returns the UNC-translated path to the currently executing server application.</summary>
		/// <returns>The physical path of the current application.</returns>
		// Token: 0x0600609E RID: 24734 RVA: 0x0014D91E File Offset: 0x0014BB1E
		public override string GetAppPathTranslated()
		{
			InternalSecurityPermissions.PathDiscovery(this._appPhysPath).Demand();
			return this._appPhysPath;
		}

		/// <summary>Returns a single server variable from a dictionary of server variables associated with the request.</summary>
		/// <param name="name">The name of the requested server variable. </param>
		/// <returns>The requested server variable.</returns>
		// Token: 0x0600609F RID: 24735 RVA: 0x0002871A File Offset: 0x0002691A
		public override string GetServerVariable(string name)
		{
			return string.Empty;
		}

		/// <summary>Returns the physical path corresponding to the specified virtual path.</summary>
		/// <param name="path">The virtual path. </param>
		/// <returns>The physical path that corresponds to the virtual path specified in the <paramref name="path" /> parameter.</returns>
		// Token: 0x060060A0 RID: 24736 RVA: 0x0014D938 File Offset: 0x0014BB38
		public override string MapPath(string path)
		{
			if (!this._hasRuntimeInfo)
			{
				return null;
			}
			string text = null;
			string text2 = this._appPhysPath.Substring(0, this._appPhysPath.Length - 1);
			if (string.IsNullOrEmpty(path) || path.Equals("/"))
			{
				text = text2;
			}
			if (StringUtil.StringStartsWith(path, this._appVirtPath))
			{
				text = text2 + path.Substring(this._appVirtPath.Length).Replace('/', '\\');
			}
			InternalSecurityPermissions.PathDiscovery(text).Demand();
			return text;
		}

		/// <summary>Gets the full physical path to the Machine.config file.</summary>
		/// <returns>The physical path to the Machine.config file.</returns>
		// Token: 0x17001B84 RID: 7044
		// (get) Token: 0x060060A1 RID: 24737 RVA: 0x0014D9C0 File Offset: 0x0014BBC0
		public override string MachineConfigPath
		{
			get
			{
				if (this._hasRuntimeInfo)
				{
					string machineConfigurationFilePath = HttpConfigurationSystem.MachineConfigurationFilePath;
					InternalSecurityPermissions.PathDiscovery(machineConfigurationFilePath).Demand();
					return machineConfigurationFilePath;
				}
				return null;
			}
		}

		/// <summary>Gets the full physical path to the root Web.config file.</summary>
		/// <returns>The physical path to the root Web.config file.</returns>
		// Token: 0x17001B85 RID: 7045
		// (get) Token: 0x060060A2 RID: 24738 RVA: 0x0014D9EC File Offset: 0x0014BBEC
		public override string RootWebConfigPath
		{
			get
			{
				if (this._hasRuntimeInfo)
				{
					string rootWebConfigurationFilePath = HttpConfigurationSystem.RootWebConfigurationFilePath;
					InternalSecurityPermissions.PathDiscovery(rootWebConfigurationFilePath).Demand();
					return rootWebConfigurationFilePath;
				}
				return null;
			}
		}

		/// <summary>Gets the physical path to the directory where the ASP.NET binaries are installed.</summary>
		/// <returns>The physical directory to the ASP.NET binary files.</returns>
		// Token: 0x17001B86 RID: 7046
		// (get) Token: 0x060060A3 RID: 24739 RVA: 0x0014DA15 File Offset: 0x0014BC15
		public override string MachineInstallDirectory
		{
			get
			{
				if (this._hasRuntimeInfo)
				{
					InternalSecurityPermissions.PathDiscovery(this._installDir).Demand();
					return this._installDir;
				}
				return null;
			}
		}

		/// <summary>Specifies the HTTP status code and status description of the response; for example, SendStatus(200, "Ok").</summary>
		/// <param name="statusCode">The status code to send </param>
		/// <param name="statusDescription">The status description to send. </param>
		// Token: 0x060060A4 RID: 24740 RVA: 0x00006164 File Offset: 0x00004364
		public override void SendStatus(int statusCode, string statusDescription)
		{
		}

		/// <summary>Adds a standard HTTP header to the response.</summary>
		/// <param name="index">The header index. For example, <see cref="F:System.Web.HttpWorkerRequest.HeaderContentLength" />. </param>
		/// <param name="value">The header value. </param>
		// Token: 0x060060A5 RID: 24741 RVA: 0x00006164 File Offset: 0x00004364
		public override void SendKnownResponseHeader(int index, string value)
		{
		}

		/// <summary>Adds a nonstandard HTTP header to the response.</summary>
		/// <param name="name">The name of the header to send.</param>
		/// <param name="value">The value of the header.</param>
		// Token: 0x060060A6 RID: 24742 RVA: 0x00006164 File Offset: 0x00004364
		public override void SendUnknownResponseHeader(string name, string value)
		{
		}

		/// <summary>Adds the contents of a byte array to the response and specifies the number of bytes to send.</summary>
		/// <param name="data">The byte array to send. </param>
		/// <param name="length">The number of bytes to send. </param>
		// Token: 0x060060A7 RID: 24743 RVA: 0x0014DA37 File Offset: 0x0014BC37
		public override void SendResponseFromMemory(byte[] data, int length)
		{
			this._output.Write(Encoding.Default.GetChars(data, 0, length));
		}

		/// <summary>Adds the contents of the file with the specified name to the response and specifies the starting position in the file and the number of bytes to send.</summary>
		/// <param name="filename">The name of the file to send. </param>
		/// <param name="offset">The starting position in the file. </param>
		/// <param name="length">The number of bytes to send. </param>
		// Token: 0x060060A8 RID: 24744 RVA: 0x00006164 File Offset: 0x00004364
		public override void SendResponseFromFile(string filename, long offset, long length)
		{
		}

		/// <summary>Adds the contents of the file with the specified handle to the response and specifies the starting position in the file and the number of bytes to send.</summary>
		/// <param name="handle">The handle of the file to send. </param>
		/// <param name="offset">The starting position in the file. </param>
		/// <param name="length">The number of bytes to send. </param>
		// Token: 0x060060A9 RID: 24745 RVA: 0x00006164 File Offset: 0x00004364
		public override void SendResponseFromFile(IntPtr handle, long offset, long length)
		{
		}

		/// <summary>Sends all pending response data to the client.</summary>
		/// <param name="finalFlush">
		///       <see langword="true" /> if this is the last time response data will be flushed; otherwise, <see langword="false" />. </param>
		// Token: 0x060060AA RID: 24746 RVA: 0x00006164 File Offset: 0x00004364
		public override void FlushResponse(bool finalFlush)
		{
		}

		/// <summary>Notifies the <see cref="T:System.Web.HttpWorkerRequest" /> that request processing for the current request is complete.</summary>
		// Token: 0x060060AB RID: 24747 RVA: 0x00006164 File Offset: 0x00004364
		public override void EndOfRequest()
		{
		}

		// Token: 0x060060AC RID: 24748 RVA: 0x0014DA51 File Offset: 0x0014BC51
		internal override void UpdateInitialCounters()
		{
			PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.REQUESTS_CURRENT);
			PerfCounters.IncrementCounter(AppPerfCounter.REQUESTS_TOTAL);
		}

		// Token: 0x060060AD RID: 24749 RVA: 0x0014DA61 File Offset: 0x0014BC61
		internal override void UpdateResponseCounters(bool finalFlush, int bytesOut)
		{
			if (HttpRuntime.UseIntegratedPipeline)
			{
				return;
			}
			if (finalFlush)
			{
				PerfCounters.DecrementGlobalCounter(GlobalPerfCounter.REQUESTS_CURRENT);
				PerfCounters.DecrementCounter(AppPerfCounter.REQUESTS_EXECUTING);
			}
			if (bytesOut > 0)
			{
				PerfCounters.IncrementCounterEx(AppPerfCounter.REQUEST_BYTES_OUT, bytesOut);
			}
		}

		// Token: 0x060060AE RID: 24750 RVA: 0x0014DA88 File Offset: 0x0014BC88
		internal override void UpdateRequestCounters(int bytesIn)
		{
			if (HttpRuntime.UseIntegratedPipeline)
			{
				return;
			}
			if (bytesIn > 0)
			{
				PerfCounters.IncrementCounterEx(AppPerfCounter.REQUEST_BYTES_IN, bytesIn);
			}
		}

		// Token: 0x060060AF RID: 24751 RVA: 0x0014DA9E File Offset: 0x0014BC9E
		private SimpleWorkerRequest()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Hosting.SimpleWorkerRequest" /> class when the target application domain has been created using the <see cref="M:System.Web.Hosting.ApplicationHost.CreateApplicationHost(System.Type,System.String,System.String)" /> method.</summary>
		/// <param name="page">The page to be requested (or the virtual path to the page, relative to the application directory). </param>
		/// <param name="query">The text of the query string. </param>
		/// <param name="output">A <see cref="T:System.IO.TextWriter" /> that captures output from the response </param>
		// Token: 0x060060B0 RID: 24752 RVA: 0x0014DAA8 File Offset: 0x0014BCA8
		public SimpleWorkerRequest(string page, string query, TextWriter output)
			: this()
		{
			this._queryString = query;
			this._output = output;
			this._page = page;
			this.ExtractPagePathInfo();
			this._appPhysPath = Thread.GetDomain().GetData(".appPath").ToString();
			this._appVirtPath = Thread.GetDomain().GetData(".appVPath").ToString();
			this._installDir = HttpRuntime.AspInstallDirectoryInternal;
			this._hasRuntimeInfo = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Hosting.SimpleWorkerRequest" /> class for use in an arbitrary application domain, when the user code creates an <see cref="T:System.Web.HttpContext" /> (passing the <see langword="SimpleWorkerRequest" /> as an argument to the <see langword="HttpContext" /> constructor).</summary>
		/// <param name="appVirtualDir">The virtual path to the application directory; for example, "/app". </param>
		/// <param name="appPhysicalDir">The physical path to the application directory; for example, "c:\app". </param>
		/// <param name="page">The virtual path for the request (relative to the application directory). </param>
		/// <param name="query">The text of the query string. </param>
		/// <param name="output">A <see cref="T:System.IO.TextWriter" /> that captures the output from the response. </param>
		/// <exception cref="T:System.Web.HttpException">The <paramref name="appVirtualDir" /> parameter cannot be overridden in this context.</exception>
		// Token: 0x060060B1 RID: 24753 RVA: 0x0014DB1C File Offset: 0x0014BD1C
		public SimpleWorkerRequest(string appVirtualDir, string appPhysicalDir, string page, string query, TextWriter output)
			: this()
		{
			if (Thread.GetDomain().GetData(".appPath") != null)
			{
				throw new HttpException(SR.GetString("Wrong_SimpleWorkerRequest"));
			}
			this._appVirtPath = appVirtualDir;
			this._appPhysPath = appPhysicalDir;
			this._queryString = query;
			this._output = output;
			this._page = page;
			this.ExtractPagePathInfo();
			if (!StringUtil.StringEndsWith(this._appPhysPath, '\\'))
			{
				this._appPhysPath += "\\";
			}
			this._hasRuntimeInfo = false;
		}

		// Token: 0x0400325C RID: 12892
		private bool _hasRuntimeInfo;

		// Token: 0x0400325D RID: 12893
		private string _appVirtPath;

		// Token: 0x0400325E RID: 12894
		private string _appPhysPath;

		// Token: 0x0400325F RID: 12895
		private string _page;

		// Token: 0x04003260 RID: 12896
		private string _pathInfo;

		// Token: 0x04003261 RID: 12897
		private string _queryString;

		// Token: 0x04003262 RID: 12898
		private TextWriter _output;

		// Token: 0x04003263 RID: 12899
		private string _installDir;
	}
}
