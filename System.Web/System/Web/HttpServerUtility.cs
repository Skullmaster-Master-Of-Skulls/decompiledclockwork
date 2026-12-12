using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.Util;

namespace System.Web
{
	/// <summary>Provides helper methods for processing Web requests.</summary>
	// Token: 0x020000B8 RID: 184
	public sealed class HttpServerUtility
	{
		// Token: 0x06000CAF RID: 3247 RVA: 0x00022E88 File Offset: 0x00021088
		internal HttpServerUtility(HttpContext context)
		{
			this._context = context;
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00022E97 File Offset: 0x00021097
		internal HttpServerUtility(HttpApplication application)
		{
			this._application = application;
		}

		/// <summary>Creates a server instance of a COM object identified by the object's programmatic identifier (ProgID).</summary>
		/// <param name="progID">The class or type of object to create an instance of.</param>
		/// <returns>The new object.</returns>
		/// <exception cref="T:System.Web.HttpException">An instance of the object could not be created.</exception>
		// Token: 0x06000CB1 RID: 3249 RVA: 0x00022EA8 File Offset: 0x000210A8
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public object CreateObject(string progID)
		{
			this.EnsureHasNotTransitionedToWebSocket();
			Type type = null;
			try
			{
				type = Type.GetTypeFromProgID(progID);
			}
			catch
			{
			}
			if (type == null)
			{
				throw new HttpException(SR.GetString("Could_not_create_object_of_type", new object[] { progID }));
			}
			AspCompatApplicationStep.CheckThreadingModel(progID, type.GUID);
			object obj = Activator.CreateInstance(type);
			AspCompatApplicationStep.OnPageStart(obj);
			return obj;
		}

		/// <summary>Creates a server instance of a COM object identified by the object's type.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> representing the object to create.</param>
		/// <returns>The new object.</returns>
		// Token: 0x06000CB2 RID: 3250 RVA: 0x00022F18 File Offset: 0x00021118
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public object CreateObject(Type type)
		{
			this.EnsureHasNotTransitionedToWebSocket();
			AspCompatApplicationStep.CheckThreadingModel(type.FullName, type.GUID);
			object obj = Activator.CreateInstance(type);
			AspCompatApplicationStep.OnPageStart(obj);
			return obj;
		}

		/// <summary>Creates a server instance of a COM object identified by the object's class identifier (CLSID).</summary>
		/// <param name="clsid">The class identifier of the object to create an instance of.</param>
		/// <returns>The new object.</returns>
		/// <exception cref="T:System.Web.HttpException">An instance of the object could not be created.</exception>
		// Token: 0x06000CB3 RID: 3251 RVA: 0x00022F4C File Offset: 0x0002114C
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public object CreateObjectFromClsid(string clsid)
		{
			this.EnsureHasNotTransitionedToWebSocket();
			object obj = null;
			Guid guid = new Guid(clsid);
			AspCompatApplicationStep.CheckThreadingModel(clsid, guid);
			try
			{
				Type typeFromCLSID = Type.GetTypeFromCLSID(guid, null, true);
				obj = Activator.CreateInstance(typeFromCLSID);
			}
			catch
			{
			}
			if (obj == null)
			{
				throw new HttpException(SR.GetString("Could_not_create_object_from_clsid", new object[] { clsid }));
			}
			AspCompatApplicationStep.OnPageStart(obj);
			return obj;
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00022FBC File Offset: 0x000211BC
		internal static CultureInfo CreateReadOnlyCultureInfo(string name)
		{
			if (!HttpServerUtility._cultureCache.Contains(name))
			{
				IDictionary cultureCache = HttpServerUtility._cultureCache;
				lock (cultureCache)
				{
					if (HttpServerUtility._cultureCache[name] == null)
					{
						HttpServerUtility._cultureCache[name] = CultureInfo.ReadOnly(new CultureInfo(name));
					}
				}
			}
			return (CultureInfo)HttpServerUtility._cultureCache[name];
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00023038 File Offset: 0x00021238
		internal static CultureInfo CreateReadOnlySpecificCultureInfo(string name)
		{
			if (name.IndexOf('-') > 0)
			{
				return HttpServerUtility.CreateReadOnlyCultureInfo(name);
			}
			CultureInfo cultureInfo = CultureInfo.CreateSpecificCulture(name);
			if (!HttpServerUtility._cultureCache.Contains(cultureInfo.Name))
			{
				IDictionary cultureCache = HttpServerUtility._cultureCache;
				lock (cultureCache)
				{
					if (HttpServerUtility._cultureCache[cultureInfo.Name] == null)
					{
						HttpServerUtility._cultureCache[cultureInfo.Name] = CultureInfo.ReadOnly(cultureInfo);
					}
				}
			}
			return (CultureInfo)HttpServerUtility._cultureCache[cultureInfo.Name];
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x000230DC File Offset: 0x000212DC
		internal static CultureInfo CreateReadOnlyCultureInfo(int culture)
		{
			if (!HttpServerUtility._cultureCache.Contains(culture))
			{
				IDictionary cultureCache = HttpServerUtility._cultureCache;
				lock (cultureCache)
				{
					if (HttpServerUtility._cultureCache[culture] == null)
					{
						HttpServerUtility._cultureCache[culture] = CultureInfo.ReadOnly(new CultureInfo(culture));
					}
				}
			}
			return (CultureInfo)HttpServerUtility._cultureCache[culture];
		}

		/// <summary>Returns the physical file path that corresponds to the specified virtual path.</summary>
		/// <param name="path">The virtual path in the Web application.</param>
		/// <returns>The physical file path on the Web server that corresponds to <paramref name="path" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> is <see langword="null" />.</exception>
		// Token: 0x06000CB7 RID: 3255 RVA: 0x0002316C File Offset: 0x0002136C
		public string MapPath(string path)
		{
			if (this._context == null)
			{
				throw new HttpException(SR.GetString("Server_not_available"));
			}
			bool hideRequestResponse = this._context.HideRequestResponse;
			string text;
			try
			{
				if (hideRequestResponse)
				{
					this._context.HideRequestResponse = false;
				}
				text = this._context.Request.MapPath(path);
			}
			finally
			{
				if (hideRequestResponse)
				{
					this._context.HideRequestResponse = true;
				}
			}
			return text;
		}

		/// <summary>Returns the previous exception.</summary>
		/// <returns>The previous exception that was thrown.</returns>
		// Token: 0x06000CB8 RID: 3256 RVA: 0x000231E4 File Offset: 0x000213E4
		public Exception GetLastError()
		{
			if (this._context != null)
			{
				return this._context.Error;
			}
			if (this._application != null)
			{
				return this._application.LastError;
			}
			return null;
		}

		/// <summary>Clears the previous exception.</summary>
		// Token: 0x06000CB9 RID: 3257 RVA: 0x0002320F File Offset: 0x0002140F
		public void ClearError()
		{
			if (this._context != null)
			{
				this._context.ClearError();
				return;
			}
			if (this._application != null)
			{
				this._application.ClearError();
			}
		}

		/// <summary>Executes the handler for the specified virtual path in the context of the current request. </summary>
		/// <param name="path">The URL path to execute.</param>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> is <see langword="null" />.- or -An error occurred while executing the handler specified by <paramref name="path" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />. - or -
		///         <paramref name="path" /> is not a virtual path.</exception>
		// Token: 0x06000CBA RID: 3258 RVA: 0x00023238 File Offset: 0x00021438
		public void Execute(string path)
		{
			this.Execute(path, null, true);
		}

		/// <summary>Executes the handler for the specified virtual path in the context of the current request. A <see cref="T:System.IO.TextWriter" /> captures output from the executed handler.</summary>
		/// <param name="path">The URL path to execute. </param>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> to capture the output. </param>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> is <see langword="null" />. - or -An error occurred while executing the handler specified by <paramref name="path" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />. - or -
		///         <paramref name="path" /> is not a virtual path. </exception>
		// Token: 0x06000CBB RID: 3259 RVA: 0x00023243 File Offset: 0x00021443
		public void Execute(string path, TextWriter writer)
		{
			this.Execute(path, writer, true);
		}

		/// <summary>Executes the handler for the specified virtual path in the context of the current request and specifies whether to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</summary>
		/// <param name="path">The URL path to execute. </param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> is <see langword="null" />.- or -An error occurred while executing the handler specified by <paramref name="path" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />. - or -
		///         <paramref name="path" /> is not a virtual path. </exception>
		// Token: 0x06000CBC RID: 3260 RVA: 0x0002324E File Offset: 0x0002144E
		public void Execute(string path, bool preserveForm)
		{
			this.Execute(path, null, preserveForm);
		}

		/// <summary>Executes the handler for the specified virtual path in the context of the current request. A <see cref="T:System.IO.TextWriter" /> captures output from the page and a Boolean parameter specifies whether to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</summary>
		/// <param name="path">The URL path to execute.</param>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> to capture the output.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> is a null reference (<see langword="Nothing" /> in Visual Basic). - or -
		///         <paramref name="path" /> ends with a period (.).- or -An error occurred while executing the handler specified by <paramref name="path" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="path" /> is not a virtual path.</exception>
		// Token: 0x06000CBD RID: 3261 RVA: 0x0002325C File Offset: 0x0002145C
		public void Execute(string path, TextWriter writer, bool preserveForm)
		{
			this.EnsureHasNotTransitionedToWebSocket();
			if (this._context == null)
			{
				throw new HttpException(SR.GetString("Server_not_available"));
			}
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			string text = null;
			HttpRequest request = this._context.Request;
			HttpResponse response = this._context.Response;
			path = response.RemoveAppPathModifier(path);
			int num = path.IndexOf('?');
			if (num >= 0)
			{
				text = path.Substring(num + 1);
				path = path.Substring(0, num);
			}
			if (!UrlPath.IsValidVirtualPathWithoutProtocol(path))
			{
				throw new ArgumentException(SR.GetString("Invalid_path_for_child_request", new object[] { path }));
			}
			VirtualPath virtualPath = VirtualPath.Create(path);
			IHttpHandler httpHandler = null;
			string text2 = request.MapPath(virtualPath);
			VirtualPath virtualPath2 = request.FilePathObject.Combine(virtualPath);
			InternalSecurityPermissions.FileReadAccess(text2).Demand();
			if (HttpRuntime.IsLegacyCas)
			{
				InternalSecurityPermissions.Unrestricted.Assert();
			}
			try
			{
				if (StringUtil.StringEndsWith(virtualPath.VirtualPathString, '.'))
				{
					throw new HttpException(404, string.Empty);
				}
				bool flag = !virtualPath2.IsWithinAppRoot;
				using (new DisposableHttpContextWrapper(this._context))
				{
					try
					{
						HttpContext context = this._context;
						int num2 = context.ServerExecuteDepth;
						context.ServerExecuteDepth = num2 + 1;
						if (this._context.WorkerRequest is IIS7WorkerRequest)
						{
							httpHandler = this._context.ApplicationInstance.MapIntegratedHttpHandler(this._context, request.RequestType, virtualPath2, text2, flag, true);
						}
						else
						{
							httpHandler = this._context.ApplicationInstance.MapHttpHandler(this._context, request.RequestType, virtualPath2, text2, flag);
						}
					}
					finally
					{
						HttpContext context2 = this._context;
						int num2 = context2.ServerExecuteDepth;
						context2.ServerExecuteDepth = num2 - 1;
					}
				}
			}
			catch (Exception ex)
			{
				if (ex is HttpException)
				{
					int httpCode = ((HttpException)ex).GetHttpCode();
					if (httpCode != 500 && httpCode != 404)
					{
						ex = null;
					}
				}
				throw new HttpException(SR.GetString("Error_executing_child_request_for_path", new object[] { path }), ex);
			}
			this.ExecuteInternal(httpHandler, writer, preserveForm, true, virtualPath, virtualPath2, text2, null, text);
		}

		/// <summary>Executes the handler for the specified virtual path in the context of the current request. A <see cref="T:System.IO.TextWriter" /> captures output from the executed handler and a Boolean parameter specifies whether to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</summary>
		/// <param name="handler">The HTTP handler that implements the <see cref="T:System.Web.IHttpHandler" /> to transfer the current request to.</param>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> to capture the output.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <exception cref="T:System.Web.HttpException">An error occurred while executing the handler specified by <paramref name="handler" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="handler" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000CBE RID: 3262 RVA: 0x0002349C File Offset: 0x0002169C
		public void Execute(IHttpHandler handler, TextWriter writer, bool preserveForm)
		{
			if (this._context == null)
			{
				throw new HttpException(SR.GetString("Server_not_available"));
			}
			this.Execute(handler, writer, preserveForm, true);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x000234C0 File Offset: 0x000216C0
		internal void Execute(IHttpHandler handler, TextWriter writer, bool preserveForm, bool setPreviousPage)
		{
			HttpRequest request = this._context.Request;
			VirtualPath currentExecutionFilePathObject = request.CurrentExecutionFilePathObject;
			string text = request.MapPath(currentExecutionFilePathObject);
			this.ExecuteInternal(handler, writer, preserveForm, setPreviousPage, null, currentExecutionFilePathObject, text, null, null);
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x000234F8 File Offset: 0x000216F8
		private void ExecuteInternal(IHttpHandler handler, TextWriter writer, bool preserveForm, bool setPreviousPage, VirtualPath path, VirtualPath filePath, string physPath, Exception error, string queryStringOverride)
		{
			this.EnsureHasNotTransitionedToWebSocket();
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			HttpRequest request = this._context.Request;
			HttpResponse response = this._context.Response;
			HttpApplication applicationInstance = this._context.ApplicationInstance;
			HttpValueCollection httpValueCollection = null;
			VirtualPath virtualPath = null;
			string text = null;
			TextWriter textWriter = null;
			AspNetSynchronizationContextBase aspNetSynchronizationContextBase = null;
			this.VerifyTransactionFlow(handler);
			this._context.PushTraceContext();
			this._context.SetCurrentHandler(handler);
			bool enabled = this._context.SyncContext.Enabled;
			this._context.SyncContext.Disable();
			try
			{
				try
				{
					HttpContext context = this._context;
					int num = context.ServerExecuteDepth;
					context.ServerExecuteDepth = num + 1;
					virtualPath = request.SwitchCurrentExecutionFilePath(filePath);
					if (!preserveForm)
					{
						httpValueCollection = request.SwitchForm(new HttpValueCollection());
						if (queryStringOverride == null)
						{
							queryStringOverride = string.Empty;
						}
					}
					if (queryStringOverride != null)
					{
						text = request.QueryStringText;
						request.QueryStringText = queryStringOverride;
					}
					if (writer != null)
					{
						textWriter = response.SwitchWriter(writer);
					}
					Page page = handler as Page;
					if (page != null)
					{
						if (setPreviousPage)
						{
							page.SetPreviousPage(this._context.PreviousHandler as Page);
						}
						Page page2 = this._context.Handler as Page;
						if (page2 != null && page2.SmartNavigation)
						{
							page.SmartNavigation = true;
						}
						if (page is IHttpAsyncHandler)
						{
							aspNetSynchronizationContextBase = this._context.InstallNewAspNetSynchronizationContext();
						}
					}
					if ((handler is StaticFileHandler || handler is DefaultHttpHandler) && !DefaultHttpHandler.IsClassicAspRequest(filePath.VirtualPathString))
					{
						try
						{
							response.WriteFile(physPath);
							goto IL_038C;
						}
						catch
						{
							error = new HttpException(404, string.Empty);
							goto IL_038C;
						}
					}
					if (!(handler is Page))
					{
						error = new HttpException(404, string.Empty);
					}
					else
					{
						if (handler is IHttpAsyncHandler)
						{
							bool isInCancellablePeriod = this._context.IsInCancellablePeriod;
							if (isInCancellablePeriod)
							{
								this._context.EndCancellablePeriod();
							}
							try
							{
								IHttpAsyncHandler httpAsyncHandler = (IHttpAsyncHandler)handler;
								if (!AppSettings.UseTaskFriendlySynchronizationContext)
								{
									IAsyncResult asyncResult = httpAsyncHandler.BeginProcessRequest(this._context, null, null);
									if (!asyncResult.IsCompleted)
									{
										bool flag = false;
										try
										{
											try
											{
											}
											finally
											{
												this._context.SyncContext.DisassociateFromCurrentThread();
												flag = true;
											}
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
										finally
										{
											if (flag)
											{
												this._context.SyncContext.AssociateWithCurrentThread();
											}
										}
									}
									try
									{
										httpAsyncHandler.EndProcessRequest(asyncResult);
										goto IL_0349;
									}
									catch (Exception ex)
									{
										error = ex;
										goto IL_0349;
									}
								}
								IAsyncResult asyncResult2;
								bool flag2;
								using (CountdownEvent countdownEvent = new CountdownEvent(1))
								{
									using (this._context.SyncContext.AcquireThreadLock())
									{
										asyncResult2 = httpAsyncHandler.BeginProcessRequest(this._context, delegate(IAsyncResult _)
										{
											countdownEvent.Signal();
										}, null);
									}
									flag2 = !countdownEvent.IsSet;
									countdownEvent.Wait();
								}
								try
								{
									using (this._context.SyncContext.AcquireThreadLock())
									{
										httpAsyncHandler.EndProcessRequest(asyncResult2);
									}
									if (flag2 && !this._context.SyncContext.AllowAsyncDuringSyncStages)
									{
										throw new InvalidOperationException(SR.GetString("Server_execute_blocked_on_async_handler"));
									}
								}
								catch (Exception ex2)
								{
									error = ex2;
								}
								IL_0349:
								goto IL_038C;
							}
							finally
							{
								if (isInCancellablePeriod)
								{
									this._context.BeginCancellablePeriod();
								}
							}
						}
						using (new DisposableHttpContextWrapper(this._context))
						{
							try
							{
								handler.ProcessRequest(this._context);
							}
							catch (Exception ex3)
							{
								error = ex3;
							}
						}
					}
					IL_038C:;
				}
				finally
				{
					HttpContext context2 = this._context;
					int num = context2.ServerExecuteDepth;
					context2.ServerExecuteDepth = num - 1;
					this._context.RestoreCurrentHandler();
					if (textWriter != null)
					{
						response.SwitchWriter(textWriter);
					}
					if (queryStringOverride != null && text != null)
					{
						request.QueryStringText = text;
					}
					if (httpValueCollection != null)
					{
						request.SwitchForm(httpValueCollection);
					}
					request.SwitchCurrentExecutionFilePath(virtualPath);
					if (aspNetSynchronizationContextBase != null)
					{
						this._context.RestoreSavedAspNetSynchronizationContext(aspNetSynchronizationContextBase);
					}
					if (enabled)
					{
						this._context.SyncContext.Enable();
					}
					this._context.PopTraceContext();
				}
			}
			catch
			{
				throw;
			}
			if (error == null)
			{
				return;
			}
			if (error is HttpException && ((HttpException)error).GetHttpCode() != 500)
			{
				error = null;
			}
			if (path != null)
			{
				throw new HttpException(SR.GetString("Error_executing_child_request_for_path", new object[] { path }), error);
			}
			throw new HttpException(SR.GetString("Error_executing_child_request_for_handler", new object[] { handler.GetType().ToString() }), error);
		}

		/// <summary>Terminates execution of the current page and starts execution of a new page by using the specified URL path of the page. Specifies whether to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</summary>
		/// <param name="path">The URL path of the new page on the server to execute.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <exception cref="T:System.ApplicationException">The current page request is a callback.</exception>
		// Token: 0x06000CC1 RID: 3265 RVA: 0x00023ACC File Offset: 0x00021CCC
		public void Transfer(string path, bool preserveForm)
		{
			Page page = this._context.Handler as Page;
			if (page != null && page.IsCallback)
			{
				throw new ApplicationException(SR.GetString("Transfer_not_allowed_in_callback"));
			}
			this.Execute(path, null, preserveForm);
			this._context.Response.End();
		}

		/// <summary>For the current request, terminates execution of the current page and starts execution of a new page by using the specified URL path of the page.</summary>
		/// <param name="path">The URL path of the new page on the server to execute.</param>
		// Token: 0x06000CC2 RID: 3266 RVA: 0x00023B20 File Offset: 0x00021D20
		public void Transfer(string path)
		{
			bool preventPostback = this._context.PreventPostback;
			this._context.PreventPostback = true;
			this.Transfer(path, true);
			this._context.PreventPostback = preventPostback;
		}

		/// <summary>Terminates execution of the current page and starts execution of a new request by using a custom HTTP handler that implements the <see cref="T:System.Web.IHttpHandler" /> interface and specifies whether to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</summary>
		/// <param name="handler">The HTTP handler that implements the <see cref="T:System.Web.IHttpHandler" /> to transfer the current request to.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.QueryString" /> and <see cref="P:System.Web.HttpRequest.Form" /> collections.</param>
		/// <exception cref="T:System.ApplicationException">The current page request is a callback.</exception>
		// Token: 0x06000CC3 RID: 3267 RVA: 0x00023B5C File Offset: 0x00021D5C
		public void Transfer(IHttpHandler handler, bool preserveForm)
		{
			Page page = handler as Page;
			if (page != null && page.IsCallback)
			{
				throw new ApplicationException(SR.GetString("Transfer_not_allowed_in_callback"));
			}
			this.Execute(handler, null, preserveForm);
			this._context.Response.End();
		}

		/// <summary>Performs an asynchronous execution of the specified URL.</summary>
		/// <param name="path">The URL path of the new page on the server to execute.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">The request requires the integrated pipeline mode of IIS 7.0.</exception>
		/// <exception cref="T:System.Web.HttpException">The server is not available to handle the request.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="path" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="path" /> parameter is invalid.</exception>
		// Token: 0x06000CC4 RID: 3268 RVA: 0x00023BA4 File Offset: 0x00021DA4
		public void TransferRequest(string path)
		{
			this.TransferRequest(path, false, null, null, true);
		}

		/// <summary>Performs an asynchronous execution of the specified URL and preserves query string parameters.</summary>
		/// <param name="path">The URL path of the new page on the server to execute.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.Form" /> collection; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.Form" /> collection.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">The request requires the integrated pipeline mode of IIS 7.0.</exception>
		/// <exception cref="T:System.Web.HttpException">The server is not available to handle the request.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="path" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="path" /> parameter is invalid.</exception>
		// Token: 0x06000CC5 RID: 3269 RVA: 0x00023BB1 File Offset: 0x00021DB1
		public void TransferRequest(string path, bool preserveForm)
		{
			this.TransferRequest(path, preserveForm, null, null, true);
		}

		/// <summary>Performs an asynchronous execution of the specified URL using the specified HTTP method and headers.</summary>
		/// <param name="path">The URL path of the new page on the server to execute.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.Form" /> collection; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.Form" /> collection.</param>
		/// <param name="method">The HTTP method to use in the execution of the new request.</param>
		/// <param name="headers">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> of request headers for the new request.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">The request requires IIS 7.0 running in integrated mode.</exception>
		/// <exception cref="T:System.Web.HttpException">The server is not available to handle the request.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="path" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="path" /> parameter is invalid.</exception>
		// Token: 0x06000CC6 RID: 3270 RVA: 0x00023BBE File Offset: 0x00021DBE
		public void TransferRequest(string path, bool preserveForm, string method, NameValueCollection headers)
		{
			this.TransferRequest(path, preserveForm, method, headers, true);
		}

		/// <summary>Performs an asynchronous execution of the specified URL using the specified HTTP method, headers, and path, and optionally preserves form values and the user identity.</summary>
		/// <param name="path">The path.</param>
		/// <param name="preserveForm">
		///       <see langword="true" /> to preserve the <see cref="P:System.Web.HttpRequest.Form" /> collection; <see langword="false" /> to clear the <see cref="P:System.Web.HttpRequest.Form" /> collection.</param>
		/// <param name="method">The HTTP method to use in the new request.</param>
		/// <param name="headers">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> object that contains request headers for the new request.</param>
		/// <param name="preserveUser">
		///       <see langword="true" /> to preserve the user identity; otherwise, <see langword="false" />. The other method overloads of this method call this overload with this parameter set to <see langword="true" />.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">The request requires the integrated pipeline mode of IIS 7.0.</exception>
		/// <exception cref="T:System.Web.HttpException">The server is not available to handle the request.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="path" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="path" /> parameter is invalid.</exception>
		// Token: 0x06000CC7 RID: 3271 RVA: 0x00023BCC File Offset: 0x00021DCC
		public void TransferRequest(string path, bool preserveForm, string method, NameValueCollection headers, bool preserveUser)
		{
			this.EnsureHasNotTransitionedToWebSocket();
			if (!HttpRuntime.UseIntegratedPipeline)
			{
				throw new PlatformNotSupportedException(SR.GetString("Requires_Iis_Integrated_Mode"));
			}
			if (this._context == null)
			{
				throw new HttpException(SR.GetString("Server_not_available"));
			}
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			IIS7WorkerRequest iis7WorkerRequest = this._context.WorkerRequest as IIS7WorkerRequest;
			HttpRequest request = this._context.Request;
			HttpResponse response = this._context.Response;
			if (iis7WorkerRequest == null)
			{
				throw new HttpException(SR.GetString("Server_not_available"));
			}
			path = response.RemoveAppPathModifier(path);
			string text = null;
			int num = path.IndexOf('?');
			if (num >= 0)
			{
				text = ((num < path.Length - 1) ? path.Substring(num + 1) : string.Empty);
				path = path.Substring(0, num);
			}
			if (!UrlPath.IsValidVirtualPathWithoutProtocol(path))
			{
				throw new ArgumentException(SR.GetString("Invalid_path_for_child_request", new object[] { path }));
			}
			VirtualPath virtualPath = request.FilePathObject.Combine(VirtualPath.Create(path));
			iis7WorkerRequest.ScheduleExecuteUrl(virtualPath.VirtualPathString, text, method, preserveForm, preserveForm ? request.EntityBody : null, headers, preserveUser);
			this._context.ApplicationInstance.EnsureReleaseState();
			this._context.ApplicationInstance.CompleteRequest();
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00023D10 File Offset: 0x00021F10
		private void VerifyTransactionFlow(IHttpHandler handler)
		{
			Page page = this._context.Handler as Page;
			Page page2 = handler as Page;
			if (page2 != null && page2.IsInAspCompatMode && page != null && !page.IsInAspCompatMode && Transactions.Utils.IsInTransaction)
			{
				throw new HttpException(SR.GetString("Transacted_page_calls_aspcompat"));
			}
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00023D64 File Offset: 0x00021F64
		internal static void ExecuteLocalRequestAndCaptureResponse(string path, TextWriter writer, ErrorFormatterGenerator errorFormatterGenerator)
		{
			HttpRequest httpRequest = new HttpRequest(VirtualPath.CreateAbsolute(path), string.Empty);
			HttpResponse httpResponse = new HttpResponse(writer);
			HttpContext httpContext = new HttpContext(httpRequest, httpResponse);
			HttpApplication httpApplication = HttpApplicationFactory.GetApplicationInstance(httpContext) as HttpApplication;
			httpContext.ApplicationInstance = httpApplication;
			try
			{
				httpContext.Server.Execute(path);
			}
			catch (HttpException ex)
			{
				if (errorFormatterGenerator != null)
				{
					httpContext.Response.SetOverrideErrorFormatter(errorFormatterGenerator.GetErrorFormatter(ex));
				}
				httpContext.Response.ReportRuntimeError(ex, false, true);
			}
			finally
			{
				if (httpApplication != null)
				{
					httpContext.ApplicationInstance = null;
					HttpApplicationFactory.RecycleApplicationInstance(httpApplication);
				}
			}
		}

		/// <summary>Gets the server's computer name.</summary>
		/// <returns>The name of the local computer.</returns>
		/// <exception cref="T:System.Web.HttpException">The computer name cannot be found.</exception>
		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x00023E08 File Offset: 0x00022008
		public string MachineName
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Medium)]
			get
			{
				return HttpServerUtility.GetMachineNameInternal();
			}
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00023E10 File Offset: 0x00022010
		internal static string GetMachineNameInternal()
		{
			if (HttpServerUtility._machineName != null)
			{
				return HttpServerUtility._machineName;
			}
			object machineNameLock = HttpServerUtility._machineNameLock;
			lock (machineNameLock)
			{
				if (HttpServerUtility._machineName != null)
				{
					return HttpServerUtility._machineName;
				}
				StringBuilder stringBuilder = new StringBuilder(256);
				int num = 256;
				if (UnsafeNativeMethods.GetComputerName(stringBuilder, ref num) == 0)
				{
					throw new HttpException(SR.GetString("Get_computer_name_failed"));
				}
				HttpServerUtility._machineName = stringBuilder.ToString();
			}
			return HttpServerUtility._machineName;
		}

		/// <summary>Gets and sets the request time-out value in seconds.</summary>
		/// <returns>The time-out value setting for requests.</returns>
		/// <exception cref="T:System.Web.HttpException">The current <see cref="T:System.Web.HttpContext" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The time-out period is <see langword="null" /> or otherwise could not be set.</exception>
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x00023EA4 File Offset: 0x000220A4
		// (set) Token: 0x06000CCD RID: 3277 RVA: 0x00023ED4 File Offset: 0x000220D4
		public int ScriptTimeout
		{
			get
			{
				if (this._context != null)
				{
					return Convert.ToInt32(this._context.Timeout.TotalSeconds);
				}
				return 110;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Medium)]
			set
			{
				if (this._context == null)
				{
					throw new HttpException(SR.GetString("Server_not_available"));
				}
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._context.Timeout = new TimeSpan(0, 0, value);
			}
		}

		/// <summary>Decodes an HTML-encoded string and returns the decoded string.</summary>
		/// <param name="s">The HTML string to decode.</param>
		/// <returns>The decoded text.</returns>
		// Token: 0x06000CCE RID: 3278 RVA: 0x00023F10 File Offset: 0x00022110
		public string HtmlDecode(string s)
		{
			return HttpUtility.HtmlDecode(s);
		}

		/// <summary>Decodes an HTML-encoded string and sends the resulting output to a <see cref="T:System.IO.TextWriter" /> output stream.</summary>
		/// <param name="s">The HTML string to decode.</param>
		/// <param name="output">The <see cref="T:System.IO.TextWriter" /> output stream that contains the decoded string.</param>
		// Token: 0x06000CCF RID: 3279 RVA: 0x00023F18 File Offset: 0x00022118
		public void HtmlDecode(string s, TextWriter output)
		{
			HttpUtility.HtmlDecode(s, output);
		}

		/// <summary>HTML-encodes a string and returns the encoded string.</summary>
		/// <param name="s">The text string to encode.</param>
		/// <returns>The HTML-encoded text.</returns>
		// Token: 0x06000CD0 RID: 3280 RVA: 0x00023F21 File Offset: 0x00022121
		public string HtmlEncode(string s)
		{
			return HttpUtility.HtmlEncode(s);
		}

		/// <summary>HTML-encodes a string and sends the resulting output to a <see cref="T:System.IO.TextWriter" /> output stream.</summary>
		/// <param name="s">The string to encode. </param>
		/// <param name="output">The <see cref="T:System.IO.TextWriter" /> output stream that contains the encoded string.</param>
		// Token: 0x06000CD1 RID: 3281 RVA: 0x00023F29 File Offset: 0x00022129
		public void HtmlEncode(string s, TextWriter output)
		{
			HttpUtility.HtmlEncode(s, output);
		}

		/// <summary>URL-encodes a string and returns the encoded string.</summary>
		/// <param name="s">The text to URL-encode.</param>
		/// <returns>The URL-encoded text.</returns>
		// Token: 0x06000CD2 RID: 3282 RVA: 0x00023F34 File Offset: 0x00022134
		public string UrlEncode(string s)
		{
			Encoding encoding = ((this._context != null) ? this._context.Response.ContentEncoding : Encoding.UTF8);
			return HttpUtility.UrlEncode(s, encoding);
		}

		/// <summary>Do not use; intended only for browser compatibility. Use <see cref="M:System.Web.HttpServerUtility.UrlEncode(System.String)" />.</summary>
		/// <param name="s">The text to URL-encode.</param>
		/// <returns>The URL encoded text.</returns>
		// Token: 0x06000CD3 RID: 3283 RVA: 0x00023F68 File Offset: 0x00022168
		public string UrlPathEncode(string s)
		{
			return HttpUtility.UrlPathEncode(s);
		}

		/// <summary>URL-encodes a string and sends the resulting output to a <see cref="T:System.IO.TextWriter" /> output stream.</summary>
		/// <param name="s">The text string to encode.</param>
		/// <param name="output">The <see cref="T:System.IO.TextWriter" /> output stream that contains the encoded string.</param>
		// Token: 0x06000CD4 RID: 3284 RVA: 0x00023F70 File Offset: 0x00022170
		public void UrlEncode(string s, TextWriter output)
		{
			if (s != null)
			{
				output.Write(this.UrlEncode(s));
			}
		}

		/// <summary>URL-decodes a string and returns the decoded string.</summary>
		/// <param name="s">The text string to decode.</param>
		/// <returns>The decoded text.</returns>
		// Token: 0x06000CD5 RID: 3285 RVA: 0x00023F84 File Offset: 0x00022184
		public string UrlDecode(string s)
		{
			Encoding encoding = ((this._context != null) ? this._context.Request.ContentEncoding : Encoding.UTF8);
			return HttpUtility.UrlDecode(s, encoding);
		}

		/// <summary>Decodes an HTML string received in a URL and sends the resulting output to a <see cref="T:System.IO.TextWriter" /> output stream.</summary>
		/// <param name="s">The HTML string to decode.</param>
		/// <param name="output">The <see cref="T:System.IO.TextWriter" /> output stream that contains the decoded string.</param>
		// Token: 0x06000CD6 RID: 3286 RVA: 0x00023FB8 File Offset: 0x000221B8
		public void UrlDecode(string s, TextWriter output)
		{
			if (s != null)
			{
				output.Write(this.UrlDecode(s));
			}
		}

		/// <summary>Encodes a byte array into its equivalent string representation using base 64 digits, which is usable for transmission on the URL.</summary>
		/// <param name="input">The byte array to encode.</param>
		/// <returns>The string containing the encoded token if the byte array length is greater than one; otherwise, an empty string ("").</returns>
		/// <exception cref="T:System.ArgumentNullException">The value of the <paramref name="input" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000CD7 RID: 3287 RVA: 0x00023FCA File Offset: 0x000221CA
		public static string UrlTokenEncode(byte[] input)
		{
			return HttpEncoder.Current.UrlTokenEncode(input);
		}

		/// <summary>Decodes a URL string token to its equivalent byte array using base 64 digits.</summary>
		/// <param name="input">The URL string token to decode.</param>
		/// <returns>The byte array containing the decoded URL string token.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value of the <paramref name="input" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000CD8 RID: 3288 RVA: 0x00023FD7 File Offset: 0x000221D7
		public static byte[] UrlTokenDecode(string input)
		{
			return HttpEncoder.Current.UrlTokenDecode(input);
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00023FE4 File Offset: 0x000221E4
		internal void EnsureHasNotTransitionedToWebSocket()
		{
			if (this._context != null)
			{
				this._context.EnsureHasNotTransitionedToWebSocket();
			}
		}

		// Token: 0x040004D5 RID: 1237
		private HttpContext _context;

		// Token: 0x040004D6 RID: 1238
		private HttpApplication _application;

		// Token: 0x040004D7 RID: 1239
		private static IDictionary _cultureCache = Hashtable.Synchronized(new Hashtable());

		// Token: 0x040004D8 RID: 1240
		private static object _machineNameLock = new object();

		// Token: 0x040004D9 RID: 1241
		private static string _machineName;

		// Token: 0x040004DA RID: 1242
		private const int _maxMachineNameLength = 256;
	}
}
