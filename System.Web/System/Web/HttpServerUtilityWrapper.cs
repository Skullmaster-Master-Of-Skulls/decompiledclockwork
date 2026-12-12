using System;
using System.Collections.Specialized;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Web
{
	/// <summary>Encapsulates the HTTP intrinsic object that provides helper methods for processing Web requests.</summary>
	// Token: 0x02000033 RID: 51
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class HttpServerUtilityWrapper : HttpServerUtilityBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpServerUtilityWrapper" /> class.</summary>
		/// <param name="httpServerUtility">The object that this wrapper class provides access to.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="httpServerUtility" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000457 RID: 1111 RVA: 0x00005AB7 File Offset: 0x00003CB7
		public HttpServerUtilityWrapper(HttpServerUtility httpServerUtility)
		{
			if (httpServerUtility == null)
			{
				throw new ArgumentNullException("httpServerUtility");
			}
			this._httpServerUtility = httpServerUtility;
		}

		/// <summary>Returns the most recent exception.</summary>
		/// <returns>The previous exception that was thrown.</returns>
		// Token: 0x06000458 RID: 1112 RVA: 0x00005AD4 File Offset: 0x00003CD4
		public override Exception GetLastError()
		{
			return this._httpServerUtility.GetLastError();
		}

		/// <summary>Gets the server's computer name.</summary>
		/// <returns>The name of the server computer.</returns>
		/// <exception cref="T:System.Web.HttpException">The computer name cannot be found.</exception>
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00005AE1 File Offset: 0x00003CE1
		public override string MachineName
		{
			get
			{
				return this._httpServerUtility.MachineName;
			}
		}

		/// <summary>Gets or sets the request time-out value in seconds.</summary>
		/// <returns>The time-out value for requests.</returns>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> object is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The time-out period is <see langword="null" /> or otherwise cannot be set.</exception>
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00005AEE File Offset: 0x00003CEE
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00005AFB File Offset: 0x00003CFB
		public override int ScriptTimeout
		{
			get
			{
				return this._httpServerUtility.ScriptTimeout;
			}
			set
			{
				this._httpServerUtility.ScriptTimeout = value;
			}
		}

		/// <summary>Clears the most recent exception.</summary>
		// Token: 0x0600045C RID: 1116 RVA: 0x00005B09 File Offset: 0x00003D09
		public override void ClearError()
		{
			this._httpServerUtility.ClearError();
		}

		/// <summary>Creates a server instance of a COM object that is identified by the object's programmatic identifier (ProgID).</summary>
		/// <param name="progID">The class or type of object to create an instance of.</param>
		/// <returns>The new object.</returns>
		/// <exception cref="T:System.Web.HttpException">An instance of the object could not be created.</exception>
		// Token: 0x0600045D RID: 1117 RVA: 0x00005B16 File Offset: 0x00003D16
		public override object CreateObject(string progID)
		{
			return this._httpServerUtility.CreateObject(progID);
		}

		/// <summary>Creates a server instance of a COM object that is identified by the object's type.</summary>
		/// <param name="type">A type that represents the object to create.</param>
		/// <returns>The new object.</returns>
		// Token: 0x0600045E RID: 1118 RVA: 0x00005B24 File Offset: 0x00003D24
		public override object CreateObject(Type type)
		{
			return this._httpServerUtility.CreateObject(type);
		}

		/// <summary>Creates a server instance of a COM object that is identified by the object's class identifier (CLSID).</summary>
		/// <param name="clsid">The class identifier of the object to create an instance of.</param>
		/// <returns>The new object.</returns>
		/// <exception cref="T:System.Web.HttpException">An instance of the object cannot be created.</exception>
		// Token: 0x0600045F RID: 1119 RVA: 0x00005B32 File Offset: 0x00003D32
		public override object CreateObjectFromClsid(string clsid)
		{
			return this._httpServerUtility.CreateObjectFromClsid(clsid);
		}

		/// <summary>Executes the handler for the specified virtual path in the context of the current process.</summary>
		/// <param name="path">The URL of the handler to execute.</param>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> object is <see langword="null" />.- or -An error occurred when the handler specified by <paramref name="path" /> was executed.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />. - or -
		///         <paramref name="path" /> is not a virtual path.</exception>
		// Token: 0x06000460 RID: 1120 RVA: 0x00005B40 File Offset: 0x00003D40
		public override void Execute(string path)
		{
			this._httpServerUtility.Execute(path);
		}

		/// <summary>Executes the handler for the specified virtual path in the context of the current process, using a <see cref="T:System.IO.TextWriter" /> instance to capture output from the executed handler.</summary>
		/// <param name="path">The URL of the handler to execute. </param>
		/// <param name="writer">An object to capture the output. </param>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> is <see langword="null" />. - or -An error occurred when the handler specified by <paramref name="path" /> was executed.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />. - or -
		///         <paramref name="path" /> is not a virtual path. </exception>
		// Token: 0x06000461 RID: 1121 RVA: 0x00005B4E File Offset: 0x00003D4E
		public override void Execute(string path, TextWriter writer)
		{
			this._httpServerUtility.Execute(path, writer);
		}

		/// <summary>Executes the handler for the specified virtual path in the context of the current process and specifies whether to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</summary>
		/// <param name="path">The URL of the handler to execute. </param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> object is <see langword="null" />.- or -An error occurred when the handler specified by <paramref name="path" /> was executed.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />. - or -
		///         <paramref name="path" /> is not a virtual path. </exception>
		// Token: 0x06000462 RID: 1122 RVA: 0x00005B5D File Offset: 0x00003D5D
		public override void Execute(string path, bool preserveForm)
		{
			this._httpServerUtility.Execute(path, preserveForm);
		}

		/// <summary>Executes the handler for the specified virtual path in the context of the current request, using a <see cref="T:System.IO.TextWriter" /> instance to capture output from the page and a value that indicates whether to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</summary>
		/// <param name="path">The URL of the handler to execute.</param>
		/// <param name="writer">The object to capture the output.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> instance is <see langword="null" />. - or -
		///         <paramref name="path" /> ends with a period (.).- or -An error occurred when the handler specified by <paramref name="path" /> was executed.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="path" /> is not a virtual path.</exception>
		// Token: 0x06000463 RID: 1123 RVA: 0x00005B6C File Offset: 0x00003D6C
		public override void Execute(string path, TextWriter writer, bool preserveForm)
		{
			this._httpServerUtility.Execute(path, writer, preserveForm);
		}

		/// <summary>Executes the specified handler in the context of the current process, using a <see cref="T:System.IO.TextWriter" /> instance to capture output from the executed handler and a value that specifies whether to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</summary>
		/// <param name="handler">The HTTP handler that implements the interface to transfer the current request to.</param>
		/// <param name="writer">The object to capture the output.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <exception cref="T:System.Web.HttpException">An error occurred when the handler specified by <paramref name="handler" /> was executed.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="handler" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000464 RID: 1124 RVA: 0x00005B7C File Offset: 0x00003D7C
		public override void Execute(IHttpHandler handler, TextWriter writer, bool preserveForm)
		{
			this._httpServerUtility.Execute(handler, writer, preserveForm);
		}

		/// <summary>Decodes an HTML-encoded string and returns the decoded string.</summary>
		/// <param name="s">The HTML string to decode.</param>
		/// <returns>The decoded text.</returns>
		// Token: 0x06000465 RID: 1125 RVA: 0x00005B8C File Offset: 0x00003D8C
		public override string HtmlDecode(string s)
		{
			return this._httpServerUtility.HtmlDecode(s);
		}

		/// <summary>Decodes an HTML-encoded string and returns the results in a stream.</summary>
		/// <param name="s">The HTML string to decode.</param>
		/// <param name="output">The stream to contain the decoded string.</param>
		// Token: 0x06000466 RID: 1126 RVA: 0x00005B9A File Offset: 0x00003D9A
		public override void HtmlDecode(string s, TextWriter output)
		{
			this._httpServerUtility.HtmlDecode(s, output);
		}

		/// <summary>HTML-encodes a string and returns the encoded string.</summary>
		/// <param name="s">The string to encode.</param>
		/// <returns>The HTML-encoded text.</returns>
		// Token: 0x06000467 RID: 1127 RVA: 0x00005BA9 File Offset: 0x00003DA9
		public override string HtmlEncode(string s)
		{
			return this._httpServerUtility.HtmlEncode(s);
		}

		/// <summary>HTML-encodes a string and sends the resulting output to an output stream.</summary>
		/// <param name="s">The string to encode. </param>
		/// <param name="output">The stream to contain the encoded string.</param>
		// Token: 0x06000468 RID: 1128 RVA: 0x00005BB7 File Offset: 0x00003DB7
		public override void HtmlEncode(string s, TextWriter output)
		{
			this._httpServerUtility.HtmlEncode(s, output);
		}

		/// <summary>Returns the physical file path that corresponds to the specified virtual path on the Web server.</summary>
		/// <param name="path">The virtual path to get the physical path for.</param>
		/// <returns>The physical file path that corresponds to <paramref name="path" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> object is <see langword="null" />.</exception>
		// Token: 0x06000469 RID: 1129 RVA: 0x00005BC6 File Offset: 0x00003DC6
		public override string MapPath(string path)
		{
			return this._httpServerUtility.MapPath(path);
		}

		/// <summary>Terminates execution of the current page and starts execution of a different page or handler by using the specified URL and a value that specifies whether to clear the <see cref="P:System.Web.HttpRequestBase.QueryString" /> and <see cref="P:System.Web.HttpRequestBase.Form" /> collections.</summary>
		/// <param name="path">The URL of the page or handler to execute.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <exception cref="T:System.ApplicationException">The current page request is a callback.</exception>
		// Token: 0x0600046A RID: 1130 RVA: 0x00005BD4 File Offset: 0x00003DD4
		public override void Transfer(string path, bool preserveForm)
		{
			this._httpServerUtility.Transfer(path, preserveForm);
		}

		/// <summary>Terminates execution of the current process and starts execution of a page or handler that is specified with a URL.</summary>
		/// <param name="path">The URL of the page or handler to execute.</param>
		// Token: 0x0600046B RID: 1131 RVA: 0x00005BE3 File Offset: 0x00003DE3
		public override void Transfer(string path)
		{
			this._httpServerUtility.Transfer(path);
		}

		/// <summary>Terminates execution of the current process and starts execution of a new request, using a custom HTTP handler and a value that specifies whether to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</summary>
		/// <param name="handler">The HTTP handler to transfer the current request to.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <exception cref="T:System.ApplicationException">The current page request is a callback.</exception>
		// Token: 0x0600046C RID: 1132 RVA: 0x00005BF1 File Offset: 0x00003DF1
		public override void Transfer(IHttpHandler handler, bool preserveForm)
		{
			this._httpServerUtility.Transfer(handler, preserveForm);
		}

		/// <summary>Asynchronously executes the end point at the specified URL.</summary>
		/// <param name="path">The URL of the page or handler to execute.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">The request requires the integrated pipeline mode of IIS 7.0.</exception>
		/// <exception cref="T:System.Web.HttpException">The server is not available to handle the request.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="path" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="path" /> parameter is invalid.</exception>
		// Token: 0x0600046D RID: 1133 RVA: 0x00005C00 File Offset: 0x00003E00
		public override void TransferRequest(string path)
		{
			this._httpServerUtility.TransferRequest(path);
		}

		/// <summary>Asynchronously executes the endpoint at the specified URL and specifies whether to clear the <see cref="P:System.Web.HttpRequestBase.QueryString" /> and <see cref="P:System.Web.HttpRequestBase.Form" /> collections.</summary>
		/// <param name="path">The URL of the page to execute.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">The request requires the integrated pipeline mode of IIS 7.0.</exception>
		/// <exception cref="T:System.Web.HttpException">The server is not available to handle the request.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="path" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="path" /> parameter is invalid.</exception>
		// Token: 0x0600046E RID: 1134 RVA: 0x00005C0E File Offset: 0x00003E0E
		public override void TransferRequest(string path, bool preserveForm)
		{
			this._httpServerUtility.TransferRequest(path, preserveForm);
		}

		/// <summary>Asynchronously executes the endpoint at the specified URL by using the specified HTTP method and headers.</summary>
		/// <param name="path">The URL of the page or handler to execute.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <param name="method">The HTTP method (<see langword="GET" />, <see langword="POST" />, and so on) to use for the new request. If <see langword="null" />, the HTTP method of the original request is used.</param>
		/// <param name="headers">A collection of request headers for the new request.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">The request requires IIS 7.0 running in integrated mode.</exception>
		/// <exception cref="T:System.Web.HttpException">The server is not available to handle the request.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="path" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="path" /> parameter is invalid.</exception>
		// Token: 0x0600046F RID: 1135 RVA: 0x00005C1D File Offset: 0x00003E1D
		public override void TransferRequest(string path, bool preserveForm, string method, NameValueCollection headers)
		{
			this._httpServerUtility.TransferRequest(path, preserveForm, method, headers);
		}

		/// <summary>Performs an asynchronous execution of the specified URL using the specified HTTP method, headers, path, and options to preserve form values and preserve the user identity.</summary>
		/// <param name="path">The path.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <param name="method">The HTTP method to use in the new request.</param>
		/// <param name="headers">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> object that contains request headers for the new request.</param>
		/// <param name="preserveUser">
		///       <see langword="true" /> to preserve the user identity; otherwise, <see langword="false" />. Other overloads of this method call this method overload with the <paramref name="preserveUser" /> parameter set to <see langword="true" />.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">The request requires the integrated pipeline mode of IIS 7.0.</exception>
		/// <exception cref="T:System.Web.HttpException">The server is not available to handle the request.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="path" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="path" /> parameter is invalid.</exception>
		// Token: 0x06000470 RID: 1136 RVA: 0x00005C2F File Offset: 0x00003E2F
		public override void TransferRequest(string path, bool preserveForm, string method, NameValueCollection headers, bool preserveUser)
		{
			this._httpServerUtility.TransferRequest(path, preserveForm, method, headers, preserveUser);
		}

		/// <summary>Decodes a URL-encoded string and returns the decoded string.</summary>
		/// <param name="s">The string to decode.</param>
		/// <returns>The decoded text.</returns>
		// Token: 0x06000471 RID: 1137 RVA: 0x00005C43 File Offset: 0x00003E43
		public override string UrlDecode(string s)
		{
			return this._httpServerUtility.UrlDecode(s);
		}

		/// <summary>Decodes a URL-encoded string and sends the resulting output to a stream.</summary>
		/// <param name="s">The HTML string to decode.</param>
		/// <param name="output">The stream to contain the decoded string.</param>
		// Token: 0x06000472 RID: 1138 RVA: 0x00005C51 File Offset: 0x00003E51
		public override void UrlDecode(string s, TextWriter output)
		{
			this._httpServerUtility.UrlDecode(s, output);
		}

		/// <summary>URL-encodes a string and returns the encoded string.</summary>
		/// <param name="s">The text to URL-encode.</param>
		/// <returns>The URL-encoded text.</returns>
		// Token: 0x06000473 RID: 1139 RVA: 0x00005C60 File Offset: 0x00003E60
		public override string UrlEncode(string s)
		{
			return this._httpServerUtility.UrlEncode(s);
		}

		/// <summary>URL-encodes a string and sends the resulting output to a stream.</summary>
		/// <param name="s">The string to encode.</param>
		/// <param name="output">The stream to contain the encoded string.</param>
		// Token: 0x06000474 RID: 1140 RVA: 0x00005C6E File Offset: 0x00003E6E
		public override void UrlEncode(string s, TextWriter output)
		{
			this._httpServerUtility.UrlEncode(s, output);
		}

		/// <summary>URL-encodes the path section of a URL string.</summary>
		/// <param name="s">The string to URL-encode.</param>
		/// <returns>The URL-encoded text.</returns>
		// Token: 0x06000475 RID: 1141 RVA: 0x00005C7D File Offset: 0x00003E7D
		public override string UrlPathEncode(string s)
		{
			return this._httpServerUtility.UrlPathEncode(s);
		}

		/// <summary>Decodes a URL string token into an equivalent byte array by using base64 digits.</summary>
		/// <param name="input">The URL string token to decode.</param>
		/// <returns>The byte array that contains the decoded URL string token.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value of the <paramref name="input" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000476 RID: 1142 RVA: 0x00005C8B File Offset: 0x00003E8B
		public override byte[] UrlTokenDecode(string input)
		{
			return HttpServerUtility.UrlTokenDecode(input);
		}

		/// <summary>Encodes a byte array into an equivalent string representation by using base64 digits, which makes it usable for transmission on the URL.</summary>
		/// <param name="input">The byte array to encode.</param>
		/// <returns>The string that contains the encoded array if the length of <paramref name="input" /> is greater than 1; otherwise, an empty string ("").</returns>
		/// <exception cref="T:System.ArgumentNullException">The value of the <paramref name="input" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000477 RID: 1143 RVA: 0x00005C93 File Offset: 0x00003E93
		public override string UrlTokenEncode(byte[] input)
		{
			return HttpServerUtility.UrlTokenEncode(input);
		}

		// Token: 0x0400010F RID: 271
		private HttpServerUtility _httpServerUtility;
	}
}
