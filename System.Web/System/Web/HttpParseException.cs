using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web
{
	/// <summary>The exception that is thrown when a parse error occurs.</summary>
	// Token: 0x0200009B RID: 155
	[Serializable]
	public sealed class HttpParseException : HttpException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpParseException" /> class.</summary>
		// Token: 0x060009F5 RID: 2549 RVA: 0x00016C58 File Offset: 0x00014E58
		public HttpParseException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpParseException" /> class with a specified error message. </summary>
		/// <param name="message">The exception message to specify when the error occurs.</param>
		// Token: 0x060009F6 RID: 2550 RVA: 0x00016C60 File Offset: 0x00014E60
		public HttpParseException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpParseException" /> class with a specified error message and a reference to the inner. </summary>
		/// <param name="message">The exception message to specify when the error occurs.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x060009F7 RID: 2551 RVA: 0x00016CA3 File Offset: 0x00014EA3
		public HttpParseException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpParseException" /> class with specific information about the source code being compiled and the line number on which the exception occurred. </summary>
		/// <param name="message">The exception message to specify when the error occurs.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If <paramref name="innerException" /> is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		/// <param name="virtualPath">The virtual path for the exception.</param>
		/// <param name="sourceCode">The source code being compiled when the exception occurs.</param>
		/// <param name="line">The line number on which the exception occurred.</param>
		// Token: 0x060009F8 RID: 2552 RVA: 0x00016E70 File Offset: 0x00015070
		public HttpParseException(string message, Exception innerException, string virtualPath, string sourceCode, int line)
			: this(message, innerException, global::System.Web.VirtualPath.CreateAllowNull(virtualPath), sourceCode, line)
		{
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00016E84 File Offset: 0x00015084
		internal HttpParseException(string message, Exception innerException, VirtualPath virtualPath, string sourceCode, int line)
			: base(message, innerException)
		{
			this._virtualPath = virtualPath;
			this._line = line;
			string text;
			if (innerException != null)
			{
				text = innerException.Message;
			}
			else
			{
				text = message;
			}
			base.SetFormatter(new ParseErrorFormatter(this, global::System.Web.VirtualPath.GetVirtualPathString(virtualPath), sourceCode, line, text));
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00016ED0 File Offset: 0x000150D0
		private HttpParseException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._virtualPath = (VirtualPath)info.GetValue("_virtualPath", typeof(VirtualPath));
			this._line = info.GetInt32("_line");
			this._parserErrors = (ParserErrorCollection)info.GetValue("_parserErrors", typeof(ParserErrorCollection));
		}

		/// <summary>When overridden in a derived class, sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with information about the exception.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060009FB RID: 2555 RVA: 0x00016F36 File Offset: 0x00015136
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("_virtualPath", this._virtualPath);
			info.AddValue("_line", this._line);
			info.AddValue("_parserErrors", this._parserErrors);
		}

		/// <summary>Gets the name of the file being parsed when the error occurs.</summary>
		/// <returns>The physical path to the source file that is being parsed when the error occurs; otherwise, <see langword="null" />, if the physical path is <see langword="null" />.</returns>
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x00016F74 File Offset: 0x00015174
		public string FileName
		{
			get
			{
				string text = this._virtualPath.MapPathInternal();
				if (text == null)
				{
					return null;
				}
				InternalSecurityPermissions.PathDiscovery(text).Demand();
				return text;
			}
		}

		/// <summary>Gets the virtual path to source file that generated the error.</summary>
		/// <returns>The virtual path to the source file that generated the error.</returns>
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x00016F9E File Offset: 0x0001519E
		public string VirtualPath
		{
			get
			{
				return global::System.Web.VirtualPath.GetVirtualPathString(this._virtualPath);
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x00016FAB File Offset: 0x000151AB
		internal VirtualPath VirtualPathObject
		{
			get
			{
				return this._virtualPath;
			}
		}

		/// <summary>Gets the number of the line being parsed when the error occurs.</summary>
		/// <returns>The number of the line being parsed when the error occurs. This value is 1-based, not 0-based.</returns>
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x00016FB3 File Offset: 0x000151B3
		public int Line
		{
			get
			{
				return this._line;
			}
		}

		/// <summary>Gets the parser errors for the current exception.</summary>
		/// <returns>A collection of the parser errors for the current exception.</returns>
		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x00016FBC File Offset: 0x000151BC
		public ParserErrorCollection ParserErrors
		{
			get
			{
				if (this._parserErrors == null)
				{
					this._parserErrors = new ParserErrorCollection();
					ParserError parserError = new ParserError(this.Message, this._virtualPath, this._line);
					this._parserErrors.Add(parserError);
				}
				return this._parserErrors;
			}
		}

		// Token: 0x040003AC RID: 940
		private VirtualPath _virtualPath;

		// Token: 0x040003AD RID: 941
		private int _line;

		// Token: 0x040003AE RID: 942
		private ParserErrorCollection _parserErrors;
	}
}
