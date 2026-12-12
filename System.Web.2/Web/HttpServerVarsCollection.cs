using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x02000090 RID: 144
	internal class HttpServerVarsCollection : HttpValueCollection
	{
		// Token: 0x06000788 RID: 1928 RVA: 0x000222C3 File Offset: 0x000212C3
		internal HttpServerVarsCollection(HttpWorkerRequest wr, HttpRequest request)
			: base(59)
		{
			this._iis7workerRequest = wr as IIS7WorkerRequest;
			this._request = request;
			this._populated = false;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x000222E7 File Offset: 0x000212E7
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new SerializationException();
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x000222EE File Offset: 0x000212EE
		internal void Dispose()
		{
			this._request = null;
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x000222F7 File Offset: 0x000212F7
		internal void AddStatic(string name, string value)
		{
			if (value == null)
			{
				value = string.Empty;
			}
			base.InvalidateCachedArrays();
			base.BaseAdd(name, new HttpServerVarsCollectionEntry(name, value));
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00022317 File Offset: 0x00021317
		internal void AddDynamic(string name, DynamicServerVariable var)
		{
			base.InvalidateCachedArrays();
			base.BaseAdd(name, new HttpServerVarsCollectionEntry(name, var));
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00022330 File Offset: 0x00021330
		private string GetServerVar(object e)
		{
			HttpServerVarsCollectionEntry httpServerVarsCollectionEntry = (HttpServerVarsCollectionEntry)e;
			if (httpServerVarsCollectionEntry == null)
			{
				return null;
			}
			return httpServerVarsCollectionEntry.GetValue(this._request);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00022355 File Offset: 0x00021355
		private void Populate()
		{
			if (!this._populated)
			{
				if (this._request != null)
				{
					base.MakeReadWrite();
					this._request.FillInServerVariablesCollection();
					if (this._iis7workerRequest == null)
					{
						base.MakeReadOnly();
					}
				}
				this._populated = true;
			}
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00022390 File Offset: 0x00021390
		private string GetSimpleServerVar(string name)
		{
			if (name != null && name.Length > 1 && this._request != null)
			{
				char c = name[0];
				if (c <= 'S')
				{
					if (c != 'A')
					{
						if (c == 'H')
						{
							goto IL_00B1;
						}
						switch (c)
						{
						case 'P':
							goto IL_00E9;
						case 'Q':
							goto IL_00CD;
						case 'R':
							goto IL_011E;
						case 'S':
							goto IL_0183;
						default:
							goto IL_019C;
						}
					}
				}
				else if (c != 'a')
				{
					if (c == 'h')
					{
						goto IL_00B1;
					}
					switch (c)
					{
					case 'p':
						goto IL_00E9;
					case 'q':
						goto IL_00CD;
					case 'r':
						goto IL_011E;
					case 's':
						goto IL_0183;
					default:
						goto IL_019C;
					}
				}
				if (StringUtil.EqualsIgnoreCase(name, "AUTH_TYPE"))
				{
					return this._request.CalcDynamicServerVariable(DynamicServerVariable.AUTH_TYPE);
				}
				if (StringUtil.EqualsIgnoreCase(name, "AUTH_USER"))
				{
					return this._request.CalcDynamicServerVariable(DynamicServerVariable.AUTH_USER);
				}
				goto IL_019C;
				IL_00B1:
				if (StringUtil.EqualsIgnoreCase(name, "HTTP_USER_AGENT"))
				{
					return this._request.UserAgent;
				}
				goto IL_019C;
				IL_00CD:
				if (StringUtil.EqualsIgnoreCase(name, "QUERY_STRING"))
				{
					return this._request.QueryStringText;
				}
				goto IL_019C;
				IL_00E9:
				if (StringUtil.EqualsIgnoreCase(name, "PATH_INFO"))
				{
					return this._request.Path;
				}
				if (StringUtil.EqualsIgnoreCase(name, "PATH_TRANSLATED"))
				{
					return this._request.PhysicalPath;
				}
				goto IL_019C;
				IL_011E:
				if (StringUtil.EqualsIgnoreCase(name, "REQUEST_METHOD"))
				{
					return this._request.HttpMethod;
				}
				if (StringUtil.EqualsIgnoreCase(name, "REMOTE_USER"))
				{
					return this._request.CalcDynamicServerVariable(DynamicServerVariable.AUTH_USER);
				}
				if (StringUtil.EqualsIgnoreCase(name, "REMOTE_HOST"))
				{
					return this._request.UserHostName;
				}
				if (StringUtil.EqualsIgnoreCase(name, "REMOTE_ADDRESS"))
				{
					return this._request.UserHostAddress;
				}
				goto IL_019C;
				IL_0183:
				if (StringUtil.EqualsIgnoreCase(name, "SCRIPT_NAME"))
				{
					return this._request.FilePath;
				}
			}
			IL_019C:
			return null;
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0002253A File Offset: 0x0002153A
		public override IEnumerator GetEnumerator()
		{
			this.Populate();
			return base.GetEnumerator();
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00022548 File Offset: 0x00021548
		public override int Count
		{
			get
			{
				this.Populate();
				return base.Count;
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00022556 File Offset: 0x00021556
		public override void Add(string name, string value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0002255D File Offset: 0x0002155D
		public override void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00022564 File Offset: 0x00021564
		public override string Get(string name)
		{
			if (!this._populated)
			{
				string simpleServerVar = this.GetSimpleServerVar(name);
				if (simpleServerVar != null)
				{
					return simpleServerVar;
				}
				this.Populate();
			}
			if (this._iis7workerRequest != null)
			{
				string text = this.GetServerVar(base.BaseGet(name));
				if (string.IsNullOrEmpty(text))
				{
					text = this._request.FetchServerVariable(name);
				}
				return text;
			}
			return this.GetServerVar(base.BaseGet(name));
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x000225C8 File Offset: 0x000215C8
		public override string[] GetValues(string name)
		{
			string text = this.Get(name);
			if (text == null)
			{
				return null;
			}
			return new string[] { text };
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x000225EE File Offset: 0x000215EE
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.High)]
		public override void Set(string name, string value)
		{
			if (this._iis7workerRequest == null)
			{
				throw new PlatformNotSupportedException();
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.SetNoDemand(name, value);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00022614 File Offset: 0x00021614
		internal void SetNoDemand(string name, string value)
		{
			if (value == null)
			{
				value = string.Empty;
			}
			this._iis7workerRequest.SetServerVariable(name, value);
			this.SetServerVariableManagedOnly(name, value);
			this.SynchronizeHeader(name, value);
			this._request.InvalidateParams();
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00022648 File Offset: 0x00021648
		private void SynchronizeHeader(string name, string value)
		{
			if (StringUtil.StringStartsWith(name, "HTTP_"))
			{
				string text = name.Substring("HTTP_".Length);
				text = text.Replace('_', '-');
				int knownRequestHeaderIndex = HttpWorkerRequest.GetKnownRequestHeaderIndex(text);
				if (knownRequestHeaderIndex > -1)
				{
					text = HttpWorkerRequest.GetKnownRequestHeaderName(knownRequestHeaderIndex);
				}
				HttpHeaderCollection httpHeaderCollection = this._request.Headers as HttpHeaderCollection;
				if (httpHeaderCollection != null)
				{
					httpHeaderCollection.SynchronizeHeader(text, value);
				}
			}
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x000226AC File Offset: 0x000216AC
		internal void SynchronizeServerVariable(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (value != null)
			{
				this.SetServerVariableManagedOnly(name, value);
			}
			else
			{
				base.Remove(name);
			}
			this._request.InvalidateParams();
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x000226DC File Offset: 0x000216DC
		private void SetServerVariableManagedOnly(string name, string value)
		{
			this.Populate();
			HttpServerVarsCollectionEntry httpServerVarsCollectionEntry = (HttpServerVarsCollectionEntry)base.BaseGet(name);
			if (httpServerVarsCollectionEntry != null && httpServerVarsCollectionEntry.IsDynamic)
			{
				throw new HttpException(SR.GetString("Server_variable_cannot_be_modified"));
			}
			base.InvalidateCachedArrays();
			base.BaseSet(name, new HttpServerVarsCollectionEntry(name, value));
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0002272B File Offset: 0x0002172B
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.High)]
		public override void Remove(string name)
		{
			if (this._iis7workerRequest == null)
			{
				throw new PlatformNotSupportedException();
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.RemoveNoDemand(name);
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00022750 File Offset: 0x00021750
		internal void RemoveNoDemand(string name)
		{
			this._iis7workerRequest.SetServerVariable(name, null);
			base.Remove(name);
			this.SynchronizeHeader(name, null);
			this._request.InvalidateParams();
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00022779 File Offset: 0x00021779
		public override string Get(int index)
		{
			this.Populate();
			return this.GetServerVar(base.BaseGet(index));
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00022790 File Offset: 0x00021790
		public override string[] GetValues(int index)
		{
			string text = this.Get(index);
			if (text == null)
			{
				return null;
			}
			return new string[] { text };
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x000227B6 File Offset: 0x000217B6
		public override string GetKey(int index)
		{
			this.Populate();
			return base.GetKey(index);
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x000227C5 File Offset: 0x000217C5
		public override string[] AllKeys
		{
			get
			{
				this.Populate();
				return base.AllKeys;
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x000227D4 File Offset: 0x000217D4
		internal override string ToString(bool urlencoded)
		{
			this.Populate();
			StringBuilder stringBuilder = new StringBuilder();
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append('&');
				}
				string text = this.GetKey(i);
				if (urlencoded)
				{
					text = HttpUtility.UrlEncodeUnicode(text);
				}
				stringBuilder.Append(text);
				stringBuilder.Append('=');
				string text2 = this.Get(i);
				if (urlencoded)
				{
					text2 = HttpUtility.UrlEncodeUnicode(text2);
				}
				stringBuilder.Append(text2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04001159 RID: 4441
		private bool _populated;

		// Token: 0x0400115A RID: 4442
		private HttpRequest _request;

		// Token: 0x0400115B RID: 4443
		private IIS7WorkerRequest _iis7workerRequest;
	}
}
