using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Routing;
using Microsoft.Owin.Host.SystemWeb.IntegratedPipeline;

namespace Microsoft.Owin.Host.SystemWeb.CallEnvironment
{
	// Token: 0x02000022 RID: 34
	[GeneratedCode("TextTemplatingFileGenerator", "")]
	internal sealed class AspNetDictionary : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x000058A5 File Offset: 0x00003AA5
		internal AspNetDictionary(AspNetDictionary.IPropertySource propertySource)
		{
			this._propertySource = propertySource;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x000058E3 File Offset: 0x00003AE3
		internal IDictionary<string, object> Extra
		{
			get
			{
				return this._extra;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x000058EB File Offset: 0x00003AEB
		private IDictionary<string, object> StrongExtra
		{
			get
			{
				if (this._extra == AspNetDictionary.WeakNilEnvironment)
				{
					Interlocked.CompareExchange<IDictionary<string, object>>(ref this._extra, new Dictionary<string, object>(), AspNetDictionary.WeakNilEnvironment);
				}
				return this._extra;
			}
		}

		// Token: 0x17000033 RID: 51
		object IDictionary<string, object>.this[string key]
		{
			get
			{
				object obj;
				if (!this.PropertiesTryGetValue(key, out obj))
				{
					return this.Extra[key];
				}
				return obj;
			}
			set
			{
				if (!this.PropertiesTrySetValue(key, value))
				{
					this.StrongExtra[key] = value;
				}
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00005957 File Offset: 0x00003B57
		void IDictionary<string, object>.Add(string key, object value)
		{
			if (!this.PropertiesTrySetValue(key, value))
			{
				this.StrongExtra.Add(key, value);
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005970 File Offset: 0x00003B70
		bool IDictionary<string, object>.ContainsKey(string key)
		{
			return this.PropertiesContainsKey(key) || this.Extra.ContainsKey(key);
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00005989 File Offset: 0x00003B89
		ICollection<string> IDictionary<string, object>.Keys
		{
			get
			{
				return this.PropertiesKeys().Concat<string>(this.Extra.Keys).ToArray<string>();
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000059A6 File Offset: 0x00003BA6
		bool IDictionary<string, object>.Remove(string key)
		{
			return this.PropertiesTryRemove(key) || this.Extra.Remove(key);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000059BF File Offset: 0x00003BBF
		public bool TryGetValue(string key, out object value)
		{
			return this.PropertiesTryGetValue(key, out value) || this.Extra.TryGetValue(key, out value);
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000059DA File Offset: 0x00003BDA
		ICollection<object> IDictionary<string, object>.Values
		{
			get
			{
				return this.PropertiesValues().Concat<object>(this.Extra.Values).ToArray<object>();
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000059F7 File Offset: 0x00003BF7
		void ICollection<KeyValuePair<string, object>>.Add(KeyValuePair<string, object> item)
		{
			((IDictionary<string, object>)this).Add(item.Key, item.Value);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00005A10 File Offset: 0x00003C10
		void ICollection<KeyValuePair<string, object>>.Clear()
		{
			foreach (string text in this.PropertiesKeys())
			{
				this.PropertiesTryRemove(text);
			}
			this.Extra.Clear();
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00005A6C File Offset: 0x00003C6C
		bool ICollection<KeyValuePair<string, object>>.Contains(KeyValuePair<string, object> item)
		{
			object obj;
			return ((IDictionary<string, object>)this).TryGetValue(item.Key, out obj) && object.Equals(obj, item.Value);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00005A99 File Offset: 0x00003C99
		void ICollection<KeyValuePair<string, object>>.CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			this.PropertiesEnumerable().Concat<KeyValuePair<string, object>>(this.Extra).ToArray<KeyValuePair<string, object>>()
				.CopyTo(array, arrayIndex);
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00005AB8 File Offset: 0x00003CB8
		int ICollection<KeyValuePair<string, object>>.Count
		{
			get
			{
				return this.PropertiesKeys().Count<string>() + this.Extra.Count;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00005AD1 File Offset: 0x00003CD1
		bool ICollection<KeyValuePair<string, object>>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00005AD4 File Offset: 0x00003CD4
		bool ICollection<KeyValuePair<string, object>>.Remove(KeyValuePair<string, object> item)
		{
			return ((ICollection<KeyValuePair<string, object>>)this).Contains(item) && ((IDictionary<string, object>)this).Remove(item.Key);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00005AEE File Offset: 0x00003CEE
		IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
		{
			return this.PropertiesEnumerable().Concat<KeyValuePair<string, object>>(this.Extra).GetEnumerator();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00005B06 File Offset: 0x00003D06
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, object>>)this).GetEnumerator();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00005B10 File Offset: 0x00003D10
		private bool InitPropertyDisableRequestBuffering()
		{
			if (!this._propertySource.TryGetDisableRequestBuffering(ref this._DisableRequestBuffering))
			{
				this._flag0 &= 4294965247U;
				this._initFlag0 &= 4294965247U;
				return false;
			}
			this._initFlag0 &= 4294965247U;
			return true;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00005B6C File Offset: 0x00003D6C
		private bool InitPropertyHostAppMode()
		{
			if (!this._propertySource.TryGetHostAppMode(ref this._HostAppMode))
			{
				this._flag0 &= 4294443007U;
				this._initFlag0 &= 4294443007U;
				return false;
			}
			this._initFlag0 &= 4294443007U;
			return true;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00005BC8 File Offset: 0x00003DC8
		private bool InitPropertyClientCert()
		{
			if (!this._propertySource.TryGetClientCert(ref this._ClientCert))
			{
				this._flag0 &= 3221225471U;
				this._initFlag0 &= 3221225471U;
				return false;
			}
			this._initFlag0 &= 3221225471U;
			return true;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00005C24 File Offset: 0x00003E24
		private bool InitPropertyLoadClientCert()
		{
			if (!this._propertySource.TryGetLoadClientCert(ref this._LoadClientCert))
			{
				this._flag0 &= 2147483647U;
				this._initFlag0 &= 2147483647U;
				return false;
			}
			this._initFlag0 &= 2147483647U;
			return true;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005C80 File Offset: 0x00003E80
		private bool InitPropertyWebSocketAccept()
		{
			if (!this._propertySource.TryGetWebSocketAccept(ref this._WebSocketAccept))
			{
				this._flag1 &= 4294967293U;
				this._initFlag1 &= 4294967293U;
				return false;
			}
			this._initFlag1 &= 4294967293U;
			return true;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00005CD0 File Offset: 0x00003ED0
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00005CD8 File Offset: 0x00003ED8
		internal string OwinVersion
		{
			get
			{
				return this._OwinVersion;
			}
			set
			{
				this._flag0 |= 1U;
				this._OwinVersion = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00005CEF File Offset: 0x00003EEF
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00005D21 File Offset: 0x00003F21
		internal CancellationToken CallCancelled
		{
			get
			{
				if ((this._initFlag0 & 2U) != 0U)
				{
					this._CallCancelled = this._propertySource.GetCallCancelled();
					this._initFlag0 &= 4294967293U;
				}
				return this._CallCancelled;
			}
			set
			{
				this._initFlag0 &= 4294967293U;
				this._flag0 |= 2U;
				this._CallCancelled = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00005D47 File Offset: 0x00003F47
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00005D79 File Offset: 0x00003F79
		internal string RequestProtocol
		{
			get
			{
				if ((this._initFlag0 & 4U) != 0U)
				{
					this._RequestProtocol = this._propertySource.GetRequestProtocol();
					this._initFlag0 &= 4294967291U;
				}
				return this._RequestProtocol;
			}
			set
			{
				this._initFlag0 &= 4294967291U;
				this._flag0 |= 4U;
				this._RequestProtocol = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00005D9F File Offset: 0x00003F9F
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00005DA7 File Offset: 0x00003FA7
		internal string RequestMethod
		{
			get
			{
				return this._RequestMethod;
			}
			set
			{
				this._flag0 |= 8U;
				this._RequestMethod = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00005DBE File Offset: 0x00003FBE
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00005DF1 File Offset: 0x00003FF1
		internal string RequestScheme
		{
			get
			{
				if ((this._initFlag0 & 16U) != 0U)
				{
					this._RequestScheme = this._propertySource.GetRequestScheme();
					this._initFlag0 &= 4294967279U;
				}
				return this._RequestScheme;
			}
			set
			{
				this._initFlag0 &= 4294967279U;
				this._flag0 |= 16U;
				this._RequestScheme = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00005E18 File Offset: 0x00004018
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00005E20 File Offset: 0x00004020
		internal string RequestPathBase
		{
			get
			{
				return this._RequestPathBase;
			}
			set
			{
				this._flag0 |= 32U;
				this._RequestPathBase = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00005E38 File Offset: 0x00004038
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00005E40 File Offset: 0x00004040
		internal string RequestPath
		{
			get
			{
				return this._RequestPath;
			}
			set
			{
				this._flag0 |= 64U;
				this._RequestPath = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00005E58 File Offset: 0x00004058
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00005E91 File Offset: 0x00004091
		internal string RequestQueryString
		{
			get
			{
				if ((this._initFlag0 & 128U) != 0U)
				{
					this._RequestQueryString = this._propertySource.GetRequestQueryString();
					this._initFlag0 &= 4294967167U;
				}
				return this._RequestQueryString;
			}
			set
			{
				this._initFlag0 &= 4294967167U;
				this._flag0 |= 128U;
				this._RequestQueryString = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00005EBE File Offset: 0x000040BE
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00005EC6 File Offset: 0x000040C6
		internal IDictionary<string, string[]> RequestHeaders
		{
			get
			{
				return this._RequestHeaders;
			}
			set
			{
				this._flag0 |= 256U;
				this._RequestHeaders = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00005EE1 File Offset: 0x000040E1
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00005F1A File Offset: 0x0000411A
		internal Stream RequestBody
		{
			get
			{
				if ((this._initFlag0 & 512U) != 0U)
				{
					this._RequestBody = this._propertySource.GetRequestBody();
					this._initFlag0 &= 4294966783U;
				}
				return this._RequestBody;
			}
			set
			{
				this._initFlag0 &= 4294966783U;
				this._flag0 |= 512U;
				this._RequestBody = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00005F47 File Offset: 0x00004147
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00005F80 File Offset: 0x00004180
		internal string RequestId
		{
			get
			{
				if ((this._initFlag0 & 1024U) != 0U)
				{
					this._RequestId = this._propertySource.GetRequestId();
					this._initFlag0 &= 4294966271U;
				}
				return this._RequestId;
			}
			set
			{
				this._initFlag0 &= 4294966271U;
				this._flag0 |= 1024U;
				this._RequestId = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00005FAD File Offset: 0x000041AD
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00005FCA File Offset: 0x000041CA
		internal Action DisableRequestBuffering
		{
			get
			{
				if ((this._initFlag0 & 2048U) != 0U)
				{
					this.InitPropertyDisableRequestBuffering();
				}
				return this._DisableRequestBuffering;
			}
			set
			{
				this._initFlag0 &= 4294965247U;
				this._flag0 |= 2048U;
				this._DisableRequestBuffering = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00005FF7 File Offset: 0x000041F7
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00006004 File Offset: 0x00004204
		internal int ResponseStatusCode
		{
			get
			{
				return this._propertySource.GetResponseStatusCode();
			}
			set
			{
				this._propertySource.SetResponseStatusCode(value);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00006012 File Offset: 0x00004212
		// (set) Token: 0x0600011B RID: 283 RVA: 0x0000601F File Offset: 0x0000421F
		internal string ResponseReasonPhrase
		{
			get
			{
				return this._propertySource.GetResponseReasonPhrase();
			}
			set
			{
				this._propertySource.SetResponseReasonPhrase(value);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600011C RID: 284 RVA: 0x0000602D File Offset: 0x0000422D
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00006035 File Offset: 0x00004235
		internal IDictionary<string, string[]> ResponseHeaders
		{
			get
			{
				return this._ResponseHeaders;
			}
			set
			{
				this._flag0 |= 16384U;
				this._ResponseHeaders = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00006050 File Offset: 0x00004250
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00006089 File Offset: 0x00004289
		internal Stream ResponseBody
		{
			get
			{
				if ((this._initFlag0 & 32768U) != 0U)
				{
					this._ResponseBody = this._propertySource.GetResponseBody();
					this._initFlag0 &= 4294934527U;
				}
				return this._ResponseBody;
			}
			set
			{
				this._initFlag0 &= 4294934527U;
				this._flag0 |= 32768U;
				this._ResponseBody = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000060B6 File Offset: 0x000042B6
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000060EF File Offset: 0x000042EF
		internal Action DisableResponseBuffering
		{
			get
			{
				if ((this._initFlag0 & 65536U) != 0U)
				{
					this._DisableResponseBuffering = this._propertySource.GetDisableResponseBuffering();
					this._initFlag0 &= 4294901759U;
				}
				return this._DisableResponseBuffering;
			}
			set
			{
				this._initFlag0 &= 4294901759U;
				this._flag0 |= 65536U;
				this._DisableResponseBuffering = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000611C File Offset: 0x0000431C
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00006124 File Offset: 0x00004324
		internal TextWriter HostTraceOutput
		{
			get
			{
				return this._HostTraceOutput;
			}
			set
			{
				this._flag0 |= 131072U;
				this._HostTraceOutput = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0000613F File Offset: 0x0000433F
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00006147 File Offset: 0x00004347
		internal string HostAppName
		{
			get
			{
				return this._HostAppName;
			}
			set
			{
				this._flag0 |= 262144U;
				this._HostAppName = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00006162 File Offset: 0x00004362
		// (set) Token: 0x06000127 RID: 295 RVA: 0x0000617F File Offset: 0x0000437F
		internal string HostAppMode
		{
			get
			{
				if ((this._initFlag0 & 524288U) != 0U)
				{
					this.InitPropertyHostAppMode();
				}
				return this._HostAppMode;
			}
			set
			{
				this._initFlag0 &= 4294443007U;
				this._flag0 |= 524288U;
				this._HostAppMode = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000128 RID: 296 RVA: 0x000061AC File Offset: 0x000043AC
		// (set) Token: 0x06000129 RID: 297 RVA: 0x000061E5 File Offset: 0x000043E5
		internal CancellationToken OnAppDisposing
		{
			get
			{
				if ((this._initFlag0 & 1048576U) != 0U)
				{
					this._OnAppDisposing = this._propertySource.GetOnAppDisposing();
					this._initFlag0 &= 4293918719U;
				}
				return this._OnAppDisposing;
			}
			set
			{
				this._initFlag0 &= 4293918719U;
				this._flag0 |= 1048576U;
				this._OnAppDisposing = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00006212 File Offset: 0x00004412
		// (set) Token: 0x0600012B RID: 299 RVA: 0x0000621A File Offset: 0x0000441A
		internal Action DisableResponseCompression
		{
			get
			{
				return this._DisableResponseCompression;
			}
			set
			{
				this._flag0 |= 2097152U;
				this._DisableResponseCompression = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00006235 File Offset: 0x00004435
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00006242 File Offset: 0x00004442
		internal IPrincipal ServerUser
		{
			get
			{
				return this._propertySource.GetServerUser();
			}
			set
			{
				this._propertySource.SetServerUser(value);
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00006250 File Offset: 0x00004450
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00006258 File Offset: 0x00004458
		internal Action<Action<object>, object> OnSendingHeaders
		{
			get
			{
				return this._OnSendingHeaders;
			}
			set
			{
				this._flag0 |= 8388608U;
				this._OnSendingHeaders = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00006273 File Offset: 0x00004473
		// (set) Token: 0x06000131 RID: 305 RVA: 0x0000627B File Offset: 0x0000447B
		internal IDictionary<string, object> ServerCapabilities
		{
			get
			{
				return this._ServerCapabilities;
			}
			set
			{
				this._flag0 |= 16777216U;
				this._ServerCapabilities = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00006296 File Offset: 0x00004496
		// (set) Token: 0x06000133 RID: 307 RVA: 0x000062CF File Offset: 0x000044CF
		internal string ServerRemoteIpAddress
		{
			get
			{
				if ((this._initFlag0 & 33554432U) != 0U)
				{
					this._ServerRemoteIpAddress = this._propertySource.GetServerRemoteIpAddress();
					this._initFlag0 &= 4261412863U;
				}
				return this._ServerRemoteIpAddress;
			}
			set
			{
				this._initFlag0 &= 4261412863U;
				this._flag0 |= 33554432U;
				this._ServerRemoteIpAddress = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000134 RID: 308 RVA: 0x000062FC File Offset: 0x000044FC
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00006335 File Offset: 0x00004535
		internal string ServerRemotePort
		{
			get
			{
				if ((this._initFlag0 & 67108864U) != 0U)
				{
					this._ServerRemotePort = this._propertySource.GetServerRemotePort();
					this._initFlag0 &= 4227858431U;
				}
				return this._ServerRemotePort;
			}
			set
			{
				this._initFlag0 &= 4227858431U;
				this._flag0 |= 67108864U;
				this._ServerRemotePort = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00006362 File Offset: 0x00004562
		// (set) Token: 0x06000137 RID: 311 RVA: 0x0000639B File Offset: 0x0000459B
		internal string ServerLocalIpAddress
		{
			get
			{
				if ((this._initFlag0 & 134217728U) != 0U)
				{
					this._ServerLocalIpAddress = this._propertySource.GetServerLocalIpAddress();
					this._initFlag0 &= 4160749567U;
				}
				return this._ServerLocalIpAddress;
			}
			set
			{
				this._initFlag0 &= 4160749567U;
				this._flag0 |= 134217728U;
				this._ServerLocalIpAddress = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000138 RID: 312 RVA: 0x000063C8 File Offset: 0x000045C8
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00006401 File Offset: 0x00004601
		internal string ServerLocalPort
		{
			get
			{
				if ((this._initFlag0 & 268435456U) != 0U)
				{
					this._ServerLocalPort = this._propertySource.GetServerLocalPort();
					this._initFlag0 &= 4026531839U;
				}
				return this._ServerLocalPort;
			}
			set
			{
				this._initFlag0 &= 4026531839U;
				this._flag0 |= 268435456U;
				this._ServerLocalPort = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600013A RID: 314 RVA: 0x0000642E File Offset: 0x0000462E
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00006467 File Offset: 0x00004667
		internal bool ServerIsLocal
		{
			get
			{
				if ((this._initFlag0 & 536870912U) != 0U)
				{
					this._ServerIsLocal = this._propertySource.GetServerIsLocal();
					this._initFlag0 &= 3758096383U;
				}
				return this._ServerIsLocal;
			}
			set
			{
				this._initFlag0 &= 3758096383U;
				this._flag0 |= 536870912U;
				this._ServerIsLocal = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00006494 File Offset: 0x00004694
		// (set) Token: 0x0600013D RID: 317 RVA: 0x000064B1 File Offset: 0x000046B1
		internal X509Certificate ClientCert
		{
			get
			{
				if ((this._initFlag0 & 1073741824U) != 0U)
				{
					this.InitPropertyClientCert();
				}
				return this._ClientCert;
			}
			set
			{
				this._initFlag0 &= 3221225471U;
				this._flag0 |= 1073741824U;
				this._ClientCert = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600013E RID: 318 RVA: 0x000064DE File Offset: 0x000046DE
		// (set) Token: 0x0600013F RID: 319 RVA: 0x000064FB File Offset: 0x000046FB
		internal Func<Task> LoadClientCert
		{
			get
			{
				if ((this._initFlag0 & 2147483648U) != 0U)
				{
					this.InitPropertyLoadClientCert();
				}
				return this._LoadClientCert;
			}
			set
			{
				this._initFlag0 &= 2147483647U;
				this._flag0 |= 2147483648U;
				this._LoadClientCert = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00006528 File Offset: 0x00004728
		// (set) Token: 0x06000141 RID: 321 RVA: 0x0000655A File Offset: 0x0000475A
		internal Func<string, long, long?, CancellationToken, Task> SendFileAsync
		{
			get
			{
				if ((this._initFlag1 & 1U) != 0U)
				{
					this._SendFileAsync = this._propertySource.GetSendFileAsync();
					this._initFlag1 &= 4294967294U;
				}
				return this._SendFileAsync;
			}
			set
			{
				this._initFlag1 &= 4294967294U;
				this._flag1 |= 1U;
				this._SendFileAsync = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00006580 File Offset: 0x00004780
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00006599 File Offset: 0x00004799
		internal Action<IDictionary<string, object>, Func<IDictionary<string, object>, Task>> WebSocketAccept
		{
			get
			{
				if ((this._initFlag1 & 2U) != 0U)
				{
					this.InitPropertyWebSocketAccept();
				}
				return this._WebSocketAccept;
			}
			set
			{
				this._initFlag1 &= 4294967293U;
				this._flag1 |= 2U;
				this._WebSocketAccept = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000065BF File Offset: 0x000047BF
		// (set) Token: 0x06000145 RID: 325 RVA: 0x000065C7 File Offset: 0x000047C7
		internal IntegratedPipelineContext IntegratedPipelineContext
		{
			get
			{
				return this._IntegratedPipelineContext;
			}
			set
			{
				this._flag1 |= 4U;
				this._IntegratedPipelineContext = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000065DE File Offset: 0x000047DE
		// (set) Token: 0x06000147 RID: 327 RVA: 0x000065E6 File Offset: 0x000047E6
		internal string IntegratedPipelineStage
		{
			get
			{
				return this._IntegratedPipelineStage;
			}
			set
			{
				this._flag1 |= 8U;
				this._IntegratedPipelineStage = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000148 RID: 328 RVA: 0x000065FD File Offset: 0x000047FD
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00006605 File Offset: 0x00004805
		internal RequestContext RequestContext
		{
			get
			{
				return this._RequestContext;
			}
			set
			{
				this._flag1 |= 16U;
				this._RequestContext = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600014A RID: 330 RVA: 0x0000661D File Offset: 0x0000481D
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00006625 File Offset: 0x00004825
		internal HttpContextBase HttpContextBase
		{
			get
			{
				return this._HttpContextBase;
			}
			set
			{
				this._flag1 |= 32U;
				this._HttpContextBase = value;
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006640 File Offset: 0x00004840
		private bool PropertiesContainsKey(string key)
		{
			switch (key.Length)
			{
			case 11:
				if ((this._flag0 & 4194304U) != 0U && string.Equals(key, "server.User", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 12:
				if ((this._flag0 & 1U) != 0U && string.Equals(key, "owin.Version", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 262144U) != 0U && string.Equals(key, "host.AppName", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 524288U) != 0U && string.Equals(key, "host.AppMode", StringComparison.Ordinal) && ((this._initFlag0 & 524288U) == 0U || this.InitPropertyHostAppMode()))
				{
					return true;
				}
				break;
			case 14:
				if ((this._flag0 & 1024U) != 0U && string.Equals(key, "owin.RequestId", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 536870912U) != 0U && string.Equals(key, "server.IsLocal", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 16:
				if ((this._flag0 & 64U) != 0U && string.Equals(key, "owin.RequestPath", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 512U) != 0U && string.Equals(key, "owin.RequestBody", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 131072U) != 0U && string.Equals(key, "host.TraceOutput", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 268435456U) != 0U && string.Equals(key, "server.LocalPort", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag1 & 2U) != 0U && string.Equals(key, "websocket.Accept", StringComparison.Ordinal) && ((this._initFlag1 & 2U) == 0U || this.InitPropertyWebSocketAccept()))
				{
					return true;
				}
				break;
			case 17:
				if ((this._flag0 & 32768U) != 0U && string.Equals(key, "owin.ResponseBody", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 67108864U) != 0U && string.Equals(key, "server.RemotePort", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 18:
				if ((this._flag0 & 2U) != 0U && string.Equals(key, "owin.CallCancelled", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 8U) != 0U && string.Equals(key, "owin.RequestMethod", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 16U) != 0U && string.Equals(key, "owin.RequestScheme", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag1 & 1U) != 0U && string.Equals(key, "sendfile.SendAsync", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 19:
				if ((this._flag0 & 256U) != 0U && string.Equals(key, "owin.RequestHeaders", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 1048576U) != 0U && string.Equals(key, "host.OnAppDisposing", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 16777216U) != 0U && string.Equals(key, "server.Capabilities", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 20:
				if ((this._flag0 & 4U) != 0U && string.Equals(key, "owin.RequestProtocol", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 32U) != 0U && string.Equals(key, "owin.RequestPathBase", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 16384U) != 0U && string.Equals(key, "owin.ResponseHeaders", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 21:
				if ((this._flag0 & 134217728U) != 0U && string.Equals(key, "server.LocalIpAddress", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 1073741824U) != 0U && string.Equals(key, "ssl.ClientCertificate", StringComparison.Ordinal) && ((this._initFlag0 & 1073741824U) == 0U || this.InitPropertyClientCert()))
				{
					return true;
				}
				break;
			case 22:
				if ((this._flag0 & 33554432U) != 0U && string.Equals(key, "server.RemoteIpAddress", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 23:
				if ((this._flag0 & 128U) != 0U && string.Equals(key, "owin.RequestQueryString", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 4096U) != 0U && string.Equals(key, "owin.ResponseStatusCode", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 8388608U) != 0U && string.Equals(key, "server.OnSendingHeaders", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 2147483648U) != 0U && string.Equals(key, "ssl.LoadClientCertAsync", StringComparison.Ordinal) && ((this._initFlag0 & 2147483648U) == 0U || this.InitPropertyLoadClientCert()))
				{
					return true;
				}
				break;
			case 25:
				if ((this._flag0 & 8192U) != 0U && string.Equals(key, "owin.ResponseReasonPhrase", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 26:
				if ((this._flag1 & 4U) != 0U && string.Equals(key, "integratedpipeline.Context", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag1 & 32U) != 0U && string.Equals(key, "System.Web.HttpContextBase", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 30:
				if ((this._flag0 & 2048U) != 0U && string.Equals(key, "server.DisableRequestBuffering", StringComparison.Ordinal) && ((this._initFlag0 & 2048U) == 0U || this.InitPropertyDisableRequestBuffering()))
				{
					return true;
				}
				break;
			case 31:
				if ((this._flag0 & 65536U) != 0U && string.Equals(key, "server.DisableResponseBuffering", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag1 & 8U) != 0U && string.Equals(key, "integratedpipeline.CurrentStage", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 33:
				if ((this._flag1 & 16U) != 0U && string.Equals(key, "System.Web.Routing.RequestContext", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 36:
				if ((this._flag0 & 2097152U) != 0U && string.Equals(key, "systemweb.DisableResponseCompression", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			}
			return false;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00006BDC File Offset: 0x00004DDC
		private bool PropertiesTryGetValue(string key, out object value)
		{
			switch (key.Length)
			{
			case 11:
				if ((this._flag0 & 4194304U) != 0U && string.Equals(key, "server.User", StringComparison.Ordinal))
				{
					value = this.ServerUser;
					return true;
				}
				break;
			case 12:
				if ((this._flag0 & 1U) != 0U && string.Equals(key, "owin.Version", StringComparison.Ordinal))
				{
					value = this.OwinVersion;
					return true;
				}
				if ((this._flag0 & 262144U) != 0U && string.Equals(key, "host.AppName", StringComparison.Ordinal))
				{
					value = this.HostAppName;
					return true;
				}
				if ((this._flag0 & 524288U) != 0U && string.Equals(key, "host.AppMode", StringComparison.Ordinal))
				{
					value = this.HostAppMode;
					if ((this._flag0 & 524288U) == 0U)
					{
						value = null;
						return false;
					}
					return true;
				}
				break;
			case 14:
				if ((this._flag0 & 1024U) != 0U && string.Equals(key, "owin.RequestId", StringComparison.Ordinal))
				{
					value = this.RequestId;
					return true;
				}
				if ((this._flag0 & 536870912U) != 0U && string.Equals(key, "server.IsLocal", StringComparison.Ordinal))
				{
					value = this.ServerIsLocal;
					return true;
				}
				break;
			case 16:
				if ((this._flag0 & 64U) != 0U && string.Equals(key, "owin.RequestPath", StringComparison.Ordinal))
				{
					value = this.RequestPath;
					return true;
				}
				if ((this._flag0 & 512U) != 0U && string.Equals(key, "owin.RequestBody", StringComparison.Ordinal))
				{
					value = this.RequestBody;
					return true;
				}
				if ((this._flag0 & 131072U) != 0U && string.Equals(key, "host.TraceOutput", StringComparison.Ordinal))
				{
					value = this.HostTraceOutput;
					return true;
				}
				if ((this._flag0 & 268435456U) != 0U && string.Equals(key, "server.LocalPort", StringComparison.Ordinal))
				{
					value = this.ServerLocalPort;
					return true;
				}
				if ((this._flag1 & 2U) != 0U && string.Equals(key, "websocket.Accept", StringComparison.Ordinal))
				{
					value = this.WebSocketAccept;
					if ((this._flag1 & 2U) == 0U)
					{
						value = null;
						return false;
					}
					return true;
				}
				break;
			case 17:
				if ((this._flag0 & 32768U) != 0U && string.Equals(key, "owin.ResponseBody", StringComparison.Ordinal))
				{
					value = this.ResponseBody;
					return true;
				}
				if ((this._flag0 & 67108864U) != 0U && string.Equals(key, "server.RemotePort", StringComparison.Ordinal))
				{
					value = this.ServerRemotePort;
					return true;
				}
				break;
			case 18:
				if ((this._flag0 & 2U) != 0U && string.Equals(key, "owin.CallCancelled", StringComparison.Ordinal))
				{
					value = this.CallCancelled;
					return true;
				}
				if ((this._flag0 & 8U) != 0U && string.Equals(key, "owin.RequestMethod", StringComparison.Ordinal))
				{
					value = this.RequestMethod;
					return true;
				}
				if ((this._flag0 & 16U) != 0U && string.Equals(key, "owin.RequestScheme", StringComparison.Ordinal))
				{
					value = this.RequestScheme;
					return true;
				}
				if ((this._flag1 & 1U) != 0U && string.Equals(key, "sendfile.SendAsync", StringComparison.Ordinal))
				{
					value = this.SendFileAsync;
					return true;
				}
				break;
			case 19:
				if ((this._flag0 & 256U) != 0U && string.Equals(key, "owin.RequestHeaders", StringComparison.Ordinal))
				{
					value = this.RequestHeaders;
					return true;
				}
				if ((this._flag0 & 1048576U) != 0U && string.Equals(key, "host.OnAppDisposing", StringComparison.Ordinal))
				{
					value = this.OnAppDisposing;
					return true;
				}
				if ((this._flag0 & 16777216U) != 0U && string.Equals(key, "server.Capabilities", StringComparison.Ordinal))
				{
					value = this.ServerCapabilities;
					return true;
				}
				break;
			case 20:
				if ((this._flag0 & 4U) != 0U && string.Equals(key, "owin.RequestProtocol", StringComparison.Ordinal))
				{
					value = this.RequestProtocol;
					return true;
				}
				if ((this._flag0 & 32U) != 0U && string.Equals(key, "owin.RequestPathBase", StringComparison.Ordinal))
				{
					value = this.RequestPathBase;
					return true;
				}
				if ((this._flag0 & 16384U) != 0U && string.Equals(key, "owin.ResponseHeaders", StringComparison.Ordinal))
				{
					value = this.ResponseHeaders;
					return true;
				}
				break;
			case 21:
				if ((this._flag0 & 134217728U) != 0U && string.Equals(key, "server.LocalIpAddress", StringComparison.Ordinal))
				{
					value = this.ServerLocalIpAddress;
					return true;
				}
				if ((this._flag0 & 1073741824U) != 0U && string.Equals(key, "ssl.ClientCertificate", StringComparison.Ordinal))
				{
					value = this.ClientCert;
					if ((this._flag0 & 1073741824U) == 0U)
					{
						value = null;
						return false;
					}
					return true;
				}
				break;
			case 22:
				if ((this._flag0 & 33554432U) != 0U && string.Equals(key, "server.RemoteIpAddress", StringComparison.Ordinal))
				{
					value = this.ServerRemoteIpAddress;
					return true;
				}
				break;
			case 23:
				if ((this._flag0 & 128U) != 0U && string.Equals(key, "owin.RequestQueryString", StringComparison.Ordinal))
				{
					value = this.RequestQueryString;
					return true;
				}
				if ((this._flag0 & 4096U) != 0U && string.Equals(key, "owin.ResponseStatusCode", StringComparison.Ordinal))
				{
					value = this.ResponseStatusCode;
					return true;
				}
				if ((this._flag0 & 8388608U) != 0U && string.Equals(key, "server.OnSendingHeaders", StringComparison.Ordinal))
				{
					value = this.OnSendingHeaders;
					return true;
				}
				if ((this._flag0 & 2147483648U) != 0U && string.Equals(key, "ssl.LoadClientCertAsync", StringComparison.Ordinal))
				{
					value = this.LoadClientCert;
					if ((this._flag0 & 2147483648U) == 0U)
					{
						value = null;
						return false;
					}
					return true;
				}
				break;
			case 25:
				if ((this._flag0 & 8192U) != 0U && string.Equals(key, "owin.ResponseReasonPhrase", StringComparison.Ordinal))
				{
					value = this.ResponseReasonPhrase;
					return true;
				}
				break;
			case 26:
				if ((this._flag1 & 4U) != 0U && string.Equals(key, "integratedpipeline.Context", StringComparison.Ordinal))
				{
					value = this.IntegratedPipelineContext;
					return true;
				}
				if ((this._flag1 & 32U) != 0U && string.Equals(key, "System.Web.HttpContextBase", StringComparison.Ordinal))
				{
					value = this.HttpContextBase;
					return true;
				}
				break;
			case 30:
				if ((this._flag0 & 2048U) != 0U && string.Equals(key, "server.DisableRequestBuffering", StringComparison.Ordinal))
				{
					value = this.DisableRequestBuffering;
					if ((this._flag0 & 2048U) == 0U)
					{
						value = null;
						return false;
					}
					return true;
				}
				break;
			case 31:
				if ((this._flag0 & 65536U) != 0U && string.Equals(key, "server.DisableResponseBuffering", StringComparison.Ordinal))
				{
					value = this.DisableResponseBuffering;
					return true;
				}
				if ((this._flag1 & 8U) != 0U && string.Equals(key, "integratedpipeline.CurrentStage", StringComparison.Ordinal))
				{
					value = this.IntegratedPipelineStage;
					return true;
				}
				break;
			case 33:
				if ((this._flag1 & 16U) != 0U && string.Equals(key, "System.Web.Routing.RequestContext", StringComparison.Ordinal))
				{
					value = this.RequestContext;
					return true;
				}
				break;
			case 36:
				if ((this._flag0 & 2097152U) != 0U && string.Equals(key, "systemweb.DisableResponseCompression", StringComparison.Ordinal))
				{
					value = this.DisableResponseCompression;
					return true;
				}
				break;
			}
			value = null;
			return false;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000072A8 File Offset: 0x000054A8
		private bool PropertiesTrySetValue(string key, object value)
		{
			switch (key.Length)
			{
			case 11:
				if (string.Equals(key, "server.User", StringComparison.Ordinal))
				{
					this.ServerUser = (IPrincipal)value;
					return true;
				}
				break;
			case 12:
				if (string.Equals(key, "owin.Version", StringComparison.Ordinal))
				{
					this.OwinVersion = (string)value;
					return true;
				}
				if (string.Equals(key, "host.AppName", StringComparison.Ordinal))
				{
					this.HostAppName = (string)value;
					return true;
				}
				if (string.Equals(key, "host.AppMode", StringComparison.Ordinal))
				{
					this.HostAppMode = (string)value;
					return true;
				}
				break;
			case 14:
				if (string.Equals(key, "owin.RequestId", StringComparison.Ordinal))
				{
					this.RequestId = (string)value;
					return true;
				}
				if (string.Equals(key, "server.IsLocal", StringComparison.Ordinal))
				{
					this.ServerIsLocal = (bool)value;
					return true;
				}
				break;
			case 16:
				if (string.Equals(key, "owin.RequestPath", StringComparison.Ordinal))
				{
					this.RequestPath = (string)value;
					return true;
				}
				if (string.Equals(key, "owin.RequestBody", StringComparison.Ordinal))
				{
					this.RequestBody = (Stream)value;
					return true;
				}
				if (string.Equals(key, "host.TraceOutput", StringComparison.Ordinal))
				{
					this.HostTraceOutput = (TextWriter)value;
					return true;
				}
				if (string.Equals(key, "server.LocalPort", StringComparison.Ordinal))
				{
					this.ServerLocalPort = (string)value;
					return true;
				}
				if (string.Equals(key, "websocket.Accept", StringComparison.Ordinal))
				{
					this.WebSocketAccept = (Action<IDictionary<string, object>, Func<IDictionary<string, object>, Task>>)value;
					return true;
				}
				break;
			case 17:
				if (string.Equals(key, "owin.ResponseBody", StringComparison.Ordinal))
				{
					this.ResponseBody = (Stream)value;
					return true;
				}
				if (string.Equals(key, "server.RemotePort", StringComparison.Ordinal))
				{
					this.ServerRemotePort = (string)value;
					return true;
				}
				break;
			case 18:
				if (string.Equals(key, "owin.CallCancelled", StringComparison.Ordinal))
				{
					this.CallCancelled = (CancellationToken)value;
					return true;
				}
				if (string.Equals(key, "owin.RequestMethod", StringComparison.Ordinal))
				{
					this.RequestMethod = (string)value;
					return true;
				}
				if (string.Equals(key, "owin.RequestScheme", StringComparison.Ordinal))
				{
					this.RequestScheme = (string)value;
					return true;
				}
				if (string.Equals(key, "sendfile.SendAsync", StringComparison.Ordinal))
				{
					this.SendFileAsync = (Func<string, long, long?, CancellationToken, Task>)value;
					return true;
				}
				break;
			case 19:
				if (string.Equals(key, "owin.RequestHeaders", StringComparison.Ordinal))
				{
					this.RequestHeaders = (IDictionary<string, string[]>)value;
					return true;
				}
				if (string.Equals(key, "host.OnAppDisposing", StringComparison.Ordinal))
				{
					this.OnAppDisposing = (CancellationToken)value;
					return true;
				}
				if (string.Equals(key, "server.Capabilities", StringComparison.Ordinal))
				{
					this.ServerCapabilities = (IDictionary<string, object>)value;
					return true;
				}
				break;
			case 20:
				if (string.Equals(key, "owin.RequestProtocol", StringComparison.Ordinal))
				{
					this.RequestProtocol = (string)value;
					return true;
				}
				if (string.Equals(key, "owin.RequestPathBase", StringComparison.Ordinal))
				{
					this.RequestPathBase = (string)value;
					return true;
				}
				if (string.Equals(key, "owin.ResponseHeaders", StringComparison.Ordinal))
				{
					this.ResponseHeaders = (IDictionary<string, string[]>)value;
					return true;
				}
				break;
			case 21:
				if (string.Equals(key, "server.LocalIpAddress", StringComparison.Ordinal))
				{
					this.ServerLocalIpAddress = (string)value;
					return true;
				}
				if (string.Equals(key, "ssl.ClientCertificate", StringComparison.Ordinal))
				{
					this.ClientCert = (X509Certificate)value;
					return true;
				}
				break;
			case 22:
				if (string.Equals(key, "server.RemoteIpAddress", StringComparison.Ordinal))
				{
					this.ServerRemoteIpAddress = (string)value;
					return true;
				}
				break;
			case 23:
				if (string.Equals(key, "owin.RequestQueryString", StringComparison.Ordinal))
				{
					this.RequestQueryString = (string)value;
					return true;
				}
				if (string.Equals(key, "owin.ResponseStatusCode", StringComparison.Ordinal))
				{
					this.ResponseStatusCode = (int)value;
					return true;
				}
				if (string.Equals(key, "server.OnSendingHeaders", StringComparison.Ordinal))
				{
					this.OnSendingHeaders = (Action<Action<object>, object>)value;
					return true;
				}
				if (string.Equals(key, "ssl.LoadClientCertAsync", StringComparison.Ordinal))
				{
					this.LoadClientCert = (Func<Task>)value;
					return true;
				}
				break;
			case 25:
				if (string.Equals(key, "owin.ResponseReasonPhrase", StringComparison.Ordinal))
				{
					this.ResponseReasonPhrase = (string)value;
					return true;
				}
				break;
			case 26:
				if (string.Equals(key, "integratedpipeline.Context", StringComparison.Ordinal))
				{
					this.IntegratedPipelineContext = (IntegratedPipelineContext)value;
					return true;
				}
				if (string.Equals(key, "System.Web.HttpContextBase", StringComparison.Ordinal))
				{
					this.HttpContextBase = (HttpContextBase)value;
					return true;
				}
				break;
			case 30:
				if (string.Equals(key, "server.DisableRequestBuffering", StringComparison.Ordinal))
				{
					this.DisableRequestBuffering = (Action)value;
					return true;
				}
				break;
			case 31:
				if (string.Equals(key, "server.DisableResponseBuffering", StringComparison.Ordinal))
				{
					this.DisableResponseBuffering = (Action)value;
					return true;
				}
				if (string.Equals(key, "integratedpipeline.CurrentStage", StringComparison.Ordinal))
				{
					this.IntegratedPipelineStage = (string)value;
					return true;
				}
				break;
			case 33:
				if (string.Equals(key, "System.Web.Routing.RequestContext", StringComparison.Ordinal))
				{
					this.RequestContext = (RequestContext)value;
					return true;
				}
				break;
			case 36:
				if (string.Equals(key, "systemweb.DisableResponseCompression", StringComparison.Ordinal))
				{
					this.DisableResponseCompression = (Action)value;
					return true;
				}
				break;
			}
			return false;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00007788 File Offset: 0x00005988
		private bool PropertiesTryRemove(string key)
		{
			switch (key.Length)
			{
			case 11:
				if ((this._flag0 & 4194304U) != 0U && string.Equals(key, "server.User", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 12:
				if ((this._flag0 & 1U) != 0U && string.Equals(key, "owin.Version", StringComparison.Ordinal))
				{
					this._flag0 &= 4294967294U;
					this._OwinVersion = null;
					return true;
				}
				if ((this._flag0 & 262144U) != 0U && string.Equals(key, "host.AppName", StringComparison.Ordinal))
				{
					this._flag0 &= 4294705151U;
					this._HostAppName = null;
					return true;
				}
				if ((this._flag0 & 524288U) != 0U && string.Equals(key, "host.AppMode", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4294443007U;
					this._flag0 &= 4294443007U;
					this._HostAppMode = null;
					return true;
				}
				break;
			case 14:
				if ((this._flag0 & 1024U) != 0U && string.Equals(key, "owin.RequestId", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4294966271U;
					this._flag0 &= 4294966271U;
					this._RequestId = null;
					return true;
				}
				if ((this._flag0 & 536870912U) != 0U && string.Equals(key, "server.IsLocal", StringComparison.Ordinal))
				{
					this._initFlag0 &= 3758096383U;
					this._flag0 &= 3758096383U;
					this._ServerIsLocal = false;
					return true;
				}
				break;
			case 16:
				if ((this._flag0 & 64U) != 0U && string.Equals(key, "owin.RequestPath", StringComparison.Ordinal))
				{
					this._flag0 &= 4294967231U;
					this._RequestPath = null;
					return true;
				}
				if ((this._flag0 & 512U) != 0U && string.Equals(key, "owin.RequestBody", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4294966783U;
					this._flag0 &= 4294966783U;
					this._RequestBody = null;
					return true;
				}
				if ((this._flag0 & 131072U) != 0U && string.Equals(key, "host.TraceOutput", StringComparison.Ordinal))
				{
					this._flag0 &= 4294836223U;
					this._HostTraceOutput = null;
					return true;
				}
				if ((this._flag0 & 268435456U) != 0U && string.Equals(key, "server.LocalPort", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4026531839U;
					this._flag0 &= 4026531839U;
					this._ServerLocalPort = null;
					return true;
				}
				if ((this._flag1 & 2U) != 0U && string.Equals(key, "websocket.Accept", StringComparison.Ordinal))
				{
					this._initFlag1 &= 4294967293U;
					this._flag1 &= 4294967293U;
					this._WebSocketAccept = null;
					return true;
				}
				break;
			case 17:
				if ((this._flag0 & 32768U) != 0U && string.Equals(key, "owin.ResponseBody", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4294934527U;
					this._flag0 &= 4294934527U;
					this._ResponseBody = null;
					return true;
				}
				if ((this._flag0 & 67108864U) != 0U && string.Equals(key, "server.RemotePort", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4227858431U;
					this._flag0 &= 4227858431U;
					this._ServerRemotePort = null;
					return true;
				}
				break;
			case 18:
				if ((this._flag0 & 2U) != 0U && string.Equals(key, "owin.CallCancelled", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4294967293U;
					this._flag0 &= 4294967293U;
					this._CallCancelled = default(CancellationToken);
					return true;
				}
				if ((this._flag0 & 8U) != 0U && string.Equals(key, "owin.RequestMethod", StringComparison.Ordinal))
				{
					this._flag0 &= 4294967287U;
					this._RequestMethod = null;
					return true;
				}
				if ((this._flag0 & 16U) != 0U && string.Equals(key, "owin.RequestScheme", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4294967279U;
					this._flag0 &= 4294967279U;
					this._RequestScheme = null;
					return true;
				}
				if ((this._flag1 & 1U) != 0U && string.Equals(key, "sendfile.SendAsync", StringComparison.Ordinal))
				{
					this._initFlag1 &= 4294967294U;
					this._flag1 &= 4294967294U;
					this._SendFileAsync = null;
					return true;
				}
				break;
			case 19:
				if ((this._flag0 & 256U) != 0U && string.Equals(key, "owin.RequestHeaders", StringComparison.Ordinal))
				{
					this._flag0 &= 4294967039U;
					this._RequestHeaders = null;
					return true;
				}
				if ((this._flag0 & 1048576U) != 0U && string.Equals(key, "host.OnAppDisposing", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4293918719U;
					this._flag0 &= 4293918719U;
					this._OnAppDisposing = default(CancellationToken);
					return true;
				}
				if ((this._flag0 & 16777216U) != 0U && string.Equals(key, "server.Capabilities", StringComparison.Ordinal))
				{
					this._flag0 &= 4278190079U;
					this._ServerCapabilities = null;
					return true;
				}
				break;
			case 20:
				if ((this._flag0 & 4U) != 0U && string.Equals(key, "owin.RequestProtocol", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4294967291U;
					this._flag0 &= 4294967291U;
					this._RequestProtocol = null;
					return true;
				}
				if ((this._flag0 & 32U) != 0U && string.Equals(key, "owin.RequestPathBase", StringComparison.Ordinal))
				{
					this._flag0 &= 4294967263U;
					this._RequestPathBase = null;
					return true;
				}
				if ((this._flag0 & 16384U) != 0U && string.Equals(key, "owin.ResponseHeaders", StringComparison.Ordinal))
				{
					this._flag0 &= 4294950911U;
					this._ResponseHeaders = null;
					return true;
				}
				break;
			case 21:
				if ((this._flag0 & 134217728U) != 0U && string.Equals(key, "server.LocalIpAddress", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4160749567U;
					this._flag0 &= 4160749567U;
					this._ServerLocalIpAddress = null;
					return true;
				}
				if ((this._flag0 & 1073741824U) != 0U && string.Equals(key, "ssl.ClientCertificate", StringComparison.Ordinal))
				{
					this._initFlag0 &= 3221225471U;
					this._flag0 &= 3221225471U;
					this._ClientCert = null;
					return true;
				}
				break;
			case 22:
				if ((this._flag0 & 33554432U) != 0U && string.Equals(key, "server.RemoteIpAddress", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4261412863U;
					this._flag0 &= 4261412863U;
					this._ServerRemoteIpAddress = null;
					return true;
				}
				break;
			case 23:
				if ((this._flag0 & 128U) != 0U && string.Equals(key, "owin.RequestQueryString", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4294967167U;
					this._flag0 &= 4294967167U;
					this._RequestQueryString = null;
					return true;
				}
				if ((this._flag0 & 4096U) != 0U && string.Equals(key, "owin.ResponseStatusCode", StringComparison.Ordinal))
				{
					return true;
				}
				if ((this._flag0 & 8388608U) != 0U && string.Equals(key, "server.OnSendingHeaders", StringComparison.Ordinal))
				{
					this._flag0 &= 4286578687U;
					this._OnSendingHeaders = null;
					return true;
				}
				if ((this._flag0 & 2147483648U) != 0U && string.Equals(key, "ssl.LoadClientCertAsync", StringComparison.Ordinal))
				{
					this._initFlag0 &= 2147483647U;
					this._flag0 &= 2147483647U;
					this._LoadClientCert = null;
					return true;
				}
				break;
			case 25:
				if ((this._flag0 & 8192U) != 0U && string.Equals(key, "owin.ResponseReasonPhrase", StringComparison.Ordinal))
				{
					return true;
				}
				break;
			case 26:
				if ((this._flag1 & 4U) != 0U && string.Equals(key, "integratedpipeline.Context", StringComparison.Ordinal))
				{
					this._flag1 &= 4294967291U;
					this._IntegratedPipelineContext = null;
					return true;
				}
				if ((this._flag1 & 32U) != 0U && string.Equals(key, "System.Web.HttpContextBase", StringComparison.Ordinal))
				{
					this._flag1 &= 4294967263U;
					this._HttpContextBase = null;
					return true;
				}
				break;
			case 30:
				if ((this._flag0 & 2048U) != 0U && string.Equals(key, "server.DisableRequestBuffering", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4294965247U;
					this._flag0 &= 4294965247U;
					this._DisableRequestBuffering = null;
					return true;
				}
				break;
			case 31:
				if ((this._flag0 & 65536U) != 0U && string.Equals(key, "server.DisableResponseBuffering", StringComparison.Ordinal))
				{
					this._initFlag0 &= 4294901759U;
					this._flag0 &= 4294901759U;
					this._DisableResponseBuffering = null;
					return true;
				}
				if ((this._flag1 & 8U) != 0U && string.Equals(key, "integratedpipeline.CurrentStage", StringComparison.Ordinal))
				{
					this._flag1 &= 4294967287U;
					this._IntegratedPipelineStage = null;
					return true;
				}
				break;
			case 33:
				if ((this._flag1 & 16U) != 0U && string.Equals(key, "System.Web.Routing.RequestContext", StringComparison.Ordinal))
				{
					this._flag1 &= 4294967279U;
					this._RequestContext = null;
					return true;
				}
				break;
			case 36:
				if ((this._flag0 & 2097152U) != 0U && string.Equals(key, "systemweb.DisableResponseCompression", StringComparison.Ordinal))
				{
					this._flag0 &= 4292870143U;
					this._DisableResponseCompression = null;
					return true;
				}
				break;
			}
			return false;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00008A00 File Offset: 0x00006C00
		private IEnumerable<string> PropertiesKeys()
		{
			if ((this._flag0 & 1U) != 0U)
			{
				yield return "owin.Version";
			}
			if ((this._flag0 & 2U) != 0U)
			{
				yield return "owin.CallCancelled";
			}
			if ((this._flag0 & 4U) != 0U)
			{
				yield return "owin.RequestProtocol";
			}
			if ((this._flag0 & 8U) != 0U)
			{
				yield return "owin.RequestMethod";
			}
			if ((this._flag0 & 16U) != 0U)
			{
				yield return "owin.RequestScheme";
			}
			if ((this._flag0 & 32U) != 0U)
			{
				yield return "owin.RequestPathBase";
			}
			if ((this._flag0 & 64U) != 0U)
			{
				yield return "owin.RequestPath";
			}
			if ((this._flag0 & 128U) != 0U)
			{
				yield return "owin.RequestQueryString";
			}
			if ((this._flag0 & 256U) != 0U)
			{
				yield return "owin.RequestHeaders";
			}
			if ((this._flag0 & 512U) != 0U)
			{
				yield return "owin.RequestBody";
			}
			if ((this._flag0 & 1024U) != 0U)
			{
				yield return "owin.RequestId";
			}
			if ((this._flag0 & 2048U) != 0U && ((this._initFlag0 & 2048U) == 0U || this.InitPropertyDisableRequestBuffering()))
			{
				yield return "server.DisableRequestBuffering";
			}
			if ((this._flag0 & 4096U) != 0U)
			{
				yield return "owin.ResponseStatusCode";
			}
			if ((this._flag0 & 8192U) != 0U)
			{
				yield return "owin.ResponseReasonPhrase";
			}
			if ((this._flag0 & 16384U) != 0U)
			{
				yield return "owin.ResponseHeaders";
			}
			if ((this._flag0 & 32768U) != 0U)
			{
				yield return "owin.ResponseBody";
			}
			if ((this._flag0 & 65536U) != 0U)
			{
				yield return "server.DisableResponseBuffering";
			}
			if ((this._flag0 & 131072U) != 0U)
			{
				yield return "host.TraceOutput";
			}
			if ((this._flag0 & 262144U) != 0U)
			{
				yield return "host.AppName";
			}
			if ((this._flag0 & 524288U) != 0U && ((this._initFlag0 & 524288U) == 0U || this.InitPropertyHostAppMode()))
			{
				yield return "host.AppMode";
			}
			if ((this._flag0 & 1048576U) != 0U)
			{
				yield return "host.OnAppDisposing";
			}
			if ((this._flag0 & 2097152U) != 0U)
			{
				yield return "systemweb.DisableResponseCompression";
			}
			if ((this._flag0 & 4194304U) != 0U)
			{
				yield return "server.User";
			}
			if ((this._flag0 & 8388608U) != 0U)
			{
				yield return "server.OnSendingHeaders";
			}
			if ((this._flag0 & 16777216U) != 0U)
			{
				yield return "server.Capabilities";
			}
			if ((this._flag0 & 33554432U) != 0U)
			{
				yield return "server.RemoteIpAddress";
			}
			if ((this._flag0 & 67108864U) != 0U)
			{
				yield return "server.RemotePort";
			}
			if ((this._flag0 & 134217728U) != 0U)
			{
				yield return "server.LocalIpAddress";
			}
			if ((this._flag0 & 268435456U) != 0U)
			{
				yield return "server.LocalPort";
			}
			if ((this._flag0 & 536870912U) != 0U)
			{
				yield return "server.IsLocal";
			}
			if ((this._flag0 & 1073741824U) != 0U && ((this._initFlag0 & 1073741824U) == 0U || this.InitPropertyClientCert()))
			{
				yield return "ssl.ClientCertificate";
			}
			if ((this._flag0 & 2147483648U) != 0U && ((this._initFlag0 & 2147483648U) == 0U || this.InitPropertyLoadClientCert()))
			{
				yield return "ssl.LoadClientCertAsync";
			}
			if ((this._flag1 & 1U) != 0U)
			{
				yield return "sendfile.SendAsync";
			}
			if ((this._flag1 & 2U) != 0U && ((this._initFlag1 & 2U) == 0U || this.InitPropertyWebSocketAccept()))
			{
				yield return "websocket.Accept";
			}
			if ((this._flag1 & 4U) != 0U)
			{
				yield return "integratedpipeline.Context";
			}
			if ((this._flag1 & 8U) != 0U)
			{
				yield return "integratedpipeline.CurrentStage";
			}
			if ((this._flag1 & 16U) != 0U)
			{
				yield return "System.Web.Routing.RequestContext";
			}
			if ((this._flag1 & 32U) != 0U)
			{
				yield return "System.Web.HttpContextBase";
			}
			yield break;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000093BC File Offset: 0x000075BC
		private IEnumerable<object> PropertiesValues()
		{
			if ((this._flag0 & 1U) != 0U)
			{
				yield return this.OwinVersion;
			}
			if ((this._flag0 & 2U) != 0U)
			{
				yield return this.CallCancelled;
			}
			if ((this._flag0 & 4U) != 0U)
			{
				yield return this.RequestProtocol;
			}
			if ((this._flag0 & 8U) != 0U)
			{
				yield return this.RequestMethod;
			}
			if ((this._flag0 & 16U) != 0U)
			{
				yield return this.RequestScheme;
			}
			if ((this._flag0 & 32U) != 0U)
			{
				yield return this.RequestPathBase;
			}
			if ((this._flag0 & 64U) != 0U)
			{
				yield return this.RequestPath;
			}
			if ((this._flag0 & 128U) != 0U)
			{
				yield return this.RequestQueryString;
			}
			if ((this._flag0 & 256U) != 0U)
			{
				yield return this.RequestHeaders;
			}
			if ((this._flag0 & 512U) != 0U)
			{
				yield return this.RequestBody;
			}
			if ((this._flag0 & 1024U) != 0U)
			{
				yield return this.RequestId;
			}
			if ((this._flag0 & 2048U) != 0U && ((this._initFlag0 & 2048U) == 0U || this.InitPropertyDisableRequestBuffering()))
			{
				yield return this.DisableRequestBuffering;
			}
			if ((this._flag0 & 4096U) != 0U)
			{
				yield return this.ResponseStatusCode;
			}
			if ((this._flag0 & 8192U) != 0U)
			{
				yield return this.ResponseReasonPhrase;
			}
			if ((this._flag0 & 16384U) != 0U)
			{
				yield return this.ResponseHeaders;
			}
			if ((this._flag0 & 32768U) != 0U)
			{
				yield return this.ResponseBody;
			}
			if ((this._flag0 & 65536U) != 0U)
			{
				yield return this.DisableResponseBuffering;
			}
			if ((this._flag0 & 131072U) != 0U)
			{
				yield return this.HostTraceOutput;
			}
			if ((this._flag0 & 262144U) != 0U)
			{
				yield return this.HostAppName;
			}
			if ((this._flag0 & 524288U) != 0U && ((this._initFlag0 & 524288U) == 0U || this.InitPropertyHostAppMode()))
			{
				yield return this.HostAppMode;
			}
			if ((this._flag0 & 1048576U) != 0U)
			{
				yield return this.OnAppDisposing;
			}
			if ((this._flag0 & 2097152U) != 0U)
			{
				yield return this.DisableResponseCompression;
			}
			if ((this._flag0 & 4194304U) != 0U)
			{
				yield return this.ServerUser;
			}
			if ((this._flag0 & 8388608U) != 0U)
			{
				yield return this.OnSendingHeaders;
			}
			if ((this._flag0 & 16777216U) != 0U)
			{
				yield return this.ServerCapabilities;
			}
			if ((this._flag0 & 33554432U) != 0U)
			{
				yield return this.ServerRemoteIpAddress;
			}
			if ((this._flag0 & 67108864U) != 0U)
			{
				yield return this.ServerRemotePort;
			}
			if ((this._flag0 & 134217728U) != 0U)
			{
				yield return this.ServerLocalIpAddress;
			}
			if ((this._flag0 & 268435456U) != 0U)
			{
				yield return this.ServerLocalPort;
			}
			if ((this._flag0 & 536870912U) != 0U)
			{
				yield return this.ServerIsLocal;
			}
			if ((this._flag0 & 1073741824U) != 0U && ((this._initFlag0 & 1073741824U) == 0U || this.InitPropertyClientCert()))
			{
				yield return this.ClientCert;
			}
			if ((this._flag0 & 2147483648U) != 0U && ((this._initFlag0 & 2147483648U) == 0U || this.InitPropertyLoadClientCert()))
			{
				yield return this.LoadClientCert;
			}
			if ((this._flag1 & 1U) != 0U)
			{
				yield return this.SendFileAsync;
			}
			if ((this._flag1 & 2U) != 0U && ((this._initFlag1 & 2U) == 0U || this.InitPropertyWebSocketAccept()))
			{
				yield return this.WebSocketAccept;
			}
			if ((this._flag1 & 4U) != 0U)
			{
				yield return this.IntegratedPipelineContext;
			}
			if ((this._flag1 & 8U) != 0U)
			{
				yield return this.IntegratedPipelineStage;
			}
			if ((this._flag1 & 16U) != 0U)
			{
				yield return this.RequestContext;
			}
			if ((this._flag1 & 32U) != 0U)
			{
				yield return this.HttpContextBase;
			}
			yield break;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00009EF8 File Offset: 0x000080F8
		private IEnumerable<KeyValuePair<string, object>> PropertiesEnumerable()
		{
			if ((this._flag0 & 1U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.Version", this.OwinVersion);
			}
			if ((this._flag0 & 2U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.CallCancelled", this.CallCancelled);
			}
			if ((this._flag0 & 4U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.RequestProtocol", this.RequestProtocol);
			}
			if ((this._flag0 & 8U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.RequestMethod", this.RequestMethod);
			}
			if ((this._flag0 & 16U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.RequestScheme", this.RequestScheme);
			}
			if ((this._flag0 & 32U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.RequestPathBase", this.RequestPathBase);
			}
			if ((this._flag0 & 64U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.RequestPath", this.RequestPath);
			}
			if ((this._flag0 & 128U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.RequestQueryString", this.RequestQueryString);
			}
			if ((this._flag0 & 256U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.RequestHeaders", this.RequestHeaders);
			}
			if ((this._flag0 & 512U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.RequestBody", this.RequestBody);
			}
			if ((this._flag0 & 1024U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.RequestId", this.RequestId);
			}
			if ((this._flag0 & 2048U) != 0U && ((this._initFlag0 & 2048U) == 0U || this.InitPropertyDisableRequestBuffering()))
			{
				yield return new KeyValuePair<string, object>("server.DisableRequestBuffering", this.DisableRequestBuffering);
			}
			if ((this._flag0 & 4096U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.ResponseStatusCode", this.ResponseStatusCode);
			}
			if ((this._flag0 & 8192U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.ResponseReasonPhrase", this.ResponseReasonPhrase);
			}
			if ((this._flag0 & 16384U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.ResponseHeaders", this.ResponseHeaders);
			}
			if ((this._flag0 & 32768U) != 0U)
			{
				yield return new KeyValuePair<string, object>("owin.ResponseBody", this.ResponseBody);
			}
			if ((this._flag0 & 65536U) != 0U)
			{
				yield return new KeyValuePair<string, object>("server.DisableResponseBuffering", this.DisableResponseBuffering);
			}
			if ((this._flag0 & 131072U) != 0U)
			{
				yield return new KeyValuePair<string, object>("host.TraceOutput", this.HostTraceOutput);
			}
			if ((this._flag0 & 262144U) != 0U)
			{
				yield return new KeyValuePair<string, object>("host.AppName", this.HostAppName);
			}
			if ((this._flag0 & 524288U) != 0U && ((this._initFlag0 & 524288U) == 0U || this.InitPropertyHostAppMode()))
			{
				yield return new KeyValuePair<string, object>("host.AppMode", this.HostAppMode);
			}
			if ((this._flag0 & 1048576U) != 0U)
			{
				yield return new KeyValuePair<string, object>("host.OnAppDisposing", this.OnAppDisposing);
			}
			if ((this._flag0 & 2097152U) != 0U)
			{
				yield return new KeyValuePair<string, object>("systemweb.DisableResponseCompression", this.DisableResponseCompression);
			}
			if ((this._flag0 & 4194304U) != 0U)
			{
				yield return new KeyValuePair<string, object>("server.User", this.ServerUser);
			}
			if ((this._flag0 & 8388608U) != 0U)
			{
				yield return new KeyValuePair<string, object>("server.OnSendingHeaders", this.OnSendingHeaders);
			}
			if ((this._flag0 & 16777216U) != 0U)
			{
				yield return new KeyValuePair<string, object>("server.Capabilities", this.ServerCapabilities);
			}
			if ((this._flag0 & 33554432U) != 0U)
			{
				yield return new KeyValuePair<string, object>("server.RemoteIpAddress", this.ServerRemoteIpAddress);
			}
			if ((this._flag0 & 67108864U) != 0U)
			{
				yield return new KeyValuePair<string, object>("server.RemotePort", this.ServerRemotePort);
			}
			if ((this._flag0 & 134217728U) != 0U)
			{
				yield return new KeyValuePair<string, object>("server.LocalIpAddress", this.ServerLocalIpAddress);
			}
			if ((this._flag0 & 268435456U) != 0U)
			{
				yield return new KeyValuePair<string, object>("server.LocalPort", this.ServerLocalPort);
			}
			if ((this._flag0 & 536870912U) != 0U)
			{
				yield return new KeyValuePair<string, object>("server.IsLocal", this.ServerIsLocal);
			}
			if ((this._flag0 & 1073741824U) != 0U && ((this._initFlag0 & 1073741824U) == 0U || this.InitPropertyClientCert()))
			{
				yield return new KeyValuePair<string, object>("ssl.ClientCertificate", this.ClientCert);
			}
			if ((this._flag0 & 2147483648U) != 0U && ((this._initFlag0 & 2147483648U) == 0U || this.InitPropertyLoadClientCert()))
			{
				yield return new KeyValuePair<string, object>("ssl.LoadClientCertAsync", this.LoadClientCert);
			}
			if ((this._flag1 & 1U) != 0U)
			{
				yield return new KeyValuePair<string, object>("sendfile.SendAsync", this.SendFileAsync);
			}
			if ((this._flag1 & 2U) != 0U && ((this._initFlag1 & 2U) == 0U || this.InitPropertyWebSocketAccept()))
			{
				yield return new KeyValuePair<string, object>("websocket.Accept", this.WebSocketAccept);
			}
			if ((this._flag1 & 4U) != 0U)
			{
				yield return new KeyValuePair<string, object>("integratedpipeline.Context", this.IntegratedPipelineContext);
			}
			if ((this._flag1 & 8U) != 0U)
			{
				yield return new KeyValuePair<string, object>("integratedpipeline.CurrentStage", this.IntegratedPipelineStage);
			}
			if ((this._flag1 & 16U) != 0U)
			{
				yield return new KeyValuePair<string, object>("System.Web.Routing.RequestContext", this.RequestContext);
			}
			if ((this._flag1 & 32U) != 0U)
			{
				yield return new KeyValuePair<string, object>("System.Web.HttpContextBase", this.HttpContextBase);
			}
			yield break;
		}

		// Token: 0x0400006E RID: 110
		private static readonly IDictionary<string, object> WeakNilEnvironment = new NilDictionary();

		// Token: 0x0400006F RID: 111
		private readonly AspNetDictionary.IPropertySource _propertySource;

		// Token: 0x04000070 RID: 112
		private IDictionary<string, object> _extra = AspNetDictionary.WeakNilEnvironment;

		// Token: 0x04000071 RID: 113
		private uint _flag0 = 4267294358U;

		// Token: 0x04000072 RID: 114
		private uint _flag1 = 3U;

		// Token: 0x04000073 RID: 115
		private uint _initFlag0 = 4267294358U;

		// Token: 0x04000074 RID: 116
		private uint _initFlag1 = 3U;

		// Token: 0x04000075 RID: 117
		private string _OwinVersion;

		// Token: 0x04000076 RID: 118
		private CancellationToken _CallCancelled;

		// Token: 0x04000077 RID: 119
		private string _RequestProtocol;

		// Token: 0x04000078 RID: 120
		private string _RequestMethod;

		// Token: 0x04000079 RID: 121
		private string _RequestScheme;

		// Token: 0x0400007A RID: 122
		private string _RequestPathBase;

		// Token: 0x0400007B RID: 123
		private string _RequestPath;

		// Token: 0x0400007C RID: 124
		private string _RequestQueryString;

		// Token: 0x0400007D RID: 125
		private IDictionary<string, string[]> _RequestHeaders;

		// Token: 0x0400007E RID: 126
		private Stream _RequestBody;

		// Token: 0x0400007F RID: 127
		private string _RequestId;

		// Token: 0x04000080 RID: 128
		private Action _DisableRequestBuffering;

		// Token: 0x04000081 RID: 129
		private IDictionary<string, string[]> _ResponseHeaders;

		// Token: 0x04000082 RID: 130
		private Stream _ResponseBody;

		// Token: 0x04000083 RID: 131
		private Action _DisableResponseBuffering;

		// Token: 0x04000084 RID: 132
		private TextWriter _HostTraceOutput;

		// Token: 0x04000085 RID: 133
		private string _HostAppName;

		// Token: 0x04000086 RID: 134
		private string _HostAppMode;

		// Token: 0x04000087 RID: 135
		private CancellationToken _OnAppDisposing;

		// Token: 0x04000088 RID: 136
		private Action _DisableResponseCompression;

		// Token: 0x04000089 RID: 137
		private Action<Action<object>, object> _OnSendingHeaders;

		// Token: 0x0400008A RID: 138
		private IDictionary<string, object> _ServerCapabilities;

		// Token: 0x0400008B RID: 139
		private string _ServerRemoteIpAddress;

		// Token: 0x0400008C RID: 140
		private string _ServerRemotePort;

		// Token: 0x0400008D RID: 141
		private string _ServerLocalIpAddress;

		// Token: 0x0400008E RID: 142
		private string _ServerLocalPort;

		// Token: 0x0400008F RID: 143
		private bool _ServerIsLocal;

		// Token: 0x04000090 RID: 144
		private X509Certificate _ClientCert;

		// Token: 0x04000091 RID: 145
		private Func<Task> _LoadClientCert;

		// Token: 0x04000092 RID: 146
		private Func<string, long, long?, CancellationToken, Task> _SendFileAsync;

		// Token: 0x04000093 RID: 147
		private Action<IDictionary<string, object>, Func<IDictionary<string, object>, Task>> _WebSocketAccept;

		// Token: 0x04000094 RID: 148
		private IntegratedPipelineContext _IntegratedPipelineContext;

		// Token: 0x04000095 RID: 149
		private string _IntegratedPipelineStage;

		// Token: 0x04000096 RID: 150
		private RequestContext _RequestContext;

		// Token: 0x04000097 RID: 151
		private HttpContextBase _HttpContextBase;

		// Token: 0x02000023 RID: 35
		internal interface IPropertySource
		{
			// Token: 0x06000154 RID: 340
			CancellationToken GetCallCancelled();

			// Token: 0x06000155 RID: 341
			string GetRequestProtocol();

			// Token: 0x06000156 RID: 342
			string GetRequestScheme();

			// Token: 0x06000157 RID: 343
			string GetRequestQueryString();

			// Token: 0x06000158 RID: 344
			Stream GetRequestBody();

			// Token: 0x06000159 RID: 345
			string GetRequestId();

			// Token: 0x0600015A RID: 346
			bool TryGetDisableRequestBuffering(ref Action value);

			// Token: 0x0600015B RID: 347
			int GetResponseStatusCode();

			// Token: 0x0600015C RID: 348
			void SetResponseStatusCode(int value);

			// Token: 0x0600015D RID: 349
			string GetResponseReasonPhrase();

			// Token: 0x0600015E RID: 350
			void SetResponseReasonPhrase(string value);

			// Token: 0x0600015F RID: 351
			Stream GetResponseBody();

			// Token: 0x06000160 RID: 352
			Action GetDisableResponseBuffering();

			// Token: 0x06000161 RID: 353
			bool TryGetHostAppMode(ref string value);

			// Token: 0x06000162 RID: 354
			CancellationToken GetOnAppDisposing();

			// Token: 0x06000163 RID: 355
			IPrincipal GetServerUser();

			// Token: 0x06000164 RID: 356
			void SetServerUser(IPrincipal value);

			// Token: 0x06000165 RID: 357
			string GetServerRemoteIpAddress();

			// Token: 0x06000166 RID: 358
			string GetServerRemotePort();

			// Token: 0x06000167 RID: 359
			string GetServerLocalIpAddress();

			// Token: 0x06000168 RID: 360
			string GetServerLocalPort();

			// Token: 0x06000169 RID: 361
			bool GetServerIsLocal();

			// Token: 0x0600016A RID: 362
			bool TryGetClientCert(ref X509Certificate value);

			// Token: 0x0600016B RID: 363
			bool TryGetLoadClientCert(ref Func<Task> value);

			// Token: 0x0600016C RID: 364
			Func<string, long, long?, CancellationToken, Task> GetSendFileAsync();

			// Token: 0x0600016D RID: 365
			bool TryGetWebSocketAccept(ref Action<IDictionary<string, object>, Func<IDictionary<string, object>, Task>> value);
		}
	}
}
