using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Compilation;
using System.Web.Util;
using System.Xml;

namespace System.Web.UI
{
	/// <summary>Provides the <see cref="T:System.Web.UI.Page" /> class and the <see cref="T:System.Web.UI.UserControl" /> class with a base set of functionality.</summary>
	// Token: 0x0200030E RID: 782
	public abstract class TemplateControl : Control, INamingContainer, IFilterResolutionService
	{
		// Token: 0x06002409 RID: 9225 RVA: 0x0007591C File Offset: 0x00073B1C
		static TemplateControl()
		{
			TemplateControl._eventObjects.Add("Page_PreInit", Page.EventPreInit);
			TemplateControl._eventObjects.Add("Page_Init", Control.EventInit);
			TemplateControl._eventObjects.Add("Page_InitComplete", Page.EventInitComplete);
			TemplateControl._eventObjects.Add("Page_Load", Control.EventLoad);
			TemplateControl._eventObjects.Add("Page_PreLoad", Page.EventPreLoad);
			TemplateControl._eventObjects.Add("Page_LoadComplete", Page.EventLoadComplete);
			TemplateControl._eventObjects.Add("Page_PreRenderComplete", Page.EventPreRenderComplete);
			TemplateControl._eventObjects.Add("Page_DataBind", Control.EventDataBinding);
			TemplateControl._eventObjects.Add("Page_PreRender", Control.EventPreRender);
			TemplateControl._eventObjects.Add("Page_SaveStateComplete", Page.EventSaveStateComplete);
			TemplateControl._eventObjects.Add("Page_Unload", Control.EventUnload);
			TemplateControl._eventObjects.Add("Page_Error", TemplateControl.EventError);
			TemplateControl._eventObjects.Add("Page_AbortTransaction", TemplateControl.EventAbortTransaction);
			TemplateControl._eventObjects.Add("OnTransactionAbort", TemplateControl.EventAbortTransaction);
			TemplateControl._eventObjects.Add("Page_CommitTransaction", TemplateControl.EventCommitTransaction);
			TemplateControl._eventObjects.Add("OnTransactionCommit", TemplateControl.EventCommitTransaction);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.TemplateControl" /> class.</summary>
		// Token: 0x0600240A RID: 9226 RVA: 0x00075AB1 File Offset: 0x00073CB1
		protected TemplateControl()
		{
			this.Construct();
		}

		/// <summary>Performs design-time logic.</summary>
		// Token: 0x0600240B RID: 9227 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Construct()
		{
		}

		/// <summary>Occurs when a transaction completes.</summary>
		// Token: 0x14000039 RID: 57
		// (add) Token: 0x0600240C RID: 9228 RVA: 0x00075ABF File Offset: 0x00073CBF
		// (remove) Token: 0x0600240D RID: 9229 RVA: 0x00075AD2 File Offset: 0x00073CD2
		[WebSysDescription("Page_OnCommitTransaction")]
		public event EventHandler CommitTransaction
		{
			add
			{
				base.Events.AddHandler(TemplateControl.EventCommitTransaction, value);
			}
			remove
			{
				base.Events.RemoveHandler(TemplateControl.EventCommitTransaction, value);
			}
		}

		/// <summary>Gets or sets a Boolean value indicating whether themes apply to the control that is derived from the <see cref="T:System.Web.UI.TemplateControl" /> class. </summary>
		/// <returns>
		///     <see langword="true" /> to use themes; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x0600240E RID: 9230 RVA: 0x00075AE5 File Offset: 0x00073CE5
		// (set) Token: 0x0600240F RID: 9231 RVA: 0x00075AED File Offset: 0x00073CED
		[Browsable(true)]
		public override bool EnableTheming
		{
			get
			{
				return base.EnableTheming;
			}
			set
			{
				base.EnableTheming = value;
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.TemplateControl.CommitTransaction" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002410 RID: 9232 RVA: 0x00075AF8 File Offset: 0x00073CF8
		protected virtual void OnCommitTransaction(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TemplateControl.EventCommitTransaction];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Occurs when a user ends a transaction.</summary>
		// Token: 0x1400003A RID: 58
		// (add) Token: 0x06002411 RID: 9233 RVA: 0x00075B26 File Offset: 0x00073D26
		// (remove) Token: 0x06002412 RID: 9234 RVA: 0x00075B39 File Offset: 0x00073D39
		[WebSysDescription("Page_OnAbortTransaction")]
		public event EventHandler AbortTransaction
		{
			add
			{
				base.Events.AddHandler(TemplateControl.EventAbortTransaction, value);
			}
			remove
			{
				base.Events.RemoveHandler(TemplateControl.EventAbortTransaction, value);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.TemplateControl.AbortTransaction" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002413 RID: 9235 RVA: 0x00075B4C File Offset: 0x00073D4C
		protected virtual void OnAbortTransaction(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TemplateControl.EventAbortTransaction];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Occurs when an unhandled exception is thrown.</summary>
		// Token: 0x1400003B RID: 59
		// (add) Token: 0x06002414 RID: 9236 RVA: 0x00075B7A File Offset: 0x00073D7A
		// (remove) Token: 0x06002415 RID: 9237 RVA: 0x00075B8D File Offset: 0x00073D8D
		[WebSysDescription("Page_Error")]
		public event EventHandler Error
		{
			add
			{
				base.Events.AddHandler(TemplateControl.EventError, value);
			}
			remove
			{
				base.Events.RemoveHandler(TemplateControl.EventError, value);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.TemplateControl.Error" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002416 RID: 9238 RVA: 0x00075BA0 File Offset: 0x00073DA0
		protected virtual void OnError(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TemplateControl.EventError];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x00075BCE File Offset: 0x00073DCE
		internal void SetNoCompileBuildResult(BuildResultNoCompileTemplateControl noCompileBuildResult)
		{
			this._noCompileBuildResult = noCompileBuildResult;
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06002418 RID: 9240 RVA: 0x00075BD7 File Offset: 0x00073DD7
		internal bool NoCompile
		{
			get
			{
				return this._noCompileBuildResult != null;
			}
		}

		/// <summary>Initializes the control that is derived from the <see cref="T:System.Web.UI.TemplateControl" /> class.</summary>
		// Token: 0x06002419 RID: 9241 RVA: 0x00075BE2 File Offset: 0x00073DE2
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected virtual void FrameworkInitialize()
		{
			if (this.NoCompile)
			{
				if (!HttpRuntime.DisableProcessRequestInApplicationTrust && HttpRuntime.NamedPermissionSet != null && !HttpRuntime.ProcessRequestInApplicationTrust)
				{
					HttpRuntime.NamedPermissionSet.PermitOnly();
				}
				this._noCompileBuildResult.FrameworkInitialize(this);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.TemplateControl" /> control supports automatic events.</summary>
		/// <returns>Always<see langword=" true" />.</returns>
		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x0600241A RID: 9242 RVA: 0x000097B7 File Offset: 0x000079B7
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected virtual bool SupportAutoEvents
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x0600241B RID: 9243 RVA: 0x00075C17 File Offset: 0x00073E17
		internal IntPtr StringResourcePointer
		{
			get
			{
				return this._stringResourcePointer;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x0600241C RID: 9244 RVA: 0x00075C1F File Offset: 0x00073E1F
		internal int MaxResourceOffset
		{
			get
			{
				return this._maxResourceOffset;
			}
		}

		/// <summary>Reads a string resource. The <see cref="M:System.Web.UI.TemplateControl.ReadStringResource(System.Type)" /> method is not intended for use from within your code.</summary>
		/// <param name="t">The <see cref="T:System.Type" /> of the resource to read.</param>
		/// <returns>An object representing the resource.</returns>
		// Token: 0x0600241D RID: 9245 RVA: 0x00075C27 File Offset: 0x00073E27
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static object ReadStringResource(Type t)
		{
			return StringResourceManager.ReadSafeStringResource(t);
		}

		/// <summary>Reads a string resource. The <see cref="M:System.Web.UI.TemplateControl.ReadStringResource" /> method is not intended for use from within your code.</summary>
		/// <returns>An object representing the resource.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="M:System.Web.UI.TemplateControl.ReadStringResource" /> is no longer supported.</exception>
		// Token: 0x0600241E RID: 9246 RVA: 0x00075C2F File Offset: 0x00073E2F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object ReadStringResource()
		{
			return StringResourceManager.ReadSafeStringResource(base.GetType());
		}

		/// <summary>Accesses literal strings stored in a resource. The <see cref="M:System.Web.UI.TemplateControl.CreateResourceBasedLiteralControl(System.Int32,System.Int32,System.Boolean)" /> method is not intended for use from within your code.</summary>
		/// <param name="offset">The offset of the start of the string in the resource. </param>
		/// <param name="size">The size of the string in bytes. </param>
		/// <param name="fAsciiOnly">A Boolean value indicating if the string in the resource contains only 7-bit ASCII characters. </param>
		/// <returns>A <see cref="T:System.Web.UI.LiteralControl" /> representing a literal string in a resource.</returns>
		// Token: 0x0600241F RID: 9247 RVA: 0x00075C3C File Offset: 0x00073E3C
		protected LiteralControl CreateResourceBasedLiteralControl(int offset, int size, bool fAsciiOnly)
		{
			return new ResourceBasedLiteralControl(this, offset, size, fAsciiOnly);
		}

		/// <summary>Sets a pointer to a string resource. The <see cref="M:System.Web.UI.TemplateControl.SetStringResourcePointer(System.Object,System.Int32)" /> method is used by generated classes and is not intended for use from within your code.</summary>
		/// <param name="stringResourcePointer">An object representing the pointer to the string resource.</param>
		/// <param name="maxResourceOffset">The resource size. </param>
		// Token: 0x06002420 RID: 9248 RVA: 0x00075C48 File Offset: 0x00073E48
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void SetStringResourcePointer(object stringResourcePointer, int maxResourceOffset)
		{
			SafeStringResource safeStringResource = (SafeStringResource)stringResourcePointer;
			this._stringResourcePointer = safeStringResource.StringResourcePointer;
			this._maxResourceOffset = safeStringResource.ResourceSize;
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06002421 RID: 9249 RVA: 0x00075C74 File Offset: 0x00073E74
		internal VirtualPath VirtualPath
		{
			get
			{
				return this._virtualPath;
			}
		}

		/// <summary>Gets or sets the application-relative, virtual directory path to the file from which the control is parsed and compiled. </summary>
		/// <returns>A string representing the path.</returns>
		/// <exception cref="T:System.ArgumentNullException">The path that is set is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">The path that is set is not rooted. </exception>
		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06002422 RID: 9250 RVA: 0x00075C7C File Offset: 0x00073E7C
		// (set) Token: 0x06002423 RID: 9251 RVA: 0x00075C89 File Offset: 0x00073E89
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public string AppRelativeVirtualPath
		{
			get
			{
				return VirtualPath.GetAppRelativeVirtualPathString(this.TemplateControlVirtualPath);
			}
			set
			{
				this.TemplateControlVirtualPath = VirtualPath.CreateNonRelative(value);
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06002424 RID: 9252 RVA: 0x00075C74 File Offset: 0x00073E74
		// (set) Token: 0x06002425 RID: 9253 RVA: 0x00075C97 File Offset: 0x00073E97
		internal VirtualPath TemplateControlVirtualPath
		{
			get
			{
				return this._virtualPath;
			}
			set
			{
				this._virtualPath = value;
				base.TemplateControlVirtualDirectory = this._virtualPath.Parent;
			}
		}

		/// <summary>Returns a Boolean value indicating whether a device filter applies to the HTTP request.</summary>
		/// <param name="filterName">The browser name to test. </param>
		/// <returns>
		///     <see langword="true" /> if the client browser specified in <paramref name="filterName" /> is the same as the specified browser; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x06002426 RID: 9254 RVA: 0x00075CB1 File Offset: 0x00073EB1
		public virtual bool TestDeviceFilter(string filterName)
		{
			return this.Context.Request.Browser.IsBrowser(filterName);
		}

		/// <summary>Writes a resource string to an <see cref="T:System.Web.UI.HtmlTextWriter" /> control. The <see cref="M:System.Web.UI.TemplateControl.WriteUTF8ResourceString(System.Web.UI.HtmlTextWriter,System.Int32,System.Int32,System.Boolean)" /> method is used by generated classes and is not intended for use from within your code.</summary>
		/// <param name="output">The control to write to.</param>
		/// <param name="offset">The starting position within <paramref name="value" />.</param>
		/// <param name="size">The number of characters within <paramref name="value" /> to use.</param>
		/// <param name="fAsciiOnly">
		///       <see langword="true" /> to bypass re-encoding; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Data that is not valid is being accessed; <paramref name="offset" /> or <paramref name="size" /> is less than zero.- or -The sum of <paramref name="offset" /> and <paramref name="size" /> is greater than the resource size.</exception>
		// Token: 0x06002427 RID: 9255 RVA: 0x00075CC9 File Offset: 0x00073EC9
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void WriteUTF8ResourceString(HtmlTextWriter output, int offset, int size, bool fAsciiOnly)
		{
			if (offset < 0 || size < 0 || checked(offset + size) > this._maxResourceOffset)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			output.WriteUTF8ResourceString(this.StringResourcePointer, offset, size, fAsciiOnly);
		}

		/// <summary>The <see cref="P:System.Web.UI.TemplateControl.AutoHandlers" /> property has been deprecated in ASP.NET NET 2.0. It is used by generated classes and is not intended for use within your code.</summary>
		/// <returns>Always 0. </returns>
		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06002428 RID: 9256 RVA: 0x00007722 File Offset: 0x00005922
		// (set) Token: 0x06002429 RID: 9257 RVA: 0x00006164 File Offset: 0x00004364
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Use of this property is not recommended because it is no longer useful. http://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual int AutoHandlers
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x00004335 File Offset: 0x00002535
		internal override TemplateControl GetTemplateControl()
		{
			return this;
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x00075CFC File Offset: 0x00073EFC
		internal void HookUpAutomaticHandlers()
		{
			if (!this.SupportAutoEvents)
			{
				return;
			}
			object obj = TemplateControl._eventListCache[base.GetType()];
			TemplateControl.EventList eventList;
			if (obj == null)
			{
				object lockObject = TemplateControl._lockObject;
				lock (lockObject)
				{
					obj = (TemplateControl.EventList)TemplateControl._eventListCache[base.GetType()];
					if (obj == null)
					{
						eventList = new TemplateControl.EventList();
						this.GetDelegateInformation(eventList);
						if (eventList.IsEmpty)
						{
							obj = TemplateControl._emptyEventSingleton;
						}
						else
						{
							obj = eventList;
						}
						TemplateControl._eventListCache[base.GetType()] = obj;
					}
				}
			}
			if (obj == TemplateControl._emptyEventSingleton)
			{
				return;
			}
			eventList = (TemplateControl.EventList)obj;
			IDictionary<string, TemplateControl.SyncEventMethodInfo> syncEvents = eventList.SyncEvents;
			foreach (KeyValuePair<string, TemplateControl.SyncEventMethodInfo> keyValuePair in syncEvents)
			{
				string key = keyValuePair.Key;
				TemplateControl.SyncEventMethodInfo value = keyValuePair.Value;
				bool flag2 = false;
				MethodInfo methodInfo = value.MethodInfo;
				Delegate @delegate = base.Events[TemplateControl._eventObjects[key]];
				if (@delegate != null)
				{
					foreach (Delegate delegate2 in @delegate.GetInvocationList())
					{
						if (delegate2.Method.Equals(methodInfo))
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					IntPtr functionPointer = methodInfo.MethodHandle.GetFunctionPointer();
					EventHandler handler = new CalliEventHandlerDelegateProxy(this, functionPointer, value.IsArgless).Handler;
					base.Events.AddHandler(TemplateControl._eventObjects[key], handler);
				}
			}
			IDictionary<string, TemplateControl.AsyncEventMethodInfo> asyncEvents = eventList.AsyncEvents;
			TemplateControl.AsyncEventMethodInfo asyncEventMethodInfo;
			if (asyncEvents.TryGetValue("Page_PreRenderCompleteAsync", out asyncEventMethodInfo))
			{
				Page page = (Page)this;
				if (asyncEventMethodInfo.RequiresCancellationToken)
				{
					Func<CancellationToken, Task> func = FastDelegateCreator<Func<CancellationToken, Task>>.BindTo(this, asyncEventMethodInfo.MethodInfo);
					page.RegisterAsyncTask(new PageAsyncTask(func));
					return;
				}
				Func<Task> func2 = FastDelegateCreator<Func<Task>>.BindTo(this, asyncEventMethodInfo.MethodInfo);
				page.RegisterAsyncTask(new PageAsyncTask(func2));
			}
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x00075F10 File Offset: 0x00074110
		private void GetDelegateInformation(TemplateControl.EventList eventList)
		{
			if (HttpRuntime.IsFullTrust)
			{
				this.GetDelegateInformationWithNoAssert(eventList);
				return;
			}
			this.GetDelegateInformationWithAssert(eventList);
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x00075F28 File Offset: 0x00074128
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		private void GetDelegateInformationWithAssert(TemplateControl.EventList eventList)
		{
			this.GetDelegateInformationWithNoAssert(eventList);
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x00075F34 File Offset: 0x00074134
		private void GetDelegateInformationWithNoAssert(TemplateControl.EventList eventList)
		{
			IDictionary<string, TemplateControl.SyncEventMethodInfo> syncEvents = eventList.SyncEvents;
			IDictionary<string, TemplateControl.AsyncEventMethodInfo> asyncEvents = eventList.AsyncEvents;
			if (this is Page)
			{
				this.GetDelegateInformationFromSyncMethod("Page_PreInit", syncEvents);
				this.GetDelegateInformationFromSyncMethod("Page_PreLoad", syncEvents);
				this.GetDelegateInformationFromSyncMethod("Page_LoadComplete", syncEvents);
				this.GetDelegateInformationFromSyncMethod("Page_PreRenderComplete", syncEvents);
				this.GetDelegateInformationFromSyncMethod("Page_InitComplete", syncEvents);
				this.GetDelegateInformationFromSyncMethod("Page_SaveStateComplete", syncEvents);
				this.GetDelegateInformationFromAsyncMethod("Page_PreRenderCompleteAsync", asyncEvents);
			}
			this.GetDelegateInformationFromSyncMethod("Page_Init", syncEvents);
			this.GetDelegateInformationFromSyncMethod("Page_Load", syncEvents);
			this.GetDelegateInformationFromSyncMethod("Page_DataBind", syncEvents);
			this.GetDelegateInformationFromSyncMethod("Page_PreRender", syncEvents);
			this.GetDelegateInformationFromSyncMethod("Page_Unload", syncEvents);
			this.GetDelegateInformationFromSyncMethod("Page_Error", syncEvents);
			if (!this.GetDelegateInformationFromSyncMethod("Page_AbortTransaction", syncEvents))
			{
				this.GetDelegateInformationFromSyncMethod("OnTransactionAbort", syncEvents);
			}
			if (!this.GetDelegateInformationFromSyncMethod("Page_CommitTransaction", syncEvents))
			{
				this.GetDelegateInformationFromSyncMethod("OnTransactionCommit", syncEvents);
			}
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x00076038 File Offset: 0x00074238
		private bool GetDelegateInformationFromAsyncMethod(string methodName, IDictionary<string, TemplateControl.AsyncEventMethodInfo> dictionary)
		{
			MethodInfo instanceMethodInfo = this.GetInstanceMethodInfo(typeof(Func<CancellationToken, Task>), methodName);
			if (instanceMethodInfo != null)
			{
				dictionary[methodName] = new TemplateControl.AsyncEventMethodInfo(instanceMethodInfo, true);
				return true;
			}
			MethodInfo instanceMethodInfo2 = this.GetInstanceMethodInfo(typeof(Func<Task>), methodName);
			if (instanceMethodInfo2 != null)
			{
				dictionary[methodName] = new TemplateControl.AsyncEventMethodInfo(instanceMethodInfo2, false);
				return true;
			}
			return false;
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x0007609C File Offset: 0x0007429C
		private bool GetDelegateInformationFromSyncMethod(string methodName, IDictionary<string, TemplateControl.SyncEventMethodInfo> dictionary)
		{
			MethodInfo instanceMethodInfo = this.GetInstanceMethodInfo(typeof(EventHandler), methodName);
			if (instanceMethodInfo != null)
			{
				dictionary[methodName] = new TemplateControl.SyncEventMethodInfo(instanceMethodInfo, false);
				return true;
			}
			MethodInfo instanceMethodInfo2 = this.GetInstanceMethodInfo(typeof(VoidMethod), methodName);
			if (instanceMethodInfo2 != null)
			{
				dictionary[methodName] = new TemplateControl.SyncEventMethodInfo(instanceMethodInfo2, true);
				return true;
			}
			return false;
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x00076100 File Offset: 0x00074300
		private MethodInfo GetInstanceMethodInfo(Type delegateType, string methodName)
		{
			Delegate @delegate = Delegate.CreateDelegate(delegateType, this, methodName, true, false);
			if (@delegate == null)
			{
				return null;
			}
			return @delegate.Method;
		}

		/// <summary>Loads a <see cref="T:System.Web.UI.Control" /> object from a file based on a specified virtual path.</summary>
		/// <param name="virtualPath">The virtual path to a control file. </param>
		/// <returns>Returns the specified <see cref="T:System.Web.UI.Control" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The virtual path is <see langword="null" /> or empty.</exception>
		// Token: 0x06002432 RID: 9266 RVA: 0x00076123 File Offset: 0x00074323
		public Control LoadControl(string virtualPath)
		{
			return this.LoadControl(VirtualPath.Create(virtualPath));
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x00076134 File Offset: 0x00074334
		internal Control LoadControl(VirtualPath virtualPath)
		{
			virtualPath = VirtualPath.Combine(base.TemplateControlVirtualDirectory, virtualPath);
			BuildResult vpathBuildResult = BuildManager.GetVPathBuildResult(this.Context, virtualPath);
			return this.LoadControl((IWebObjectFactory)vpathBuildResult, virtualPath, null, null);
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x0007616C File Offset: 0x0007436C
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		private void AddStackContextToHashCode(HashCodeCombiner combinedHashCode)
		{
			StackTrace stackTrace = new StackTrace();
			int num = 2;
			for (;;)
			{
				StackFrame frame = stackTrace.GetFrame(num);
				if (frame.GetMethod().DeclaringType != typeof(TemplateControl))
				{
					break;
				}
				num++;
			}
			for (int i = num; i < num + 2; i++)
			{
				StackFrame frame2 = stackTrace.GetFrame(i);
				MethodBase method = frame2.GetMethod();
				combinedHashCode.AddObject(method.DeclaringType.AssemblyQualifiedName);
				combinedHashCode.AddObject(method.Name);
				combinedHashCode.AddObject(frame2.GetNativeOffset());
			}
		}

		/// <summary>Loads a <see cref="T:System.Web.UI.Control" /> object based on a specified type and constructor parameters.</summary>
		/// <param name="t">The type of the control.</param>
		/// <param name="parameters">An array of arguments that match in number, order, and type the parameters of the constructor to invoke. If <paramref name="parameters" /> is an empty array or <see langword="null" />, the constructor that takes no parameters (the default constructor) is invoked.</param>
		/// <returns>Returns the specified <see cref="T:System.Web.UI.UserControl" />.</returns>
		// Token: 0x06002435 RID: 9269 RVA: 0x000761F7 File Offset: 0x000743F7
		public Control LoadControl(Type t, object[] parameters)
		{
			return this.LoadControl(null, null, t, parameters);
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x00076204 File Offset: 0x00074404
		private Control LoadControl(IWebObjectFactory objectFactory, VirtualPath virtualPath, Type t, object[] parameters)
		{
			BuildResultNoCompileUserControl buildResultNoCompileUserControl = null;
			if (objectFactory != null)
			{
				BuildResultCompiledType buildResultCompiledType = objectFactory as BuildResultCompiledType;
				if (buildResultCompiledType != null)
				{
					t = buildResultCompiledType.ResultType;
					Util.CheckAssignableType(typeof(UserControl), t);
				}
				else
				{
					buildResultNoCompileUserControl = (BuildResultNoCompileUserControl)objectFactory;
				}
			}
			else if (t != null)
			{
				Util.CheckAssignableType(typeof(Control), t);
			}
			PartialCachingAttribute partialCachingAttribute;
			if (t != null)
			{
				partialCachingAttribute = (PartialCachingAttribute)TypeDescriptor.GetAttributes(t)[typeof(PartialCachingAttribute)];
			}
			else
			{
				partialCachingAttribute = buildResultNoCompileUserControl.CachingAttribute;
			}
			if (partialCachingAttribute == null)
			{
				Control control;
				if (objectFactory != null)
				{
					control = (Control)objectFactory.CreateInstance();
				}
				else
				{
					control = (Control)HttpRuntime.CreatePublicInstance(t, parameters);
				}
				UserControl userControl = control as UserControl;
				if (userControl != null)
				{
					if (virtualPath != null)
					{
						userControl.TemplateControlVirtualPath = virtualPath;
					}
					userControl.InitializeAsUserControl(this.Page);
				}
				return control;
			}
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			if (objectFactory != null)
			{
				hashCodeCombiner.AddObject(objectFactory);
			}
			else
			{
				hashCodeCombiner.AddObject(t);
			}
			if (!partialCachingAttribute.Shared)
			{
				this.AddStackContextToHashCode(hashCodeCombiner);
			}
			string combinedHashString = hashCodeCombiner.CombinedHashString;
			return new PartialCachingControl(objectFactory, t, partialCachingAttribute, "_" + combinedHashString, parameters);
		}

		/// <summary>Obtains an instance of the <see cref="T:System.Web.UI.ITemplate" /> interface from an external file.</summary>
		/// <param name="virtualPath">The virtual path to a user control file. </param>
		/// <returns>An instance of the specified template.</returns>
		// Token: 0x06002437 RID: 9271 RVA: 0x00076323 File Offset: 0x00074523
		public ITemplate LoadTemplate(string virtualPath)
		{
			return this.LoadTemplate(VirtualPath.Create(virtualPath));
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x00076334 File Offset: 0x00074534
		internal ITemplate LoadTemplate(VirtualPath virtualPath)
		{
			virtualPath = VirtualPath.Combine(base.TemplateControlVirtualDirectory, virtualPath);
			ITypedWebObjectFactory typedWebObjectFactory = (ITypedWebObjectFactory)BuildManager.GetVPathBuildResult(this.Context, virtualPath);
			return new TemplateControl.SimpleTemplate(typedWebObjectFactory);
		}

		/// <summary>Parses an input string into a <see cref="T:System.Web.UI.Control" /> object on the Web Forms page or user control.</summary>
		/// <param name="content">A string that contains a user control. </param>
		/// <returns>The parsed <see cref="T:System.Web.UI.Control" />.</returns>
		// Token: 0x06002439 RID: 9273 RVA: 0x00076367 File Offset: 0x00074567
		public Control ParseControl(string content)
		{
			return this.ParseControl(content, true);
		}

		/// <summary>Parses an input string into a <see cref="T:System.Web.UI.Control" /> object on the ASP.NET Web page or user control.</summary>
		/// <param name="content">A string that contains a user control.</param>
		/// <param name="ignoreParserFilter">A value that specifies whether to ignore the parser filter.</param>
		/// <returns>The parsed control.</returns>
		// Token: 0x0600243A RID: 9274 RVA: 0x00076371 File Offset: 0x00074571
		public Control ParseControl(string content, bool ignoreParserFilter)
		{
			return TemplateParser.ParseControl(content, VirtualPath.Create(this.AppRelativeVirtualPath), ignoreParserFilter);
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x00076385 File Offset: 0x00074585
		private void CheckPageExists()
		{
			if (this.Page == null)
			{
				throw new InvalidOperationException(SR.GetString("TemplateControl_DataBindingRequiresPage"));
			}
		}

		/// <summary>Evaluates a data-binding expression.</summary>
		/// <param name="expression">The navigation path from the container to the public property value to place in the bound control property.</param>
		/// <returns>An object that results from the evaluation of the data-binding expression.</returns>
		/// <exception cref="T:System.InvalidOperationException">The data-binding method can be used only for controls contained on a <see cref="T:System.Web.UI.Page" />. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="expression" /> is <see langword="null" />. - or -
		///         <paramref name="expression" /> is an empty string ("").</exception>
		// Token: 0x0600243C RID: 9276 RVA: 0x0007639F File Offset: 0x0007459F
		protected internal object Eval(string expression)
		{
			this.CheckPageExists();
			return DataBinder.Eval(this.Page.GetDataItem(), expression);
		}

		/// <summary>Evaluates a data-binding expression using the specified format string to display the result.</summary>
		/// <param name="expression">The navigation path from the container to the public property value to place in the bound control property.</param>
		/// <param name="format">A .NET Framework format string to apply to the result.</param>
		/// <returns>A string that results from the evaluation of the data-binding expression and conversion to a string type.</returns>
		/// <exception cref="T:System.InvalidOperationException">The data-binding method can only be used for controls contained on a <see cref="T:System.Web.UI.Page" />. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="expression" /> is <see langword="null" />. - or -
		///         <paramref name="expression" /> is an empty string ("").</exception>
		// Token: 0x0600243D RID: 9277 RVA: 0x000763B8 File Offset: 0x000745B8
		protected internal string Eval(string expression, string format)
		{
			this.CheckPageExists();
			return DataBinder.Eval(this.Page.GetDataItem(), expression, format);
		}

		/// <summary>Evaluates an XPath data-binding expression.</summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For more information, see <see cref="T:System.Web.UI.XPathBinder" />.</param>
		/// <returns>An object that results from the evaluation of the data-binding expression.</returns>
		/// <exception cref="T:System.InvalidOperationException">The data-binding method can be used only for controls contained on a <see cref="T:System.Web.UI.Page" />. </exception>
		// Token: 0x0600243E RID: 9278 RVA: 0x000763D2 File Offset: 0x000745D2
		protected internal object XPath(string xPathExpression)
		{
			this.CheckPageExists();
			return XPathBinder.Eval(this.Page.GetDataItem(), xPathExpression);
		}

		/// <summary>Evaluates an XPath data-binding expression using the specified prefix and namespace mappings for namespace resolution.</summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For more information, see <see cref="T:System.Web.UI.XPathBinder" />. </param>
		/// <param name="resolver">A set of prefix and namespace mappings used for namespace resolution.</param>
		/// <returns>An object that results from the evaluation of the data-binding expression. </returns>
		/// <exception cref="T:System.InvalidOperationException">The data-binding method can be used only for controls contained on a <see cref="T:System.Web.UI.Page" />. </exception>
		// Token: 0x0600243F RID: 9279 RVA: 0x000763EB File Offset: 0x000745EB
		protected internal object XPath(string xPathExpression, IXmlNamespaceResolver resolver)
		{
			this.CheckPageExists();
			return XPathBinder.Eval(this.Page.GetDataItem(), xPathExpression, resolver);
		}

		/// <summary>Evaluates an XPath data-binding expression using the specified format string to display the result. </summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For more information, see <see cref="T:System.Web.UI.XPathBinder" />. </param>
		/// <param name="format">A .NET Framework format string to apply to the result. </param>
		/// <returns>A string that results from the evaluation of the data-binding expression and conversion to a string type.</returns>
		/// <exception cref="T:System.InvalidOperationException">The data-binding method can be used only for controls contained on a <see cref="T:System.Web.UI.Page" />. </exception>
		// Token: 0x06002440 RID: 9280 RVA: 0x00076405 File Offset: 0x00074605
		protected internal string XPath(string xPathExpression, string format)
		{
			this.CheckPageExists();
			return XPathBinder.Eval(this.Page.GetDataItem(), xPathExpression, format);
		}

		/// <summary>Evaluates an XPath data-binding expression using the specified prefix and namespace mappings for namespace resolution and the specified format string to display the result.</summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For more information, see <see cref="T:System.Web.UI.XPathBinder" />. </param>
		/// <param name="format">A .NET Framework format string to apply to the result. </param>
		/// <param name="resolver">A set of prefix and namespace mappings used for namespace resolution. </param>
		/// <returns>A string that results from the evaluation of the data-binding expression and conversion to a string type.</returns>
		/// <exception cref="T:System.InvalidOperationException">The data-binding method can be used only for controls contained on a <see cref="T:System.Web.UI.Page" />. </exception>
		// Token: 0x06002441 RID: 9281 RVA: 0x0007641F File Offset: 0x0007461F
		protected internal string XPath(string xPathExpression, string format, IXmlNamespaceResolver resolver)
		{
			this.CheckPageExists();
			return XPathBinder.Eval(this.Page.GetDataItem(), xPathExpression, format, resolver);
		}

		/// <summary>Evaluates an XPath data-binding expression and returns a node collection that implements the <see cref="T:System.Collections.IEnumerable" /> interface.</summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For more information, see <see cref="T:System.Web.UI.XPathBinder" />. </param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> node list. </returns>
		// Token: 0x06002442 RID: 9282 RVA: 0x0007643A File Offset: 0x0007463A
		protected internal IEnumerable XPathSelect(string xPathExpression)
		{
			this.CheckPageExists();
			return XPathBinder.Select(this.Page.GetDataItem(), xPathExpression);
		}

		/// <summary>Evaluates an XPath data-binding expression using the specified prefix and namespace mappings for namespace resolution and returns a node collection that implements the <see cref="T:System.Collections.IEnumerable" /> interface.</summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For more information, see <see cref="T:System.Web.UI.XPathBinder" />. </param>
		/// <param name="resolver">A set of prefix and namespace mappings used for namespace resolution. </param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> node list. </returns>
		// Token: 0x06002443 RID: 9283 RVA: 0x00076453 File Offset: 0x00074653
		protected internal IEnumerable XPathSelect(string xPathExpression, IXmlNamespaceResolver resolver)
		{
			this.CheckPageExists();
			return XPathBinder.Select(this.Page.GetDataItem(), xPathExpression, resolver);
		}

		/// <summary>Gets a page-level resource object based on the specified <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" /> property.</summary>
		/// <param name="resourceKey">A string representing a <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" />.</param>
		/// <returns>An object representing the requested resource object; otherwise, <see langword="null" />.</returns>
		// Token: 0x06002444 RID: 9284 RVA: 0x0007646D File Offset: 0x0007466D
		protected object GetLocalResourceObject(string resourceKey)
		{
			if (this._resourceProvider == null)
			{
				this._resourceProvider = ResourceExpressionBuilder.GetLocalResourceProvider(this);
			}
			return ResourceExpressionBuilder.GetResourceObject(this._resourceProvider, resourceKey, null);
		}

		/// <summary>Gets a page-level resource object based on the specified <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" /> property, object type, and property name.</summary>
		/// <param name="resourceKey">A string representing a <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" />.</param>
		/// <param name="objType">The type of the resource object to get.</param>
		/// <param name="propName">The property name of the resource object to get.</param>
		/// <returns>An object representing the requested resource object; otherwise, <see langword="null" />.</returns>
		// Token: 0x06002445 RID: 9285 RVA: 0x00076490 File Offset: 0x00074690
		protected object GetLocalResourceObject(string resourceKey, Type objType, string propName)
		{
			if (this._resourceProvider == null)
			{
				this._resourceProvider = ResourceExpressionBuilder.GetLocalResourceProvider(this);
			}
			return ResourceExpressionBuilder.GetResourceObject(this._resourceProvider, resourceKey, null, objType, propName);
		}

		/// <summary>Gets an application-level resource object based on the specified <see cref="P:System.Web.Compilation.ResourceExpressionFields.ClassKey" /> and <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" /> properties. </summary>
		/// <param name="className">A string representing a <see cref="P:System.Web.Compilation.ResourceExpressionFields.ClassKey" />.</param>
		/// <param name="resourceKey">A string representing a <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" />.</param>
		/// <returns>An object representing the requested resource object; otherwise, <see langword="null" />.</returns>
		// Token: 0x06002446 RID: 9286 RVA: 0x000764B5 File Offset: 0x000746B5
		protected object GetGlobalResourceObject(string className, string resourceKey)
		{
			return ResourceExpressionBuilder.GetGlobalResourceObject(className, resourceKey, null, null, null);
		}

		/// <summary>Gets an application-level resource object based on the specified <see cref="P:System.Web.Compilation.ResourceExpressionFields.ClassKey" /> and <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" /> properties, object type, and property name of the resource.</summary>
		/// <param name="className">A string representing a <see cref="P:System.Web.Compilation.ResourceExpressionFields.ClassKey" />. </param>
		/// <param name="resourceKey">A string representing a <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" />. </param>
		/// <param name="objType">The type of object in the resource to get. </param>
		/// <param name="propName">The property name of the object to get.</param>
		/// <returns>An object representing the requested resource object; otherwise, <see langword="null" />.</returns>
		// Token: 0x06002447 RID: 9287 RVA: 0x000764C1 File Offset: 0x000746C1
		protected object GetGlobalResourceObject(string className, string resourceKey, Type objType, string propName)
		{
			return ResourceExpressionBuilder.GetGlobalResourceObject(className, resourceKey, objType, propName, null);
		}

		/// <summary>Returns a value that indicates whether the specified filter is a type of the current filter object.</summary>
		/// <param name="filterName">The name of a device filter.</param>
		/// <returns>
		///     <see langword="true" /> if the specified filter is a type applicable to the current filter object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002448 RID: 9288 RVA: 0x000764CE File Offset: 0x000746CE
		bool IFilterResolutionService.EvaluateFilter(string filterName)
		{
			return this.TestDeviceFilter(filterName);
		}

		/// <summary>Returns a value that indicates whether a parent/child relationship exists between two specified device filters. </summary>
		/// <param name="filter1">A device filter name. </param>
		/// <param name="filter2">A device filter name. </param>
		/// <returns>1, if <paramref name="filter1" /> is a parent of <paramref name="filter2" />; -1, if <paramref name="filter2" /> is a parent of <paramref name="filter1" />; otherwise, 0, if there is no parent/child relationship between <paramref name="filter1" /> and <paramref name="filter2" />.</returns>
		// Token: 0x06002449 RID: 9289 RVA: 0x000764D7 File Offset: 0x000746D7
		int IFilterResolutionService.CompareFilters(string filter1, string filter2)
		{
			return BrowserCapabilitiesCompiler.BrowserCapabilitiesFactory.CompareFilters(filter1, filter2);
		}

		// Token: 0x04001CE1 RID: 7393
		private IntPtr _stringResourcePointer;

		// Token: 0x04001CE2 RID: 7394
		private int _maxResourceOffset;

		// Token: 0x04001CE3 RID: 7395
		private static object _lockObject = new object();

		// Token: 0x04001CE4 RID: 7396
		private static Hashtable _eventListCache = new Hashtable();

		// Token: 0x04001CE5 RID: 7397
		private static object _emptyEventSingleton = new TemplateControl.EventList();

		// Token: 0x04001CE6 RID: 7398
		private VirtualPath _virtualPath;

		// Token: 0x04001CE7 RID: 7399
		private IResourceProvider _resourceProvider;

		// Token: 0x04001CE8 RID: 7400
		private const string _pagePreInitEventName = "Page_PreInit";

		// Token: 0x04001CE9 RID: 7401
		private const string _pageInitEventName = "Page_Init";

		// Token: 0x04001CEA RID: 7402
		private const string _pageInitCompleteEventName = "Page_InitComplete";

		// Token: 0x04001CEB RID: 7403
		private const string _pageLoadEventName = "Page_Load";

		// Token: 0x04001CEC RID: 7404
		private const string _pagePreLoadEventName = "Page_PreLoad";

		// Token: 0x04001CED RID: 7405
		private const string _pageLoadCompleteEventName = "Page_LoadComplete";

		// Token: 0x04001CEE RID: 7406
		private const string _pagePreRenderCompleteEventName = "Page_PreRenderComplete";

		// Token: 0x04001CEF RID: 7407
		private const string _pagePreRenderCompleteAsyncEventName = "Page_PreRenderCompleteAsync";

		// Token: 0x04001CF0 RID: 7408
		private const string _pageDataBindEventName = "Page_DataBind";

		// Token: 0x04001CF1 RID: 7409
		private const string _pagePreRenderEventName = "Page_PreRender";

		// Token: 0x04001CF2 RID: 7410
		private const string _pageSaveStateCompleteEventName = "Page_SaveStateComplete";

		// Token: 0x04001CF3 RID: 7411
		private const string _pageUnloadEventName = "Page_Unload";

		// Token: 0x04001CF4 RID: 7412
		private const string _pageErrorEventName = "Page_Error";

		// Token: 0x04001CF5 RID: 7413
		private const string _pageAbortTransactionEventName = "Page_AbortTransaction";

		// Token: 0x04001CF6 RID: 7414
		private const string _onTransactionAbortEventName = "OnTransactionAbort";

		// Token: 0x04001CF7 RID: 7415
		private const string _pageCommitTransactionEventName = "Page_CommitTransaction";

		// Token: 0x04001CF8 RID: 7416
		private const string _onTransactionCommitEventName = "OnTransactionCommit";

		// Token: 0x04001CF9 RID: 7417
		private static IDictionary _eventObjects = new Hashtable(16);

		// Token: 0x04001CFA RID: 7418
		private BuildResultNoCompileTemplateControl _noCompileBuildResult;

		// Token: 0x04001CFB RID: 7419
		private static readonly object EventCommitTransaction = new object();

		// Token: 0x04001CFC RID: 7420
		private static readonly object EventAbortTransaction = new object();

		// Token: 0x04001CFD RID: 7421
		private static readonly object EventError = new object();

		// Token: 0x02000988 RID: 2440
		internal class SimpleTemplate : ITemplate
		{
			// Token: 0x06006A4F RID: 27215 RVA: 0x0017B70D File Offset: 0x0017990D
			internal SimpleTemplate(ITypedWebObjectFactory objectFactory)
			{
				Util.CheckAssignableType(typeof(UserControl), objectFactory.InstantiatedType);
				this._objectFactory = objectFactory;
			}

			// Token: 0x06006A50 RID: 27216 RVA: 0x0017B734 File Offset: 0x00179934
			public virtual void InstantiateIn(Control control)
			{
				UserControl userControl = (UserControl)this._objectFactory.CreateInstance();
				userControl.InitializeAsUserControl(control.Page);
				control.Controls.Add(userControl);
			}

			// Token: 0x040038BF RID: 14527
			private IWebObjectFactory _objectFactory;
		}

		// Token: 0x02000989 RID: 2441
		private class EventList
		{
			// Token: 0x17001D3D RID: 7485
			// (get) Token: 0x06006A51 RID: 27217 RVA: 0x0017B76A File Offset: 0x0017996A
			internal bool IsEmpty
			{
				get
				{
					return this.AsyncEvents.Count == 0 && this.SyncEvents.Count == 0;
				}
			}

			// Token: 0x040038C0 RID: 14528
			internal readonly IDictionary<string, TemplateControl.AsyncEventMethodInfo> AsyncEvents = new Dictionary<string, TemplateControl.AsyncEventMethodInfo>(StringComparer.Ordinal);

			// Token: 0x040038C1 RID: 14529
			internal readonly IDictionary<string, TemplateControl.SyncEventMethodInfo> SyncEvents = new Dictionary<string, TemplateControl.SyncEventMethodInfo>(StringComparer.Ordinal);
		}

		// Token: 0x0200098A RID: 2442
		private class SyncEventMethodInfo
		{
			// Token: 0x06006A53 RID: 27219 RVA: 0x0017B7B1 File Offset: 0x001799B1
			internal SyncEventMethodInfo(MethodInfo methodInfo, bool isArgless)
			{
				if (TemplateControl.SyncEventMethodInfo.IsAsyncVoidMethod(methodInfo))
				{
					SynchronizationContextUtil.ValidateModeForPageAsyncVoidMethods();
				}
				this.MethodInfo = methodInfo;
				this.IsArgless = isArgless;
			}

			// Token: 0x17001D3E RID: 7486
			// (get) Token: 0x06006A54 RID: 27220 RVA: 0x0017B7D4 File Offset: 0x001799D4
			// (set) Token: 0x06006A55 RID: 27221 RVA: 0x0017B7DC File Offset: 0x001799DC
			internal bool IsArgless { get; private set; }

			// Token: 0x17001D3F RID: 7487
			// (get) Token: 0x06006A56 RID: 27222 RVA: 0x0017B7E5 File Offset: 0x001799E5
			// (set) Token: 0x06006A57 RID: 27223 RVA: 0x0017B7ED File Offset: 0x001799ED
			internal MethodInfo MethodInfo { get; private set; }

			// Token: 0x06006A58 RID: 27224 RVA: 0x0017B7F6 File Offset: 0x001799F6
			private static bool IsAsyncVoidMethod(MethodInfo methodInfo)
			{
				return methodInfo.IsDefined(typeof(AsyncStateMachineAttribute), false);
			}
		}

		// Token: 0x0200098B RID: 2443
		private class AsyncEventMethodInfo
		{
			// Token: 0x06006A59 RID: 27225 RVA: 0x0017B809 File Offset: 0x00179A09
			internal AsyncEventMethodInfo(MethodInfo methodInfo, bool requiresCancellationToken)
			{
				this.MethodInfo = methodInfo;
				this.RequiresCancellationToken = requiresCancellationToken;
			}

			// Token: 0x17001D40 RID: 7488
			// (get) Token: 0x06006A5A RID: 27226 RVA: 0x0017B81F File Offset: 0x00179A1F
			// (set) Token: 0x06006A5B RID: 27227 RVA: 0x0017B827 File Offset: 0x00179A27
			internal MethodInfo MethodInfo { get; private set; }

			// Token: 0x17001D41 RID: 7489
			// (get) Token: 0x06006A5C RID: 27228 RVA: 0x0017B830 File Offset: 0x00179A30
			// (set) Token: 0x06006A5D RID: 27229 RVA: 0x0017B838 File Offset: 0x00179A38
			internal bool RequiresCancellationToken { get; private set; }
		}
	}
}
