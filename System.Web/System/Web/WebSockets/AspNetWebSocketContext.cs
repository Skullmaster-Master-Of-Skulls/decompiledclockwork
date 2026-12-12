using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using System.Net.WebSockets;
using System.Security.Principal;
using System.Web.Caching;
using System.Web.Profile;

namespace System.Web.WebSockets
{
	/// <summary>Provides a base class that represents contextual details about an individual <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> request.</summary>
	// Token: 0x020001B9 RID: 441
	public abstract class AspNetWebSocketContext : WebSocketContext
	{
		/// <summary>Gets the anonymous-user identifier for the current <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection.</summary>
		/// <returns>The identifier for the anonymous user.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x060016AC RID: 5804 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string AnonymousID
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpApplicationState" /> object for the host ASP.NET application.</summary>
		/// <returns>A reference to the application state.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x060016AD RID: 5805 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpApplicationStateBase Application
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the root virtual path of the host ASP.NET application.</summary>
		/// <returns>The path of the application.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060016AE RID: 5806 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string ApplicationPath
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Caching.Cache" /> object for the current application domain.</summary>
		/// <returns>The cache object.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060016AF RID: 5807 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Cache Cache
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the certificate that a remote client issues in response to the server's request for the client's identity.</summary>
		/// <returns>A string that represents the binary stream of the certificate's content in ASN.1 format.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060016B0 RID: 5808 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpClientCertificate ClientCertificate
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the number of active WebSocket connections.</summary>
		/// <returns>The number of active WebSocket connections.</returns>
		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x060016B1 RID: 5809 RVA: 0x00047F35 File Offset: 0x00046135
		public static int ConnectionCount
		{
			get
			{
				return AspNetWebSocketManager.Current.ActiveSocketCount;
			}
		}

		/// <summary>Returns the <see cref="P:System.Web.WebSockets.AspNetWebSocketContext.Cookies" /> collection typed as a <see cref="T:System.Net.CookieCollection" /> for Windows applications that use cookies based on the <see cref="T:System.Net.Cookie" /> class (such as WCF server applications).</summary>
		/// <returns>The collection of cookies.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x060016B2 RID: 5810 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override CookieCollection CookieCollection
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the collection of cookies that was sent by a remote client in an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> message.</summary>
		/// <returns>The collection of cookies.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x060016B3 RID: 5811 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpCookieCollection Cookies
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the virtual path of the requested file.</summary>
		/// <returns>The virtual path.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x060016B4 RID: 5812 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string FilePath
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the collection of headers that was sent by a remote client.</summary>
		/// <returns>The collection of message headers.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060016B5 RID: 5813 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override NameValueCollection Headers
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets a value that indicates whether a message from a remote client has been authenticated.</summary>
		/// <returns>
		///     <see langword="true" /> if the message has been authenticated; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060016B6 RID: 5814 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override bool IsAuthenticated
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets a value that indicates whether the client is connected to the server.</summary>
		/// <returns>
		///     <see langword="true" /> if the client is connected; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060016B7 RID: 5815 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsClientConnected
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets a value that indicates whether the application that hosts the current <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection is running in ASP.NET debug mode.</summary>
		/// <returns>
		///     <see langword="true" /> if the application is in debug mode; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060016B8 RID: 5816 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsDebuggingEnabled
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets a value that indicates whether an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> message was sent from the local computer.</summary>
		/// <returns>
		///     <see langword="true" /> if the message is from the local computer; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x060016B9 RID: 5817 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override bool IsLocal
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets a value that indicates  whether the <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection uses the WebSocket Secure protocol (WSS).</summary>
		/// <returns>
		///     <see langword="true" /> if the connection uses WSS; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override bool IsSecureConnection
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a key/value collection that can be used to share data between a module and a handler during an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> request.</summary>
		/// <returns>The key/value collection.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x060016BB RID: 5819 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual IDictionary Items
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the security token for the current user.</summary>
		/// <returns>An object that provides identity information to IIS about the current user.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x060016BC RID: 5820 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual WindowsIdentity LogonUserIdentity
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the origin of the WebSocket connection.</summary>
		/// <returns>The origin of the WebSocket connection.</returns>
		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x060016BD RID: 5821 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override string Origin
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the virtual path of the requested resource.</summary>
		/// <returns>The virtual path.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x060016BE RID: 5822 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string Path
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets additional path information for a resource that has a URL extension.</summary>
		/// <returns>A string that contains additional path information for a resource.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x060016BF RID: 5823 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string PathInfo
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets an object that contains user profile data.</summary>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileBase" /> object if the application configuration file contains a definition for the profile's properties; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x060016C0 RID: 5824 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual ProfileBase Profile
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the collection of query string variables from an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> message that was sent by the client.</summary>
		/// <returns>The collection of query string variables that was sent by the client. For example, if the request URL is http://www.contoso.com/default.aspx?id=44, this property returns a collection that contains a single item whose value is id=44.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x060016C1 RID: 5825 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual NameValueCollection QueryString
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the portion of a URL that follows the website name in an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> message that was sent by the client.</summary>
		/// <returns>The part of the URL that follows the website name. For example, if the complete request URL is http://www.contoso.com/default.aspx?id=44, the value of this property is /default.aspx?id=44.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x060016C2 RID: 5826 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string RawUrl
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the original Uniform Resource Identifier (URI) of an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> message that was sent by the client.</summary>
		/// <returns>The original URI.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x060016C3 RID: 5827 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override Uri RequestUri
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the encrypted key that is sent in the handshake request to establish an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection.</summary>
		/// <returns>The encrypted key.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x060016C4 RID: 5828 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override string SecWebSocketKey
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets a list of application-level protocols (subprotocols) that a client can use to send messages using an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection.</summary>
		/// <returns>The list of subprotocols, separated by spaces.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x060016C5 RID: 5829 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override IEnumerable<string> SecWebSocketProtocols
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the version of the WebSocket protocol that an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection must use.</summary>
		/// <returns>The specified version of the WebSocket protocol.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x060016C6 RID: 5830 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override string SecWebSocketVersion
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpServerUtility" /> object that provides methods that are used in processing requests.</summary>
		/// <returns>The <see cref="T:System.Web.HttpServerUtility" /> object that provides methods that are used in processing requests.</returns>
		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x060016C7 RID: 5831 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpServerUtilityBase Server
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets a name/value collection of variables that provide information about the web server and about the current <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection.</summary>
		/// <returns>The collection of server variables.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x060016C8 RID: 5832 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual NameValueCollection ServerVariables
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the timestamp of an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> message that was sent by the client.</summary>
		/// <returns>The timestamp.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x060016C9 RID: 5833 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual DateTime Timestamp
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets unvalidated versions of one or more field values that are submitted in an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> message.</summary>
		/// <returns>The unvalidated values.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060016CA RID: 5834 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual UnvalidatedRequestValuesBase Unvalidated
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets a collection of URI data about the message that was sent by the client prior to the current message.</summary>
		/// <returns>The URI data.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Uri UrlReferrer
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets an object that represents the security context of the user for the current <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection.</summary>
		/// <returns>The security context of the user.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060016CC RID: 5836 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override IPrincipal User
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the name of the remote client.</summary>
		/// <returns>The browser name and version.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string UserAgent
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the IP address of the remote client.</summary>
		/// <returns>The IP address.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string UserHostAddress
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the DNS name of the remote client.</summary>
		/// <returns>The DNS name.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string UserHostName
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets the collection of language preferences for the remote client.</summary>
		/// <returns>The client language preferences.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060016D0 RID: 5840 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string[] UserLanguages
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets a reference to the current <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> instance.</summary>
		/// <returns>The current <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> instance.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override WebSocket WebSocket
		{
			get
			{
				throw new NotImplementedException();
			}
		}
	}
}
