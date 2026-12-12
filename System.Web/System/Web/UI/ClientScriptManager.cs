using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using System.Web.Handlers;
using System.Web.Security.Cryptography;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Defines methods for managing client scripts in Web applications.</summary>
	// Token: 0x02000252 RID: 594
	public sealed class ClientScriptManager
	{
		// Token: 0x06001B45 RID: 6981 RVA: 0x000554CC File Offset: 0x000536CC
		internal ClientScriptManager(Page owner)
		{
			this._owner = owner;
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001B46 RID: 6982 RVA: 0x000554DB File Offset: 0x000536DB
		internal bool HasRegisteredHiddenFields
		{
			get
			{
				return this._registeredHiddenFields != null && this._registeredHiddenFields.Count > 0;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001B47 RID: 6983 RVA: 0x000554F5 File Offset: 0x000536F5
		internal bool HasSubmitStatements
		{
			get
			{
				return this._registeredOnSubmitStatements != null && this._registeredOnSubmitStatements.Count > 0;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001B48 RID: 6984 RVA: 0x0005550F File Offset: 0x0005370F
		internal Dictionary<Assembly, Dictionary<string, object>> RegisteredResourcesToSuppress
		{
			get
			{
				if (this._registeredResourcesToSuppress == null)
				{
					this._registeredResourcesToSuppress = new Dictionary<Assembly, Dictionary<string, object>>();
				}
				return this._registeredResourcesToSuppress;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001B49 RID: 6985 RVA: 0x0005552A File Offset: 0x0005372A
		private ClientScriptManager.IEventValidationProvider EventValidationProvider
		{
			get
			{
				if (this._eventValidationProvider == null)
				{
					if (AppSettings.UseLegacyEventValidationCompatibility)
					{
						this._eventValidationProvider = new ClientScriptManager.LegacyEventValidationProvider(this);
					}
					else
					{
						this._eventValidationProvider = new ClientScriptManager.DefaultEventValidationProvider(this);
					}
				}
				return this._eventValidationProvider;
			}
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x0005555C File Offset: 0x0005375C
		internal string GetEventValidationFieldValue()
		{
			if (this._eventValidationProvider != null)
			{
				object eventValidationStoreObject = this._eventValidationProvider.GetEventValidationStoreObject();
				if (eventValidationStoreObject != null)
				{
					IStateFormatter2 stateFormatter = this._owner.CreateStateFormatter();
					return stateFormatter.Serialize(eventValidationStoreObject, Purpose.WebForms_ClientScriptManager_EventValidation);
				}
			}
			return string.Empty;
		}

		/// <summary>Registers an event reference for validation with <see cref="T:System.Web.UI.PostBackOptions" />.</summary>
		/// <param name="options">A <see cref="T:System.Web.UI.PostBackOptions" /> object that specifies how client JavaScript is generated to initiate a postback event.</param>
		// Token: 0x06001B4B RID: 6987 RVA: 0x0005559E File Offset: 0x0005379E
		public void RegisterForEventValidation(PostBackOptions options)
		{
			this.RegisterForEventValidation(options.TargetControl.UniqueID, options.Argument);
		}

		/// <summary>Registers an event reference for validation with a unique control ID representing the client control generating the event.</summary>
		/// <param name="uniqueId">A unique ID representing the client control generating the event.</param>
		// Token: 0x06001B4C RID: 6988 RVA: 0x000555B7 File Offset: 0x000537B7
		public void RegisterForEventValidation(string uniqueId)
		{
			this.RegisterForEventValidation(uniqueId, string.Empty);
		}

		/// <summary>Registers an event reference for validation with a unique control ID and event arguments representing the client control generating the event.</summary>
		/// <param name="uniqueId">A unique ID representing the client control generating the event.</param>
		/// <param name="argument">Event arguments passed with the client event.</param>
		/// <exception cref="T:System.InvalidOperationException">The method is called prior to the <see cref="M:System.Web.UI.Page.Render(System.Web.UI.HtmlTextWriter)" /> method.</exception>
		// Token: 0x06001B4D RID: 6989 RVA: 0x000555C8 File Offset: 0x000537C8
		public void RegisterForEventValidation(string uniqueId, string argument)
		{
			if (!this._owner.EnableEventValidation || this._owner.DesignMode)
			{
				return;
			}
			if (string.IsNullOrEmpty(uniqueId))
			{
				return;
			}
			if (this._owner.ControlState < ControlState.PreRendered && !this._owner.IsCallback)
			{
				throw new InvalidOperationException(SR.GetString("ClientScriptManager_RegisterForEventValidation_Too_Early"));
			}
			this.EventValidationProvider.RegisterForEventValidation(uniqueId, argument);
			if (this._owner.PartialCachingControlStack != null)
			{
				foreach (object obj in this._owner.PartialCachingControlStack)
				{
					BasePartialCachingControl basePartialCachingControl = (BasePartialCachingControl)obj;
					basePartialCachingControl.RegisterForEventValidation(uniqueId, argument);
				}
			}
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x00055690 File Offset: 0x00053890
		internal void SaveEventValidationField()
		{
			string eventValidationFieldValue = this.GetEventValidationFieldValue();
			if (!string.IsNullOrEmpty(eventValidationFieldValue))
			{
				this.RegisterHiddenField("__EVENTVALIDATION", eventValidationFieldValue);
			}
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x000556B8 File Offset: 0x000538B8
		internal static void EnsureJqueryRegistered()
		{
			if (ClientScriptManager._scriptResourceMapping != null && ClientScriptManager._scriptResourceMapping.GetDefinition("jquery", typeof(Page).Assembly) == null && ClientScriptManager._scriptResourceMapping.GetDefinition("jquery") == null)
			{
				throw new InvalidOperationException(SR.GetString("ClientScriptManager_JqueryNotRegistered"));
			}
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x00055710 File Offset: 0x00053910
		private void EnsureEventValidationFieldLoaded()
		{
			if (this._eventValidationFieldLoaded)
			{
				return;
			}
			this._eventValidationFieldLoaded = true;
			string text = null;
			if (this._owner.RequestValueCollection != null)
			{
				text = this._owner.RequestValueCollection["__EVENTVALIDATION"];
			}
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			IStateFormatter2 stateFormatter = this._owner.CreateStateFormatter();
			object obj = null;
			try
			{
				obj = stateFormatter.Deserialize(text, Purpose.WebForms_ClientScriptManager_EventValidation);
			}
			catch (Exception ex)
			{
				if (!this._owner.ShouldSuppressMacValidationException(ex))
				{
					ViewStateException.ThrowViewStateError(ex, text);
				}
			}
			if (!this.EventValidationProvider.TryLoadEventValidationField(obj))
			{
				ViewStateException.ThrowViewStateError(null, text);
			}
		}

		/// <summary>Validates a client event that was registered for event validation using the <see cref="M:System.Web.UI.ClientScriptManager.RegisterForEventValidation(System.String)" /> method.</summary>
		/// <param name="uniqueId">A unique ID representing the client control generating the event.</param>
		// Token: 0x06001B51 RID: 6993 RVA: 0x000557B8 File Offset: 0x000539B8
		public void ValidateEvent(string uniqueId)
		{
			this.ValidateEvent(uniqueId, string.Empty);
		}

		/// <summary>Validates a client event that was registered for event validation using the <see cref="M:System.Web.UI.ClientScriptManager.RegisterForEventValidation(System.String,System.String)" /> method.</summary>
		/// <param name="uniqueId">A unique ID representing the client control generating the event.</param>
		/// <param name="argument">The event arguments passed with the client event.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="uniqueId" /> is <see langword="null" /> or an empty string ("").</exception>
		// Token: 0x06001B52 RID: 6994 RVA: 0x000557C8 File Offset: 0x000539C8
		public void ValidateEvent(string uniqueId, string argument)
		{
			if (!this._owner.EnableEventValidation)
			{
				return;
			}
			if (string.IsNullOrEmpty(uniqueId))
			{
				throw new ArgumentException(SR.GetString("Parameter_NullOrEmpty", new object[] { "uniqueId" }), "uniqueId");
			}
			this.EnsureEventValidationFieldLoaded();
			if (this._eventValidationProvider == null || !this._eventValidationProvider.IsValid(uniqueId, argument))
			{
				throw new ArgumentException(SR.GetString("ClientScriptManager_InvalidPostBackArgument"));
			}
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x0005583B File Offset: 0x00053A3B
		internal void ClearHiddenFields()
		{
			this._registeredHiddenFields = null;
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x00055844 File Offset: 0x00053A44
		internal static ScriptKey CreateScriptKey(Type type, string key)
		{
			return new ScriptKey(type, key);
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x0005584D File Offset: 0x00053A4D
		internal static ScriptKey CreateScriptIncludeKey(Type type, string key, bool isResource)
		{
			return new ScriptKey(type, key, true, isResource);
		}

		/// <summary>Obtains a reference to a client function that, when invoked, initiates a client call back to a server event. The client function for this overloaded method includes a specified control, argument, client script, and context.</summary>
		/// <param name="control">The server <see cref="T:System.Web.UI.Control" /> that handles the client callback. The control must implement the <see cref="T:System.Web.UI.ICallbackEventHandler" /> interface and provide a <see cref="M:System.Web.UI.ICallbackEventHandler.RaiseCallbackEvent(System.String)" /> method. </param>
		/// <param name="argument">An argument passed from the client script to the server 
		///       <see cref="M:System.Web.UI.ICallbackEventHandler.RaiseCallbackEvent(System.String)" />  method. </param>
		/// <param name="clientCallback">The name of the client event handler that receives the result of the successful server event. </param>
		/// <param name="context">The client script that is evaluated on the client prior to initiating the callback. The result of the script is passed back to the client event handler. </param>
		/// <returns>The name of a client function that invokes the client callback. </returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.Control" /> specified is <see langword="null" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.Control" /> specified does not implement the <see cref="T:System.Web.UI.ICallbackEventHandler" /> interface.</exception>
		// Token: 0x06001B56 RID: 6998 RVA: 0x00055858 File Offset: 0x00053A58
		public string GetCallbackEventReference(Control control, string argument, string clientCallback, string context)
		{
			return this.GetCallbackEventReference(control, argument, clientCallback, context, false);
		}

		/// <summary>Obtains a reference to a client function that, when invoked, initiates a client call back to server events. The client function for this overloaded method includes a specified control, argument, client script, context, and Boolean value.</summary>
		/// <param name="control">The server <see cref="T:System.Web.UI.Control" /> that handles the client callback. The control must implement the <see cref="T:System.Web.UI.ICallbackEventHandler" /> interface and provide a <see cref="M:System.Web.UI.ICallbackEventHandler.RaiseCallbackEvent(System.String)" /> method. </param>
		/// <param name="argument">An argument passed from the client script to the server 
		///       <see cref="M:System.Web.UI.ICallbackEventHandler.RaiseCallbackEvent(System.String)" />  method. </param>
		/// <param name="clientCallback">The name of the client event handler that receives the result of the successful server event. </param>
		/// <param name="context">The client script that is evaluated on the client prior to initiating the callback. The result of the script is passed back to the client event handler. </param>
		/// <param name="useAsync">
		///       <see langword="true" /> to perform the callback asynchronously; <see langword="false" /> to perform the callback synchronously.</param>
		/// <returns>The name of a client function that invokes the client callback. </returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.Control" /> specified is <see langword="null" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.Control" /> specified does not implement the <see cref="T:System.Web.UI.ICallbackEventHandler" /> interface.</exception>
		// Token: 0x06001B57 RID: 6999 RVA: 0x00055866 File Offset: 0x00053A66
		public string GetCallbackEventReference(Control control, string argument, string clientCallback, string context, bool useAsync)
		{
			return this.GetCallbackEventReference(control, argument, clientCallback, context, null, useAsync);
		}

		/// <summary>Obtains a reference to a client function that, when invoked, initiates a client call back to server events. The client function for this overloaded method includes a specified control, argument, client script, context, error handler, and Boolean value.</summary>
		/// <param name="control">The server <see cref="T:System.Web.UI.Control" /> that handles the client callback. The control must implement the <see cref="T:System.Web.UI.ICallbackEventHandler" /> interface and provide a <see cref="M:System.Web.UI.ICallbackEventHandler.RaiseCallbackEvent(System.String)" /> method. </param>
		/// <param name="argument">An argument passed from the client script to the server <see cref="M:System.Web.UI.ICallbackEventHandler.RaiseCallbackEvent(System.String)" />  method. </param>
		/// <param name="clientCallback">The name of the client event handler that receives the result of the successful server event. </param>
		/// <param name="context">The client script that is evaluated on the client prior to initiating the callback. The result of the script is passed back to the client event handler. </param>
		/// <param name="clientErrorCallback">The name of the client event handler that receives the result when an error occurs in the server event handler. </param>
		/// <param name="useAsync">
		///       <see langword="true " />to perform the callback asynchronously; <see langword="false" /> to perform the callback synchronously. </param>
		/// <returns>The name of a client function that invokes the client callback. </returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.Control" /> specified is <see langword="null" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.Control" /> specified does not implement the <see cref="T:System.Web.UI.ICallbackEventHandler" /> interface.</exception>
		// Token: 0x06001B58 RID: 7000 RVA: 0x00055878 File Offset: 0x00053A78
		public string GetCallbackEventReference(Control control, string argument, string clientCallback, string context, string clientErrorCallback, bool useAsync)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (!(control is ICallbackEventHandler))
			{
				throw new InvalidOperationException(SR.GetString("Page_CallBackTargetInvalid", new object[] { control.UniqueID }));
			}
			return this.GetCallbackEventReference("'" + control.UniqueID + "'", argument, clientCallback, context, clientErrorCallback, useAsync);
		}

		/// <summary>Obtains a reference to a client function that, when invoked, initiates a client call back to server events. The client function for this overloaded method includes a specified target, argument, client script, context, error handler, and Boolean value.</summary>
		/// <param name="target">The name of a server <see cref="T:System.Web.UI.Control" /> that handles the client callback. The control must implement the <see cref="T:System.Web.UI.ICallbackEventHandler" /> interface and provide a <see cref="M:System.Web.UI.ICallbackEventHandler.RaiseCallbackEvent(System.String)" /> method.</param>
		/// <param name="argument">An argument passed from the client script to the server 
		///       <see cref="M:System.Web.UI.ICallbackEventHandler.RaiseCallbackEvent(System.String)" />  method. </param>
		/// <param name="clientCallback">The name of the client event handler that receives the result of the successful server event. </param>
		/// <param name="context">The client script that is evaluated on the client prior to initiating the callback. The result of the script is passed back to the client event handler.</param>
		/// <param name="clientErrorCallback">The name of the client event handler that receives the result when an error occurs in the server event handler. </param>
		/// <param name="useAsync">
		///       <see langword="true " /> to perform the callback asynchronously; <see langword="false" /> to perform the callback synchronously.</param>
		/// <returns>The name of a client function that invokes the client callback. </returns>
		// Token: 0x06001B59 RID: 7001 RVA: 0x000558E0 File Offset: 0x00053AE0
		public string GetCallbackEventReference(string target, string argument, string clientCallback, string context, string clientErrorCallback, bool useAsync)
		{
			this._owner.RegisterWebFormsScript();
			if (this._owner.ClientSupportsJavaScript && this._owner.RequestInternal != null && this._owner.RequestInternal.Browser.SupportsCallback)
			{
				this.RegisterStartupScript(typeof(Page), "PageCallbackScript", (this._owner.RequestInternal != null && string.Equals(this._owner.RequestInternal.Url.Scheme, "https", StringComparison.OrdinalIgnoreCase)) ? ("\r\nvar callBackFrameUrl='" + Util.QuoteJScriptString(this.GetWebResourceUrl(typeof(Page), "SmartNav.htm"), false) + "';\r\nWebForm_InitCallback();") : "\r\nWebForm_InitCallback();", true);
			}
			if (argument == null)
			{
				argument = "null";
			}
			else if (argument.Length == 0)
			{
				argument = "\"\"";
			}
			if (context == null)
			{
				context = "null";
			}
			else if (context.Length == 0)
			{
				context = "\"\"";
			}
			return string.Concat(new string[]
			{
				"WebForm_DoCallback(",
				target,
				",",
				argument,
				",",
				clientCallback,
				",",
				context,
				",",
				(clientErrorCallback == null) ? "null" : clientErrorCallback,
				",",
				useAsync ? "true" : "false",
				")"
			});
		}

		/// <summary>Gets a reference, with <see langword="javascript:" /> appended to the beginning of it, that can be used in a client event to post back to the server for the specified control and with the specified event arguments.</summary>
		/// <param name="control">The server control to process the postback.</param>
		/// <param name="argument">The parameter passed to the server control. </param>
		/// <returns>A string representing a JavaScript call to the postback function that includes the target control's ID and event arguments.</returns>
		// Token: 0x06001B5A RID: 7002 RVA: 0x00055A59 File Offset: 0x00053C59
		public string GetPostBackClientHyperlink(Control control, string argument)
		{
			return this.GetPostBackClientHyperlink(control, argument, true, false);
		}

		/// <summary>Gets a reference, with <see langword="javascript:" /> appended to the beginning of it, that can be used in a client event to post back to the server for the specified control with the specified event arguments and Boolean indication whether to register the post back for event validation.</summary>
		/// <param name="control">The server control to process the postback.</param>
		/// <param name="argument">The parameter passed to the server control.</param>
		/// <param name="registerForEventValidation">
		///       <see langword="true" /> to register the postback event for validation; <see langword="false" /> to not register the post back event for validation.</param>
		/// <returns>A string representing a JavaScript call to the postback function that includes the target control's ID and event arguments.</returns>
		// Token: 0x06001B5B RID: 7003 RVA: 0x00055A65 File Offset: 0x00053C65
		public string GetPostBackClientHyperlink(Control control, string argument, bool registerForEventValidation)
		{
			return this.GetPostBackClientHyperlink(control, argument, true, registerForEventValidation);
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x00055A71 File Offset: 0x00053C71
		internal string GetPostBackClientHyperlink(Control control, string argument, bool escapePercent, bool registerForEventValidation)
		{
			return "javascript:" + this.GetPostBackEventReference(control, argument, escapePercent, registerForEventValidation);
		}

		/// <summary>Returns a string that can be used in a client event to cause postback to the server. The reference string is defined by the specified control that handles the postback and a string argument of additional event information.</summary>
		/// <param name="control">The server <see cref="T:System.Web.UI.Control" /> that processes the postback on the server.</param>
		/// <param name="argument">A string of optional arguments to pass to the control that processes the postback.</param>
		/// <returns>A string that, when treated as script on the client, initiates the postback.</returns>
		/// <exception cref="T:System.ArgumentNullException">The specified <see cref="T:System.Web.UI.Control" /> is <see langword="null" />.</exception>
		// Token: 0x06001B5D RID: 7005 RVA: 0x00055A88 File Offset: 0x00053C88
		public string GetPostBackEventReference(Control control, string argument)
		{
			return this.GetPostBackEventReference(control, argument, false, false);
		}

		/// <summary>Returns a string to use in a client event to cause postback to the server. The reference string is defined by the specified control that handles the postback and a string argument of additional event information. Optionally, registers the event reference for validation.</summary>
		/// <param name="control">The server <see cref="T:System.Web.UI.Control" /> that processes the postback on the server.</param>
		/// <param name="argument">A string of optional arguments to pass to <paramref name="control" />.</param>
		/// <param name="registerForEventValidation">
		///       <see langword="true" /> to register the event reference for validation; otherwise, <see langword="false" />.</param>
		/// <returns>A string that, when treated as script on the client, initiates the postback.</returns>
		/// <exception cref="T:System.ArgumentNullException">The specified <see cref="T:System.Web.UI.Control" /> is <see langword="null" />.</exception>
		// Token: 0x06001B5E RID: 7006 RVA: 0x00055A94 File Offset: 0x00053C94
		public string GetPostBackEventReference(Control control, string argument, bool registerForEventValidation)
		{
			return this.GetPostBackEventReference(control, argument, false, registerForEventValidation);
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x00055AA0 File Offset: 0x00053CA0
		private string GetPostBackEventReference(Control control, string argument, bool forUrl, bool registerForEventValidation)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			this._owner.RegisterPostBackScript();
			string text = control.UniqueID;
			if (registerForEventValidation)
			{
				this.RegisterForEventValidation(text, argument);
			}
			if (control.EnableLegacyRendering && this._owner.IsInOnFormRender && text != null && text.IndexOf(':') >= 0)
			{
				text = text.Replace(':', '$');
			}
			string text2 = "__doPostBack('" + text + "','";
			return text2 + Util.QuoteJScriptString(argument, forUrl) + "')";
		}

		/// <summary>Returns a string that can be used in a client event to cause postback to the server. The reference string is defined by the specified <see cref="T:System.Web.UI.PostBackOptions" /> instance.</summary>
		/// <param name="options">A <see cref="T:System.Web.UI.PostBackOptions" /> that defines the postback.</param>
		/// <returns>A string that, when treated as script on the client, initiates the client postback.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.PostBackOptions" /> parameter is <see langword="null" /></exception>
		// Token: 0x06001B60 RID: 7008 RVA: 0x00055B2C File Offset: 0x00053D2C
		public string GetPostBackEventReference(PostBackOptions options)
		{
			return this.GetPostBackEventReference(options, false);
		}

		/// <summary>Returns a string that can be used in a client event to cause postback to the server. The reference string is defined by the specified <see cref="T:System.Web.UI.PostBackOptions" /> object. Optionally, registers the event reference for validation.</summary>
		/// <param name="options">A <see cref="T:System.Web.UI.PostBackOptions" /> that defines the postback.</param>
		/// <param name="registerForEventValidation">
		///       <see langword="true" /> to register the event reference for validation; otherwise, <see langword="false" />.</param>
		/// <returns>A string that, when treated as script on the client, initiates the client postback.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.PostBackOptions" /> is <see langword="null" />.</exception>
		// Token: 0x06001B61 RID: 7009 RVA: 0x00055B38 File Offset: 0x00053D38
		public string GetPostBackEventReference(PostBackOptions options, bool registerForEventValidation)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (registerForEventValidation)
			{
				this.RegisterForEventValidation(options);
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			if (options.RequiresJavaScriptProtocol)
			{
				stringBuilder.Append("javascript:");
			}
			if (options.AutoPostBack)
			{
				stringBuilder.Append("setTimeout('");
			}
			if (!options.PerformValidation && !options.TrackFocus && options.ClientSubmit && string.IsNullOrEmpty(options.ActionUrl))
			{
				string postBackEventReference = this.GetPostBackEventReference(options.TargetControl, options.Argument);
				if (options.AutoPostBack)
				{
					stringBuilder.Append(Util.QuoteJScriptString(postBackEventReference));
					stringBuilder.Append("', 0)");
				}
				else
				{
					stringBuilder.Append(postBackEventReference);
				}
				return stringBuilder.ToString();
			}
			stringBuilder.Append("WebForm_DoPostBackWithOptions");
			stringBuilder.Append("(new WebForm_PostBackOptions(\"");
			stringBuilder.Append(options.TargetControl.UniqueID);
			stringBuilder.Append("\", ");
			if (string.IsNullOrEmpty(options.Argument))
			{
				stringBuilder.Append("\"\", ");
			}
			else
			{
				stringBuilder.Append("\"");
				stringBuilder.Append(Util.QuoteJScriptString(options.Argument));
				stringBuilder.Append("\", ");
			}
			if (options.PerformValidation)
			{
				flag = true;
				stringBuilder.Append("true, ");
			}
			else
			{
				stringBuilder.Append("false, ");
			}
			if (options.ValidationGroup != null && options.ValidationGroup.Length > 0)
			{
				flag = true;
				stringBuilder.Append("\"");
				stringBuilder.Append(options.ValidationGroup);
				stringBuilder.Append("\", ");
			}
			else
			{
				stringBuilder.Append("\"\", ");
			}
			if (options.ActionUrl != null && options.ActionUrl.Length > 0)
			{
				flag = true;
				this._owner.ContainsCrossPagePost = true;
				stringBuilder.Append("\"");
				stringBuilder.Append(Util.QuoteJScriptString(options.ActionUrl));
				stringBuilder.Append("\", ");
			}
			else
			{
				stringBuilder.Append("\"\", ");
			}
			if (options.TrackFocus)
			{
				this._owner.RegisterFocusScript();
				flag = true;
				stringBuilder.Append("true, ");
			}
			else
			{
				stringBuilder.Append("false, ");
			}
			if (options.ClientSubmit)
			{
				flag = true;
				this._owner.RegisterPostBackScript();
				stringBuilder.Append("true))");
			}
			else
			{
				stringBuilder.Append("false))");
			}
			if (options.AutoPostBack)
			{
				stringBuilder.Append("', 0)");
			}
			string text = null;
			if (flag)
			{
				text = stringBuilder.ToString();
				this._owner.RegisterWebFormsScript();
			}
			return text;
		}

		/// <summary>Gets a URL reference to a resource in an assembly.</summary>
		/// <param name="type">The type of the resource. </param>
		/// <param name="resourceName">The fully qualified name of the resource in the assembly. </param>
		/// <returns>The URL reference to the resource.</returns>
		/// <exception cref="T:System.ArgumentNullException">The web resource type is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The web resource name is <see langword="null" />.- or -The web resource name has a length of zero.</exception>
		// Token: 0x06001B62 RID: 7010 RVA: 0x00055DC7 File Offset: 0x00053FC7
		public string GetWebResourceUrl(Type type, string resourceName)
		{
			return ClientScriptManager.GetWebResourceUrl(this._owner, type, resourceName, false, (this._owner == null) ? null : this._owner.ScriptManager);
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x00055DF0 File Offset: 0x00053FF0
		internal static string GetWebResourceUrl(Page owner, Type type, string resourceName, bool htmlEncoded, IScriptManager scriptManager)
		{
			bool flag = scriptManager != null && scriptManager.EnableCdn;
			return ClientScriptManager.GetWebResourceUrl(owner, type, resourceName, htmlEncoded, scriptManager, flag);
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x00055E18 File Offset: 0x00054018
		internal static string GetWebResourceUrl(Page owner, Type type, string resourceName, bool htmlEncoded, IScriptManager scriptManager, bool enableCdn)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (string.IsNullOrEmpty(resourceName))
			{
				throw new ArgumentNullException("resourceName");
			}
			if (owner != null && owner.DesignMode)
			{
				ISite site = ((IComponent)owner).Site;
				if (site != null)
				{
					IResourceUrlGenerator resourceUrlGenerator = site.GetService(typeof(IResourceUrlGenerator)) as IResourceUrlGenerator;
					if (resourceUrlGenerator != null)
					{
						return resourceUrlGenerator.GetResourceUrl(type, resourceName);
					}
				}
				return resourceName;
			}
			return AssemblyResourceLoader.GetWebResourceUrl(type, resourceName, htmlEncoded, scriptManager, enableCdn);
		}

		/// <summary>Determines whether the client script block is registered with the <see cref="T:System.Web.UI.Page" /> object using the specified key. </summary>
		/// <param name="key">The key of the client script block to search for.</param>
		/// <returns>
		///     <see langword="true" /> if the client script block is registered; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001B65 RID: 7013 RVA: 0x00055E91 File Offset: 0x00054091
		public bool IsClientScriptBlockRegistered(string key)
		{
			return this.IsClientScriptBlockRegistered(typeof(Page), key);
		}

		/// <summary>Determines whether the client script block is registered with the <see cref="T:System.Web.UI.Page" /> object using a key and type.</summary>
		/// <param name="type">The type of the client script block to search for.  </param>
		/// <param name="key">The key of the client script block to search for. </param>
		/// <returns>
		///     <see langword="true" /> if the client script block is registered; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The client script type is <see langword="null" />.</exception>
		// Token: 0x06001B66 RID: 7014 RVA: 0x00055EA4 File Offset: 0x000540A4
		public bool IsClientScriptBlockRegistered(Type type, string key)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return this._registeredClientScriptBlocks != null && this._registeredClientScriptBlocks.Contains(ClientScriptManager.CreateScriptKey(type, key));
		}

		/// <summary>Determines whether the client script include is registered with the <see cref="T:System.Web.UI.Page" /> object using the specified key. </summary>
		/// <param name="key">The key of the client script include to search for. </param>
		/// <returns>
		///     <see langword="true" /> if the client script include is registered; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001B67 RID: 7015 RVA: 0x00055ED6 File Offset: 0x000540D6
		public bool IsClientScriptIncludeRegistered(string key)
		{
			return this.IsClientScriptIncludeRegistered(typeof(Page), key);
		}

		/// <summary>Determines whether the client script include is registered with the <see cref="T:System.Web.UI.Page" /> object using a key and type.</summary>
		/// <param name="type">The type of the client script include to search for. </param>
		/// <param name="key">The key of the client script include to search for. </param>
		/// <returns>
		///     <see langword="true" /> if the client script include is registered; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The client script include type is <see langword="null" />.</exception>
		// Token: 0x06001B68 RID: 7016 RVA: 0x00055EE9 File Offset: 0x000540E9
		public bool IsClientScriptIncludeRegistered(Type type, string key)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return this._registeredClientScriptBlocks != null && this._registeredClientScriptBlocks.Contains(ClientScriptManager.CreateScriptIncludeKey(type, key, false));
		}

		/// <summary>Determines whether the startup script is registered with the <see cref="T:System.Web.UI.Page" /> object using the specified key.</summary>
		/// <param name="key">The key of the startup script to search for.</param>
		/// <returns>
		///     <see langword="true" /> if the startup script is registered; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001B69 RID: 7017 RVA: 0x00055F1C File Offset: 0x0005411C
		public bool IsStartupScriptRegistered(string key)
		{
			return this.IsStartupScriptRegistered(typeof(Page), key);
		}

		/// <summary>Determines whether the startup script is registered with the <see cref="T:System.Web.UI.Page" /> object using the specified key and type.</summary>
		/// <param name="type">The type of the startup script to search for. </param>
		/// <param name="key">The key of the startup script to search for.</param>
		/// <returns>
		///     <see langword="true" /> if the startup script is registered; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The startup script type is <see langword="null" />.</exception>
		// Token: 0x06001B6A RID: 7018 RVA: 0x00055F2F File Offset: 0x0005412F
		public bool IsStartupScriptRegistered(Type type, string key)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return this._registeredClientStartupScripts != null && this._registeredClientStartupScripts.Contains(ClientScriptManager.CreateScriptKey(type, key));
		}

		/// <summary>Determines whether the OnSubmit statement is registered with the <see cref="T:System.Web.UI.Page" /> object using the specified key. </summary>
		/// <param name="key">The key of the OnSubmit statement to search for.</param>
		/// <returns>
		///     <see langword="true" /> if the OnSubmit statement is registered; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001B6B RID: 7019 RVA: 0x00055F61 File Offset: 0x00054161
		public bool IsOnSubmitStatementRegistered(string key)
		{
			return this.IsOnSubmitStatementRegistered(typeof(Page), key);
		}

		/// <summary>Determines whether the OnSubmit statement is registered with the <see cref="T:System.Web.UI.Page" /> object using the specified key and type.</summary>
		/// <param name="type">The type of the OnSubmit statement to search for. </param>
		/// <param name="key">The key of the OnSubmit statement to search for. </param>
		/// <returns>
		///     <see langword="true" /> if the OnSubmit statement is registered; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The OnSubmit statement type is <see langword="null" />.</exception>
		// Token: 0x06001B6C RID: 7020 RVA: 0x00055F74 File Offset: 0x00054174
		public bool IsOnSubmitStatementRegistered(Type type, string key)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return this._registeredOnSubmitStatements != null && this._registeredOnSubmitStatements.Contains(ClientScriptManager.CreateScriptKey(type, key));
		}

		/// <summary>Registers a JavaScript array declaration with the <see cref="T:System.Web.UI.Page" /> object using an array name and array value.</summary>
		/// <param name="arrayName">The array name to register.</param>
		/// <param name="arrayValue">The array value or values to register.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="arrayName" /> is <see langword="null" />.</exception>
		// Token: 0x06001B6D RID: 7021 RVA: 0x00055FA8 File Offset: 0x000541A8
		public void RegisterArrayDeclaration(string arrayName, string arrayValue)
		{
			if (arrayName == null)
			{
				throw new ArgumentNullException("arrayName");
			}
			if (this._registeredArrayDeclares == null)
			{
				this._registeredArrayDeclares = new ListDictionary();
			}
			if (!this._registeredArrayDeclares.Contains(arrayName))
			{
				this._registeredArrayDeclares[arrayName] = new ArrayList();
			}
			ArrayList arrayList = (ArrayList)this._registeredArrayDeclares[arrayName];
			arrayList.Add(arrayValue);
			if (this._owner.PartialCachingControlStack != null)
			{
				foreach (object obj in this._owner.PartialCachingControlStack)
				{
					BasePartialCachingControl basePartialCachingControl = (BasePartialCachingControl)obj;
					basePartialCachingControl.RegisterArrayDeclaration(arrayName, arrayValue);
				}
			}
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x00056070 File Offset: 0x00054270
		internal void RegisterArrayDeclaration(Control control, string arrayName, string arrayValue)
		{
			IScriptManager scriptManager = this._owner.ScriptManager;
			if (scriptManager != null && scriptManager.SupportsPartialRendering)
			{
				scriptManager.RegisterArrayDeclaration(control, arrayName, arrayValue);
				return;
			}
			this.RegisterArrayDeclaration(arrayName, arrayValue);
		}

		/// <summary>Registers a name/value pair as a custom (expando) attribute of the specified control given a control ID, attribute name, and attribute value.</summary>
		/// <param name="controlId">The <see cref="T:System.Web.UI.Control" /> on the page that contains the custom attribute. </param>
		/// <param name="attributeName">The name of the custom attribute to register. </param>
		/// <param name="attributeValue">The value of the custom attribute. </param>
		// Token: 0x06001B6F RID: 7023 RVA: 0x000560A6 File Offset: 0x000542A6
		public void RegisterExpandoAttribute(string controlId, string attributeName, string attributeValue)
		{
			this.RegisterExpandoAttribute(controlId, attributeName, attributeValue, true);
		}

		/// <summary>Registers a name/value pair as a custom (expando) attribute of the specified control given a control ID, an attribute name, an attribute value, and a Boolean value indicating whether to encode the attribute value.</summary>
		/// <param name="controlId">The <see cref="T:System.Web.UI.Control" /> on the page that contains the custom attribute.</param>
		/// <param name="attributeName">The name of the custom attribute to register.</param>
		/// <param name="attributeValue">The value of the custom attribute.</param>
		/// <param name="encode">A Boolean value indicating whether to encode the custom attribute to register.</param>
		// Token: 0x06001B70 RID: 7024 RVA: 0x000560B4 File Offset: 0x000542B4
		public void RegisterExpandoAttribute(string controlId, string attributeName, string attributeValue, bool encode)
		{
			StringUtil.CheckAndTrimString(controlId, "controlId");
			StringUtil.CheckAndTrimString(attributeName, "attributeName");
			ListDictionary listDictionary = null;
			if (this._registeredControlsWithExpandoAttributes == null)
			{
				this._registeredControlsWithExpandoAttributes = new ListDictionary(StringComparer.Ordinal);
			}
			else
			{
				listDictionary = (ListDictionary)this._registeredControlsWithExpandoAttributes[controlId];
			}
			if (listDictionary == null)
			{
				listDictionary = new ListDictionary(StringComparer.Ordinal);
				this._registeredControlsWithExpandoAttributes.Add(controlId, listDictionary);
			}
			if (encode)
			{
				attributeValue = Util.QuoteJScriptString(attributeValue);
			}
			listDictionary.Add(attributeName, attributeValue);
			if (this._owner.PartialCachingControlStack != null)
			{
				foreach (object obj in this._owner.PartialCachingControlStack)
				{
					BasePartialCachingControl basePartialCachingControl = (BasePartialCachingControl)obj;
					basePartialCachingControl.RegisterExpandoAttribute(controlId, attributeName, attributeValue);
				}
			}
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x00056198 File Offset: 0x00054398
		internal void RegisterExpandoAttribute(Control control, string controlId, string attributeName, string attributeValue, bool encode)
		{
			IScriptManager scriptManager = this._owner.ScriptManager;
			if (scriptManager != null && scriptManager.SupportsPartialRendering)
			{
				scriptManager.RegisterExpandoAttribute(control, controlId, attributeName, attributeValue, encode);
				return;
			}
			this.RegisterExpandoAttribute(controlId, attributeName, attributeValue, encode);
		}

		/// <summary>Registers a hidden value with the <see cref="T:System.Web.UI.Page" /> object.</summary>
		/// <param name="hiddenFieldName">The name of the hidden field to register.</param>
		/// <param name="hiddenFieldInitialValue">The initial value of the field to register.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="hiddenFieldName" /> is <see langword="null" />.</exception>
		// Token: 0x06001B72 RID: 7026 RVA: 0x000561D8 File Offset: 0x000543D8
		public void RegisterHiddenField(string hiddenFieldName, string hiddenFieldInitialValue)
		{
			if (hiddenFieldName == null)
			{
				throw new ArgumentNullException("hiddenFieldName");
			}
			if (this._registeredHiddenFields == null)
			{
				this._registeredHiddenFields = new ListDictionary();
			}
			if (!this._registeredHiddenFields.Contains(hiddenFieldName))
			{
				this._registeredHiddenFields.Add(hiddenFieldName, hiddenFieldInitialValue);
			}
			if (this._owner._hiddenFieldsToRender == null)
			{
				this._owner._hiddenFieldsToRender = new Dictionary<string, string>();
			}
			this._owner._hiddenFieldsToRender[hiddenFieldName] = hiddenFieldInitialValue;
			if (this._owner.PartialCachingControlStack != null)
			{
				foreach (object obj in this._owner.PartialCachingControlStack)
				{
					BasePartialCachingControl basePartialCachingControl = (BasePartialCachingControl)obj;
					basePartialCachingControl.RegisterHiddenField(hiddenFieldName, hiddenFieldInitialValue);
				}
			}
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x000562B0 File Offset: 0x000544B0
		internal void RegisterHiddenField(Control control, string hiddenFieldName, string hiddenFieldValue)
		{
			IScriptManager scriptManager = this._owner.ScriptManager;
			if (scriptManager != null && scriptManager.SupportsPartialRendering)
			{
				scriptManager.RegisterHiddenField(control, hiddenFieldName, hiddenFieldValue);
				return;
			}
			this.RegisterHiddenField(hiddenFieldName, hiddenFieldValue);
		}

		/// <summary>Registers the client script with the <see cref="T:System.Web.UI.Page" /> object using a type, key, and script literal.</summary>
		/// <param name="type">The type of the client script to register. </param>
		/// <param name="key">The key of the client script to register. </param>
		/// <param name="script">The client script literal to register. </param>
		// Token: 0x06001B74 RID: 7028 RVA: 0x000562E6 File Offset: 0x000544E6
		public void RegisterClientScriptBlock(Type type, string key, string script)
		{
			this.RegisterClientScriptBlock(type, key, script, false);
		}

		/// <summary>Registers the client script with the <see cref="T:System.Web.UI.Page" /> object using a type, key, script literal, and Boolean value indicating whether to add script tags.</summary>
		/// <param name="type">The type of the client script to register. </param>
		/// <param name="key">The key of the client script to register. </param>
		/// <param name="script">The client script literal to register.  </param>
		/// <param name="addScriptTags">A Boolean value indicating whether to add script tags.</param>
		/// <exception cref="T:System.ArgumentNullException">The client script block type is <see langword="null" />.</exception>
		// Token: 0x06001B75 RID: 7029 RVA: 0x000562F2 File Offset: 0x000544F2
		public void RegisterClientScriptBlock(Type type, string key, string script, bool addScriptTags)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (addScriptTags)
			{
				this.RegisterScriptBlock(ClientScriptManager.CreateScriptKey(type, key), script, ClientAPIRegisterType.ClientScriptBlocksWithoutTags);
				return;
			}
			this.RegisterScriptBlock(ClientScriptManager.CreateScriptKey(type, key), script, ClientAPIRegisterType.ClientScriptBlocks);
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x0005632C File Offset: 0x0005452C
		internal void RegisterClientScriptBlock(Control control, Type type, string key, string script, bool addScriptTags)
		{
			IScriptManager scriptManager = this._owner.ScriptManager;
			if (scriptManager != null && scriptManager.SupportsPartialRendering)
			{
				scriptManager.RegisterClientScriptBlock(control, type, key, script, addScriptTags);
				return;
			}
			this.RegisterClientScriptBlock(type, key, script, addScriptTags);
		}

		/// <summary>Registers the client script with the <see cref="T:System.Web.UI.Page" /> object using a key and a URL, which enables the script to be called from the client.</summary>
		/// <param name="key">The key of the client script include to register. </param>
		/// <param name="url">The URL of the client script include to register. </param>
		// Token: 0x06001B77 RID: 7031 RVA: 0x0005636A File Offset: 0x0005456A
		public void RegisterClientScriptInclude(string key, string url)
		{
			this.RegisterClientScriptInclude(typeof(Page), key, url);
		}

		/// <summary>Registers the client script include with the <see cref="T:System.Web.UI.Page" /> object using a type, a key, and a URL.</summary>
		/// <param name="type">The type of the client script include to register. </param>
		/// <param name="key">The key of the client script include to register. </param>
		/// <param name="url">The URL of the client script include to register. </param>
		/// <exception cref="T:System.ArgumentNullException">The client script include type is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The URL is <see langword="null" />. - or -The URL is empty.</exception>
		// Token: 0x06001B78 RID: 7032 RVA: 0x0005637E File Offset: 0x0005457E
		public void RegisterClientScriptInclude(Type type, string key, string url)
		{
			this.RegisterClientScriptInclude(type, key, url, false);
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x0005638C File Offset: 0x0005458C
		internal void RegisterClientScriptInclude(Type type, string key, string url, bool isResource)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (string.IsNullOrEmpty(url))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("url");
			}
			string text = "\r\n<script src=\"" + HttpUtility.HtmlAttributeEncode(url) + "\" type=\"text/javascript\"></script>";
			this.RegisterScriptBlock(ClientScriptManager.CreateScriptIncludeKey(type, key, isResource), text, ClientAPIRegisterType.ClientScriptBlocks);
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x000563E8 File Offset: 0x000545E8
		internal void RegisterClientScriptInclude(Control control, Type type, string key, string url)
		{
			IScriptManager scriptManager = this._owner.ScriptManager;
			if (scriptManager != null && scriptManager.SupportsPartialRendering)
			{
				scriptManager.RegisterClientScriptInclude(control, type, key, url);
				return;
			}
			this.RegisterClientScriptInclude(type, key, url);
		}

		/// <summary>Registers the client script resource with the <see cref="T:System.Web.UI.Page" /> object using a type and a resource name.</summary>
		/// <param name="type">The type of the client script resource to register. </param>
		/// <param name="resourceName">The name of the client script resource to register. </param>
		/// <exception cref="T:System.ArgumentNullException">The client resource type is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The client resource name is <see langword="null" />.- or -The client resource name has a length of zero.</exception>
		// Token: 0x06001B7B RID: 7035 RVA: 0x00056422 File Offset: 0x00054622
		public void RegisterClientScriptResource(Type type, string resourceName)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.RegisterClientScriptInclude(type, resourceName, this.GetWebResourceUrl(type, resourceName), true);
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x0005644C File Offset: 0x0005464C
		internal void RegisterClientScriptResource(Control control, Type type, string resourceName)
		{
			IScriptManager scriptManager = this._owner.ScriptManager;
			if (scriptManager != null && scriptManager.SupportsPartialRendering)
			{
				scriptManager.RegisterClientScriptResource(control, type, resourceName);
				return;
			}
			this.RegisterClientScriptResource(type, resourceName);
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x00056484 File Offset: 0x00054684
		internal void RegisterDefaultButtonScript(Control button, HtmlTextWriter writer, bool useAddAttribute)
		{
			this._owner.RegisterWebFormsScript();
			if (this._owner.EnableLegacyRendering)
			{
				if (useAddAttribute)
				{
					writer.AddAttribute("language", "javascript", false);
				}
				else
				{
					writer.WriteAttribute("language", "javascript", false);
				}
			}
			string text = "javascript:return WebForm_FireDefaultButton(event, '" + button.ClientID + "')";
			if (useAddAttribute)
			{
				writer.AddAttribute("onkeypress", text);
				return;
			}
			writer.WriteAttribute("onkeypress", text);
		}

		/// <summary>Registers an OnSubmit statement with the <see cref="T:System.Web.UI.Page" /> object using a type, a key, and a script literal. The statement executes when the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> is submitted.</summary>
		/// <param name="type">The type of the OnSubmit statement to register. </param>
		/// <param name="key">The key of the OnSubmit statement to register. </param>
		/// <param name="script">The script literal of the OnSubmit statement to register. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="type" /> is <see langword="null" />.</exception>
		// Token: 0x06001B7E RID: 7038 RVA: 0x00056502 File Offset: 0x00054702
		public void RegisterOnSubmitStatement(Type type, string key, string script)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.RegisterOnSubmitStatementInternal(ClientScriptManager.CreateScriptKey(type, key), script);
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x00056528 File Offset: 0x00054728
		internal void RegisterOnSubmitStatement(Control control, Type type, string key, string script)
		{
			IScriptManager scriptManager = this._owner.ScriptManager;
			if (scriptManager != null && scriptManager.SupportsPartialRendering)
			{
				scriptManager.RegisterOnSubmitStatement(control, type, key, script);
				return;
			}
			this.RegisterOnSubmitStatement(type, key, script);
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x00056564 File Offset: 0x00054764
		internal void RegisterOnSubmitStatementInternal(ScriptKey key, string script)
		{
			if (string.IsNullOrEmpty(script))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("script");
			}
			if (this._registeredOnSubmitStatements == null)
			{
				this._registeredOnSubmitStatements = new ListDictionary();
			}
			int num = script.Length - 1;
			while (num >= 0 && char.IsWhiteSpace(script, num))
			{
				num--;
			}
			if (num >= 0 && script[num] != ';')
			{
				script = script.Substring(0, num + 1) + ";" + script.Substring(num + 1);
			}
			if (!this._registeredOnSubmitStatements.Contains(key))
			{
				this._registeredOnSubmitStatements.Add(key, script);
			}
			if (this._owner.PartialCachingControlStack != null)
			{
				foreach (object obj in this._owner.PartialCachingControlStack)
				{
					BasePartialCachingControl basePartialCachingControl = (BasePartialCachingControl)obj;
					basePartialCachingControl.RegisterOnSubmitStatement(key, script);
				}
			}
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x0005665C File Offset: 0x0005485C
		internal void RegisterScriptBlock(ScriptKey key, string script, ClientAPIRegisterType type)
		{
			switch (type)
			{
			case ClientAPIRegisterType.ClientScriptBlocks:
				this.RegisterScriptBlock(key, script, ref this._registeredClientScriptBlocks, ref this._clientScriptBlocks, false);
				break;
			case ClientAPIRegisterType.ClientScriptBlocksWithoutTags:
				this.RegisterScriptBlock(key, script, ref this._registeredClientScriptBlocks, ref this._clientScriptBlocks, true);
				break;
			case ClientAPIRegisterType.ClientStartupScripts:
				this.RegisterScriptBlock(key, script, ref this._registeredClientStartupScripts, ref this._clientStartupScripts, false);
				break;
			case ClientAPIRegisterType.ClientStartupScriptsWithoutTags:
				this.RegisterScriptBlock(key, script, ref this._registeredClientStartupScripts, ref this._clientStartupScripts, true);
				break;
			}
			if (this._owner.PartialCachingControlStack != null)
			{
				foreach (object obj in this._owner.PartialCachingControlStack)
				{
					BasePartialCachingControl basePartialCachingControl = (BasePartialCachingControl)obj;
					basePartialCachingControl.RegisterScriptBlock(type, key, script);
				}
			}
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x00056740 File Offset: 0x00054940
		private void RegisterScriptBlock(ScriptKey key, string script, ref ListDictionary scriptBlocks, ref ArrayList scriptList, bool needsScriptTags)
		{
			if (scriptBlocks == null)
			{
				scriptBlocks = new ListDictionary();
				scriptList = new ArrayList();
			}
			if (!scriptBlocks.Contains(key))
			{
				Tuple<ScriptKey, string, bool> tuple = new Tuple<ScriptKey, string, bool>(key, script, needsScriptTags);
				scriptBlocks.Add(key, null);
				scriptList.Add(tuple);
			}
		}

		/// <summary>Registers the startup script with the <see cref="T:System.Web.UI.Page" /> object using a type, a key, and a script literal.</summary>
		/// <param name="type">The type of the startup script to register. </param>
		/// <param name="key">The key of the startup script to register. </param>
		/// <param name="script">The startup script literal to register. </param>
		// Token: 0x06001B83 RID: 7043 RVA: 0x00056787 File Offset: 0x00054987
		public void RegisterStartupScript(Type type, string key, string script)
		{
			this.RegisterStartupScript(type, key, script, false);
		}

		/// <summary>Registers the startup script with the <see cref="T:System.Web.UI.Page" /> object using a type, a key, a script literal, and a Boolean value indicating whether to add script tags.</summary>
		/// <param name="type">The type of the startup script to register. </param>
		/// <param name="key">The key of the startup script to register. </param>
		/// <param name="script">The startup script literal to register. </param>
		/// <param name="addScriptTags">A Boolean value indicating whether to add script tags. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="type" /> is <see langword="null" />.</exception>
		// Token: 0x06001B84 RID: 7044 RVA: 0x00056793 File Offset: 0x00054993
		public void RegisterStartupScript(Type type, string key, string script, bool addScriptTags)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (addScriptTags)
			{
				this.RegisterScriptBlock(ClientScriptManager.CreateScriptKey(type, key), script, ClientAPIRegisterType.ClientStartupScriptsWithoutTags);
				return;
			}
			this.RegisterScriptBlock(ClientScriptManager.CreateScriptKey(type, key), script, ClientAPIRegisterType.ClientStartupScripts);
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x000567CC File Offset: 0x000549CC
		internal void RegisterStartupScript(Control control, Type type, string key, string script, bool addScriptTags)
		{
			IScriptManager scriptManager = this._owner.ScriptManager;
			if (scriptManager != null && scriptManager.SupportsPartialRendering)
			{
				scriptManager.RegisterStartupScript(control, type, key, script, addScriptTags);
				return;
			}
			this.RegisterStartupScript(type, key, script, addScriptTags);
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x0005680C File Offset: 0x00054A0C
		internal void RenderArrayDeclares(HtmlTextWriter writer)
		{
			if (this._registeredArrayDeclares == null || this._registeredArrayDeclares.Count == 0)
			{
				return;
			}
			writer.Write(this._owner.EnableLegacyRendering ? "\r\n<script type=\"text/javascript\">\r\n<!--\r\n" : "\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n");
			IDictionaryEnumerator enumerator = this._registeredArrayDeclares.GetEnumerator();
			while (enumerator.MoveNext())
			{
				writer.Write("var ");
				writer.Write(enumerator.Key);
				writer.Write(" =  new Array(");
				IEnumerator enumerator2 = ((ArrayList)enumerator.Value).GetEnumerator();
				bool flag = true;
				while (enumerator2.MoveNext())
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						writer.Write(", ");
					}
					writer.Write(enumerator2.Current);
				}
				writer.WriteLine(");");
			}
			writer.Write(this._owner.EnableLegacyRendering ? "// -->\r\n</script>\r\n" : "//]]>\r\n</script>\r\n");
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x000568EC File Offset: 0x00054AEC
		internal void RenderExpandoAttribute(HtmlTextWriter writer)
		{
			if (this._registeredControlsWithExpandoAttributes == null || this._registeredControlsWithExpandoAttributes.Count == 0)
			{
				return;
			}
			writer.Write(this._owner.EnableLegacyRendering ? "\r\n<script type=\"text/javascript\">\r\n<!--\r\n" : "\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n");
			foreach (object obj in this._registeredControlsWithExpandoAttributes)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				writer.Write("var ");
				writer.Write(text);
				writer.Write(" = document.all ? document.all[\"");
				writer.Write(text);
				writer.Write("\"] : document.getElementById(\"");
				writer.Write(text);
				writer.WriteLine("\");");
				ListDictionary listDictionary = (ListDictionary)dictionaryEntry.Value;
				foreach (object obj2 in listDictionary)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					writer.Write(text);
					writer.Write(".");
					writer.Write(dictionaryEntry2.Key);
					if (dictionaryEntry2.Value == null)
					{
						writer.WriteLine(" = null;");
					}
					else
					{
						writer.Write(" = \"");
						writer.Write(dictionaryEntry2.Value);
						writer.WriteLine("\";");
					}
				}
			}
			writer.Write(this._owner.EnableLegacyRendering ? "// -->\r\n</script>\r\n" : "//]]>\r\n</script>\r\n");
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x00056AAC File Offset: 0x00054CAC
		internal void RenderHiddenFields(HtmlTextWriter writer)
		{
			if (this._registeredHiddenFields == null || this._registeredHiddenFields.Count == 0)
			{
				return;
			}
			foreach (object obj in this._registeredHiddenFields)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				if (text == null)
				{
					text = string.Empty;
				}
				writer.WriteLine();
				writer.Write("<input type=\"hidden\" name=\"");
				writer.Write(text);
				writer.Write("\" id=\"");
				writer.Write(text);
				writer.Write("\" value=\"");
				HttpUtility.HtmlEncode((string)dictionaryEntry.Value, writer);
				writer.Write("\" />");
			}
			this.ClearHiddenFields();
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x00056B84 File Offset: 0x00054D84
		internal void RenderClientScriptBlocks(HtmlTextWriter writer)
		{
			bool flag = false;
			if (this._clientScriptBlocks != null)
			{
				flag = this.RenderRegisteredScripts(writer, this._clientScriptBlocks, true);
			}
			if (!string.IsNullOrEmpty(this._owner.ClientOnSubmitEvent) && this._owner.ClientSupportsJavaScript)
			{
				if (!flag)
				{
					writer.Write(this._owner.EnableLegacyRendering ? "\r\n<script type=\"text/javascript\">\r\n<!--\r\n" : "\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n");
				}
				writer.Write("function WebForm_OnSubmit() {\r\n");
				if (this._registeredOnSubmitStatements != null)
				{
					foreach (object obj in this._registeredOnSubmitStatements.Values)
					{
						string text = (string)obj;
						writer.Write(text);
					}
				}
				writer.WriteLine("\r\nreturn true;\r\n}");
				writer.Write(this._owner.EnableLegacyRendering ? "// -->\r\n</script>\r\n" : "//]]>\r\n</script>\r\n");
				return;
			}
			if (flag)
			{
				writer.Write(this._owner.EnableLegacyRendering ? "// -->\r\n</script>\r\n" : "//]]>\r\n</script>\r\n");
			}
		}

		// Token: 0x06001B8A RID: 7050 RVA: 0x00056CA4 File Offset: 0x00054EA4
		internal void RenderClientStartupScripts(HtmlTextWriter writer)
		{
			if (this._clientStartupScripts != null)
			{
				bool flag = this.RenderRegisteredScripts(writer, this._clientStartupScripts, false);
				if (flag)
				{
					writer.Write(this._owner.EnableLegacyRendering ? "// -->\r\n</script>\r\n" : "//]]>\r\n</script>\r\n");
				}
			}
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x00056CEC File Offset: 0x00054EEC
		private bool RenderRegisteredScripts(HtmlTextWriter writer, ArrayList scripts, bool checkForScriptManagerRegistrations)
		{
			writer.WriteLine();
			bool flag = false;
			checkForScriptManagerRegistrations &= this._registeredResourcesToSuppress != null;
			foreach (object obj in scripts)
			{
				Tuple<ScriptKey, string, bool> tuple = (Tuple<ScriptKey, string, bool>)obj;
				if (checkForScriptManagerRegistrations)
				{
					ScriptKey item = tuple.Item1;
					Dictionary<string, object> dictionary;
					if (item.IsResource && this._registeredResourcesToSuppress.TryGetValue(item.Assembly, out dictionary) && dictionary.ContainsKey(item.Key))
					{
						continue;
					}
				}
				if (tuple.Item3)
				{
					if (!flag)
					{
						writer.Write(this._owner.EnableLegacyRendering ? "\r\n<script type=\"text/javascript\">\r\n<!--\r\n" : "\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n");
						flag = true;
					}
				}
				else if (flag)
				{
					writer.Write(this._owner.EnableLegacyRendering ? "// -->\r\n</script>\r\n" : "//]]>\r\n</script>\r\n");
					flag = false;
				}
				writer.Write(tuple.Item2);
			}
			return flag;
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x00056DEC File Offset: 0x00054FEC
		internal void RenderWebFormsScript(HtmlTextWriter writer)
		{
			Dictionary<string, object> dictionary;
			if (this._registeredResourcesToSuppress != null && this._registeredResourcesToSuppress.TryGetValue(AssemblyResourceLoader.GetAssemblyFromType(typeof(Page)), out dictionary) && dictionary.ContainsKey("WebForms.js"))
			{
				return;
			}
			writer.Write("\r\n<script src=\"");
			writer.Write(ClientScriptManager.GetWebResourceUrl(this._owner, typeof(Page), "WebForms.js", true, this._owner.ScriptManager));
			writer.Write("\" type=\"text/javascript\"></script>");
			if (this._owner.ScriptManager != null && this._owner.ScriptManager.EnableCdn && this._owner.ScriptManager.EnableCdnFallback)
			{
				string webResourceUrl = ClientScriptManager.GetWebResourceUrl(this._owner, typeof(Page), "WebForms.js", true, this._owner.ScriptManager, false);
				if (!string.IsNullOrEmpty(webResourceUrl))
				{
					writer.Write("\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n");
					writer.Write("window.WebForm_PostBackOptions||document.write('<script type=\"text/javascript\" src=\"" + webResourceUrl + "\"><\\/script>');");
					writer.Write("//]]>\r\n</script>\r\n");
				}
			}
			writer.WriteLine();
		}

		// Token: 0x040018A3 RID: 6307
		private const string IncludeScriptBegin = "\r\n<script src=\"";

		// Token: 0x040018A4 RID: 6308
		private const string IncludeScriptEnd = "\" type=\"text/javascript\"></script>";

		// Token: 0x040018A5 RID: 6309
		internal const string ClientScriptStart = "\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n";

		// Token: 0x040018A6 RID: 6310
		internal const string ClientScriptStartLegacy = "\r\n<script type=\"text/javascript\">\r\n<!--\r\n";

		// Token: 0x040018A7 RID: 6311
		internal const string ClientScriptEnd = "//]]>\r\n</script>\r\n";

		// Token: 0x040018A8 RID: 6312
		internal const string ClientScriptEndLegacy = "// -->\r\n</script>\r\n";

		// Token: 0x040018A9 RID: 6313
		internal const string JscriptPrefix = "javascript:";

		// Token: 0x040018AA RID: 6314
		private const string _callbackFunctionName = "WebForm_DoCallback";

		// Token: 0x040018AB RID: 6315
		private const string _postbackOptionsFunctionName = "WebForm_DoPostBackWithOptions";

		// Token: 0x040018AC RID: 6316
		private const string _postBackFunctionName = "__doPostBack";

		// Token: 0x040018AD RID: 6317
		private const string PageCallbackScriptKey = "PageCallbackScript";

		// Token: 0x040018AE RID: 6318
		internal static IScriptResourceMapping _scriptResourceMapping;

		// Token: 0x040018AF RID: 6319
		private ListDictionary _registeredClientScriptBlocks;

		// Token: 0x040018B0 RID: 6320
		private ArrayList _clientScriptBlocks;

		// Token: 0x040018B1 RID: 6321
		private ListDictionary _registeredClientStartupScripts;

		// Token: 0x040018B2 RID: 6322
		private ArrayList _clientStartupScripts;

		// Token: 0x040018B3 RID: 6323
		private Dictionary<Assembly, Dictionary<string, object>> _registeredResourcesToSuppress;

		// Token: 0x040018B4 RID: 6324
		private bool _eventValidationFieldLoaded;

		// Token: 0x040018B5 RID: 6325
		private ListDictionary _registeredOnSubmitStatements;

		// Token: 0x040018B6 RID: 6326
		private IDictionary _registeredArrayDeclares;

		// Token: 0x040018B7 RID: 6327
		private ListDictionary _registeredHiddenFields;

		// Token: 0x040018B8 RID: 6328
		private ListDictionary _registeredControlsWithExpandoAttributes;

		// Token: 0x040018B9 RID: 6329
		private ClientScriptManager.IEventValidationProvider _eventValidationProvider;

		// Token: 0x040018BA RID: 6330
		private Page _owner;

		// Token: 0x02000955 RID: 2389
		private interface IEventValidationProvider
		{
			// Token: 0x060069A9 RID: 27049
			object GetEventValidationStoreObject();

			// Token: 0x060069AA RID: 27050
			bool IsValid(string uniqueId, string argument);

			// Token: 0x060069AB RID: 27051
			void RegisterForEventValidation(string uniqueId, string argument);

			// Token: 0x060069AC RID: 27052
			bool TryLoadEventValidationField(object eventValidationField);
		}

		// Token: 0x02000956 RID: 2390
		private sealed class DefaultEventValidationProvider : ClientScriptManager.IEventValidationProvider
		{
			// Token: 0x060069AD RID: 27053 RVA: 0x0017780A File Offset: 0x00175A0A
			internal DefaultEventValidationProvider(ClientScriptManager clientScriptManager)
			{
				this._clientScriptManager = clientScriptManager;
			}

			// Token: 0x060069AE RID: 27054 RVA: 0x00177819 File Offset: 0x00175A19
			public object GetEventValidationStoreObject()
			{
				if (this._outboundEvents != null && this._outboundEvents.Count > 0)
				{
					return this._outboundEvents;
				}
				return null;
			}

			// Token: 0x060069AF RID: 27055 RVA: 0x00177839 File Offset: 0x00175A39
			public bool IsValid(string uniqueId, string argument)
			{
				return this._inboundEvents != null && this._inboundEvents.Contains(uniqueId, argument);
			}

			// Token: 0x060069B0 RID: 27056 RVA: 0x00177854 File Offset: 0x00175A54
			public void RegisterForEventValidation(string uniqueId, string argument)
			{
				if (this._outboundEvents == null)
				{
					if (this._clientScriptManager._owner.IsCallback)
					{
						this._clientScriptManager.EnsureEventValidationFieldLoaded();
						if (this._outboundEvents == null)
						{
							this._outboundEvents = new EventValidationStore();
						}
					}
					else
					{
						this._outboundEvents = new EventValidationStore();
						this._outboundEvents.Add(null, this._clientScriptManager._owner.ClientState);
					}
				}
				this._outboundEvents.Add(uniqueId, argument);
			}

			// Token: 0x060069B1 RID: 27057 RVA: 0x001778D0 File Offset: 0x00175AD0
			public bool TryLoadEventValidationField(object eventValidationField)
			{
				EventValidationStore eventValidationStore = eventValidationField as EventValidationStore;
				if (eventValidationStore == null || eventValidationStore.Count < 1)
				{
					return true;
				}
				string requestViewStateString = this._clientScriptManager._owner.RequestViewStateString;
				if (!eventValidationStore.Contains(null, requestViewStateString))
				{
					return false;
				}
				this._inboundEvents = eventValidationStore;
				if (this._clientScriptManager._owner.IsCallback)
				{
					EventValidationStore eventValidationStore2 = eventValidationStore.Clone();
					this._outboundEvents = eventValidationStore2;
				}
				return true;
			}

			// Token: 0x040037E5 RID: 14309
			private readonly ClientScriptManager _clientScriptManager;

			// Token: 0x040037E6 RID: 14310
			private EventValidationStore _inboundEvents;

			// Token: 0x040037E7 RID: 14311
			private EventValidationStore _outboundEvents;
		}

		// Token: 0x02000957 RID: 2391
		private sealed class LegacyEventValidationProvider : ClientScriptManager.IEventValidationProvider
		{
			// Token: 0x060069B2 RID: 27058 RVA: 0x00177937 File Offset: 0x00175B37
			internal LegacyEventValidationProvider(ClientScriptManager clientScriptManager)
			{
				this._clientScriptManager = clientScriptManager;
			}

			// Token: 0x060069B3 RID: 27059 RVA: 0x00177946 File Offset: 0x00175B46
			private static int ComputeHashKey(string uniqueId, string argument)
			{
				if (string.IsNullOrEmpty(argument))
				{
					return StringUtil.GetStringHashCode(uniqueId);
				}
				return StringUtil.GetStringHashCode(uniqueId) ^ StringUtil.GetStringHashCode(argument);
			}

			// Token: 0x060069B4 RID: 27060 RVA: 0x00177964 File Offset: 0x00175B64
			public object GetEventValidationStoreObject()
			{
				if (this._validEventReferences != null && this._validEventReferences.Count > 0)
				{
					return this._validEventReferences;
				}
				return null;
			}

			// Token: 0x060069B5 RID: 27061 RVA: 0x00177984 File Offset: 0x00175B84
			public bool IsValid(string uniqueId, string argument)
			{
				if (this._clientPostBackValidatedEventTable == null)
				{
					return false;
				}
				int num = ClientScriptManager.LegacyEventValidationProvider.ComputeHashKey(uniqueId, argument);
				return this._clientPostBackValidatedEventTable.Contains(num);
			}

			// Token: 0x060069B6 RID: 27062 RVA: 0x001779B4 File Offset: 0x00175BB4
			public void RegisterForEventValidation(string uniqueId, string argument)
			{
				int num = ClientScriptManager.LegacyEventValidationProvider.ComputeHashKey(uniqueId, argument);
				string text = this._clientScriptManager._owner.ClientState;
				if (text == null)
				{
					text = string.Empty;
				}
				if (this._validEventReferences == null)
				{
					if (this._clientScriptManager._owner.IsCallback)
					{
						this._clientScriptManager.EnsureEventValidationFieldLoaded();
						if (this._validEventReferences == null)
						{
							this._validEventReferences = new ArrayList();
						}
					}
					else
					{
						this._validEventReferences = new ArrayList();
						this._validEventReferences.Add(StringUtil.GetStringHashCode(text));
					}
				}
				this._validEventReferences.Add(num);
			}

			// Token: 0x060069B7 RID: 27063 RVA: 0x00177A54 File Offset: 0x00175C54
			public bool TryLoadEventValidationField(object eventValidationField)
			{
				ArrayList arrayList = eventValidationField as ArrayList;
				if (arrayList == null || arrayList.Count < 1)
				{
					return true;
				}
				int num = (int)arrayList[0];
				string requestViewStateString = this._clientScriptManager._owner.RequestViewStateString;
				if (num != StringUtil.GetStringHashCode(requestViewStateString))
				{
					return false;
				}
				this._clientPostBackValidatedEventTable = new HybridDictionary(arrayList.Count - 1, true);
				for (int i = 1; i < arrayList.Count; i++)
				{
					int num2 = (int)arrayList[i];
					this._clientPostBackValidatedEventTable[num2] = null;
				}
				if (this._clientScriptManager._owner.IsCallback)
				{
					this._validEventReferences = arrayList;
				}
				return true;
			}

			// Token: 0x040037E8 RID: 14312
			private readonly ClientScriptManager _clientScriptManager;

			// Token: 0x040037E9 RID: 14313
			private ArrayList _validEventReferences;

			// Token: 0x040037EA RID: 14314
			private HybridDictionary _clientPostBackValidatedEventTable;
		}
	}
}
