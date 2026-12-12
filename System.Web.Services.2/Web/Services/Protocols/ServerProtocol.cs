using System;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Caching;

namespace System.Web.Services.Protocols
{
	/// <summary>The .NET Framework uses classes that are derived from the <see cref="T:System.Web.Services.Protocols.ServerProtocol" /> class to process XML Web service requests.</summary>
	// Token: 0x020000F5 RID: 245
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public abstract class ServerProtocol
	{
		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x0003C4B8 File Offset: 0x0003A6B8
		internal static object InternalSyncObject
		{
			get
			{
				if (ServerProtocol.s_InternalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref ServerProtocol.s_InternalSyncObject, obj, null);
				}
				return ServerProtocol.s_InternalSyncObject;
			}
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0003C4E4 File Offset: 0x0003A6E4
		internal void SetContext(Type type, HttpContext context, HttpRequest request, HttpResponse response)
		{
			PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
			this.type = type;
			this.context = context;
			this.request = request;
			this.response = response;
			this.Initialize();
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0003C510 File Offset: 0x0003A710
		internal virtual void CreateServerInstance()
		{
			this.target = Activator.CreateInstance(this.ServerType.Type);
			WebService webService = this.target as WebService;
			if (webService != null)
			{
				webService.SetContext(this.context);
			}
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0003C550 File Offset: 0x0003A750
		internal virtual void DisposeServerInstance()
		{
			if (this.target == null)
			{
				return;
			}
			IDisposable disposable = this.target as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
			this.target = null;
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpContext" /> object for the derived class.</summary>
		/// <returns>An <see cref="T:System.Web.HttpContext" /> object.</returns>
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x0003C582 File Offset: 0x0003A782
		protected internal HttpContext Context
		{
			get
			{
				return this.context;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpRequest" /> object for the derived class.</summary>
		/// <returns>An <see cref="T:System.Web.HttpRequest" /> object. </returns>
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x0003C58A File Offset: 0x0003A78A
		protected internal HttpRequest Request
		{
			get
			{
				return this.request;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpResponse" /> object for the derived class.</summary>
		/// <returns>An <see cref="T:System.Web.HttpResponse" /> object.</returns>
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x0003C592 File Offset: 0x0003A792
		protected internal HttpResponse Response
		{
			get
			{
				return this.response;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x0003C59A File Offset: 0x0003A79A
		internal Type Type
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>Gets the service object that is invoked.</summary>
		/// <returns>The service object that is invoked.</returns>
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x0003C5A2 File Offset: 0x0003A7A2
		protected internal virtual object Target
		{
			get
			{
				return this.target;
			}
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00007222 File Offset: 0x00005422
		internal virtual bool WriteException(Exception e, Stream outputStream)
		{
			return false;
		}

		// Token: 0x0600083A RID: 2106
		internal abstract bool Initialize();

		// Token: 0x0600083B RID: 2107
		internal abstract object[] ReadParameters();

		// Token: 0x0600083C RID: 2108
		internal abstract void WriteReturns(object[] returns, Stream outputStream);

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600083D RID: 2109
		internal abstract LogicalMethodInfo MethodInfo { get; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600083E RID: 2110
		internal abstract ServerType ServerType { get; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600083F RID: 2111
		internal abstract bool IsOneWay { get; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x00002BE8 File Offset: 0x00000DE8
		internal virtual Exception OnewayInitException
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x0003C5AA File Offset: 0x0003A7AA
		internal WebMethodAttribute MethodAttribute
		{
			get
			{
				if (this.methodAttr == null)
				{
					this.methodAttr = this.MethodInfo.MethodAttribute;
				}
				return this.methodAttr;
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0003C5CB File Offset: 0x0003A7CB
		internal string GenerateFaultString(Exception e)
		{
			return this.GenerateFaultString(e, false);
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0003C5D5 File Offset: 0x0003A7D5
		internal static void SetHttpResponseStatusCode(HttpResponse httpResponse, int statusCode)
		{
			httpResponse.TrySkipIisCustomErrors = true;
			httpResponse.StatusCode = statusCode;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0003C5E8 File Offset: 0x0003A7E8
		internal string GenerateFaultString(Exception e, bool htmlEscapeMessage)
		{
			bool flag = this.Context != null && !this.Context.IsCustomErrorEnabled;
			if (flag && !htmlEscapeMessage)
			{
				return e.ToString();
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (flag)
			{
				ServerProtocol.GenerateFaultString(e, stringBuilder);
			}
			else
			{
				for (Exception ex = e; ex != null; ex = ex.InnerException)
				{
					string text = (htmlEscapeMessage ? HttpUtility.HtmlEncode(ex.Message) : ex.Message);
					if (text.Length == 0)
					{
						text = e.GetType().Name;
					}
					stringBuilder.Append(text);
					if (ex.InnerException != null)
					{
						stringBuilder.Append(" ---> ");
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0003C68C File Offset: 0x0003A88C
		private static void GenerateFaultString(Exception e, StringBuilder builder)
		{
			builder.Append(e.GetType().FullName);
			if (e.Message != null && e.Message.Length > 0)
			{
				builder.Append(": ");
				builder.Append(HttpUtility.HtmlEncode(e.Message));
			}
			if (e.InnerException != null)
			{
				builder.Append(" ---> ");
				ServerProtocol.GenerateFaultString(e.InnerException, builder);
				builder.Append(Environment.NewLine);
				builder.Append("   ");
				builder.Append(Res.GetString("StackTraceEnd"));
			}
			if (e.StackTrace != null)
			{
				builder.Append(Environment.NewLine);
				builder.Append(e.StackTrace);
			}
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0003C749 File Offset: 0x0003A949
		internal void WriteOneWayResponse()
		{
			this.context.Response.ContentType = null;
			this.Response.StatusCode = 202;
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00036530 File Offset: 0x00034730
		private static string DefaultCreateCustomKeyForAspNetWebServiceMetadataCache(Type protocolType, Type serverType, string originalKey)
		{
			return originalKey;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0003C76C File Offset: 0x0003A96C
		private static ServerProtocol.CreateCustomKeyForAspNetWebServiceMetadataCache GetCreateCustomKeyForAspNetWebServiceMetadataCacheDelegate(Type serverType)
		{
			PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
			string text = "CreateCustomKeyForAspNetWebServiceMetadataCache-" + serverType.FullName;
			ServerProtocol.CreateCustomKeyForAspNetWebServiceMetadataCache createCustomKeyForAspNetWebServiceMetadataCache = (ServerProtocol.CreateCustomKeyForAspNetWebServiceMetadataCache)HttpRuntime.Cache.Get(text);
			if (createCustomKeyForAspNetWebServiceMetadataCache == null)
			{
				MethodInfo createKeyMethod = serverType.GetMethod("CreateCustomKeyForAspNetWebServiceMetadataCache", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.ExactBinding, null, new Type[]
				{
					typeof(Type),
					typeof(Type),
					typeof(string)
				}, null);
				if (createKeyMethod == null)
				{
					createCustomKeyForAspNetWebServiceMetadataCache = new ServerProtocol.CreateCustomKeyForAspNetWebServiceMetadataCache(ServerProtocol.DefaultCreateCustomKeyForAspNetWebServiceMetadataCache);
				}
				else
				{
					createCustomKeyForAspNetWebServiceMetadataCache = (Type pt, Type st, string originalString) => (string)createKeyMethod.Invoke(null, new object[] { pt, st, originalString });
				}
				HttpRuntime.Cache.Add(text, createCustomKeyForAspNetWebServiceMetadataCache, null, Cache.NoAbsoluteExpiration, Cache.NoSlidingExpiration, CacheItemPriority.NotRemovable, null);
			}
			return createCustomKeyForAspNetWebServiceMetadataCache;
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x0003C838 File Offset: 0x0003AA38
		private string CreateKey(Type protocolType, Type serverType, bool excludeSchemeHostPort = false, string keySuffix = null)
		{
			string fullName = protocolType.FullName;
			string fullName2 = serverType.FullName;
			string text = serverType.TypeHandle.Value.ToString();
			string text2 = (excludeSchemeHostPort ? this.Request.Url.AbsolutePath : this.Request.Url.GetLeftPart(UriPartial.Path));
			int num = fullName.Length + text2.Length + fullName2.Length + text.Length;
			StringBuilder stringBuilder = new StringBuilder(num);
			stringBuilder.Append(fullName);
			stringBuilder.Append(text2);
			stringBuilder.Append(fullName2);
			stringBuilder.Append(text);
			if (keySuffix != null)
			{
				stringBuilder.Append(keySuffix);
			}
			ServerProtocol.CreateCustomKeyForAspNetWebServiceMetadataCache createCustomKeyForAspNetWebServiceMetadataCacheDelegate = ServerProtocol.GetCreateCustomKeyForAspNetWebServiceMetadataCacheDelegate(serverType);
			return createCustomKeyForAspNetWebServiceMetadataCacheDelegate(protocolType, serverType, stringBuilder.ToString());
		}

		/// <summary>Stores a <see cref="T:System.Object" /> in the cache using a key that is created from the specified protocol type and server type.</summary>
		/// <param name="protocolType">A <see cref="T:System.Type" /> that is used to create the key to store <paramref name="value" /> in the cache.</param>
		/// <param name="serverType">A <see cref="T:System.Type" /> that is used to create the key to store <paramref name="value" /> in the cache.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to be stored in the cache.</param>
		// Token: 0x0600084A RID: 2122 RVA: 0x0003C903 File Offset: 0x0003AB03
		protected void AddToCache(Type protocolType, Type serverType, object value)
		{
			this.AddToCache(protocolType, serverType, value, false);
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0003C90F File Offset: 0x0003AB0F
		internal void AddToCache(Type protocolType, Type serverType, object value, bool excludeSchemeHostPort)
		{
			PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
			HttpRuntime.Cache.Insert(this.CreateKey(protocolType, serverType, excludeSchemeHostPort, null), value, null, Cache.NoAbsoluteExpiration, Cache.NoSlidingExpiration, CacheItemPriority.NotRemovable, null);
		}

		/// <summary>Retrieves the <see cref="T:System.Object" /> that is stored in the cache using the key that was created from the specified protocol type and server type.</summary>
		/// <param name="protocolType">A <see cref="T:System.Type" /> that is used to create the key to retrieve <paramref name="value" /> from the cache.</param>
		/// <param name="serverType">A <see cref="T:System.Type" /> that is used to create the key to retrieve <paramref name="value" /> from the cache.</param>
		/// <returns>The <see cref="T:System.Object" /> that is stored in the cache using the key that was created from <paramref name="protocolType" /> and <paramref name="serverType" />.</returns>
		// Token: 0x0600084C RID: 2124 RVA: 0x0003C939 File Offset: 0x0003AB39
		protected object GetFromCache(Type protocolType, Type serverType)
		{
			return this.GetFromCache(protocolType, serverType, false);
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0003C944 File Offset: 0x0003AB44
		internal object GetFromCache(Type protocolType, Type serverType, bool excludeSchemeHostPort)
		{
			PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
			return HttpRuntime.Cache.Get(this.CreateKey(protocolType, serverType, excludeSchemeHostPort, null));
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0003C960 File Offset: 0x0003AB60
		internal bool IsCacheUnderPressure(Type protocolType, Type serverType)
		{
			PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
			string text = this.CreateKey(protocolType, serverType, true, "CachePressure");
			ServerProtocol.ServerProtocolCachePressure serverProtocolCachePressure = (ServerProtocol.ServerProtocolCachePressure)HttpRuntime.Cache.Get(text);
			if (serverProtocolCachePressure != null)
			{
				return serverProtocolCachePressure.Pressure < 10 && Interlocked.Increment(ref serverProtocolCachePressure.Pressure) >= 10;
			}
			HttpRuntime.Cache.Insert(text, new ServerProtocol.ServerProtocolCachePressure
			{
				Pressure = 1
			}, null, Cache.NoAbsoluteExpiration, Cache.NoSlidingExpiration, CacheItemPriority.NotRemovable, null);
			return false;
		}

		// Token: 0x04000537 RID: 1335
		private Type type;

		// Token: 0x04000538 RID: 1336
		private HttpRequest request;

		// Token: 0x04000539 RID: 1337
		private HttpResponse response;

		// Token: 0x0400053A RID: 1338
		private HttpContext context;

		// Token: 0x0400053B RID: 1339
		private object target;

		// Token: 0x0400053C RID: 1340
		private WebMethodAttribute methodAttr;

		// Token: 0x0400053D RID: 1341
		private static object s_InternalSyncObject;

		// Token: 0x0200014F RID: 335
		// (Invoke) Token: 0x06000A73 RID: 2675
		private delegate string CreateCustomKeyForAspNetWebServiceMetadataCache(Type protocolType, Type serverType, string originalKey);

		// Token: 0x02000150 RID: 336
		private class ServerProtocolCachePressure
		{
			// Token: 0x04000661 RID: 1633
			public int Pressure;
		}
	}
}
