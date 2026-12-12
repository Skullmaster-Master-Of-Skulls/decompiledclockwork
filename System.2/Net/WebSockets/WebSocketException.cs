using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net.WebSockets
{
	/// <summary>Represents an exception that occurred when performing an operation on a WebSocket connection.</summary>
	// Token: 0x02000236 RID: 566
	[Serializable]
	public sealed class WebSocketException : Win32Exception
	{
		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		// Token: 0x06001525 RID: 5413 RVA: 0x0006E6AD File Offset: 0x0006C8AD
		public WebSocketException()
			: this(Marshal.GetLastWin32Error())
		{
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="error">The error from the WebSocketError enumeration.</param>
		// Token: 0x06001526 RID: 5414 RVA: 0x0006E6BA File Offset: 0x0006C8BA
		public WebSocketException(WebSocketError error)
			: this(error, WebSocketException.GetErrorMessage(error))
		{
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="error">The error from the WebSocketError enumeration.</param>
		/// <param name="message">The description of the error.</param>
		// Token: 0x06001527 RID: 5415 RVA: 0x0006E6C9 File Offset: 0x0006C8C9
		public WebSocketException(WebSocketError error, string message)
			: base(message)
		{
			this.m_WebSocketErrorCode = error;
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="error">The error from the WebSocketError enumeration.</param>
		/// <param name="innerException">Indicates the previous exception that led to the current exception.</param>
		// Token: 0x06001528 RID: 5416 RVA: 0x0006E6D9 File Offset: 0x0006C8D9
		public WebSocketException(WebSocketError error, Exception innerException)
			: this(error, WebSocketException.GetErrorMessage(error), innerException)
		{
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="error">The error from the WebSocketError enumeration.</param>
		/// <param name="message">The description of the error.</param>
		/// <param name="innerException">Indicates the previous exception that led to the current exception.</param>
		// Token: 0x06001529 RID: 5417 RVA: 0x0006E6E9 File Offset: 0x0006C8E9
		public WebSocketException(WebSocketError error, string message, Exception innerException)
			: base(message, innerException)
		{
			this.m_WebSocketErrorCode = error;
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="nativeError">The native error code for the exception.</param>
		// Token: 0x0600152A RID: 5418 RVA: 0x0006E6FA File Offset: 0x0006C8FA
		public WebSocketException(int nativeError)
			: base(nativeError)
		{
			this.m_WebSocketErrorCode = ((!WebSocketProtocolComponent.Succeeded(nativeError)) ? WebSocketError.NativeError : WebSocketError.Success);
			this.SetErrorCodeOnError(nativeError);
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="nativeError">The native error code for the exception.</param>
		/// <param name="message">The description of the error.</param>
		// Token: 0x0600152B RID: 5419 RVA: 0x0006E71C File Offset: 0x0006C91C
		public WebSocketException(int nativeError, string message)
			: base(nativeError, message)
		{
			this.m_WebSocketErrorCode = ((!WebSocketProtocolComponent.Succeeded(nativeError)) ? WebSocketError.NativeError : WebSocketError.Success);
			this.SetErrorCodeOnError(nativeError);
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="nativeError">The native error code for the exception.</param>
		/// <param name="innerException">Indicates the previous exception that led to the current exception.</param>
		// Token: 0x0600152C RID: 5420 RVA: 0x0006E73F File Offset: 0x0006C93F
		public WebSocketException(int nativeError, Exception innerException)
			: base(SR.GetString("net_WebSockets_Generic"), innerException)
		{
			this.m_WebSocketErrorCode = ((!WebSocketProtocolComponent.Succeeded(nativeError)) ? WebSocketError.NativeError : WebSocketError.Success);
			this.SetErrorCodeOnError(nativeError);
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="error">The error from the WebSocketError enumeration.</param>
		/// <param name="nativeError">The native error code for the exception.</param>
		// Token: 0x0600152D RID: 5421 RVA: 0x0006E76B File Offset: 0x0006C96B
		public WebSocketException(WebSocketError error, int nativeError)
			: this(error, nativeError, WebSocketException.GetErrorMessage(error))
		{
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="error">The error from the WebSocketError enumeration.</param>
		/// <param name="nativeError">The native error code for the exception.</param>
		/// <param name="message">The description of the error.</param>
		// Token: 0x0600152E RID: 5422 RVA: 0x0006E77B File Offset: 0x0006C97B
		public WebSocketException(WebSocketError error, int nativeError, string message)
			: base(message)
		{
			this.m_WebSocketErrorCode = error;
			this.SetErrorCodeOnError(nativeError);
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="error">The error from the WebSocketError enumeration.</param>
		/// <param name="nativeError">The native error code for the exception.</param>
		/// <param name="innerException">Indicates the previous exception that led to the current exception.</param>
		// Token: 0x0600152F RID: 5423 RVA: 0x0006E792 File Offset: 0x0006C992
		public WebSocketException(WebSocketError error, int nativeError, Exception innerException)
			: this(error, nativeError, WebSocketException.GetErrorMessage(error), innerException)
		{
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="error">The error from the WebSocketError enumeration.</param>
		/// <param name="nativeError">The native error code for the exception.</param>
		/// <param name="message">The description of the error.</param>
		/// <param name="innerException">Indicates the previous exception that led to the current exception.</param>
		// Token: 0x06001530 RID: 5424 RVA: 0x0006E7A3 File Offset: 0x0006C9A3
		public WebSocketException(WebSocketError error, int nativeError, string message, Exception innerException)
			: base(message, innerException)
		{
			this.m_WebSocketErrorCode = error;
			this.SetErrorCodeOnError(nativeError);
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="message">The description of the error.</param>
		// Token: 0x06001531 RID: 5425 RVA: 0x0006E7BC File Offset: 0x0006C9BC
		public WebSocketException(string message)
			: base(message)
		{
		}

		/// <summary>Creates an instance of the <see cref="T:System.Net.WebSockets.WebSocketException" /> class.</summary>
		/// <param name="message">The description of the error.</param>
		/// <param name="innerException">Indicates the previous exception that led to the current exception.</param>
		// Token: 0x06001532 RID: 5426 RVA: 0x0006E7C5 File Offset: 0x0006C9C5
		public WebSocketException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x0006E7CF File Offset: 0x0006C9CF
		private WebSocketException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}

		/// <summary>The native error code for the exception that occurred.</summary>
		/// <returns>Returns <see cref="T:System.Int32" />.</returns>
		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001534 RID: 5428 RVA: 0x0006E7D9 File Offset: 0x0006C9D9
		public override int ErrorCode
		{
			get
			{
				return base.NativeErrorCode;
			}
		}

		/// <summary>Returns a WebSocketError indicating the type of error that occurred.</summary>
		/// <returns>Returns <see cref="T:System.Net.WebSockets.WebSocketError" />.</returns>
		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001535 RID: 5429 RVA: 0x0006E7E1 File Offset: 0x0006C9E1
		public WebSocketError WebSocketErrorCode
		{
			get
			{
				return this.m_WebSocketErrorCode;
			}
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x0006E7EC File Offset: 0x0006C9EC
		private static string GetErrorMessage(WebSocketError error)
		{
			switch (error)
			{
			case WebSocketError.InvalidMessageType:
				return SR.GetString("net_WebSockets_InvalidMessageType_Generic", new object[]
				{
					typeof(WebSocket).Name + "CloseAsync",
					typeof(WebSocket).Name + "CloseOutputAsync"
				});
			case WebSocketError.Faulted:
				return SR.GetString("net_Websockets_WebSocketBaseFaulted");
			case WebSocketError.NotAWebSocket:
				return SR.GetString("net_WebSockets_NotAWebSocket_Generic");
			case WebSocketError.UnsupportedVersion:
				return SR.GetString("net_WebSockets_UnsupportedWebSocketVersion_Generic");
			case WebSocketError.UnsupportedProtocol:
				return SR.GetString("net_WebSockets_UnsupportedProtocol_Generic");
			case WebSocketError.HeaderError:
				return SR.GetString("net_WebSockets_HeaderError_Generic");
			case WebSocketError.ConnectionClosedPrematurely:
				return SR.GetString("net_WebSockets_ConnectionClosedPrematurely_Generic");
			case WebSocketError.InvalidState:
				return SR.GetString("net_WebSockets_InvalidState_Generic");
			}
			return SR.GetString("net_WebSockets_Generic");
		}

		/// <summary>Sets the SerializationInfo object with the file name and line number where the exception occurred.</summary>
		/// <param name="info">A SerializationInfo object.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x06001537 RID: 5431 RVA: 0x0006E8CA File Offset: 0x0006CACA
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("WebSocketErrorCode", this.m_WebSocketErrorCode);
			base.GetObjectData(info, context);
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x0006E8F8 File Offset: 0x0006CAF8
		private void SetErrorCodeOnError(int nativeError)
		{
			if (!WebSocketProtocolComponent.Succeeded(nativeError))
			{
				base.HResult = nativeError;
			}
		}

		// Token: 0x04001691 RID: 5777
		private WebSocketError m_WebSocketErrorCode;
	}
}
