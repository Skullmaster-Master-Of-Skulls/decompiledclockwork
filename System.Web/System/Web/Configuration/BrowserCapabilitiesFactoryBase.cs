using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;
using System.Web.UI;

namespace System.Web.Configuration
{
	/// <summary>The <see cref="T:System.Web.Configuration.BrowserCapabilitiesFactoryBase" /> class is the base class from which <see cref="T:System.Web.Configuration.BrowserCapabilitiesFactory" /> is derived. It is used internally at run time by the configuration system to create request-specific instances of the <see cref="T:System.Web.Configuration.HttpCapabilitiesBase" /> class, publicly accessed through the ASP.NET intrinsic <see langword="Request.Browser" /> property.</summary>
	// Token: 0x020006A6 RID: 1702
	public class BrowserCapabilitiesFactoryBase
	{
		/// <summary>Used internally by the configuration system to represent a collection of information relating to various browser capabilities.</summary>
		/// <returns>A dictionary of browser capabilities.</returns>
		// Token: 0x17001773 RID: 6003
		// (get) Token: 0x06005291 RID: 21137 RVA: 0x0012268C File Offset: 0x0012088C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected IDictionary BrowserElements
		{
			get
			{
				if (this._browserElements == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						if (this._browserElements == null)
						{
							Hashtable hashtable = Hashtable.Synchronized(new Hashtable(StringComparer.OrdinalIgnoreCase));
							this.PopulateBrowserElements(hashtable);
							this._browserElements = hashtable;
						}
					}
				}
				return this._browserElements;
			}
		}

		/// <summary>Used internally by the configuration system to populate a collection of browser capabilities based on the supported browser.</summary>
		/// <param name="dictionary">A collection of key/value pairs representing the browser capabilities.</param>
		// Token: 0x06005292 RID: 21138 RVA: 0x00006164 File Offset: 0x00004364
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void PopulateBrowserElements(IDictionary dictionary)
		{
		}

		// Token: 0x06005293 RID: 21139 RVA: 0x001226FC File Offset: 0x001208FC
		internal IDictionary InternalGetMatchedHeaders()
		{
			return this.MatchedHeaders;
		}

		// Token: 0x06005294 RID: 21140 RVA: 0x00122704 File Offset: 0x00120904
		internal IDictionary InternalGetBrowserElements()
		{
			return this.BrowserElements;
		}

		/// <summary>Used internally by the configuration system to represent a collection of request-header values.</summary>
		/// <returns>A collection of request headers.</returns>
		// Token: 0x17001774 RID: 6004
		// (get) Token: 0x06005295 RID: 21141 RVA: 0x0012270C File Offset: 0x0012090C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected IDictionary MatchedHeaders
		{
			get
			{
				if (this._matchedHeaders == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						if (this._matchedHeaders == null)
						{
							Hashtable hashtable = Hashtable.Synchronized(new Hashtable(24, StringComparer.OrdinalIgnoreCase));
							this.PopulateMatchedHeaders(hashtable);
							this._matchedHeaders = hashtable;
						}
					}
				}
				return this._matchedHeaders;
			}
		}

		/// <summary>Used internally by the configuration system to populate a collection of request headers based on the supported browser.</summary>
		/// <param name="dictionary">A collection of key/value pairs representing the browser capabilities.</param>
		// Token: 0x06005296 RID: 21142 RVA: 0x00006164 File Offset: 0x00004364
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void PopulateMatchedHeaders(IDictionary dictionary)
		{
		}

		// Token: 0x06005297 RID: 21143 RVA: 0x0012277C File Offset: 0x0012097C
		internal int CompareFilters(string filter1, string filter2)
		{
			bool flag = string.IsNullOrEmpty(filter1);
			bool flag2 = string.IsNullOrEmpty(filter2);
			IDictionary browserElements = this.BrowserElements;
			bool flag3 = browserElements.Contains(filter1) || flag;
			bool flag4 = browserElements.Contains(filter2) || flag2;
			if (!flag3)
			{
				if (!flag4)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (!flag4)
				{
					return 1;
				}
				if (flag && !flag2)
				{
					return 1;
				}
				if (flag2 && !flag)
				{
					return -1;
				}
				if (flag && flag2)
				{
					return 0;
				}
				int num = (int)((Triplet)this.BrowserElements[filter1]).Third;
				int num2 = (int)((Triplet)this.BrowserElements[filter2]).Third;
				return num2 - num;
			}
		}

		/// <summary>Used internally at run time to configure an <see cref="T:System.Web.HttpBrowserCapabilities" /> object.</summary>
		/// <param name="headers">A collection of request headers.</param>
		/// <param name="browserCaps">An <see cref="T:System.Web.HttpBrowserCapabilities" /> object.</param>
		// Token: 0x06005298 RID: 21144 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ConfigureBrowserCapabilities(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Used internally at run time to configure custom hierarchies of browser capabilities.</summary>
		/// <param name="headers">A collection of request headers.</param>
		/// <param name="browserCaps">An object that specifies the capabilities of the browser.</param>
		// Token: 0x06005299 RID: 21145 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ConfigureCustomCapabilities(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600529A RID: 21146 RVA: 0x0012281C File Offset: 0x00120A1C
		internal static string GetBrowserCapKey(IDictionary headers, HttpRequest request)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in headers.Keys)
			{
				string text = (string)obj;
				if (text.Length == 0)
				{
					stringBuilder.Append(HttpCapabilitiesDefaultProvider.GetUserAgent(request));
				}
				else
				{
					stringBuilder.Append(request.Headers[text]);
				}
				stringBuilder.Append("\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600529B RID: 21147 RVA: 0x001228B0 File Offset: 0x00120AB0
		internal HttpBrowserCapabilities GetHttpBrowserCapabilities(HttpRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			NameValueCollection headers = request.Headers;
			HttpBrowserCapabilities httpBrowserCapabilities = new HttpBrowserCapabilities();
			Hashtable hashtable = new Hashtable(180, StringComparer.OrdinalIgnoreCase);
			hashtable[string.Empty] = HttpCapabilitiesDefaultProvider.GetUserAgent(request);
			httpBrowserCapabilities.Capabilities = hashtable;
			this.ConfigureBrowserCapabilities(headers, httpBrowserCapabilities);
			this.ConfigureCustomCapabilities(headers, httpBrowserCapabilities);
			return httpBrowserCapabilities;
		}

		/// <summary>Used internally by the configuration system to determine whether the browser represented by the specified <see cref="T:System.Web.HttpBrowserCapabilities" /> object does not have an available adapter.</summary>
		/// <param name="browserCaps">An <see cref="T:System.Web.HttpBrowserCapabilities" /> object.</param>
		/// <returns>
		///     <see langword="true" /> if the represented browser does not have an available adapter; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600529C RID: 21148 RVA: 0x00122911 File Offset: 0x00120B11
		protected bool IsBrowserUnknown(HttpCapabilitiesBase browserCaps)
		{
			return browserCaps.Browsers == null || browserCaps.Browsers.Count <= 1;
		}

		// Token: 0x04002B4D RID: 11085
		private IDictionary _matchedHeaders;

		// Token: 0x04002B4E RID: 11086
		private IDictionary _browserElements;

		// Token: 0x04002B4F RID: 11087
		private object _lock = new object();
	}
}
