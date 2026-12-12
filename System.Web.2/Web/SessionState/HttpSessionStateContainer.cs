using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Threading;

namespace System.Web.SessionState
{
	// Token: 0x0200036D RID: 877
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class HttpSessionStateContainer : IHttpSessionState
	{
		// Token: 0x06002A81 RID: 10881 RVA: 0x000BC870 File Offset: 0x000BB870
		public HttpSessionStateContainer(string id, ISessionStateItemCollection sessionItems, HttpStaticObjectsCollection staticObjects, int timeout, bool newSession, HttpCookieMode cookieMode, SessionStateMode mode, bool isReadonly)
			: this(null, id, sessionItems, staticObjects, timeout, newSession, cookieMode, mode, isReadonly)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x000BC8A0 File Offset: 0x000BB8A0
		internal HttpSessionStateContainer(SessionStateModule stateModule, string id, ISessionStateItemCollection sessionItems, HttpStaticObjectsCollection staticObjects, int timeout, bool newSession, HttpCookieMode cookieMode, SessionStateMode mode, bool isReadonly)
		{
			this._stateModule = stateModule;
			this._id = id;
			this._sessionItems = sessionItems;
			this._staticObjects = staticObjects;
			this._timeout = timeout;
			this._newSession = newSession;
			this._cookieMode = cookieMode;
			this._mode = mode;
			this._isReadonly = isReadonly;
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x000BC8F8 File Offset: 0x000BB8F8
		internal HttpSessionStateContainer()
		{
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06002A84 RID: 10884 RVA: 0x000BC900 File Offset: 0x000BB900
		public string SessionID
		{
			get
			{
				if (this._id == null)
				{
					this._id = this._stateModule.DelayedGetSessionId();
				}
				return this._id;
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06002A85 RID: 10885 RVA: 0x000BC921 File Offset: 0x000BB921
		// (set) Token: 0x06002A86 RID: 10886 RVA: 0x000BC92C File Offset: 0x000BB92C
		public int Timeout
		{
			get
			{
				return this._timeout;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentException(SR.GetString("Timeout_must_be_positive"));
				}
				if (value > 525600 && (this.Mode == SessionStateMode.InProc || this.Mode == SessionStateMode.StateServer))
				{
					throw new ArgumentException(SR.GetString("Invalid_cache_based_session_timeout"));
				}
				this._timeout = value;
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06002A87 RID: 10887 RVA: 0x000BC97E File Offset: 0x000BB97E
		public bool IsNewSession
		{
			get
			{
				return this._newSession;
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06002A88 RID: 10888 RVA: 0x000BC986 File Offset: 0x000BB986
		public SessionStateMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06002A89 RID: 10889 RVA: 0x000BC98E File Offset: 0x000BB98E
		public bool IsCookieless
		{
			get
			{
				if (this._stateModule != null)
				{
					return this._stateModule.SessionIDManagerUseCookieless;
				}
				return this.CookieMode == HttpCookieMode.UseUri;
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06002A8A RID: 10890 RVA: 0x000BC9AD File Offset: 0x000BB9AD
		public HttpCookieMode CookieMode
		{
			get
			{
				return this._cookieMode;
			}
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x000BC9B5 File Offset: 0x000BB9B5
		public void Abandon()
		{
			this._abandon = true;
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06002A8C RID: 10892 RVA: 0x000BC9BE File Offset: 0x000BB9BE
		// (set) Token: 0x06002A8D RID: 10893 RVA: 0x000BC9CF File Offset: 0x000BB9CF
		public int LCID
		{
			get
			{
				return Thread.CurrentThread.CurrentCulture.LCID;
			}
			set
			{
				Thread.CurrentThread.CurrentCulture = HttpServerUtility.CreateReadOnlyCultureInfo(value);
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06002A8E RID: 10894 RVA: 0x000BC9E1 File Offset: 0x000BB9E1
		// (set) Token: 0x06002A8F RID: 10895 RVA: 0x000BCA09 File Offset: 0x000BBA09
		public int CodePage
		{
			get
			{
				if (HttpContext.Current != null)
				{
					return HttpContext.Current.Response.ContentEncoding.CodePage;
				}
				return Encoding.Default.CodePage;
			}
			set
			{
				if (HttpContext.Current != null)
				{
					HttpContext.Current.Response.ContentEncoding = Encoding.GetEncoding(value);
				}
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06002A90 RID: 10896 RVA: 0x000BCA27 File Offset: 0x000BBA27
		public bool IsAbandoned
		{
			get
			{
				return this._abandon;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x000BCA2F File Offset: 0x000BBA2F
		public HttpStaticObjectsCollection StaticObjects
		{
			get
			{
				return this._staticObjects;
			}
		}

		// Token: 0x1700091C RID: 2332
		public object this[string name]
		{
			get
			{
				return this._sessionItems[name];
			}
			set
			{
				this._sessionItems[name] = value;
			}
		}

		// Token: 0x1700091D RID: 2333
		public object this[int index]
		{
			get
			{
				return this._sessionItems[index];
			}
			set
			{
				this._sessionItems[index] = value;
			}
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x000BCA71 File Offset: 0x000BBA71
		public void Add(string name, object value)
		{
			this._sessionItems[name] = value;
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x000BCA80 File Offset: 0x000BBA80
		public void Remove(string name)
		{
			this._sessionItems.Remove(name);
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x000BCA8E File Offset: 0x000BBA8E
		public void RemoveAt(int index)
		{
			this._sessionItems.RemoveAt(index);
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x000BCA9C File Offset: 0x000BBA9C
		public void Clear()
		{
			this._sessionItems.Clear();
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x000BCAA9 File Offset: 0x000BBAA9
		public void RemoveAll()
		{
			this.Clear();
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06002A9B RID: 10907 RVA: 0x000BCAB1 File Offset: 0x000BBAB1
		public int Count
		{
			get
			{
				return this._sessionItems.Count;
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06002A9C RID: 10908 RVA: 0x000BCABE File Offset: 0x000BBABE
		public NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				return this._sessionItems.Keys;
			}
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x000BCACB File Offset: 0x000BBACB
		public IEnumerator GetEnumerator()
		{
			return this._sessionItems.GetEnumerator();
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x000BCAD8 File Offset: 0x000BBAD8
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06002A9F RID: 10911 RVA: 0x000BCB08 File Offset: 0x000BBB08
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06002AA0 RID: 10912 RVA: 0x000BCB0B File Offset: 0x000BBB0B
		public bool IsReadOnly
		{
			get
			{
				return this._isReadonly;
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06002AA1 RID: 10913 RVA: 0x000BCB13 File Offset: 0x000BBB13
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F6A RID: 8042
		private string _id;

		// Token: 0x04001F6B RID: 8043
		private ISessionStateItemCollection _sessionItems;

		// Token: 0x04001F6C RID: 8044
		private HttpStaticObjectsCollection _staticObjects;

		// Token: 0x04001F6D RID: 8045
		private int _timeout;

		// Token: 0x04001F6E RID: 8046
		private bool _newSession;

		// Token: 0x04001F6F RID: 8047
		private HttpCookieMode _cookieMode;

		// Token: 0x04001F70 RID: 8048
		private SessionStateMode _mode;

		// Token: 0x04001F71 RID: 8049
		private bool _abandon;

		// Token: 0x04001F72 RID: 8050
		private bool _isReadonly;

		// Token: 0x04001F73 RID: 8051
		private SessionStateModule _stateModule;
	}
}
