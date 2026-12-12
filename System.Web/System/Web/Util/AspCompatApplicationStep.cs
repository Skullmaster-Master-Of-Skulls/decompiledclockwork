using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Caching;
using System.Web.SessionState;
using Microsoft.Win32;

namespace System.Web.Util
{
	// Token: 0x020001EC RID: 492
	internal class AspCompatApplicationStep : HttpApplication.IExecutionStep, IManagedContext
	{
		// Token: 0x0600184A RID: 6218 RVA: 0x0004B6F2 File Offset: 0x000498F2
		internal AspCompatApplicationStep(HttpContext context, AspCompatCallback code)
		{
			this._code = code;
			this.Init(context, context.ApplicationInstance);
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x0004B70E File Offset: 0x0004990E
		private AspCompatApplicationStep(HttpContext context, HttpApplication app, string sessionId, EventHandler codeEventHandler, object codeEventSource, EventArgs codeEventArgs)
		{
			this._codeEventHandler = codeEventHandler;
			this._codeEventSource = codeEventSource;
			this._codeEventArgs = codeEventArgs;
			this._sessionId = sessionId;
			this.Init(context, app);
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x0004B740 File Offset: 0x00049940
		private void Init(HttpContext context, HttpApplication app)
		{
			this._context = context;
			this._app = app;
			this._execCallback = new AspCompatCallback(this.OnAspCompatExecution);
			this._compCallback = new WorkItemCallback(this.OnAspCompatCompletion);
			if (this._sessionId == null && this._context != null && this._context.Session != null)
			{
				this._sessionId = this._context.Session.SessionID;
			}
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x0004B7B2 File Offset: 0x000499B2
		private void MarkCallContext(AspCompatApplicationStep mark)
		{
			CallContext.SetData("AspCompat", mark);
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x0600184E RID: 6222 RVA: 0x0004B7BF File Offset: 0x000499BF
		private static AspCompatApplicationStep Current
		{
			get
			{
				return (AspCompatApplicationStep)CallContext.GetData("AspCompat");
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x0600184F RID: 6223 RVA: 0x0004B7D0 File Offset: 0x000499D0
		internal static bool IsInAspCompatMode
		{
			get
			{
				return AspCompatApplicationStep.Current != null;
			}
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x0004B7DA File Offset: 0x000499DA
		void HttpApplication.IExecutionStep.Execute()
		{
			SynchronizationContextUtil.ValidateModeForAspCompat();
			if (this._code != null)
			{
				this._code();
				return;
			}
			if (this._codeEventHandler != null)
			{
				this._codeEventHandler(this._codeEventSource, this._codeEventArgs);
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x000097B7 File Offset: 0x000079B7
		bool HttpApplication.IExecutionStep.CompletedSynchronously
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001852 RID: 6226 RVA: 0x0004B814 File Offset: 0x00049A14
		bool HttpApplication.IExecutionStep.IsCancellable
		{
			get
			{
				return this._context != null;
			}
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x0004B81F File Offset: 0x00049A1F
		private void RememberStaComponent(object component)
		{
			if (this._staComponents == null)
			{
				this._staComponents = new ArrayList();
			}
			this._staComponents.Add(component);
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x0004B844 File Offset: 0x00049A44
		private bool IsStaComponentInSessionState(object component)
		{
			if (this._context == null)
			{
				return false;
			}
			HttpSessionState session = this._context.Session;
			if (session == null)
			{
				return false;
			}
			int count = session.Count;
			for (int i = 0; i < count; i++)
			{
				if (component == session[i])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x0004B88C File Offset: 0x00049A8C
		internal static bool AnyStaObjectsInSessionState(HttpSessionState session)
		{
			if (session == null)
			{
				return false;
			}
			int count = session.Count;
			for (int i = 0; i < count; i++)
			{
				object obj = session[i];
				if (obj != null && obj.GetType().FullName == "System.__ComObject" && UnsafeNativeMethods.AspCompatIsApartmentComponent(obj) != 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x0004B8E0 File Offset: 0x00049AE0
		internal static void OnPageStart(object component)
		{
			if (!AspCompatApplicationStep.IsInAspCompatMode)
			{
				return;
			}
			int num = UnsafeNativeMethods.AspCompatOnPageStart(component);
			if (num != 1)
			{
				throw new HttpException(SR.GetString("Error_onpagestart"));
			}
			if (UnsafeNativeMethods.AspCompatIsApartmentComponent(component) != 0)
			{
				AspCompatApplicationStep.Current.RememberStaComponent(component);
			}
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x0004B924 File Offset: 0x00049B24
		internal static void OnPageStartSessionObjects()
		{
			if (!AspCompatApplicationStep.IsInAspCompatMode)
			{
				return;
			}
			HttpContext context = AspCompatApplicationStep.Current._context;
			if (context == null)
			{
				return;
			}
			HttpSessionState session = context.Session;
			if (session == null)
			{
				return;
			}
			int count = session.Count;
			for (int i = 0; i < count; i++)
			{
				object obj = session[i];
				if (obj != null && !(obj is string))
				{
					int num = UnsafeNativeMethods.AspCompatOnPageStart(obj);
					if (num != 1)
					{
						throw new HttpException(SR.GetString("Error_onpagestart"));
					}
				}
			}
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x0004B99C File Offset: 0x00049B9C
		internal static void CheckThreadingModel(string progidDisplayName, Guid clsid)
		{
			if (AspCompatApplicationStep.IsInAspCompatMode)
			{
				return;
			}
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			string text = "s" + progidDisplayName;
			string text2 = (string)internalCache.Get(text);
			RegistryKey registryKey = null;
			if (text2 == null)
			{
				try
				{
					RegistryKey classesRoot = Registry.ClassesRoot;
					string text3 = "CLSID\\{";
					Guid guid = clsid;
					registryKey = classesRoot.OpenSubKey(text3 + guid.ToString() + "}\\InprocServer32");
					if (registryKey != null)
					{
						text2 = (string)registryKey.GetValue("ThreadingModel");
					}
				}
				catch
				{
				}
				finally
				{
					if (registryKey != null)
					{
						registryKey.Close();
					}
				}
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				internalCache.Insert(text, text2, null);
			}
			if (StringUtil.EqualsIgnoreCase(text2, "Apartment"))
			{
				throw new HttpException(SR.GetString("Apartment_component_not_allowed", new object[] { progidDisplayName }));
			}
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x0004BA7C File Offset: 0x00049C7C
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		internal IAsyncResult BeginAspCompatExecution(AsyncCallback cb, object extraData)
		{
			SynchronizationContextUtil.ValidateModeForAspCompat();
			if (AspCompatApplicationStep.IsInAspCompatMode)
			{
				bool flag = true;
				Exception ex = this._app.ExecuteStep(this, ref flag);
				this._ar = new HttpAsyncResult(cb, extraData, true, null, ex);
				this._syncCaller = true;
			}
			else
			{
				this._ar = new HttpAsyncResult(cb, extraData);
				this._syncCaller = cb == null;
				this._rootedThis = GCHandle.Alloc(this);
				bool flag2 = this._sessionId != null;
				int num = (flag2 ? this._sessionId.GetHashCode() : 0);
				if (UnsafeNativeMethods.AspCompatProcessRequest(this._execCallback, this, flag2, num) != 1)
				{
					this._rootedThis.Free();
					this._ar.Complete(true, null, new HttpException(SR.GetString("Cannot_access_AspCompat")));
				}
			}
			return this._ar;
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x0004BB3C File Offset: 0x00049D3C
		internal void EndAspCompatExecution(IAsyncResult ar)
		{
			this._ar.End();
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0004BB4C File Offset: 0x00049D4C
		internal static void RaiseAspCompatEvent(HttpContext context, HttpApplication app, string sessionId, EventHandler eventHandler, object source, EventArgs eventArgs)
		{
			AspCompatApplicationStep aspCompatApplicationStep = new AspCompatApplicationStep(context, app, sessionId, eventHandler, source, eventArgs);
			IAsyncResult asyncResult = aspCompatApplicationStep.BeginAspCompatExecution(null, null);
			if (!asyncResult.IsCompleted)
			{
				WaitHandle asyncWaitHandle = asyncResult.AsyncWaitHandle;
				if (asyncWaitHandle != null)
				{
					asyncWaitHandle.WaitOne();
				}
				else
				{
					while (!asyncResult.IsCompleted)
					{
						Thread.Sleep(1);
					}
				}
			}
			aspCompatApplicationStep.EndAspCompatExecution(asyncResult);
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x0004BBA0 File Offset: 0x00049DA0
		private void ExecuteAspCompatCode()
		{
			this.MarkCallContext(this);
			try
			{
				bool flag = true;
				if (this._context != null)
				{
					ThreadContext threadContext = null;
					try
					{
						threadContext = this._app.OnThreadEnter();
						this._error = this._app.ExecuteStep(this, ref flag);
						return;
					}
					finally
					{
						if (threadContext != null)
						{
							threadContext.DisassociateFromCurrentThread();
						}
					}
				}
				this._error = this._app.ExecuteStep(this, ref flag);
			}
			finally
			{
				this.MarkCallContext(null);
			}
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x0004BC28 File Offset: 0x00049E28
		private void OnAspCompatExecution()
		{
			try
			{
				if (this._syncCaller)
				{
					this.ExecuteAspCompatCode();
				}
				else
				{
					HttpApplication app = this._app;
					lock (app)
					{
						this.ExecuteAspCompatCode();
					}
				}
			}
			finally
			{
				UnsafeNativeMethods.AspCompatOnPageEnd();
				if (this._staComponents != null)
				{
					foreach (object obj in this._staComponents)
					{
						if (!this.IsStaComponentInSessionState(obj))
						{
							Marshal.ReleaseComObject(obj);
						}
					}
				}
				this._ar.SetComplete();
				WorkItem.PostInternal(this._compCallback);
			}
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0004BCFC File Offset: 0x00049EFC
		private void OnAspCompatCompletion()
		{
			this._rootedThis.Free();
			this._ar.Complete(false, null, this._error);
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x0004BD1C File Offset: 0x00049F1C
		private static string EncodeTab(string value)
		{
			if (string.IsNullOrEmpty(value) || value.IndexOfAny(AspCompatApplicationStep.TabOrBackSpace) < 0)
			{
				return value;
			}
			return value.Replace("\b", "\bB").Replace("\t", "\bT");
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0004BD55 File Offset: 0x00049F55
		private static string EncodeTab(object value)
		{
			return AspCompatApplicationStep.EncodeTab((string)value);
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x0004BD64 File Offset: 0x00049F64
		private static string CollectionToString(NameValueCollection c)
		{
			int count = c.Count;
			if (count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(256);
			for (int i = 0; i < count; i++)
			{
				string text = AspCompatApplicationStep.EncodeTab(c.GetKey(i));
				string[] values = c.GetValues(i);
				int num = ((values != null) ? values.Length : 0);
				stringBuilder.Append(text + "\t" + num.ToString() + "\t");
				for (int j = 0; j < num; j++)
				{
					stringBuilder.Append(AspCompatApplicationStep.EncodeTab(values[j]));
					if (j < values.Length - 1)
					{
						stringBuilder.Append("\t");
					}
				}
				if (i < count - 1)
				{
					stringBuilder.Append("\t");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x0004BE30 File Offset: 0x0004A030
		private static string CookiesToString(HttpCookieCollection cc)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			StringBuilder stringBuilder2 = new StringBuilder(128);
			int count = cc.Count;
			stringBuilder.Append(count.ToString() + "\t");
			for (int i = 0; i < count; i++)
			{
				HttpCookie httpCookie = cc[i];
				string text = AspCompatApplicationStep.EncodeTab(httpCookie.Name);
				string text2 = AspCompatApplicationStep.EncodeTab(httpCookie.Value);
				stringBuilder.Append(text + "\t" + text2 + "\t");
				if (i > 0)
				{
					stringBuilder2.Append(";" + text + "=" + text2);
				}
				else
				{
					stringBuilder2.Append(text + "=" + text2);
				}
				NameValueCollection values = httpCookie.Values;
				int count2 = values.Count;
				bool flag = false;
				if (values.HasKeys())
				{
					for (int j = 0; j < count2; j++)
					{
						string key = values.GetKey(j);
						if (!string.IsNullOrEmpty(key))
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					stringBuilder.Append(count2.ToString() + "\t");
					for (int k = 0; k < count2; k++)
					{
						stringBuilder.Append(AspCompatApplicationStep.EncodeTab(values.GetKey(k)) + "\t" + AspCompatApplicationStep.EncodeTab(values.Get(k)) + "\t");
					}
				}
				else
				{
					stringBuilder.Append("0\t");
				}
			}
			stringBuilder2.Append("\t");
			stringBuilder2.Append(stringBuilder.ToString());
			return stringBuilder2.ToString();
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x0004BFCC File Offset: 0x0004A1CC
		private static string StringArrayToString(string[] ss)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			if (ss != null)
			{
				for (int i = 0; i < ss.Length; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append("\t");
					}
					stringBuilder.Append(AspCompatApplicationStep.EncodeTab(ss[i]));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x0004C01C File Offset: 0x0004A21C
		private static string EnumKeysToString(IEnumerator e)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			if (e.MoveNext())
			{
				stringBuilder.Append(AspCompatApplicationStep.EncodeTab(e.Current));
				while (e.MoveNext())
				{
					stringBuilder.Append("\t");
					stringBuilder.Append(AspCompatApplicationStep.EncodeTab(e.Current));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x0004C07C File Offset: 0x0004A27C
		private static string DictEnumKeysToString(IDictionaryEnumerator e)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			if (e.MoveNext())
			{
				stringBuilder.Append(AspCompatApplicationStep.EncodeTab(e.Key));
				while (e.MoveNext())
				{
					stringBuilder.Append("\t");
					stringBuilder.Append(AspCompatApplicationStep.EncodeTab(e.Key));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x0004C0DC File Offset: 0x0004A2DC
		int IManagedContext.Context_IsPresent()
		{
			if (this._context == null)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x0004C0E9 File Offset: 0x0004A2E9
		void IManagedContext.Application_Lock()
		{
			this._context.Application.Lock();
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x0004C0FB File Offset: 0x0004A2FB
		void IManagedContext.Application_UnLock()
		{
			this._context.Application.UnLock();
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0004C10D File Offset: 0x0004A30D
		string IManagedContext.Application_GetContentsNames()
		{
			return AspCompatApplicationStep.StringArrayToString(this._context.Application.AllKeys);
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0004C124 File Offset: 0x0004A324
		string IManagedContext.Application_GetStaticNames()
		{
			return AspCompatApplicationStep.DictEnumKeysToString((IDictionaryEnumerator)this._context.Application.StaticObjects.GetEnumerator());
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0004C145 File Offset: 0x0004A345
		object IManagedContext.Application_GetContentsObject(string name)
		{
			return this._context.Application[name];
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x0004C158 File Offset: 0x0004A358
		void IManagedContext.Application_SetContentsObject(string name, object obj)
		{
			this._context.Application[name] = obj;
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0004C16C File Offset: 0x0004A36C
		void IManagedContext.Application_RemoveContentsObject(string name)
		{
			this._context.Application.Remove(name);
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x0004C17F File Offset: 0x0004A37F
		void IManagedContext.Application_RemoveAllContentsObjects()
		{
			this._context.Application.RemoveAll();
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x0004C191 File Offset: 0x0004A391
		object IManagedContext.Application_GetStaticObject(string name)
		{
			return this._context.Application.StaticObjects[name];
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x0004C1AC File Offset: 0x0004A3AC
		string IManagedContext.Request_GetAsString(int what)
		{
			string empty = string.Empty;
			switch (what)
			{
			case 1:
				return AspCompatApplicationStep.CollectionToString(this._context.Request.QueryString);
			case 2:
				return AspCompatApplicationStep.CollectionToString(this._context.Request.Form);
			case 3:
				return string.Empty;
			case 4:
				return AspCompatApplicationStep.CollectionToString(this._context.Request.ServerVariables);
			default:
				return empty;
			}
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x0004C224 File Offset: 0x0004A424
		string IManagedContext.Request_GetCookiesAsString()
		{
			return AspCompatApplicationStep.CookiesToString(this._context.Request.Cookies);
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x0004C23B File Offset: 0x0004A43B
		int IManagedContext.Request_GetTotalBytes()
		{
			return this._context.Request.TotalBytes;
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x0004C24D File Offset: 0x0004A44D
		int IManagedContext.Request_BinaryRead(byte[] bytes, int size)
		{
			return this._context.Request.InputStream.Read(bytes, 0, size);
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x0004C267 File Offset: 0x0004A467
		string IManagedContext.Response_GetCookiesAsString()
		{
			return AspCompatApplicationStep.CookiesToString(this._context.Response.Cookies);
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x0004C27E File Offset: 0x0004A47E
		void IManagedContext.Response_AddCookie(string name)
		{
			this._context.Response.Cookies.Add(new HttpCookie(name));
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x0004C29B File Offset: 0x0004A49B
		void IManagedContext.Response_SetCookieText(string name, string text)
		{
			this._context.Response.Cookies[name].Value = text;
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x0004C2B9 File Offset: 0x0004A4B9
		void IManagedContext.Response_SetCookieSubValue(string name, string key, string value)
		{
			this._context.Response.Cookies[name].Values[key] = value;
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x0004C2DD File Offset: 0x0004A4DD
		void IManagedContext.Response_SetCookieExpires(string name, double dtExpires)
		{
			this._context.Response.Cookies[name].Expires = DateTime.FromOADate(dtExpires);
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x0004C300 File Offset: 0x0004A500
		void IManagedContext.Response_SetCookieDomain(string name, string domain)
		{
			this._context.Response.Cookies[name].Domain = domain;
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x0004C31E File Offset: 0x0004A51E
		void IManagedContext.Response_SetCookiePath(string name, string path)
		{
			this._context.Response.Cookies[name].Path = path;
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x0004C33C File Offset: 0x0004A53C
		void IManagedContext.Response_SetCookieSecure(string name, int secure)
		{
			this._context.Response.Cookies[name].Secure = secure != 0;
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x0004C35D File Offset: 0x0004A55D
		void IManagedContext.Response_Write(string text)
		{
			this._context.Response.Write(text);
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x0004C370 File Offset: 0x0004A570
		void IManagedContext.Response_BinaryWrite(byte[] bytes, int size)
		{
			this._context.Response.OutputStream.Write(bytes, 0, size);
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x0004C38A File Offset: 0x0004A58A
		void IManagedContext.Response_Redirect(string url)
		{
			this._context.Response.Redirect(url);
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x0004C39D File Offset: 0x0004A59D
		void IManagedContext.Response_AddHeader(string name, string value)
		{
			this._context.Response.AppendHeader(name, value);
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x0004C3B1 File Offset: 0x0004A5B1
		void IManagedContext.Response_Pics(string value)
		{
			this._context.Response.Pics(value);
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x0004C3C4 File Offset: 0x0004A5C4
		void IManagedContext.Response_Clear()
		{
			this._context.Response.Clear();
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x0004C3D6 File Offset: 0x0004A5D6
		void IManagedContext.Response_Flush()
		{
			this._context.Response.Flush();
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x0004C3E8 File Offset: 0x0004A5E8
		void IManagedContext.Response_End()
		{
			this._context.Response.End();
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x0004C3FA File Offset: 0x0004A5FA
		void IManagedContext.Response_AppendToLog(string entry)
		{
			this._context.Response.AppendToLog(entry);
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x0004C40D File Offset: 0x0004A60D
		string IManagedContext.Response_GetContentType()
		{
			return this._context.Response.ContentType;
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x0004C41F File Offset: 0x0004A61F
		void IManagedContext.Response_SetContentType(string contentType)
		{
			this._context.Response.ContentType = contentType;
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x0004C432 File Offset: 0x0004A632
		string IManagedContext.Response_GetCharSet()
		{
			return this._context.Response.Charset;
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x0004C444 File Offset: 0x0004A644
		void IManagedContext.Response_SetCharSet(string charSet)
		{
			this._context.Response.Charset = charSet;
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x0004C457 File Offset: 0x0004A657
		string IManagedContext.Response_GetCacheControl()
		{
			return this._context.Response.CacheControl;
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x0004C469 File Offset: 0x0004A669
		void IManagedContext.Response_SetCacheControl(string cacheControl)
		{
			this._context.Response.CacheControl = cacheControl;
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x0004C47C File Offset: 0x0004A67C
		string IManagedContext.Response_GetStatus()
		{
			return this._context.Response.Status;
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x0004C48E File Offset: 0x0004A68E
		void IManagedContext.Response_SetStatus(string status)
		{
			this._context.Response.Status = status;
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x0004C4A1 File Offset: 0x0004A6A1
		int IManagedContext.Response_GetExpiresMinutes()
		{
			return this._context.Response.Expires;
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x0004C4B3 File Offset: 0x0004A6B3
		void IManagedContext.Response_SetExpiresMinutes(int expiresMinutes)
		{
			this._context.Response.Expires = expiresMinutes;
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x0004C4C8 File Offset: 0x0004A6C8
		double IManagedContext.Response_GetExpiresAbsolute()
		{
			return this._context.Response.ExpiresAbsolute.ToOADate();
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x0004C4ED File Offset: 0x0004A6ED
		void IManagedContext.Response_SetExpiresAbsolute(double dtExpires)
		{
			this._context.Response.ExpiresAbsolute = DateTime.FromOADate(dtExpires);
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x0004C505 File Offset: 0x0004A705
		int IManagedContext.Response_GetIsBuffering()
		{
			if (!this._context.Response.BufferOutput)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x0004C51C File Offset: 0x0004A71C
		void IManagedContext.Response_SetIsBuffering(int isBuffering)
		{
			this._context.Response.BufferOutput = isBuffering != 0;
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x0004C532 File Offset: 0x0004A732
		int IManagedContext.Response_IsClientConnected()
		{
			if (!this._context.Response.IsClientConnected)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x0004C549 File Offset: 0x0004A749
		object IManagedContext.Server_CreateObject(string progId)
		{
			return this._context.Server.CreateObject(progId);
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x0004C55C File Offset: 0x0004A75C
		string IManagedContext.Server_MapPath(string logicalPath)
		{
			return this._context.Server.MapPath(logicalPath);
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x00023F21 File Offset: 0x00022121
		string IManagedContext.Server_HTMLEncode(string str)
		{
			return HttpUtility.HtmlEncode(str);
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x0004C56F File Offset: 0x0004A76F
		string IManagedContext.Server_URLEncode(string str)
		{
			return this._context.Server.UrlEncode(str);
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x0004C582 File Offset: 0x0004A782
		string IManagedContext.Server_URLPathEncode(string str)
		{
			return this._context.Server.UrlPathEncode(str);
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x0004C595 File Offset: 0x0004A795
		int IManagedContext.Server_GetScriptTimeout()
		{
			return this._context.Server.ScriptTimeout;
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x0004C5A7 File Offset: 0x0004A7A7
		void IManagedContext.Server_SetScriptTimeout(int timeoutSeconds)
		{
			this._context.Server.ScriptTimeout = timeoutSeconds;
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x0004C5BA File Offset: 0x0004A7BA
		void IManagedContext.Server_Execute(string url)
		{
			this._context.Server.Execute(url);
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x0004C5CD File Offset: 0x0004A7CD
		void IManagedContext.Server_Transfer(string url)
		{
			this._context.Server.Transfer(url);
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x0004C5E0 File Offset: 0x0004A7E0
		int IManagedContext.Session_IsPresent()
		{
			if (this._context.Session == null)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x0004C5F2 File Offset: 0x0004A7F2
		string IManagedContext.Session_GetID()
		{
			return this._context.Session.SessionID;
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x0004C604 File Offset: 0x0004A804
		int IManagedContext.Session_GetTimeout()
		{
			return this._context.Session.Timeout;
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x0004C616 File Offset: 0x0004A816
		void IManagedContext.Session_SetTimeout(int value)
		{
			this._context.Session.Timeout = value;
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x0004C629 File Offset: 0x0004A829
		int IManagedContext.Session_GetCodePage()
		{
			return this._context.Session.CodePage;
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x0004C63B File Offset: 0x0004A83B
		void IManagedContext.Session_SetCodePage(int value)
		{
			this._context.Session.CodePage = value;
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x0004C64E File Offset: 0x0004A84E
		int IManagedContext.Session_GetLCID()
		{
			return this._context.Session.LCID;
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x0004C660 File Offset: 0x0004A860
		void IManagedContext.Session_SetLCID(int value)
		{
			this._context.Session.LCID = value;
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x0004C673 File Offset: 0x0004A873
		void IManagedContext.Session_Abandon()
		{
			this._context.Session.Abandon();
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x0004C685 File Offset: 0x0004A885
		string IManagedContext.Session_GetContentsNames()
		{
			return AspCompatApplicationStep.EnumKeysToString(this._context.Session.GetEnumerator());
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x0004C69C File Offset: 0x0004A89C
		string IManagedContext.Session_GetStaticNames()
		{
			return AspCompatApplicationStep.DictEnumKeysToString((IDictionaryEnumerator)this._context.Session.StaticObjects.GetEnumerator());
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x0004C6BD File Offset: 0x0004A8BD
		object IManagedContext.Session_GetContentsObject(string name)
		{
			return this._context.Session[name];
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x0004C6D0 File Offset: 0x0004A8D0
		void IManagedContext.Session_SetContentsObject(string name, object obj)
		{
			this._context.Session[name] = obj;
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x0004C6E4 File Offset: 0x0004A8E4
		void IManagedContext.Session_RemoveContentsObject(string name)
		{
			this._context.Session.Remove(name);
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x0004C6F7 File Offset: 0x0004A8F7
		void IManagedContext.Session_RemoveAllContentsObjects()
		{
			this._context.Session.RemoveAll();
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x0004C709 File Offset: 0x0004A909
		object IManagedContext.Session_GetStaticObject(string name)
		{
			return this._context.Session.StaticObjects[name];
		}

		// Token: 0x0400176D RID: 5997
		private GCHandle _rootedThis;

		// Token: 0x0400176E RID: 5998
		private HttpContext _context;

		// Token: 0x0400176F RID: 5999
		private HttpApplication _app;

		// Token: 0x04001770 RID: 6000
		private string _sessionId;

		// Token: 0x04001771 RID: 6001
		private AspCompatCallback _code;

		// Token: 0x04001772 RID: 6002
		private EventHandler _codeEventHandler;

		// Token: 0x04001773 RID: 6003
		private object _codeEventSource;

		// Token: 0x04001774 RID: 6004
		private EventArgs _codeEventArgs;

		// Token: 0x04001775 RID: 6005
		private Exception _error;

		// Token: 0x04001776 RID: 6006
		private HttpAsyncResult _ar;

		// Token: 0x04001777 RID: 6007
		private bool _syncCaller;

		// Token: 0x04001778 RID: 6008
		private AspCompatCallback _execCallback;

		// Token: 0x04001779 RID: 6009
		private WorkItemCallback _compCallback;

		// Token: 0x0400177A RID: 6010
		private ArrayList _staComponents;

		// Token: 0x0400177B RID: 6011
		private static char[] TabOrBackSpace = new char[] { '\t', '\b' };
	}
}
