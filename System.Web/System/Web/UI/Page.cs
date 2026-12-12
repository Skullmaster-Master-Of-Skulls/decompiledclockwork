using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Configuration;
using System.EnterpriseServices;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Caching;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Management;
using System.Web.ModelBinding;
using System.Web.RegularExpressions;
using System.Web.Routing;
using System.Web.Security.Cryptography;
using System.Web.SessionState;
using System.Web.UI.Adapters;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.Util;
using System.Xml;

namespace System.Web.UI
{
	/// <summary>Represents an .aspx file, also known as a Web Forms page, requested from a server that hosts an ASP.NET Web application.</summary>
	// Token: 0x020002D2 RID: 722
	[DefaultEvent("Load")]
	[Designer("Microsoft.VisualStudio.Web.WebForms.WebFormDesigner, Microsoft.VisualStudio.Web, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(IRootDesigner))]
	[DesignerCategory("ASPXCodeBehind")]
	[DesignerSerializer("Microsoft.VisualStudio.Web.WebForms.WebFormCodeDomSerializer, Microsoft.VisualStudio.Web, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.ComponentModel.Design.Serialization.TypeCodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem(false)]
	public class Page : TemplateControl, IHttpHandler
	{
		// Token: 0x06002077 RID: 8311 RVA: 0x00068180 File Offset: 0x00066380
		static Page()
		{
			Page.s_systemPostFields.Add("__EVENTTARGET");
			Page.s_systemPostFields.Add("__EVENTARGUMENT");
			Page.s_systemPostFields.Add("__VIEWSTATEFIELDCOUNT");
			Page.s_systemPostFields.Add("__VIEWSTATEGENERATOR");
			Page.s_systemPostFields.Add("__VIEWSTATE");
			Page.s_systemPostFields.Add("__VIEWSTATEENCRYPTED");
			Page.s_systemPostFields.Add("__PREVIOUSPAGE");
			Page.s_systemPostFields.Add("__CALLBACKID");
			Page.s_systemPostFields.Add("__CALLBACKPARAM");
			Page.s_systemPostFields.Add("__LASTFOCUS");
			Page.s_systemPostFields.Add(Page.UniqueFilePathSuffixID);
			Page.s_systemPostFields.Add(HttpResponse.RedirectQueryStringVariable);
			Page.s_systemPostFields.Add("__EVENTVALIDATION");
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Page" /> class.</summary>
		// Token: 0x06002078 RID: 8312 RVA: 0x0006830C File Offset: 0x0006650C
		public Page()
		{
			this._page = this;
			this._enableViewStateMac = true;
			this.ID = "__Page";
			this._supportsStyleSheets = -1;
			base.SetValidateRequestModeInternal(ValidateRequestMode.Enabled, false);
		}

		/// <summary>Gets the model state dictionary object that contains the state of the model and of model-binding validation.</summary>
		/// <returns>The model state dictionary object.</returns>
		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06002079 RID: 8313 RVA: 0x00068359 File Offset: 0x00066559
		public ModelStateDictionary ModelState
		{
			get
			{
				if (this._modelState == null)
				{
					this._modelState = new ModelStateDictionary();
				}
				return this._modelState;
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x0600207A RID: 8314 RVA: 0x00068374 File Offset: 0x00066574
		// (set) Token: 0x0600207B RID: 8315 RVA: 0x0006837C File Offset: 0x0006657C
		private IValueProvider ActiveValueProvider { get; set; }

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x0600207C RID: 8316 RVA: 0x00068385 File Offset: 0x00066585
		// (set) Token: 0x0600207D RID: 8317 RVA: 0x0006838D File Offset: 0x0006658D
		internal bool IsExecutingAsyncTasks
		{
			get
			{
				return this._executingAsyncTasks;
			}
			set
			{
				this._executingAsyncTasks = value;
			}
		}

		/// <summary>Gets the model binding execution context.</summary>
		/// <returns>The model binding execution context. If the model binding execution context is <see langword="null" />, a new one is created and returned.</returns>
		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x0600207E RID: 8318 RVA: 0x00068398 File Offset: 0x00066598
		public ModelBindingExecutionContext ModelBindingExecutionContext
		{
			get
			{
				if (this._modelBindingExecutionContext == null)
				{
					this._modelBindingExecutionContext = new ModelBindingExecutionContext(new HttpContextWrapper(this.Context), this.ModelState);
					this._modelBindingExecutionContext.PublishService<StateBag>(this.ViewState);
					this._modelBindingExecutionContext.PublishService<RouteData>(this.RouteData);
				}
				return this._modelBindingExecutionContext;
			}
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x000683F1 File Offset: 0x000665F1
		internal void SetActiveValueProvider(IValueProvider valueProvider)
		{
			this.ActiveValueProvider = valueProvider;
		}

		/// <summary>Updates the specified model instance using values from the data-bound control.</summary>
		/// <param name="model">The model.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <returns>
		///     <see langword="true" /> if model binding is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002080 RID: 8320 RVA: 0x000683FA File Offset: 0x000665FA
		public virtual bool TryUpdateModel<TModel>(TModel model) where TModel : class
		{
			if (this.ActiveValueProvider == null)
			{
				throw new InvalidOperationException(SR.GetString("Page_InvalidUpdateModelAttempt", new object[] { "TryUpdateModel" }));
			}
			return this.TryUpdateModel<TModel>(model, this.ActiveValueProvider);
		}

		/// <summary>Updates the model instance using values from the specified value provider.</summary>
		/// <param name="model">The model.</param>
		/// <param name="valueProvider">The value provider.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <returns>
		///     <see langword="true" /> if model binding is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002081 RID: 8321 RVA: 0x00068430 File Offset: 0x00066630
		public virtual bool TryUpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			if (model == null)
			{
				throw new ArgumentNullException("model");
			}
			if (valueProvider == null)
			{
				throw new ArgumentNullException("valueProvider");
			}
			IModelBinder defaultBinder = ModelBinders.Binders.DefaultBinder;
			ModelBindingContext modelBindingContext = new ModelBindingContext
			{
				ModelBinderProviders = ModelBinderProviders.Providers,
				ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(() => model, typeof(TModel)),
				ModelState = this.ModelState,
				ValueProvider = valueProvider
			};
			return defaultBinder.BindModel(this.ModelBindingExecutionContext, modelBindingContext) && this.ModelState.IsValid;
		}

		/// <summary>Updates the specified model instance using values from the data-bound control.</summary>
		/// <param name="model">The model.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		// Token: 0x06002082 RID: 8322 RVA: 0x000684E3 File Offset: 0x000666E3
		public virtual void UpdateModel<TModel>(TModel model) where TModel : class
		{
			if (this.ActiveValueProvider == null)
			{
				throw new InvalidOperationException(SR.GetString("Page_InvalidUpdateModelAttempt", new object[] { "UpdateModel" }));
			}
			this.UpdateModel<TModel>(model, this.ActiveValueProvider);
		}

		/// <summary>Updates the specified model instance using values from a specified value provider.</summary>
		/// <param name="model">The model.</param>
		/// <param name="valueProvider">The value provider.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		// Token: 0x06002083 RID: 8323 RVA: 0x00068518 File Offset: 0x00066718
		public virtual void UpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			if (!this.TryUpdateModel<TModel>(model, valueProvider))
			{
				throw new InvalidOperationException(SR.GetString("Page_UpdateModel_UpdateUnsuccessful", new object[] { typeof(TModel).FullName }));
			}
		}

		/// <summary>Gets or sets a value that indicates whether unobtrusive JavaScript is used for client-side validation.</summary>
		/// <returns>
		///     <see langword="true" /> if unobtrusive JavaScript is used; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06002084 RID: 8324 RVA: 0x0006854C File Offset: 0x0006674C
		// (set) Token: 0x06002085 RID: 8325 RVA: 0x00068576 File Offset: 0x00066776
		[DefaultValue(UnobtrusiveValidationMode.None)]
		[WebCategory("Behavior")]
		[WebSysDescription("Page_UnobtrusiveValidationMode")]
		public UnobtrusiveValidationMode UnobtrusiveValidationMode
		{
			get
			{
				UnobtrusiveValidationMode? unobtrusiveValidationMode = this._unobtrusiveValidationMode;
				if (unobtrusiveValidationMode == null)
				{
					return ValidationSettings.UnobtrusiveValidationMode;
				}
				return unobtrusiveValidationMode.GetValueOrDefault();
			}
			set
			{
				if (value < UnobtrusiveValidationMode.None || value > UnobtrusiveValidationMode.WebForms)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._unobtrusiveValidationMode = new UnobtrusiveValidationMode?(value);
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpApplicationState" /> object for the current Web request.</summary>
		/// <returns>The current data in the <see cref="T:System.Web.HttpApplicationState" /> class.</returns>
		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06002086 RID: 8326 RVA: 0x00068597 File Offset: 0x00066797
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpApplicationState Application
		{
			get
			{
				return this._application;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpContext" /> object associated with the page.</summary>
		/// <returns>An <see cref="T:System.Web.HttpContext" /> object that contains information associated with the current page.</returns>
		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06002087 RID: 8327 RVA: 0x0006859F File Offset: 0x0006679F
		protected internal override HttpContext Context
		{
			get
			{
				if (this._context == null)
				{
					this._context = HttpContext.Current;
				}
				return this._context;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06002088 RID: 8328 RVA: 0x000685BA File Offset: 0x000667BA
		private StringSet ControlStateLoadedControlIds
		{
			get
			{
				if (this._controlStateLoadedControlIds == null)
				{
					this._controlStateLoadedControlIds = new StringSet();
				}
				return this._controlStateLoadedControlIds;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06002089 RID: 8329 RVA: 0x000685D5 File Offset: 0x000667D5
		// (set) Token: 0x0600208A RID: 8330 RVA: 0x000685DD File Offset: 0x000667DD
		internal string ClientState
		{
			get
			{
				return this._clientState;
			}
			set
			{
				this._clientState = value;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x0600208B RID: 8331 RVA: 0x000685E6 File Offset: 0x000667E6
		internal string ClientOnSubmitEvent
		{
			get
			{
				if (this.ClientScript.HasSubmitStatements || (this.Form != null && this.Form.SubmitDisabledControls && this.EnabledControls.Count > 0))
				{
					return "javascript:return WebForm_OnSubmit();";
				}
				return string.Empty;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.ClientScriptManager" /> object used to manage, register, and add script to the page.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ClientScriptManager" /> object.</returns>
		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x0600208C RID: 8332 RVA: 0x00068623 File Offset: 0x00066823
		public ClientScriptManager ClientScript
		{
			get
			{
				if (this._clientScriptManager == null)
				{
					this._clientScriptManager = new ClientScriptManager(this);
				}
				return this._clientScriptManager;
			}
		}

		/// <summary>Gets or sets a value that allows you to override automatic detection of browser capabilities and to specify how a page is rendered for particular browser clients.</summary>
		/// <returns>A <see cref="T:System.String" /> that specifies the browser capabilities that you want to override.</returns>
		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x0600208D RID: 8333 RVA: 0x0006863F File Offset: 0x0006683F
		// (set) Token: 0x0600208E RID: 8334 RVA: 0x00068655 File Offset: 0x00066855
		[DefaultValue("")]
		[WebSysDescription("Page_ClientTarget")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ClientTarget
		{
			get
			{
				if (this._clientTarget != null)
				{
					return this._clientTarget;
				}
				return string.Empty;
			}
			set
			{
				this._clientTarget = value;
				if (this._request != null)
				{
					this._request.ClientTarget = value;
				}
			}
		}

		/// <summary>Gets the query string portion of the requested URL.</summary>
		/// <returns>The query string portion of the requested URL.</returns>
		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x0600208F RID: 8335 RVA: 0x00068674 File Offset: 0x00066874
		public string ClientQueryString
		{
			get
			{
				if (this._clientQueryString == null)
				{
					if (this.RequestInternal != null && this.Request.HasQueryString)
					{
						Hashtable hashtable = new Hashtable();
						foreach (object obj in ((IEnumerable)Page.s_systemPostFields))
						{
							string text = (string)obj;
							hashtable.Add(text, true);
						}
						HttpValueCollection httpValueCollection = (HttpValueCollection)(this.SkipFormActionValidation ? this.Request.Unvalidated.QueryString : this.Request.QueryString);
						this._clientQueryString = httpValueCollection.ToString(true, hashtable);
					}
					else
					{
						this._clientQueryString = string.Empty;
					}
				}
				return this._clientQueryString;
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06002090 RID: 8336 RVA: 0x00068750 File Offset: 0x00066950
		// (set) Token: 0x06002091 RID: 8337 RVA: 0x00068758 File Offset: 0x00066958
		internal bool ContainsEncryptedViewState
		{
			get
			{
				return this._containsEncryptedViewState;
			}
			set
			{
				this._containsEncryptedViewState = value;
			}
		}

		/// <summary>Gets or sets the error page to which the requesting browser is redirected in the event of an unhandled page exception.</summary>
		/// <returns>The error page to which the browser is redirected.</returns>
		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06002092 RID: 8338 RVA: 0x00068761 File Offset: 0x00066961
		// (set) Token: 0x06002093 RID: 8339 RVA: 0x00068769 File Offset: 0x00066969
		[DefaultValue("")]
		[WebSysDescription("Page_ErrorPage")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ErrorPage
		{
			get
			{
				return this._errorPage;
			}
			set
			{
				this._errorPage = value;
			}
		}

		/// <summary>Gets a value that indicates whether the page request is the result of a callback.</summary>
		/// <returns>
		///     <see langword="true" /> if the page request is the result of a callback; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06002094 RID: 8340 RVA: 0x00068772 File Offset: 0x00066972
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsCallback
		{
			get
			{
				return this._isCallback;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.Page" /> object can be reused.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases. </returns>
		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06002095 RID: 8341 RVA: 0x00007722 File Offset: 0x00005922
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a unique suffix to append to the file path for caching browsers.</summary>
		/// <returns>A unique suffix appended to the file path. The default is "__ufps=" plus a unique 6-digit number.</returns>
		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06002096 RID: 8342 RVA: 0x0006877C File Offset: 0x0006697C
		protected internal virtual string UniqueFilePathSuffix
		{
			get
			{
				if (this._uniqueFilePathSuffix != null)
				{
					return this._uniqueFilePathSuffix;
				}
				long num = DateTime.Now.Ticks % 999983L;
				this._uniqueFilePathSuffix = Page.UniqueFilePathSuffixID + "=" + num.ToString("D6", CultureInfo.InvariantCulture);
				this._uniqueFilePathSuffix = this._uniqueFilePathSuffix.PadLeft(6, '0');
				return this._uniqueFilePathSuffix;
			}
		}

		/// <summary>Gets or sets the control in the page that is used to perform postbacks.</summary>
		/// <returns>The control that is used to perform postbacks.</returns>
		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06002097 RID: 8343 RVA: 0x000687F2 File Offset: 0x000669F2
		// (set) Token: 0x06002098 RID: 8344 RVA: 0x000687FA File Offset: 0x000669FA
		public Control AutoPostBackControl
		{
			get
			{
				return this._autoPostBackControl;
			}
			set
			{
				this._autoPostBackControl = value;
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x00068804 File Offset: 0x00066A04
		internal bool ClientSupportsFocus
		{
			get
			{
				return this._request != null && (this._request.Browser.EcmaScriptVersion >= Page.FocusMinimumEcmaVersion || this._request.Browser.JScriptVersion >= Page.FocusMinimumJScriptVersion);
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x00068854 File Offset: 0x00066A54
		internal bool ClientSupportsJavaScript
		{
			get
			{
				if (!this._clientSupportsJavaScriptChecked)
				{
					this._clientSupportsJavaScript = this._request != null && this._request.Browser.EcmaScriptVersion >= Page.JavascriptMinimumVersion;
					this._clientSupportsJavaScriptChecked = true;
				}
				return this._clientSupportsJavaScript;
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x000688A1 File Offset: 0x00066AA1
		private ArrayList EnabledControls
		{
			get
			{
				if (this._enabledControls == null)
				{
					this._enabledControls = new ArrayList();
				}
				return this._enabledControls;
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x0600209C RID: 8348 RVA: 0x000688BC File Offset: 0x00066ABC
		internal string FocusedControlID
		{
			get
			{
				if (this._focusedControlID == null)
				{
					return string.Empty;
				}
				return this._focusedControlID;
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x000688D2 File Offset: 0x00066AD2
		internal Control FocusedControl
		{
			get
			{
				return this._focusedControl;
			}
		}

		/// <summary>Gets the document header for the page if the <see langword="head" /> element is defined with a <see langword="runat=server" /> in the page declaration.</summary>
		/// <returns>An <see cref="T:System.Web.UI.HtmlControls.HtmlHead" /> containing the page header.</returns>
		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x000688DA File Offset: 0x00066ADA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HtmlHead Header
		{
			get
			{
				return this._header;
			}
		}

		/// <summary>Gets the character used to separate control identifiers when building a unique ID for a control on a page.</summary>
		/// <returns>The character used to separate control identifiers. The default is set by the <see cref="T:System.Web.UI.Adapters.PageAdapter" /> instance that renders the page. The <see cref="P:System.Web.UI.Page.IdSeparator" /> is a server-side field and should not be modified.</returns>
		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x0600209F RID: 8351 RVA: 0x000688E2 File Offset: 0x00066AE2
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new virtual char IdSeparator
		{
			get
			{
				if (!this._haveIdSeparator)
				{
					if (base.AdapterInternal != null)
					{
						this._idSeparator = this.PageAdapter.IdSeparator;
					}
					else
					{
						this._idSeparator = base.IdSeparatorFromConfig;
					}
					this._haveIdSeparator = true;
				}
				return this._idSeparator;
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x00068920 File Offset: 0x00066B20
		internal string LastFocusedControl
		{
			[AspNetHostingPermission(SecurityAction.Assert, Level = AspNetHostingPermissionLevel.Low)]
			get
			{
				if (this.RequestInternal != null)
				{
					string text = this.Request["__LASTFOCUS"];
					if (text != null)
					{
						return text;
					}
				}
				return string.Empty;
			}
		}

		/// <summary>Gets or sets a value indicating whether to return the user to the same position in the client browser after postback. This property replaces the obsolete <see cref="P:System.Web.UI.Page.SmartNavigation" /> property.</summary>
		/// <returns>
		///     <see langword="true" /> if the client position should be maintained; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x060020A1 RID: 8353 RVA: 0x00068950 File Offset: 0x00066B50
		// (set) Token: 0x060020A2 RID: 8354 RVA: 0x00068981 File Offset: 0x00066B81
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool MaintainScrollPositionOnPostBack
		{
			get
			{
				return (this.RequestInternal == null || this.RequestInternal.Browser == null || this.RequestInternal.Browser.SupportsMaintainScrollPositionOnPostback) && this._maintainScrollPosition;
			}
			set
			{
				if (this._maintainScrollPosition != value)
				{
					this._maintainScrollPosition = value;
					if (this._maintainScrollPosition)
					{
						this.LoadScrollPosition();
					}
				}
			}
		}

		/// <summary>Gets the master page that determines the overall look of the page.</summary>
		/// <returns>The <see cref="T:System.Web.UI.MasterPage" /> associated with this page if it exists; otherwise, <see langword="null" />. </returns>
		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x060020A3 RID: 8355 RVA: 0x000689A1 File Offset: 0x00066BA1
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("MasterPage_MasterPage")]
		public MasterPage Master
		{
			get
			{
				if (this._master == null && !this._preInitWorkComplete)
				{
					this._master = MasterPage.CreateMaster(this, this.Context, this._masterPageFile, this._contentTemplateCollection);
				}
				return this._master;
			}
		}

		/// <summary>Gets or sets the virtual path of the master page.</summary>
		/// <returns>The virtual path of the master page.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.Page.MasterPageFile" /> property is set after the <see cref="E:System.Web.UI.Page.PreInit" /> event is complete.</exception>
		/// <exception cref="T:System.Web.HttpException">The file specified in the <see cref="P:System.Web.UI.Page.MasterPageFile" /> property does not exist.- or -The page does not have a <see cref="T:System.Web.UI.WebControls.Content" /> control as the top level control.</exception>
		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x000689D7 File Offset: 0x00066BD7
		// (set) Token: 0x060020A5 RID: 8357 RVA: 0x000689E4 File Offset: 0x00066BE4
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("MasterPage_MasterPageFile")]
		public virtual string MasterPageFile
		{
			get
			{
				return VirtualPath.GetVirtualPathString(this._masterPageFile);
			}
			set
			{
				if (this._preInitWorkComplete)
				{
					throw new InvalidOperationException(SR.GetString("PropertySetBeforePageEvent", new object[] { "MasterPageFile", "Page_PreInit" }));
				}
				if (value != VirtualPath.GetVirtualPathString(this._masterPageFile))
				{
					this._masterPageFile = VirtualPath.CreateAllowNull(value);
					if (this._master != null && this.Controls.Contains(this._master))
					{
						this.Controls.Remove(this._master);
					}
					this._master = null;
				}
			}
		}

		/// <summary>Gets or sets the maximum length for the page's state field.</summary>
		/// <returns>The maximum length, in bytes, for the page's state field. The default is -1.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Web.UI.Page.MaxPageStateFieldLength" /> property is not equal to -1 or a positive number.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.Page.MaxPageStateFieldLength" /> property was set after the page was initialized.</exception>
		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x00068A71 File Offset: 0x00066C71
		// (set) Token: 0x060020A7 RID: 8359 RVA: 0x00068A7C File Offset: 0x00066C7C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int MaxPageStateFieldLength
		{
			get
			{
				return this._maxPageStateFieldLength;
			}
			set
			{
				if (base.ControlState > ControlState.FrameworkInitialized)
				{
					throw new InvalidOperationException(SR.GetString("PropertySetAfterFrameworkInitialize", new object[] { "MaxPageStateFieldLength" }));
				}
				if (value == 0 || value < -1)
				{
					throw new ArgumentException(SR.GetString("Page_Illegal_MaxPageStateFieldLength"), "MaxPageStateFieldLength");
				}
				this._maxPageStateFieldLength = value;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x00068AD3 File Offset: 0x00066CD3
		// (set) Token: 0x060020A9 RID: 8361 RVA: 0x00068ADB File Offset: 0x00066CDB
		internal bool ContainsCrossPagePost
		{
			get
			{
				return this._containsCrossPagePost;
			}
			set
			{
				this._containsCrossPagePost = value;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060020AA RID: 8362 RVA: 0x00068AE4 File Offset: 0x00066CE4
		internal bool RenderFocusScript
		{
			get
			{
				return this._requireFocusScript;
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060020AB RID: 8363 RVA: 0x00068AEC File Offset: 0x00066CEC
		internal Stack PartialCachingControlStack
		{
			get
			{
				return this._partialCachingControlStack;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.PageStatePersister" /> object associated with the page.</summary>
		/// <returns>A <see cref="T:System.Web.UI.PageStatePersister" /> associated with the page.</returns>
		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x00068AF4 File Offset: 0x00066CF4
		protected virtual PageStatePersister PageStatePersister
		{
			get
			{
				if (this._persister == null)
				{
					PageAdapter pageAdapter = this.PageAdapter;
					if (pageAdapter != null)
					{
						this._persister = pageAdapter.GetStatePersister();
					}
					if (this._persister == null)
					{
						this._persister = new HiddenFieldPageStatePersister(this);
					}
				}
				return this._persister;
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x00068B3C File Offset: 0x00066D3C
		internal string RequestViewStateString
		{
			get
			{
				if (!this._cachedRequestViewState)
				{
					StringBuilder stringBuilder = new StringBuilder();
					try
					{
						NameValueCollection requestValueCollection = this.RequestValueCollection;
						if (requestValueCollection != null)
						{
							string text = this.RequestValueCollection["__VIEWSTATEFIELDCOUNT"];
							if (this.MaxPageStateFieldLength == -1 || text == null)
							{
								this._cachedRequestViewState = true;
								this._requestViewState = this.RequestValueCollection["__VIEWSTATE"];
								return this._requestViewState;
							}
							int num = Convert.ToInt32(text, CultureInfo.InvariantCulture);
							if (num < 0)
							{
								throw new HttpException(SR.GetString("ViewState_InvalidViewState"));
							}
							for (int i = 0; i < num; i++)
							{
								string text2 = "__VIEWSTATE";
								if (i > 0)
								{
									text2 += i.ToString(CultureInfo.InvariantCulture);
								}
								string text3 = this.RequestValueCollection[text2];
								if (text3 == null)
								{
									throw new HttpException(SR.GetString("ViewState_MissingViewStateField", new object[] { text2 }));
								}
								stringBuilder.Append(text3);
							}
						}
						this._cachedRequestViewState = true;
						this._requestViewState = stringBuilder.ToString();
					}
					catch (Exception ex)
					{
						ViewStateException.ThrowViewStateError(ex, stringBuilder.ToString());
					}
				}
				return this._requestViewState;
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060020AE RID: 8366 RVA: 0x00068C78 File Offset: 0x00066E78
		internal string ValidatorInvalidControl
		{
			get
			{
				if (this._validatorInvalidControl == null)
				{
					return string.Empty;
				}
				return this._validatorInvalidControl;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.TraceContext" /> object for the current Web request.</summary>
		/// <returns>Data from the <see cref="T:System.Web.TraceContext" /> object for the current Web request.</returns>
		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x00068C8E File Offset: 0x00066E8E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TraceContext Trace
		{
			get
			{
				return this.Context.Trace;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpRequest" /> object for the requested page.</summary>
		/// <returns>The current <see cref="T:System.Web.HttpRequest" /> associated with the page.</returns>
		/// <exception cref="T:System.Web.HttpException">Occurs when the <see cref="T:System.Web.HttpRequest" /> object is not available. </exception>
		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x00068C9B File Offset: 0x00066E9B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpRequest Request
		{
			get
			{
				if (this._request == null)
				{
					throw new HttpException(SR.GetString("Request_not_available"));
				}
				return this._request;
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x060020B1 RID: 8369 RVA: 0x00068CBB File Offset: 0x00066EBB
		internal HttpRequest RequestInternal
		{
			get
			{
				return this._request;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpResponse" /> object associated with the <see cref="T:System.Web.UI.Page" /> object. This object allows you to send HTTP response data to a client and contains information about that response.</summary>
		/// <returns>The current <see cref="T:System.Web.HttpResponse" /> associated with the page.</returns>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.HttpResponse" /> object is not available. </exception>
		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x00068CC3 File Offset: 0x00066EC3
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpResponse Response
		{
			get
			{
				if (this._response == null)
				{
					throw new HttpException(SR.GetString("Response_not_available"));
				}
				return this._response;
			}
		}

		/// <summary>Gets the <see cref="P:System.Web.Routing.RequestContext.RouteData" /> value of the current <see cref="T:System.Web.Routing.RequestContext" /> instance.</summary>
		/// <returns>The <see cref="P:System.Web.Routing.RequestContext.RouteData" /> value of the current <see cref="T:System.Web.Routing.RequestContext" /> instance.</returns>
		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x060020B3 RID: 8371 RVA: 0x00068CE3 File Offset: 0x00066EE3
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public RouteData RouteData
		{
			get
			{
				if (this.Context != null && this.Context.Request != null)
				{
					return this.Context.Request.RequestContext.RouteData;
				}
				return null;
			}
		}

		/// <summary>Gets the <see langword="Server" /> object, which is an instance of the <see cref="T:System.Web.HttpServerUtility" /> class.</summary>
		/// <returns>The current <see langword="Server" /> object associated with the page.</returns>
		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x00068D11 File Offset: 0x00066F11
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpServerUtility Server
		{
			get
			{
				return this.Context.Server;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Caching.Cache" /> object associated with the application in which the page resides.</summary>
		/// <returns>The <see cref="T:System.Web.Caching.Cache" /> associated with the page's application.</returns>
		/// <exception cref="T:System.Web.HttpException">An instance of <see cref="T:System.Web.Caching.Cache" /> is not created. </exception>
		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x060020B5 RID: 8373 RVA: 0x00068D1E File Offset: 0x00066F1E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Cache Cache
		{
			get
			{
				if (this._cache == null)
				{
					throw new HttpException(SR.GetString("Cache_not_available"));
				}
				return this._cache;
			}
		}

		/// <summary>Gets the current <see langword="Session" /> object provided by ASP.NET.</summary>
		/// <returns>The current session-state data.</returns>
		/// <exception cref="T:System.Web.HttpException">Occurs when the session information is set to <see langword="null" />. </exception>
		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x00068D40 File Offset: 0x00066F40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual HttpSessionState Session
		{
			get
			{
				if (!this._sessionRetrieved)
				{
					this._sessionRetrieved = true;
					try
					{
						this._session = this.Context.Session;
					}
					catch
					{
					}
				}
				if (this._session == null)
				{
					throw new HttpException(SR.GetString("Session_not_enabled"));
				}
				return this._session;
			}
		}

		/// <summary>Gets or sets the title for the page.</summary>
		/// <returns>The title of the page.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.Page.Title" /> property requires a header control on the page.</exception>
		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060020B7 RID: 8375 RVA: 0x00068DA0 File Offset: 0x00066FA0
		// (set) Token: 0x060020B8 RID: 8376 RVA: 0x00068DF4 File Offset: 0x00066FF4
		[Bindable(true)]
		[Localizable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Title
		{
			get
			{
				if (this.Page.Header == null && base.ControlState >= ControlState.ChildrenInitialized)
				{
					throw new InvalidOperationException(SR.GetString("Page_Title_Requires_Head"));
				}
				if (this._titleToBeSet != null)
				{
					return this._titleToBeSet;
				}
				return this.Page.Header.Title;
			}
			set
			{
				if (this.Page.Header != null)
				{
					this.Page.Header.Title = value;
					return;
				}
				if (base.ControlState >= ControlState.ChildrenInitialized)
				{
					throw new InvalidOperationException(SR.GetString("Page_Title_Requires_Head"));
				}
				this._titleToBeSet = value;
			}
		}

		/// <summary>Gets or sets the content of the "description" <see langword="meta" /> element.</summary>
		/// <returns>The content of the "description" <see langword="meta" /> element.</returns>
		/// <exception cref="T:System.InvalidOperationException">The page does not have a header control (a <see langword="head" /> element with the <see langword="runat" /> attribute set to "server"). </exception>
		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060020B9 RID: 8377 RVA: 0x00068E40 File Offset: 0x00067040
		// (set) Token: 0x060020BA RID: 8378 RVA: 0x00068E94 File Offset: 0x00067094
		[Bindable(true)]
		[Localizable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string MetaDescription
		{
			get
			{
				if (this.Page.Header == null && base.ControlState >= ControlState.ChildrenInitialized)
				{
					throw new InvalidOperationException(SR.GetString("Page_Description_Requires_Head"));
				}
				if (this._descriptionToBeSet != null)
				{
					return this._descriptionToBeSet;
				}
				return this.Page.Header.Description;
			}
			set
			{
				if (this.Page.Header != null)
				{
					this.Page.Header.Description = value;
					return;
				}
				if (base.ControlState >= ControlState.ChildrenInitialized)
				{
					throw new InvalidOperationException(SR.GetString("Page_Description_Requires_Head"));
				}
				this._descriptionToBeSet = value;
			}
		}

		/// <summary>Gets or sets the content of the "keywords" <see langword="meta" /> element.</summary>
		/// <returns>The content of the "keywords" <see langword="meta" /> element.</returns>
		/// <exception cref="T:System.InvalidOperationException">The page does not have a header control (a <see langword="head" /> element with the <see langword="runat" /> attribute set to "server"). </exception>
		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060020BB RID: 8379 RVA: 0x00068EE0 File Offset: 0x000670E0
		// (set) Token: 0x060020BC RID: 8380 RVA: 0x00068F34 File Offset: 0x00067134
		[Bindable(true)]
		[Localizable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string MetaKeywords
		{
			get
			{
				if (this.Page.Header == null && base.ControlState >= ControlState.ChildrenInitialized)
				{
					throw new InvalidOperationException(SR.GetString("Page_Keywords_Requires_Head"));
				}
				if (this._keywordsToBeSet != null)
				{
					return this._keywordsToBeSet;
				}
				return this.Page.Header.Keywords;
			}
			set
			{
				if (this.Page.Header != null)
				{
					this.Page.Header.Keywords = value;
					return;
				}
				if (base.ControlState >= ControlState.ChildrenInitialized)
				{
					throw new InvalidOperationException(SR.GetString("Page_Keywords_Requires_Head"));
				}
				this._keywordsToBeSet = value;
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x060020BD RID: 8381 RVA: 0x00068F80 File Offset: 0x00067180
		internal bool ContainsTheme
		{
			get
			{
				return this._theme != null;
			}
		}

		/// <summary>Gets or sets the name of the page theme.</summary>
		/// <returns>The name of the page theme.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set <see cref="P:System.Web.UI.Page.Theme" /> after the <see cref="E:System.Web.UI.Page.PreInit" /> event has occurred.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <see cref="P:System.Web.UI.Page.Theme" /> is set to an invalid theme name.</exception>
		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x00068F8B File Offset: 0x0006718B
		// (set) Token: 0x060020BF RID: 8383 RVA: 0x00068F94 File Offset: 0x00067194
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Theme
		{
			get
			{
				return this._themeName;
			}
			set
			{
				if (this._preInitWorkComplete)
				{
					throw new InvalidOperationException(SR.GetString("PropertySetBeforePageEvent", new object[] { "Theme", "Page_PreInit" }));
				}
				if (!string.IsNullOrEmpty(value) && !FileUtil.IsValidDirectoryName(value))
				{
					throw new ArgumentException(SR.GetString("Page_theme_invalid_name", new object[] { value }), "Theme");
				}
				this._themeName = value;
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x00069008 File Offset: 0x00067208
		internal bool SupportsStyleSheets
		{
			get
			{
				if (this._supportsStyleSheets != -1)
				{
					return this._supportsStyleSheets == 1;
				}
				if (this.Header != null && this.Header.StyleSheet != null && this.RequestInternal != null && this.Request.Browser != null && this.Request.Browser["preferredRenderingType"] != "xhtml-mp" && this.Request.Browser.SupportsCss && !this.Page.IsCallback && (this.ScriptManager == null || !this.ScriptManager.IsInAsyncPostBack))
				{
					this._supportsStyleSheets = 1;
					return true;
				}
				this._supportsStyleSheets = 0;
				return false;
			}
		}

		/// <summary>Gets or sets the name of the theme that is applied to the page early in the page life cycle.</summary>
		/// <returns>The name of the theme that is applied to the page early in the page life cycle.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set the <see cref="P:System.Web.UI.Page.StyleSheetTheme" /> property after the <see cref="M:System.Web.UI.Page.FrameworkInitialize" /> method was called.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <see cref="P:System.Web.UI.Page.StyleSheetTheme" /> is set to an invalid theme name. This exception is thrown when the <see cref="M:System.Web.UI.Page.FrameworkInitialize" /> method is called, not by the property setter.</exception>
		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x060020C1 RID: 8385 RVA: 0x000690BE File Offset: 0x000672BE
		// (set) Token: 0x060020C2 RID: 8386 RVA: 0x000690C6 File Offset: 0x000672C6
		[Browsable(false)]
		[Filterable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string StyleSheetTheme
		{
			get
			{
				return this._styleSheetName;
			}
			set
			{
				if (this._pageFlags[1])
				{
					throw new InvalidOperationException(SR.GetString("SetStyleSheetThemeCannotBeSet"));
				}
				this._styleSheetName = value;
			}
		}

		/// <summary>Gets information about the user making the page request.</summary>
		/// <returns>An <see cref="T:System.Security.Principal.IPrincipal" /> that represents the user making the page request.</returns>
		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x060020C3 RID: 8387 RVA: 0x000690ED File Offset: 0x000672ED
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IPrincipal User
		{
			get
			{
				return this.Context.User;
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x000690FA File Offset: 0x000672FA
		internal XhtmlConformanceMode XhtmlConformanceMode
		{
			get
			{
				if (!this._xhtmlConformanceModeSet)
				{
					if (base.DesignMode)
					{
						this._xhtmlConformanceMode = XhtmlConformanceMode.Transitional;
					}
					else
					{
						this._xhtmlConformanceMode = base.GetXhtmlConformanceSection().Mode;
					}
					this._xhtmlConformanceModeSet = true;
				}
				return this._xhtmlConformanceMode;
			}
		}

		/// <summary>Creates an <see cref="T:System.Web.UI.HtmlTextWriter" /> object to render the page's content.</summary>
		/// <param name="tw">The <see cref="T:System.IO.TextWriter" /> used to create the <see cref="T:System.Web.UI.HtmlTextWriter" />.</param>
		/// <returns>An <see cref="T:System.Web.UI.HtmlTextWriter" /> or <see cref="T:System.Web.UI.Html32TextWriter" />.</returns>
		// Token: 0x060020C5 RID: 8389 RVA: 0x00069134 File Offset: 0x00067334
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected internal virtual HtmlTextWriter CreateHtmlTextWriter(TextWriter tw)
		{
			if (this.Context != null && this.Context.Request != null && this.Context.Request.Browser != null)
			{
				return this.Context.Request.Browser.CreateHtmlTextWriter(tw);
			}
			HtmlTextWriter htmlTextWriter = Page.CreateHtmlTextWriterInternal(tw, this._request);
			if (htmlTextWriter == null)
			{
				htmlTextWriter = new HtmlTextWriter(tw);
			}
			return htmlTextWriter;
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x00069197 File Offset: 0x00067397
		internal static HtmlTextWriter CreateHtmlTextWriterInternal(TextWriter tw, HttpRequest request)
		{
			if (request != null && request.Browser != null)
			{
				return request.Browser.CreateHtmlTextWriterInternal(tw);
			}
			return new Html32TextWriter(tw);
		}

		/// <summary>Creates a specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object to render the page's content.</summary>
		/// <param name="tw">The <see cref="T:System.IO.TextWriter" /> used to create the <see cref="T:System.Web.UI.HtmlTextWriter" />. </param>
		/// <param name="writerType">The type of text writer to create.</param>
		/// <returns>An <see cref="T:System.Web.UI.HtmlTextWriter" /> that renders the content of the page.</returns>
		/// <exception cref="T:System.Web.HttpException">The <paramref name="writerType" /> parameter is set to an invalid type.</exception>
		// Token: 0x060020C7 RID: 8391 RVA: 0x000691B8 File Offset: 0x000673B8
		public static HtmlTextWriter CreateHtmlTextWriterFromType(TextWriter tw, Type writerType)
		{
			if (writerType == typeof(HtmlTextWriter))
			{
				return new HtmlTextWriter(tw);
			}
			if (writerType == typeof(Html32TextWriter))
			{
				return new Html32TextWriter(tw);
			}
			HtmlTextWriter htmlTextWriter;
			try
			{
				Util.CheckAssignableType(typeof(HtmlTextWriter), writerType);
				htmlTextWriter = (HtmlTextWriter)HttpRuntime.CreateNonPublicInstance(writerType, new object[] { tw });
			}
			catch
			{
				throw new HttpException(SR.GetString("Invalid_HtmlTextWriter", new object[] { writerType.FullName }));
			}
			return htmlTextWriter;
		}

		/// <summary>Searches the page naming container for a server control with the specified identifier.</summary>
		/// <param name="id">The identifier for the control to be found. </param>
		/// <returns>The specified control, or <see langword="null" /> if the specified control does not exist.</returns>
		// Token: 0x060020C8 RID: 8392 RVA: 0x00069254 File Offset: 0x00067454
		public override Control FindControl(string id)
		{
			if (StringUtil.EqualsIgnoreCase(id, "__Page"))
			{
				return this;
			}
			return base.FindControl(id, 0);
		}

		/// <summary>Retrieves a hash code that is generated by <see cref="T:System.Web.UI.Page" /> objects that are generated at run time. This hash code is unique to the <see cref="T:System.Web.UI.Page" /> object's control hierarchy.</summary>
		/// <returns>The hash code generated at run time. The default is 0.</returns>
		// Token: 0x060020C9 RID: 8393 RVA: 0x00007722 File Offset: 0x00005922
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual int GetTypeHashCode()
		{
			return 0;
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x0006926D File Offset: 0x0006746D
		internal override string GetUniqueIDPrefix()
		{
			if (this.Parent == null)
			{
				return string.Empty;
			}
			return base.GetUniqueIDPrefix();
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x00069284 File Offset: 0x00067484
		internal uint GetClientStateIdentifier()
		{
			int nonRandomizedHashCode = StringUtil.GetNonRandomizedHashCode(this.TemplateSourceDirectory, true);
			return (uint)(nonRandomizedHashCode + StringUtil.GetNonRandomizedHashCode(base.GetType().Name, true));
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x000692B4 File Offset: 0x000674B4
		private bool HandleError(Exception e)
		{
			try
			{
				this.Context.TempError = e;
				this.OnError(EventArgs.Empty);
				if (this.Context.TempError == null)
				{
					return true;
				}
			}
			finally
			{
				this.Context.TempError = null;
			}
			if (!string.IsNullOrEmpty(this._errorPage) && this.Context.IsCustomErrorEnabled)
			{
				this._response.RedirectToErrorPage(this._errorPage, CustomErrorsSection.GetSettings(this.Context).RedirectMode);
				return true;
			}
			PerfCounters.IncrementCounter(AppPerfCounter.ERRORS_UNHANDLED);
			string text = null;
			if (this.Context.TraceIsEnabled)
			{
				this.Trace.Warn(SR.GetString("Unhandled_Err_Error"), null, e);
				if (this.Trace.PageOutput)
				{
					StringWriter stringWriter = new StringWriter();
					HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
					this.BuildPageProfileTree(false);
					this.Trace.EndRequest();
					this.Trace.StopTracing();
					this.Trace.StatusCode = 500;
					this.Trace.Render(htmlTextWriter);
					text = stringWriter.ToString();
				}
			}
			if (HttpException.GetErrorFormatter(e) != null)
			{
				return false;
			}
			if (e is SecurityException)
			{
				return false;
			}
			throw new HttpUnhandledException(null, text, e);
		}

		/// <summary>Gets a value indicating whether the page is involved in a cross-page postback.</summary>
		/// <returns>
		///     <see langword="true" /> if the page is participating in a cross-page request; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x060020CD RID: 8397 RVA: 0x000693F0 File Offset: 0x000675F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsCrossPagePostBack
		{
			get
			{
				return this._isCrossPagePostBack;
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x000693F8 File Offset: 0x000675F8
		internal bool IsExportingWebPart
		{
			get
			{
				return this._pageFlags[2];
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x060020CF RID: 8399 RVA: 0x00069406 File Offset: 0x00067606
		internal bool IsExportingWebPartShared
		{
			get
			{
				return this._pageFlags[4];
			}
		}

		/// <summary>Gets a value that indicates whether the page is being rendered for the first time or is being loaded in response to a postback.</summary>
		/// <returns>
		///     <see langword="true" /> if the page is being loaded in response to a client postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x00069414 File Offset: 0x00067614
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsPostBack
		{
			get
			{
				return this._requestValueCollection != null && (this._isCrossPagePostBack || (!this._pageFlags[8] && !this.ViewStateMacValidationErrorWasSuppressed && (this.Context.ServerExecuteDepth <= 0 || (this.Context.Handler != null && !(base.GetType() != this.Context.Handler.GetType()))) && !this._fPageLayoutChanged));
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x00069492 File Offset: 0x00067692
		internal NameValueCollection RequestValueCollection
		{
			get
			{
				return this._requestValueCollection;
			}
		}

		/// <summary>Gets or sets a value indicating whether the page validates postback and callback events.</summary>
		/// <returns>
		///     <see langword="true" /> if the page validates postback and callback events; otherwise, <see langword="false" />.The default is <see langword="true" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.Page.EnableEventValidation" /> property was set after the page was initialized.</exception>
		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x0006949A File Offset: 0x0006769A
		// (set) Token: 0x060020D3 RID: 8403 RVA: 0x000694A2 File Offset: 0x000676A2
		[Browsable(false)]
		[DefaultValue(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual bool EnableEventValidation
		{
			get
			{
				return this._enableEventValidation;
			}
			set
			{
				if (base.ControlState > ControlState.FrameworkInitialized)
				{
					throw new InvalidOperationException(SR.GetString("PropertySetAfterFrameworkInitialize", new object[] { "EnableEventValidation" }));
				}
				this._enableEventValidation = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the page maintains its view state, and the view state of any server controls it contains, when the current page request ends.</summary>
		/// <returns>
		///     <see langword="true" /> if the page maintains its view state; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x000694D2 File Offset: 0x000676D2
		// (set) Token: 0x060020D5 RID: 8405 RVA: 0x000694DA File Offset: 0x000676DA
		[Browsable(false)]
		public override bool EnableViewState
		{
			get
			{
				return base.EnableViewState;
			}
			set
			{
				base.EnableViewState = value;
			}
		}

		/// <summary>Gets or sets the encryption mode of the view state.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.ViewStateEncryptionMode" /> values. The default value is <see cref="F:System.Web.UI.ViewStateEncryptionMode.Auto" />. </returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value set is not a member of the <see cref="T:System.Web.UI.ViewStateEncryptionMode" /> enumeration.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.Page.ViewStateEncryptionMode" /> property can be set only in or before the page <see langword="PreRender" />phase in the page life cycle.</exception>
		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x000694E3 File Offset: 0x000676E3
		// (set) Token: 0x060020D7 RID: 8407 RVA: 0x000694EC File Offset: 0x000676EC
		[Browsable(false)]
		[DefaultValue(ViewStateEncryptionMode.Auto)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ViewStateEncryptionMode ViewStateEncryptionMode
		{
			get
			{
				return this._encryptionMode;
			}
			set
			{
				if (base.ControlState > ControlState.FrameworkInitialized)
				{
					throw new InvalidOperationException(SR.GetString("PropertySetAfterFrameworkInitialize", new object[] { "ViewStateEncryptionMode" }));
				}
				if (value < ViewStateEncryptionMode.Auto || value > ViewStateEncryptionMode.Never)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._encryptionMode = value;
			}
		}

		/// <summary>Assigns an identifier to an individual user in the view-state variable associated with the current page.</summary>
		/// <returns>The identifier for the individual user.</returns>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.UI.Page.ViewStateUserKey" /> property was accessed too late during page processing. </exception>
		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x060020D8 RID: 8408 RVA: 0x0006953A File Offset: 0x0006773A
		// (set) Token: 0x060020D9 RID: 8409 RVA: 0x00069542 File Offset: 0x00067742
		[Browsable(false)]
		public string ViewStateUserKey
		{
			get
			{
				return this._viewStateUserKey;
			}
			set
			{
				if (base.ControlState >= ControlState.Initialized)
				{
					throw new HttpException(SR.GetString("Too_late_for_ViewStateUserKey"));
				}
				this._viewStateUserKey = value;
			}
		}

		/// <summary>Gets or sets an identifier for a particular instance of the <see cref="T:System.Web.UI.Page" /> class.</summary>
		/// <returns>The identifier for the instance of the <see cref="T:System.Web.UI.Page" /> class. The default value is '_Page'.</returns>
		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x060020DA RID: 8410 RVA: 0x00069564 File Offset: 0x00067764
		// (set) Token: 0x060020DB RID: 8411 RVA: 0x0006956C File Offset: 0x0006776C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ID
		{
			get
			{
				return base.ID;
			}
			set
			{
				base.ID = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the page checks client input from the browser for potentially dangerous values.</summary>
		/// <returns>A value that indicates whether the page checks client input. The default is <see cref="F:System.Web.UI.ValidateRequestMode.Enabled" />.</returns>
		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x00069575 File Offset: 0x00067775
		// (set) Token: 0x060020DD RID: 8413 RVA: 0x0006957D File Offset: 0x0006777D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(ValidateRequestMode.Enabled)]
		public override ValidateRequestMode ValidateRequestMode
		{
			get
			{
				return base.ValidateRequestMode;
			}
			set
			{
				base.ValidateRequestMode = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the query string value is validated.</summary>
		/// <returns>
		///     <see langword="true" /> if query string validation should be skipped (the query string should not be validated); otherwise, <see langword="false" /> if query string validation should take place as normal. The default is <see langword="false" />.</returns>
		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x060020DE RID: 8414 RVA: 0x00069586 File Offset: 0x00067786
		// (set) Token: 0x060020DF RID: 8415 RVA: 0x00069595 File Offset: 0x00067795
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(false)]
		public bool SkipFormActionValidation
		{
			get
			{
				return this._pageFlags[64];
			}
			set
			{
				if (value != this.SkipFormActionValidation)
				{
					this._clientQueryString = null;
				}
				this._pageFlags[64] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.Page" /> object is rendered.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.Page" /> is to be rendered; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x000695B5 File Offset: 0x000677B5
		// (set) Token: 0x060020E1 RID: 8417 RVA: 0x000695BD File Offset: 0x000677BD
		[Browsable(false)]
		public override bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x000695C8 File Offset: 0x000677C8
		internal static string DecryptString(string s, Purpose purpose)
		{
			if (s == null)
			{
				return null;
			}
			byte[] array = HttpServerUtility.UrlTokenDecode(s);
			byte[] array2 = null;
			if (array != null)
			{
				if (AspNetCryptoServiceProvider.Instance.IsDefaultProvider)
				{
					ICryptoService cryptoService = AspNetCryptoServiceProvider.Instance.GetCryptoService(purpose, CryptoServiceOptions.CacheableOutput);
					array2 = cryptoService.Unprotect(array);
				}
				else
				{
					array2 = MachineKeySection.EncryptOrDecryptData(false, array, null, 0, array.Length, false, false, IVType.Hash);
				}
			}
			if (array2 == null)
			{
				throw new HttpException(SR.GetString("ViewState_InvalidViewState"));
			}
			return Encoding.UTF8.GetString(array2);
		}

		/// <summary>Performs any initialization of the instance of the <see cref="T:System.Web.UI.Page" /> class that is required by RAD designers. This method is used only at design time.</summary>
		// Token: 0x060020E3 RID: 8419 RVA: 0x00069637 File Offset: 0x00067837
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void DesignerInitialize()
		{
			this.InitRecursive(null);
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x00069640 File Offset: 0x00067840
		internal NameValueCollection GetCollectionBasedOnMethod(bool dontReturnNull)
		{
			if (this._request.HttpVerb == HttpVerb.POST)
			{
				if (!dontReturnNull && !this._request.HasForm)
				{
					return null;
				}
				return this._request.Form;
			}
			else
			{
				if (!dontReturnNull && !this._request.HasQueryString)
				{
					return null;
				}
				return this._request.QueryString;
			}
		}

		// Token: 0x060020E5 RID: 8421 RVA: 0x00069698 File Offset: 0x00067898
		private bool DetermineIsExportingWebPart()
		{
			byte[] queryStringBytes = this.Request.QueryStringBytes;
			if (queryStringBytes == null || queryStringBytes.Length < 28)
			{
				return false;
			}
			if (queryStringBytes[0] != 95 || queryStringBytes[1] != 95 || queryStringBytes[2] != 87 || queryStringBytes[3] != 69 || queryStringBytes[4] != 66 || queryStringBytes[5] != 80 || queryStringBytes[6] != 65 || queryStringBytes[7] != 82 || queryStringBytes[8] != 84 || queryStringBytes[9] != 69 || queryStringBytes[10] != 88 || queryStringBytes[11] != 80 || queryStringBytes[12] != 79 || queryStringBytes[13] != 82 || queryStringBytes[14] != 84 || queryStringBytes[15] != 61 || queryStringBytes[16] != 116 || queryStringBytes[17] != 114 || queryStringBytes[18] != 117 || queryStringBytes[19] != 101 || queryStringBytes[20] != 38)
			{
				return false;
			}
			this._pageFlags.Set(2);
			return true;
		}

		/// <summary>Returns a <see cref="T:System.Collections.Specialized.NameValueCollection" /> of data posted back to the page using either a POST or a GET command. </summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.NameValueCollection" /> object that contains the form data. If the postback used the POST command, the form information is returned from the <see cref="P:System.Web.UI.Page.Context" /> object. If the postback used the GET command, the query string information is returned. If the page is being requested for the first time, <see langword="null" /> is returned.</returns>
		// Token: 0x060020E6 RID: 8422 RVA: 0x00069778 File Offset: 0x00067978
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected internal virtual NameValueCollection DeterminePostBackMode()
		{
			if (this.Context.Request == null)
			{
				return null;
			}
			if (this.Context.PreventPostback)
			{
				return null;
			}
			NameValueCollection nameValueCollection = this.GetCollectionBasedOnMethod(false);
			if (nameValueCollection == null)
			{
				return null;
			}
			bool flag = false;
			string[] values = nameValueCollection.GetValues(null);
			if (values != null)
			{
				int num = values.Length;
				for (int i = 0; i < num; i++)
				{
					if (values[i].StartsWith("__VIEWSTATE", StringComparison.Ordinal) || values[i] == "__EVENTTARGET")
					{
						flag = true;
						break;
					}
				}
			}
			if (nameValueCollection["__VIEWSTATE"] == null && nameValueCollection["__VIEWSTATEFIELDCOUNT"] == null && nameValueCollection["__EVENTTARGET"] == null && !flag)
			{
				nameValueCollection = null;
			}
			else if (this.Request.QueryStringText.IndexOf(HttpResponse.RedirectQueryStringAssignment, StringComparison.Ordinal) != -1)
			{
				nameValueCollection = null;
			}
			return nameValueCollection;
		}

		/// <summary>Returns a name-value collection of data that was posted to the page using either a POST or a GET command, without performing ASP.NET request validation on the request.</summary>
		/// <returns>An object that contains the unvalidated form data.</returns>
		// Token: 0x060020E7 RID: 8423 RVA: 0x00069840 File Offset: 0x00067A40
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected internal virtual NameValueCollection DeterminePostBackModeUnvalidated()
		{
			if (this._request.HttpVerb != HttpVerb.POST)
			{
				return this._request.Unvalidated.QueryString;
			}
			return this._request.Unvalidated.Form;
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x00069874 File Offset: 0x00067A74
		internal static string EncryptString(string s, Purpose purpose)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			byte[] array;
			if (AspNetCryptoServiceProvider.Instance.IsDefaultProvider)
			{
				ICryptoService cryptoService = AspNetCryptoServiceProvider.Instance.GetCryptoService(purpose, CryptoServiceOptions.CacheableOutput);
				array = cryptoService.Protect(bytes);
			}
			else
			{
				array = MachineKeySection.EncryptOrDecryptData(true, bytes, null, 0, bytes.Length, false, false, IVType.Hash);
			}
			return HttpServerUtility.UrlTokenEncode(array);
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x000698C8 File Offset: 0x00067AC8
		private void LoadAllState()
		{
			object obj = this.LoadPageStateFromPersistenceMedium();
			IDictionary dictionary = null;
			Pair pair = null;
			Pair pair2 = obj as Pair;
			if (obj != null)
			{
				dictionary = pair2.First as IDictionary;
				pair = pair2.Second as Pair;
			}
			if (dictionary != null)
			{
				this._controlsRequiringPostBack = (ArrayList)dictionary["__ControlsRequirePostBackKey__"];
				if (this._registeredControlsRequiringControlState != null)
				{
					foreach (object obj2 in ((IEnumerable)this._registeredControlsRequiringControlState))
					{
						Control control = (Control)obj2;
						control.LoadControlStateInternal(dictionary[control.UniqueID]);
					}
				}
			}
			if (pair != null)
			{
				string text = (string)pair.First;
				int num = int.Parse(text, NumberFormatInfo.InvariantInfo);
				this._fPageLayoutChanged = num != this.GetTypeHashCode();
				if (!this._fPageLayoutChanged)
				{
					base.LoadViewStateRecursive(pair.Second);
				}
			}
		}

		/// <summary>Loads any saved view-state information to the <see cref="T:System.Web.UI.Page" /> object. </summary>
		/// <returns>The saved view state.</returns>
		// Token: 0x060020EA RID: 8426 RVA: 0x000699CC File Offset: 0x00067BCC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected internal virtual object LoadPageStateFromPersistenceMedium()
		{
			PageStatePersister pageStatePersister = this.PageStatePersister;
			try
			{
				pageStatePersister.Load();
			}
			catch (HttpException ex)
			{
				if (this._pageFlags[8])
				{
					return null;
				}
				if (this.ShouldSuppressMacValidationException(ex))
				{
					if (this.Context != null && this.Context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Ignoring page state", ex);
					}
					this.ViewStateMacValidationErrorWasSuppressed = true;
					return null;
				}
				ex.WebEventCode = 3002;
				throw;
			}
			return new Pair(pageStatePersister.ControlState, pageStatePersister.ViewState);
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x060020EB RID: 8427 RVA: 0x00069A6C File Offset: 0x00067C6C
		// (set) Token: 0x060020EC RID: 8428 RVA: 0x00069A7E File Offset: 0x00067C7E
		private bool ViewStateMacValidationErrorWasSuppressed
		{
			get
			{
				return this._pageFlags[128];
			}
			set
			{
				this._pageFlags[128] = value;
			}
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x00069A94 File Offset: 0x00067C94
		internal bool ShouldSuppressMacValidationException(Exception e)
		{
			if (!EnableViewStateMacRegistryHelper.SuppressMacValidationErrorsFromCrossPagePostbacks)
			{
				return false;
			}
			if (ViewStateException.IsMacValidationException(e))
			{
				if (EnableViewStateMacRegistryHelper.SuppressMacValidationErrorsAlways)
				{
					return true;
				}
				if (!string.IsNullOrEmpty(this.ViewStateUserKey))
				{
					return false;
				}
				if (this._requestValueCollection == null)
				{
					return true;
				}
				if (!this.VerifyClientStateIdentifier(this._requestValueCollection["__VIEWSTATEGENERATOR"]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x00069AF0 File Offset: 0x00067CF0
		private bool VerifyClientStateIdentifier(string identifier)
		{
			uint num;
			return identifier != null && uint.TryParse(identifier, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out num) && num == this.GetClientStateIdentifier();
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x00069B20 File Offset: 0x00067D20
		internal void LoadScrollPosition()
		{
			if (this._previousPagePath != null)
			{
				return;
			}
			if (this._requestValueCollection != null)
			{
				string text = this._requestValueCollection["__SCROLLPOSITIONX"];
				if (text != null)
				{
					double num;
					this._scrollPositionX = (HttpUtility.TryParseCoordinates(text, out num) ? ((int)num) : 0);
				}
				string text2 = this._requestValueCollection["__SCROLLPOSITIONY"];
				if (text2 != null)
				{
					double num;
					this._scrollPositionY = (HttpUtility.TryParseCoordinates(text2, out num) ? ((int)num) : 0);
				}
			}
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x00069B96 File Offset: 0x00067D96
		internal IStateFormatter2 CreateStateFormatter()
		{
			return new ObjectStateFormatter(this, true);
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x00069BA0 File Offset: 0x00067DA0
		internal ICollection DecomposeViewStateIntoChunks()
		{
			string clientState = this.ClientState;
			if (clientState == null)
			{
				return null;
			}
			if (this.MaxPageStateFieldLength <= 0)
			{
				return new ArrayList(1) { clientState };
			}
			int num = this.ClientState.Length / this.MaxPageStateFieldLength;
			ArrayList arrayList = new ArrayList(num + 1);
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				arrayList.Add(clientState.Substring(num2, this.MaxPageStateFieldLength));
				num2 += this.MaxPageStateFieldLength;
			}
			if (num2 < clientState.Length)
			{
				arrayList.Add(clientState.Substring(num2));
			}
			if (arrayList.Count == 0)
			{
				arrayList.Add(string.Empty);
			}
			return arrayList;
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x00069C50 File Offset: 0x00067E50
		internal void RenderViewStateFields(HtmlTextWriter writer)
		{
			if (this._hiddenFieldsToRender == null)
			{
				this._hiddenFieldsToRender = new Dictionary<string, string>();
			}
			if (this.ClientState != null)
			{
				ICollection collection = this.DecomposeViewStateIntoChunks();
				writer.WriteLine();
				if (collection.Count > 1)
				{
					string text = collection.Count.ToString(CultureInfo.InvariantCulture);
					writer.Write("<input type=\"hidden\" name=\"");
					writer.Write("__VIEWSTATEFIELDCOUNT");
					writer.Write("\" id=\"");
					writer.Write("__VIEWSTATEFIELDCOUNT");
					writer.Write("\" value=\"");
					writer.Write(text);
					writer.WriteLine("\" />");
					this._hiddenFieldsToRender["__VIEWSTATEFIELDCOUNT"] = text;
				}
				int num = 0;
				foreach (object obj in collection)
				{
					string text2 = (string)obj;
					writer.Write("<input type=\"hidden\" name=\"");
					string text3 = "__VIEWSTATE";
					writer.Write("__VIEWSTATE");
					if (num > 0)
					{
						string text4 = num.ToString(CultureInfo.InvariantCulture);
						text3 += text4;
						writer.Write(text4);
					}
					writer.Write("\" id=\"");
					writer.Write(text3);
					writer.Write("\" value=\"");
					writer.Write(text2);
					writer.WriteLine("\" />");
					num++;
					this._hiddenFieldsToRender[text3] = text2;
				}
				if (EnableViewStateMacRegistryHelper.WriteViewStateGeneratorField)
				{
					this.ClientScript.RegisterHiddenField("__VIEWSTATEGENERATOR", this.GetClientStateIdentifier().ToString("X8", CultureInfo.InvariantCulture));
					return;
				}
			}
			else
			{
				writer.Write("\r\n<input type=\"hidden\" name=\"");
				writer.Write("__VIEWSTATE");
				writer.Write("\" id=\"");
				writer.Write("__VIEWSTATE");
				writer.WriteLine("\" value=\"\" />");
				this._hiddenFieldsToRender["__VIEWSTATE"] = string.Empty;
			}
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x00069E58 File Offset: 0x00068058
		internal void BeginFormRender(HtmlTextWriter writer, string formUniqueID)
		{
			bool flag = this.RenderDivAroundHiddenInputs(writer);
			if (flag)
			{
				writer.WriteLine();
				if (this.RenderingCompatibility >= VersionUtil.Framework40)
				{
					writer.Write("<div class=\"aspNetHidden\">");
				}
				else
				{
					writer.Write("<div>");
				}
			}
			this.ClientScript.RenderHiddenFields(writer);
			this.RenderViewStateFields(writer);
			if (flag)
			{
				writer.WriteLine("</div>");
			}
			if (this.ClientSupportsJavaScript)
			{
				if (this.MaintainScrollPositionOnPostBack && !this._requireScrollScript)
				{
					this.ClientScript.RegisterHiddenField("__SCROLLPOSITIONX", this._scrollPositionX.ToString(CultureInfo.InvariantCulture));
					this.ClientScript.RegisterHiddenField("__SCROLLPOSITIONY", this._scrollPositionY.ToString(CultureInfo.InvariantCulture));
					this.ClientScript.RegisterStartupScript(typeof(Page), "PageScrollPositionScript", "\r\ntheForm.oldSubmit = theForm.submit;\r\ntheForm.submit = WebForm_SaveScrollPositionSubmit;\r\n\r\ntheForm.oldOnSubmit = theForm.onsubmit;\r\ntheForm.onsubmit = WebForm_SaveScrollPositionOnSubmit;\r\n" + (this.IsPostBack ? "\r\ntheForm.oldOnLoad = window.onload;\r\nwindow.onload = WebForm_RestoreScrollPosition;\r\n" : string.Empty), true);
					this.RegisterWebFormsScript();
					this._requireScrollScript = true;
				}
				if (this.ClientSupportsFocus && this.Form != null && (this.RenderFocusScript || this.Form.DefaultFocus.Length > 0 || this.Form.DefaultButton.Length > 0))
				{
					string text = string.Empty;
					if (this.FocusedControlID.Length > 0)
					{
						text = this.FocusedControlID;
					}
					else if (this.FocusedControl != null)
					{
						if (this.FocusedControl.Visible)
						{
							text = this.FocusedControl.ClientID;
						}
					}
					else if (this.ValidatorInvalidControl.Length > 0)
					{
						text = this.ValidatorInvalidControl;
					}
					else if (this.LastFocusedControl.Length > 0)
					{
						text = this.LastFocusedControl;
					}
					else if (this.Form.DefaultFocus.Length > 0)
					{
						text = this.Form.DefaultFocus;
					}
					else if (this.Form.DefaultButton.Length > 0)
					{
						text = this.Form.DefaultButton;
					}
					int num;
					if (text.Length > 0 && !CrossSiteScriptingValidation.IsDangerousString(text, out num) && CrossSiteScriptingValidation.IsValidJavascriptId(text))
					{
						this.ClientScript.RegisterClientScriptResource(typeof(HtmlForm), "Focus.js");
						if (!this.ClientScript.IsClientScriptBlockRegistered(typeof(HtmlForm), "Focus"))
						{
							this.RegisterWebFormsScript();
							this.ClientScript.RegisterStartupScript(typeof(HtmlForm), "Focus", "WebForm_AutoFocus('" + Util.QuoteJScriptString(text) + "');", true);
						}
						IScriptManager scriptManager = this.ScriptManager;
						if (scriptManager != null)
						{
							scriptManager.SetFocusInternal(text);
						}
					}
				}
				if (this.RenderDisabledControlsScript)
				{
					this.ClientScript.RegisterOnSubmitStatement(typeof(Page), "PageReEnableControlsScript", "WebForm_ReEnableControls();");
					this.RegisterWebFormsScript();
				}
				if (this._fRequirePostBackScript)
				{
					this.RenderPostBackScript(writer, formUniqueID);
				}
				if (this._fRequireWebFormsScript)
				{
					this.RenderWebFormsScript(writer);
				}
			}
			this.ClientScript.RenderClientScriptBlocks(writer);
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x0006A158 File Offset: 0x00068358
		internal void EndFormRenderArrayAndExpandoAttribute(HtmlTextWriter writer, string formUniqueID)
		{
			if (this.ClientSupportsJavaScript)
			{
				if (this.RenderDisabledControlsScript)
				{
					foreach (object obj in this.EnabledControls)
					{
						Control control = (Control)obj;
						this.ClientScript.RegisterArrayDeclaration("__enabledControlArray", "'" + control.ClientID + "'");
					}
				}
				this.ClientScript.RenderArrayDeclares(writer);
				this.ClientScript.RenderExpandoAttribute(writer);
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x060020F5 RID: 8437 RVA: 0x0006A1F8 File Offset: 0x000683F8
		private bool RenderDisabledControlsScript
		{
			get
			{
				return this.Form.SubmitDisabledControls && this.EnabledControls.Count > 0 && this._request.Browser.W3CDomVersion.Major > 0;
			}
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x0006A230 File Offset: 0x00068430
		internal void EndFormRenderHiddenFields(HtmlTextWriter writer, string formUniqueID)
		{
			if (this.RequiresViewStateEncryptionInternal)
			{
				this.ClientScript.RegisterHiddenField("__VIEWSTATEENCRYPTED", string.Empty);
			}
			if (this._containsCrossPagePost)
			{
				string text = Page.EncryptString(this.Request.CurrentExecutionFilePath, Purpose.WebForms_Page_PreviousPageID);
				this.ClientScript.RegisterHiddenField("__PREVIOUSPAGE", text);
			}
			if (this.EnableEventValidation)
			{
				this.ClientScript.SaveEventValidationField();
			}
			if (this.ClientScript.HasRegisteredHiddenFields)
			{
				bool flag = this.RenderDivAroundHiddenInputs(writer);
				if (flag)
				{
					writer.WriteLine();
					if (this.RenderingCompatibility >= VersionUtil.Framework40)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "aspNetHidden");
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
				}
				this.ClientScript.RenderHiddenFields(writer);
				if (flag)
				{
					writer.RenderEndTag();
				}
			}
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x0006A2F8 File Offset: 0x000684F8
		internal void EndFormRenderPostBackAndWebFormsScript(HtmlTextWriter writer, string formUniqueID)
		{
			if (this.ClientSupportsJavaScript)
			{
				if (this._fRequirePostBackScript && !this._fPostBackScriptRendered)
				{
					this.RenderPostBackScript(writer, formUniqueID);
				}
				if (this._fRequireWebFormsScript && !this._fWebFormsScriptRendered)
				{
					this.RenderWebFormsScript(writer);
				}
			}
			this.ClientScript.RenderClientStartupScripts(writer);
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x0006A348 File Offset: 0x00068548
		internal void EndFormRender(HtmlTextWriter writer, string formUniqueID)
		{
			this.EndFormRenderArrayAndExpandoAttribute(writer, formUniqueID);
			this.EndFormRenderHiddenFields(writer, formUniqueID);
			this.EndFormRenderPostBackAndWebFormsScript(writer, formUniqueID);
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x060020F9 RID: 8441 RVA: 0x0006A362 File Offset: 0x00068562
		internal bool IsInOnFormRender
		{
			get
			{
				return this._inOnFormRender;
			}
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x0006A36A File Offset: 0x0006856A
		internal void OnFormRender()
		{
			if (this._fOnFormRenderCalled)
			{
				throw new HttpException(SR.GetString("Multiple_forms_not_allowed"));
			}
			this._fOnFormRenderCalled = true;
			this._inOnFormRender = true;
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x0006A392 File Offset: 0x00068592
		internal void OnFormPostRender(HtmlTextWriter writer)
		{
			this._inOnFormRender = false;
			if (this._postFormRenderDelegate != null)
			{
				this._postFormRenderDelegate(writer, null);
			}
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x0006A3B0 File Offset: 0x000685B0
		internal void ResetOnFormRenderCalled()
		{
			this._fOnFormRenderCalled = false;
		}

		/// <summary>Sets the browser focus to the specified control. </summary>
		/// <param name="control">The control to receive focus.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="control" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <see cref="M:System.Web.UI.Page.SetFocus(System.Web.UI.Control)" /> is called when the control is not part of a Web Forms page. - or -
		///         <see cref="M:System.Web.UI.Page.SetFocus(System.Web.UI.Control)" /> is called after the <see cref="E:System.Web.UI.Control.PreRender" /> event. </exception>
		// Token: 0x060020FD RID: 8445 RVA: 0x0006A3BC File Offset: 0x000685BC
		public void SetFocus(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (this.Form == null)
			{
				throw new InvalidOperationException(SR.GetString("Form_Required_For_Focus"));
			}
			if (this.Form.ControlState == ControlState.PreRendered)
			{
				throw new InvalidOperationException(SR.GetString("Page_MustCallBeforeAndDuringPreRender", new object[] { "SetFocus" }));
			}
			this._focusedControl = control;
			this._focusedControlID = null;
			this.RegisterFocusScript();
		}

		/// <summary>Sets the browser focus to the control with the specified identifier. </summary>
		/// <param name="clientID">The ID of the control to set focus to.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="clientID" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <see cref="M:System.Web.UI.Page.SetFocus(System.String)" /> is called when the control is not part of a Web Forms page.- or -
		///         <see cref="M:System.Web.UI.Page.SetFocus(System.String)" /> is called after the <see cref="E:System.Web.UI.Control.PreRender" /> event.</exception>
		// Token: 0x060020FE RID: 8446 RVA: 0x0006A430 File Offset: 0x00068630
		public void SetFocus(string clientID)
		{
			if (clientID == null || clientID.Trim().Length == 0)
			{
				throw new ArgumentNullException("clientID");
			}
			if (this.Form == null)
			{
				throw new InvalidOperationException(SR.GetString("Form_Required_For_Focus"));
			}
			if (this.Form.ControlState == ControlState.PreRendered)
			{
				throw new InvalidOperationException(SR.GetString("Page_MustCallBeforeAndDuringPreRender", new object[] { "SetFocus" }));
			}
			this._focusedControlID = clientID.Trim();
			this._focusedControl = null;
			this.RegisterFocusScript();
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x0006A4B5 File Offset: 0x000686B5
		internal void SetValidatorInvalidControlFocus(string clientID)
		{
			if (string.IsNullOrEmpty(this._validatorInvalidControl))
			{
				this._validatorInvalidControl = clientID;
				this.RegisterFocusScript();
			}
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x0006A4D1 File Offset: 0x000686D1
		[SecurityPermission(SecurityAction.Assert, ControlThread = true)]
		internal static void ThreadResetAbortWithAssert()
		{
			Thread.ResetAbort();
		}

		/// <summary>Returns a string that can be used in a client event to cause postback to the server. The reference string is defined by the specified <see cref="T:System.Web.UI.Control" /> object.</summary>
		/// <param name="control">The server control to process the postback on the server. </param>
		/// <returns>A string that, when treated as script on the client, initiates the postback.</returns>
		// Token: 0x06002101 RID: 8449 RVA: 0x0006A4D8 File Offset: 0x000686D8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Obsolete("The recommended alternative is ClientScript.GetPostBackEventReference. http://go.microsoft.com/fwlink/?linkid=14202")]
		public string GetPostBackEventReference(Control control)
		{
			return this.ClientScript.GetPostBackEventReference(control, string.Empty);
		}

		/// <summary>Returns a string that can be used in a client event to cause postback to the server. The reference string is defined by the specified control that handles the postback and a string argument of additional event information. </summary>
		/// <param name="control">The server control to process the postback. </param>
		/// <param name="argument">The parameter passed to the server control. </param>
		/// <returns>A string that, when treated as script on the client, initiates the postback.</returns>
		// Token: 0x06002102 RID: 8450 RVA: 0x0006A4EB File Offset: 0x000686EB
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Obsolete("The recommended alternative is ClientScript.GetPostBackEventReference. http://go.microsoft.com/fwlink/?linkid=14202")]
		public string GetPostBackEventReference(Control control, string argument)
		{
			return this.ClientScript.GetPostBackEventReference(control, argument);
		}

		/// <summary>Gets a reference that can be used in a client event to post back to the server for the specified control and with the specified event arguments.</summary>
		/// <param name="control">The server control that receives the client event postback. </param>
		/// <param name="argument">A <see cref="T:System.String" /> that is passed to <see cref="M:System.Web.UI.IPostBackEventHandler.RaisePostBackEvent(System.String)" />. </param>
		/// <returns>The string that represents the client event.</returns>
		// Token: 0x06002103 RID: 8451 RVA: 0x0006A4EB File Offset: 0x000686EB
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Obsolete("The recommended alternative is ClientScript.GetPostBackEventReference. http://go.microsoft.com/fwlink/?linkid=14202")]
		public string GetPostBackClientEvent(Control control, string argument)
		{
			return this.ClientScript.GetPostBackEventReference(control, argument);
		}

		/// <summary>Gets a reference, with <see langword="javascript:" /> appended to the beginning of it, that can be used in a client event to post back to the server for the specified control and with the specified event arguments.</summary>
		/// <param name="control">The server control to process the postback. </param>
		/// <param name="argument">The parameter passed to the server control. </param>
		/// <returns>A string representing a JavaScript call to the postback function that includes the target control's ID and event arguments.</returns>
		// Token: 0x06002104 RID: 8452 RVA: 0x0006A4FA File Offset: 0x000686FA
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Obsolete("The recommended alternative is ClientScript.GetPostBackClientHyperlink. http://go.microsoft.com/fwlink/?linkid=14202")]
		public string GetPostBackClientHyperlink(Control control, string argument)
		{
			return this.ClientScript.GetPostBackClientHyperlink(control, argument, false);
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x0006A50C File Offset: 0x0006870C
		internal void InitializeStyleSheet()
		{
			if (this._pageFlags[1])
			{
				return;
			}
			string styleSheetTheme = this.StyleSheetTheme;
			if (!string.IsNullOrEmpty(styleSheetTheme))
			{
				BuildResultCompiledType themeBuildResultType = ThemeDirectoryCompiler.GetThemeBuildResultType(this.Context, styleSheetTheme);
				if (themeBuildResultType == null)
				{
					throw new HttpException(SR.GetString("Page_theme_not_found", new object[] { styleSheetTheme }));
				}
				this._styleSheet = (PageTheme)themeBuildResultType.CreateInstance();
				this._styleSheet.Initialize(this, true);
			}
			this._pageFlags.Set(1);
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x0006A590 File Offset: 0x00068790
		private void InitializeThemes()
		{
			string theme = this.Theme;
			if (string.IsNullOrEmpty(theme))
			{
				return;
			}
			BuildResultCompiledType themeBuildResultType = ThemeDirectoryCompiler.GetThemeBuildResultType(this.Context, theme);
			if (themeBuildResultType != null)
			{
				this._theme = (PageTheme)themeBuildResultType.CreateInstance();
				this._theme.Initialize(this, false);
				return;
			}
			throw new HttpException(SR.GetString("Page_theme_not_found", new object[] { theme }));
		}

		/// <summary>Called during page initialization to create a collection of content (from content controls) that is handed to a master page, if the current page or master page refers to a master page. </summary>
		/// <param name="templateName">The name of the content template to add.</param>
		/// <param name="template">The content template</param>
		/// <exception cref="T:System.Web.HttpException">A content template with the same name already exists.</exception>
		// Token: 0x06002107 RID: 8455 RVA: 0x0006A5F8 File Offset: 0x000687F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal void AddContentTemplate(string templateName, ITemplate template)
		{
			if (this._contentTemplateCollection == null)
			{
				this._contentTemplateCollection = new Hashtable(11, StringComparer.OrdinalIgnoreCase);
			}
			try
			{
				this._contentTemplateCollection.Add(templateName, template);
			}
			catch (ArgumentException)
			{
				throw new HttpException(SR.GetString("MasterPage_Multiple_content", new object[] { templateName }));
			}
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x0006A65C File Offset: 0x0006885C
		private void ApplyMasterPage()
		{
			if (this.Master != null)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(this._masterPageFile.VirtualPathString.ToLower(CultureInfo.InvariantCulture));
				MasterPage.ApplyMasterRecursive(this.Master, arrayList);
			}
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x0006A69F File Offset: 0x0006889F
		internal void ApplyControlSkin(Control ctrl)
		{
			if (this._theme != null)
			{
				this._theme.ApplyControlSkin(ctrl);
			}
		}

		// Token: 0x0600210A RID: 8458 RVA: 0x0006A6B5 File Offset: 0x000688B5
		internal bool ApplyControlStyleSheet(Control ctrl)
		{
			if (this._styleSheet != null)
			{
				this._styleSheet.ApplyControlSkin(ctrl);
				return true;
			}
			return false;
		}

		// Token: 0x0600210B RID: 8459 RVA: 0x0006A6D0 File Offset: 0x000688D0
		internal void RegisterFocusScript()
		{
			if (this.ClientSupportsFocus && !this._requireFocusScript)
			{
				this.ClientScript.RegisterHiddenField("__LASTFOCUS", string.Empty);
				this._requireFocusScript = true;
				if (this._partialCachingControlStack != null)
				{
					foreach (object obj in this._partialCachingControlStack)
					{
						BasePartialCachingControl basePartialCachingControl = (BasePartialCachingControl)obj;
						basePartialCachingControl.RegisterFocusScript();
					}
				}
			}
		}

		// Token: 0x0600210C RID: 8460 RVA: 0x0006A75C File Offset: 0x0006895C
		internal void RegisterPostBackScript()
		{
			if (!this.ClientSupportsJavaScript)
			{
				return;
			}
			if (this._fPostBackScriptRendered)
			{
				return;
			}
			if (!this._fRequirePostBackScript)
			{
				this.ClientScript.RegisterHiddenField("__EVENTTARGET", string.Empty);
				this.ClientScript.RegisterHiddenField("__EVENTARGUMENT", string.Empty);
				this._fRequirePostBackScript = true;
			}
			if (this._partialCachingControlStack != null)
			{
				foreach (object obj in this._partialCachingControlStack)
				{
					BasePartialCachingControl basePartialCachingControl = (BasePartialCachingControl)obj;
					basePartialCachingControl.RegisterPostBackScript();
				}
			}
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x0006A808 File Offset: 0x00068A08
		private void RenderPostBackScript(HtmlTextWriter writer, string formUniqueID)
		{
			writer.Write(base.EnableLegacyRendering ? "\r\n<script type=\"text/javascript\">\r\n<!--\r\n" : "\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n");
			if (this.PageAdapter != null)
			{
				writer.Write("var theForm = ");
				writer.Write(this.PageAdapter.GetPostBackFormReference(formUniqueID));
				writer.WriteLine(";");
			}
			else
			{
				writer.Write("var theForm = document.forms['");
				writer.Write(formUniqueID);
				writer.WriteLine("'];");
				writer.Write("if (!theForm) {\r\n    theForm = document.");
				writer.Write(formUniqueID);
				writer.WriteLine(";\r\n}");
			}
			writer.WriteLine("function __doPostBack(eventTarget, eventArgument) {\r\n    if (!theForm.onsubmit || (theForm.onsubmit() != false)) {\r\n        theForm.__EVENTTARGET.value = eventTarget;\r\n        theForm.__EVENTARGUMENT.value = eventArgument;\r\n        theForm.submit();\r\n    }\r\n}");
			writer.WriteLine(base.EnableLegacyRendering ? "// -->\r\n</script>\r\n" : "//]]>\r\n</script>\r\n");
			this._fPostBackScriptRendered = true;
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x0006A8C8 File Offset: 0x00068AC8
		internal void RegisterWebFormsScript()
		{
			if (this.ClientSupportsJavaScript)
			{
				if (this._fWebFormsScriptRendered)
				{
					return;
				}
				this.RegisterPostBackScript();
				this._fRequireWebFormsScript = true;
				if (this._partialCachingControlStack != null)
				{
					foreach (object obj in this._partialCachingControlStack)
					{
						BasePartialCachingControl basePartialCachingControl = (BasePartialCachingControl)obj;
						basePartialCachingControl.RegisterWebFormsScript();
					}
				}
			}
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x0006A948 File Offset: 0x00068B48
		private void RenderWebFormsScript(HtmlTextWriter writer)
		{
			this.ClientScript.RenderWebFormsScript(writer);
			this._fWebFormsScriptRendered = true;
		}

		/// <summary>Determines whether the client script block with the specified key is registered with the page.</summary>
		/// <param name="key">The string key of the client script to search for. </param>
		/// <returns>
		///     <see langword="true" /> if the script block is registered; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002110 RID: 8464 RVA: 0x0006A95D File Offset: 0x00068B5D
		[Obsolete("The recommended alternative is ClientScript.IsClientScriptBlockRegistered(string key). http://go.microsoft.com/fwlink/?linkid=14202")]
		public bool IsClientScriptBlockRegistered(string key)
		{
			return this.ClientScript.IsClientScriptBlockRegistered(typeof(Page), key);
		}

		/// <summary>Determines whether the client startup script is registered with the <see cref="T:System.Web.UI.Page" /> object.</summary>
		/// <param name="key">The string key of the startup script to search for. </param>
		/// <returns>
		///     <see langword="true" /> if the startup script is registered; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002111 RID: 8465 RVA: 0x0006A975 File Offset: 0x00068B75
		[Obsolete("The recommended alternative is ClientScript.IsStartupScriptRegistered(string key). http://go.microsoft.com/fwlink/?linkid=14202")]
		public bool IsStartupScriptRegistered(string key)
		{
			return this.ClientScript.IsStartupScriptRegistered(typeof(Page), key);
		}

		/// <summary>Declares a value that is declared as an ECMAScript array declaration when the page is rendered.</summary>
		/// <param name="arrayName">The name of the array in which to declare the value. </param>
		/// <param name="arrayValue">The value to place in the array. </param>
		// Token: 0x06002112 RID: 8466 RVA: 0x0006A98D File Offset: 0x00068B8D
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Obsolete("The recommended alternative is ClientScript.RegisterArrayDeclaration(string arrayName, string arrayValue). http://go.microsoft.com/fwlink/?linkid=14202")]
		public void RegisterArrayDeclaration(string arrayName, string arrayValue)
		{
			this.ClientScript.RegisterArrayDeclaration(arrayName, arrayValue);
		}

		/// <summary>Allows server controls to automatically register a hidden field on the form. The field will be sent to the <see cref="T:System.Web.UI.Page" /> object when the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> server control is rendered.</summary>
		/// <param name="hiddenFieldName">The unique name of the hidden field to be rendered. </param>
		/// <param name="hiddenFieldInitialValue">The value to be emitted in the hidden form. </param>
		// Token: 0x06002113 RID: 8467 RVA: 0x0006A99C File Offset: 0x00068B9C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Obsolete("The recommended alternative is ClientScript.RegisterHiddenField(string hiddenFieldName, string hiddenFieldInitialValue). http://go.microsoft.com/fwlink/?linkid=14202")]
		public virtual void RegisterHiddenField(string hiddenFieldName, string hiddenFieldInitialValue)
		{
			this.ClientScript.RegisterHiddenField(hiddenFieldName, hiddenFieldInitialValue);
		}

		/// <summary>Emits client-side script blocks to the response.</summary>
		/// <param name="key">Unique key that identifies a script block. </param>
		/// <param name="script">Content of script that is sent to the client. </param>
		// Token: 0x06002114 RID: 8468 RVA: 0x0006A9AB File Offset: 0x00068BAB
		[Obsolete("The recommended alternative is ClientScript.RegisterClientScriptBlock(Type type, string key, string script). http://go.microsoft.com/fwlink/?linkid=14202")]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual void RegisterClientScriptBlock(string key, string script)
		{
			this.ClientScript.RegisterClientScriptBlock(typeof(Page), key, script);
		}

		/// <summary>Emits a client-side script block in the page response. </summary>
		/// <param name="key">Unique key that identifies a script block. </param>
		/// <param name="script">Content of script that will be sent to the client. </param>
		// Token: 0x06002115 RID: 8469 RVA: 0x0006A9C4 File Offset: 0x00068BC4
		[Obsolete("The recommended alternative is ClientScript.RegisterStartupScript(Type type, string key, string script). http://go.microsoft.com/fwlink/?linkid=14202")]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual void RegisterStartupScript(string key, string script)
		{
			this.ClientScript.RegisterStartupScript(typeof(Page), key, script, false);
		}

		/// <summary>Allows a page to access the client <see langword="OnSubmit" /> event. The script should be a function call to client code registered elsewhere.</summary>
		/// <param name="key">Unique key that identifies a script block. </param>
		/// <param name="script">The client-side script to be sent to the client. </param>
		// Token: 0x06002116 RID: 8470 RVA: 0x0006A9DE File Offset: 0x00068BDE
		[Obsolete("The recommended alternative is ClientScript.RegisterOnSubmitStatement(Type type, string key, string script). http://go.microsoft.com/fwlink/?linkid=14202")]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void RegisterOnSubmitStatement(string key, string script)
		{
			this.ClientScript.RegisterOnSubmitStatement(typeof(Page), key, script);
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x0006A9F7 File Offset: 0x00068BF7
		internal void RegisterEnabledControl(Control control)
		{
			this.EnabledControls.Add(control);
		}

		/// <summary>Registers a control as one whose control state must be persisted.</summary>
		/// <param name="control">The control to register.</param>
		/// <exception cref="T:System.ArgumentException">The control to register is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.UI.Page.RegisterRequiresControlState(System.Web.UI.Control)" /> method can be called only before or during the <see cref="E:System.Web.UI.Control.PreRender" /> event.</exception>
		// Token: 0x06002118 RID: 8472 RVA: 0x0006AA08 File Offset: 0x00068C08
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void RegisterRequiresControlState(Control control)
		{
			if (control == null)
			{
				throw new ArgumentException(SR.GetString("Page_ControlState_ControlCannotBeNull"));
			}
			if (control.ControlState == ControlState.PreRendered)
			{
				throw new InvalidOperationException(SR.GetString("Page_MustCallBeforeAndDuringPreRender", new object[] { "RegisterRequiresControlState" }));
			}
			if (this._registeredControlsRequiringControlState == null)
			{
				this._registeredControlsRequiringControlState = new ControlSet();
			}
			if (!this._registeredControlsRequiringControlState.Contains(control))
			{
				this._registeredControlsRequiringControlState.Add(control);
				IDictionary dictionary = (IDictionary)this.PageStatePersister.ControlState;
				if (dictionary != null)
				{
					string uniqueID = control.UniqueID;
					if (!this.ControlStateLoadedControlIds.Contains(uniqueID))
					{
						control.LoadControlStateInternal(dictionary[uniqueID]);
						this.ControlStateLoadedControlIds.Add(uniqueID);
					}
				}
			}
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.UI.Control" /> object is registered to participate in control state management.</summary>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> to check for a control state requirement.</param>
		/// <returns>
		///     <see langword="true" /> if the specified <see cref="T:System.Web.UI.Control" /> requires control state; otherwise, <see langword="false" /></returns>
		// Token: 0x06002119 RID: 8473 RVA: 0x0006AABE File Offset: 0x00068CBE
		public bool RequiresControlState(Control control)
		{
			return this._registeredControlsRequiringControlState != null && this._registeredControlsRequiringControlState.Contains(control);
		}

		/// <summary>Stops persistence of control state for the specified control.</summary>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> for which to stop persistence of control state.</param>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Web.UI.Control" /> is <see langword="null" />.</exception>
		// Token: 0x0600211A RID: 8474 RVA: 0x0006AAD6 File Offset: 0x00068CD6
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void UnregisterRequiresControlState(Control control)
		{
			if (control == null)
			{
				throw new ArgumentException(SR.GetString("Page_ControlState_ControlCannotBeNull"));
			}
			if (this._registeredControlsRequiringControlState == null)
			{
				return;
			}
			this._registeredControlsRequiringControlState.Remove(control);
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x0006AB00 File Offset: 0x00068D00
		internal bool ShouldLoadControlState(Control control)
		{
			if (this._registeredControlsRequiringClearChildControlState == null)
			{
				return true;
			}
			foreach (object obj in this._registeredControlsRequiringClearChildControlState.Keys)
			{
				Control control2 = (Control)obj;
				if (control != control2 && control.IsDescendentOf(control2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x0006AB78 File Offset: 0x00068D78
		internal void RegisterRequiresClearChildControlState(Control control)
		{
			if (this._registeredControlsRequiringClearChildControlState == null)
			{
				this._registeredControlsRequiringClearChildControlState = new HybridDictionary();
				this._registeredControlsRequiringClearChildControlState.Add(control, true);
			}
			else if (this._registeredControlsRequiringClearChildControlState[control] == null)
			{
				this._registeredControlsRequiringClearChildControlState.Add(control, true);
			}
			IDictionary dictionary = (IDictionary)this.PageStatePersister.ControlState;
			if (dictionary != null)
			{
				List<string> list = new List<string>(dictionary.Count);
				foreach (object obj in dictionary.Keys)
				{
					string text = (string)obj;
					Control control2 = this.FindControl(text);
					if (control2 != null && control2.IsDescendentOf(control))
					{
						list.Add(text);
					}
				}
				foreach (string text2 in list)
				{
					dictionary[text2] = null;
				}
			}
		}

		/// <summary>Registers a control as one that requires postback handling when the page is posted back to the server. </summary>
		/// <param name="control">The control to be registered. </param>
		/// <exception cref="T:System.Web.HttpException">The control to register does not implement the <see cref="T:System.Web.UI.IPostBackDataHandler" /> interface. </exception>
		// Token: 0x0600211D RID: 8477 RVA: 0x0006AC98 File Offset: 0x00068E98
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void RegisterRequiresPostBack(Control control)
		{
			if (!(control is IPostBackDataHandler) && !(control.AdapterInternal is IPostBackDataHandler))
			{
				throw new HttpException(SR.GetString("Ctrl_not_data_handler"));
			}
			if (this._registeredControlsThatRequirePostBack == null)
			{
				this._registeredControlsThatRequirePostBack = new ArrayList();
			}
			this._registeredControlsThatRequirePostBack.Add(control.UniqueID);
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x0006ACF1 File Offset: 0x00068EF1
		internal void PushCachingControl(BasePartialCachingControl c)
		{
			if (this._partialCachingControlStack == null)
			{
				this._partialCachingControlStack = new Stack();
			}
			this._partialCachingControlStack.Push(c);
		}

		// Token: 0x0600211F RID: 8479 RVA: 0x0006AD12 File Offset: 0x00068F12
		internal void PopCachingControl()
		{
			this._partialCachingControlStack.Pop();
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x0006AD20 File Offset: 0x00068F20
		private void ProcessPostData(NameValueCollection postData, bool fBeforeLoad)
		{
			if (this._changedPostDataConsumers == null)
			{
				this._changedPostDataConsumers = new ArrayList();
			}
			if (postData != null)
			{
				foreach (object obj in postData)
				{
					string text = (string)obj;
					if (text != null && !Page.IsSystemPostField(text))
					{
						Control control = this.FindControl(text);
						if (control == null)
						{
							if (fBeforeLoad)
							{
								if (this._leftoverPostData == null)
								{
									this._leftoverPostData = new NameValueCollection();
								}
								this._leftoverPostData.Add(text, null);
							}
						}
						else
						{
							IPostBackDataHandler postBackDataHandler = control.PostBackDataHandler;
							if (postBackDataHandler == null)
							{
								if (control.PostBackEventHandler != null)
								{
									this.RegisterRequiresRaiseEvent(control.PostBackEventHandler);
								}
							}
							else
							{
								if (postBackDataHandler != null)
								{
									NameValueCollection nameValueCollection = (control.CalculateEffectiveValidateRequest() ? this._requestValueCollection : this._unvalidatedRequestValueCollection);
									bool flag = postBackDataHandler.LoadPostData(text, nameValueCollection);
									if (flag)
									{
										this._changedPostDataConsumers.Add(control);
									}
								}
								if (this._controlsRequiringPostBack != null)
								{
									this._controlsRequiringPostBack.Remove(text);
								}
							}
						}
					}
				}
			}
			ArrayList arrayList = null;
			if (this._controlsRequiringPostBack != null)
			{
				foreach (object obj2 in this._controlsRequiringPostBack)
				{
					string text2 = (string)obj2;
					Control control2 = this.FindControl(text2);
					if (control2 != null)
					{
						IPostBackDataHandler postBackDataHandler2 = control2.AdapterInternal as IPostBackDataHandler;
						if (postBackDataHandler2 == null)
						{
							postBackDataHandler2 = control2 as IPostBackDataHandler;
						}
						if (postBackDataHandler2 == null)
						{
							throw new HttpException(SR.GetString("Postback_ctrl_not_found", new object[] { text2 }));
						}
						NameValueCollection nameValueCollection2 = (control2.CalculateEffectiveValidateRequest() ? this._requestValueCollection : this._unvalidatedRequestValueCollection);
						bool flag2 = postBackDataHandler2.LoadPostData(text2, nameValueCollection2);
						if (flag2)
						{
							this._changedPostDataConsumers.Add(control2);
						}
					}
					else if (fBeforeLoad)
					{
						if (arrayList == null)
						{
							arrayList = new ArrayList();
						}
						arrayList.Add(text2);
					}
				}
				this._controlsRequiringPostBack = arrayList;
			}
		}

		// Token: 0x06002121 RID: 8481 RVA: 0x0006AF3C File Offset: 0x0006913C
		private async Task ProcessPostDataAsync(NameValueCollection postData, bool fBeforeLoad)
		{
			if (this._changedPostDataConsumers == null)
			{
				this._changedPostDataConsumers = new ArrayList();
			}
			if (postData != null)
			{
				foreach (object obj in postData)
				{
					string postKey = (string)obj;
					if (postKey != null)
					{
						if (Page.IsSystemPostField(postKey))
						{
							continue;
						}
						Control ctrl = null;
						using (this.Context.SyncContext.AllowVoidAsyncOperationsBlock())
						{
							ctrl = this.FindControl(postKey);
							await this.GetWaitForPreviousStepCompletionAwaitable();
						}
						IDisposable disposable = null;
						if (ctrl == null)
						{
							if (fBeforeLoad)
							{
								if (this._leftoverPostData == null)
								{
									this._leftoverPostData = new NameValueCollection();
								}
								this._leftoverPostData.Add(postKey, null);
								continue;
							}
							continue;
						}
						else
						{
							IPostBackDataHandler postBackDataHandler = ctrl.PostBackDataHandler;
							if (postBackDataHandler == null)
							{
								if (ctrl.PostBackEventHandler != null)
								{
									this.RegisterRequiresRaiseEvent(ctrl.PostBackEventHandler);
									continue;
								}
								continue;
							}
							else
							{
								if (postBackDataHandler != null && await this.LoadPostDataAsync(postBackDataHandler, postKey, ctrl.CalculateEffectiveValidateRequest() ? this._requestValueCollection : this._unvalidatedRequestValueCollection))
								{
									this._changedPostDataConsumers.Add(ctrl);
								}
								if (this._controlsRequiringPostBack != null)
								{
									this._controlsRequiringPostBack.Remove(postKey);
								}
								ctrl = null;
							}
						}
					}
					postKey = null;
				}
				IEnumerator enumerator = null;
			}
			ArrayList leftOverControlsRequiringPostBack = null;
			if (this._controlsRequiringPostBack != null)
			{
				foreach (object obj2 in this._controlsRequiringPostBack)
				{
					string postKey = (string)obj2;
					Control ctrl = null;
					using (this.Context.SyncContext.AllowVoidAsyncOperationsBlock())
					{
						ctrl = this.FindControl(postKey);
						await this.GetWaitForPreviousStepCompletionAwaitable();
					}
					IDisposable disposable = null;
					if (ctrl != null)
					{
						IPostBackDataHandler postBackDataHandler2 = ctrl.AdapterInternal as IPostBackDataHandler;
						if (postBackDataHandler2 == null)
						{
							postBackDataHandler2 = ctrl as IPostBackDataHandler;
						}
						if (postBackDataHandler2 == null)
						{
							throw new HttpException(SR.GetString("Postback_ctrl_not_found", new object[] { postKey }));
						}
						if (await this.LoadPostDataAsync(postBackDataHandler2, postKey, ctrl.CalculateEffectiveValidateRequest() ? this._requestValueCollection : this._unvalidatedRequestValueCollection))
						{
							this._changedPostDataConsumers.Add(ctrl);
						}
					}
					else if (fBeforeLoad)
					{
						if (leftOverControlsRequiringPostBack == null)
						{
							leftOverControlsRequiringPostBack = new ArrayList();
						}
						leftOverControlsRequiringPostBack.Add(postKey);
					}
					ctrl = null;
					postKey = null;
				}
				IEnumerator enumerator = null;
				this._controlsRequiringPostBack = leftOverControlsRequiringPostBack;
			}
		}

		// Token: 0x06002122 RID: 8482 RVA: 0x0006AF90 File Offset: 0x00069190
		private async Task<bool> LoadPostDataAsync(IPostBackDataHandler consumer, string postKey, NameValueCollection postCollection)
		{
			if (AppSettings.EnableAsyncModelBinding && consumer is ListControl)
			{
				ListControl listControl = consumer as ListControl;
				listControl.SkipEnsureDataBoundInLoadPostData = true;
				using (this.Context.SyncContext.AllowVoidAsyncOperationsBlock())
				{
					listControl.InternalEnsureDataBound();
					await this.GetWaitForPreviousStepCompletionAwaitable();
				}
				IDisposable disposable = null;
			}
			return consumer.LoadPostData(postKey, postCollection);
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x0006AFEC File Offset: 0x000691EC
		internal void RaiseChangedEvents()
		{
			if (this._changedPostDataConsumers != null)
			{
				for (int i = 0; i < this._changedPostDataConsumers.Count; i++)
				{
					Control control = (Control)this._changedPostDataConsumers[i];
					if (control != null)
					{
						IPostBackDataHandler postBackDataHandler = control.PostBackDataHandler;
						if ((control == null || control.IsDescendentOf(this)) && control != null && control.PostBackDataHandler != null)
						{
							postBackDataHandler.RaisePostDataChangedEvent();
						}
					}
				}
			}
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x0006B050 File Offset: 0x00069250
		internal async Task RaiseChangedEventsAsync()
		{
			if (this._changedPostDataConsumers != null)
			{
				for (int i = 0; i < this._changedPostDataConsumers.Count; i++)
				{
					Control control = (Control)this._changedPostDataConsumers[i];
					if (control != null)
					{
						IPostBackDataHandler postBackDataHandler = control.PostBackDataHandler;
						if ((control == null || control.IsDescendentOf(this)) && control != null && control.PostBackDataHandler != null)
						{
							using (this.Context.SyncContext.AllowVoidAsyncOperationsBlock())
							{
								postBackDataHandler.RaisePostDataChangedEvent();
								await this.GetWaitForPreviousStepCompletionAwaitable();
							}
							IDisposable disposable = null;
						}
					}
				}
			}
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x0006B094 File Offset: 0x00069294
		private void RaisePostBackEvent(NameValueCollection postData)
		{
			if (this._registeredControlThatRequireRaiseEvent != null)
			{
				this.RaisePostBackEvent(this._registeredControlThatRequireRaiseEvent, null);
				return;
			}
			string text = postData["__EVENTTARGET"];
			bool flag = !string.IsNullOrEmpty(text);
			if (flag || this.AutoPostBackControl != null)
			{
				Control control = null;
				if (flag)
				{
					control = this.FindControl(text);
				}
				if (control != null && control.PostBackEventHandler != null)
				{
					string text2 = postData["__EVENTARGUMENT"];
					this.RaisePostBackEvent(control.PostBackEventHandler, text2);
					return;
				}
			}
			else
			{
				this.Validate();
			}
		}

		/// <summary>Notifies the server control that caused the postback that it should handle an incoming postback event.</summary>
		/// <param name="sourceControl">The ASP.NET server control that caused the postback. This control must implement the <see cref="T:System.Web.UI.IPostBackEventHandler" /> interface. </param>
		/// <param name="eventArgument">The postback argument. </param>
		// Token: 0x06002126 RID: 8486 RVA: 0x0006B110 File Offset: 0x00069310
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void RaisePostBackEvent(IPostBackEventHandler sourceControl, string eventArgument)
		{
			sourceControl.RaisePostBackEvent(eventArgument);
		}

		/// <summary>Registers an ASP.NET server control as one requiring an event to be raised when the control is processed on the <see cref="T:System.Web.UI.Page" /> object.</summary>
		/// <param name="control">The control to register. </param>
		// Token: 0x06002127 RID: 8487 RVA: 0x0006B119 File Offset: 0x00069319
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual void RegisterRequiresRaiseEvent(IPostBackEventHandler control)
		{
			this._registeredControlThatRequireRaiseEvent = control;
		}

		/// <summary>Gets a value that indicates whether the control in the page that performs postbacks has been registered.</summary>
		/// <returns>
		///     <see langword="true" /> if the control has been registered; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06002128 RID: 8488 RVA: 0x0006B122 File Offset: 0x00069322
		public bool IsPostBackEventControlRegistered
		{
			get
			{
				return this._registeredControlThatRequireRaiseEvent != null;
			}
		}

		/// <summary>Gets a value indicating whether page validation succeeded.</summary>
		/// <returns>
		///     <see langword="true" /> if page validation succeeded; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.UI.Page.IsValid" /> property is called before validation has occurred.</exception>
		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06002129 RID: 8489 RVA: 0x0006B130 File Offset: 0x00069330
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsValid
		{
			get
			{
				if (!this._validated)
				{
					throw new HttpException(SR.GetString("IsValid_Cant_Be_Called"));
				}
				if (this._validators != null)
				{
					ValidatorCollection validators = this.Validators;
					int count = validators.Count;
					for (int i = 0; i < count; i++)
					{
						if (!validators[i].IsValid)
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		/// <summary>Gets a collection of all validation controls contained on the requested page.</summary>
		/// <returns>The collection of validation controls.</returns>
		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x0006B188 File Offset: 0x00069388
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ValidatorCollection Validators
		{
			get
			{
				if (this._validators == null)
				{
					this._validators = new ValidatorCollection();
				}
				return this._validators;
			}
		}

		/// <summary>Gets the page that transferred control to the current page.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Page" /> representing the page that transferred control to the current page.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current user is not allowed to access the previous page.-or-ASP.NET routing is in use and the previous page's URL is a routed URL. When ASP.NET checks access permissions, it assumes that the URL is an actual path to a file. Because this is not the case with a routed URL, the check fails.</exception>
		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x0600212B RID: 8491 RVA: 0x0006B1A4 File Offset: 0x000693A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Page PreviousPage
		{
			get
			{
				if (this._previousPage == null && this._previousPagePath != null)
				{
					if (!Util.IsUserAllowedToPath(this.Context, this._previousPagePath))
					{
						throw new InvalidOperationException(SR.GetString("Previous_Page_Not_Authorized"));
					}
					ITypedWebObjectFactory typedWebObjectFactory = (ITypedWebObjectFactory)BuildManager.GetVPathBuildResult(this.Context, this._previousPagePath);
					if (typeof(Page).IsAssignableFrom(typedWebObjectFactory.InstantiatedType))
					{
						this._previousPage = (Page)typedWebObjectFactory.CreateInstance();
						this._previousPage._isCrossPagePostBack = true;
						this.Server.Execute(this._previousPage, TextWriter.Null, true, false);
					}
				}
				return this._previousPage;
			}
		}

		/// <summary>Retrieves the physical path that a virtual path, either absolute or relative, or an application-relative path maps to.</summary>
		/// <param name="virtualPath">A <see cref="T:System.String" /> that represents the virtual path. </param>
		/// <returns>The physical path associated with the virtual path or application-relative path.</returns>
		// Token: 0x0600212C RID: 8492 RVA: 0x0006B259 File Offset: 0x00069459
		public string MapPath(string virtualPath)
		{
			return this._request.MapPath(VirtualPath.CreateAllowNull(virtualPath), base.TemplateControlVirtualDirectory, true);
		}

		/// <summary>Initializes the output cache for the current page request.</summary>
		/// <param name="duration">The amount of time that objects stored in the output cache are valid. </param>
		/// <param name="varyByHeader">A semicolon-separated list of headers that content from the output cache will vary by. </param>
		/// <param name="varyByCustom">The <see langword="Vary" /> HTTP header. </param>
		/// <param name="location">One of the <see cref="T:System.Web.UI.OutputCacheLocation" /> values. </param>
		/// <param name="varyByParam">A semicolon-separated list of parameters received by a GET or POST method that content from the output cache will vary by.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">An invalid value is specified for <paramref name="location" />. </exception>
		// Token: 0x0600212D RID: 8493 RVA: 0x0006B273 File Offset: 0x00069473
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected virtual void InitOutputCache(int duration, string varyByHeader, string varyByCustom, OutputCacheLocation location, string varyByParam)
		{
			this.InitOutputCache(duration, null, varyByHeader, varyByCustom, location, varyByParam);
		}

		/// <summary>Initializes the output cache for the current page request.</summary>
		/// <param name="duration">The amount of time that objects stored in the output cache are valid.</param>
		/// <param name="varyByContentEncoding">A semicolon-separated list of character-sets (content encodings) that content from the output cache will vary by.</param>
		/// <param name="varyByHeader">A semicolon-separated list of headers that content from the output cache will vary by.</param>
		/// <param name="varyByCustom">The <see langword="Vary" /> HTTP header.</param>
		/// <param name="location">One of the <see cref="T:System.Web.UI.OutputCacheLocation" /> values.</param>
		/// <param name="varyByParam">A semicolon-separated list of parameters received by a GET or POST method that content from the output cache will vary by.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">An invalid value is specified for <paramref name="location" />. </exception>
		// Token: 0x0600212E RID: 8494 RVA: 0x0006B284 File Offset: 0x00069484
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected virtual void InitOutputCache(int duration, string varyByContentEncoding, string varyByHeader, string varyByCustom, OutputCacheLocation location, string varyByParam)
		{
			if (this._isCrossPagePostBack)
			{
				return;
			}
			this.InitOutputCache(new OutputCacheParameters
			{
				Duration = duration,
				VaryByContentEncoding = varyByContentEncoding,
				VaryByHeader = varyByHeader,
				VaryByCustom = varyByCustom,
				Location = location,
				VaryByParam = varyByParam
			});
		}

		/// <summary>Initializes the output cache for the current page request based on an <see cref="T:System.Web.UI.OutputCacheParameters" /> object.</summary>
		/// <param name="cacheSettings">An <see cref="T:System.Web.UI.OutputCacheParameters" /> that contains the cache settings.</param>
		/// <exception cref="T:System.Web.HttpException">The cache profile was not found.- or -A missing directive or configuration settings profile attribute.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The output cache settings location is invalid. </exception>
		// Token: 0x0600212F RID: 8495 RVA: 0x0006B2D4 File Offset: 0x000694D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void InitOutputCache(OutputCacheParameters cacheSettings)
		{
			if (this._isCrossPagePostBack)
			{
				return;
			}
			OutputCacheProfile outputCacheProfile = null;
			HttpCachePolicy cache = this.Response.Cache;
			OutputCacheLocation outputCacheLocation = (OutputCacheLocation)(-1);
			int num = 0;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			bool flag = false;
			RuntimeConfig appConfig = RuntimeConfig.GetAppConfig();
			OutputCacheSection outputCache = appConfig.OutputCache;
			if (!outputCache.EnableOutputCache)
			{
				return;
			}
			if (cacheSettings.CacheProfile != null && cacheSettings.CacheProfile.Length != 0)
			{
				OutputCacheSettingsSection outputCacheSettings = appConfig.OutputCacheSettings;
				outputCacheProfile = outputCacheSettings.OutputCacheProfiles[cacheSettings.CacheProfile];
				if (outputCacheProfile == null)
				{
					throw new HttpException(SR.GetString("CacheProfile_Not_Found", new object[] { cacheSettings.CacheProfile }));
				}
				if (!outputCacheProfile.Enabled)
				{
					return;
				}
			}
			if (outputCacheProfile != null)
			{
				num = outputCacheProfile.Duration;
				text = outputCacheProfile.VaryByContentEncoding;
				text2 = outputCacheProfile.VaryByHeader;
				text3 = outputCacheProfile.VaryByCustom;
				text4 = outputCacheProfile.VaryByParam;
				text5 = outputCacheProfile.SqlDependency;
				flag = outputCacheProfile.NoStore;
				text6 = outputCacheProfile.VaryByControl;
				outputCacheLocation = outputCacheProfile.Location;
				if (string.IsNullOrEmpty(text))
				{
					text = null;
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = null;
				}
				if (string.IsNullOrEmpty(text3))
				{
					text3 = null;
				}
				if (string.IsNullOrEmpty(text4))
				{
					text4 = null;
				}
				if (string.IsNullOrEmpty(text6))
				{
					text6 = null;
				}
				if (StringUtil.EqualsIgnoreCase(text4, "none"))
				{
					text4 = null;
				}
				if (StringUtil.EqualsIgnoreCase(text6, "none"))
				{
					text6 = null;
				}
			}
			if (cacheSettings.IsParameterSet(OutputCacheParameter.Duration))
			{
				num = cacheSettings.Duration;
			}
			if (cacheSettings.IsParameterSet(OutputCacheParameter.VaryByContentEncoding))
			{
				text = cacheSettings.VaryByContentEncoding;
			}
			if (cacheSettings.IsParameterSet(OutputCacheParameter.VaryByHeader))
			{
				text2 = cacheSettings.VaryByHeader;
			}
			if (cacheSettings.IsParameterSet(OutputCacheParameter.VaryByCustom))
			{
				text3 = cacheSettings.VaryByCustom;
			}
			if (cacheSettings.IsParameterSet(OutputCacheParameter.VaryByControl))
			{
				text6 = cacheSettings.VaryByControl;
			}
			if (cacheSettings.IsParameterSet(OutputCacheParameter.VaryByParam))
			{
				text4 = cacheSettings.VaryByParam;
			}
			if (cacheSettings.IsParameterSet(OutputCacheParameter.SqlDependency))
			{
				text5 = cacheSettings.SqlDependency;
			}
			if (cacheSettings.IsParameterSet(OutputCacheParameter.NoStore))
			{
				flag = cacheSettings.NoStore;
			}
			if (cacheSettings.IsParameterSet(OutputCacheParameter.Location))
			{
				outputCacheLocation = cacheSettings.Location;
			}
			if (outputCacheLocation == (OutputCacheLocation)(-1))
			{
				outputCacheLocation = OutputCacheLocation.Any;
			}
			if (outputCacheLocation != OutputCacheLocation.None && (outputCacheProfile == null || outputCacheProfile.Enabled))
			{
				if ((outputCacheProfile == null || outputCacheProfile.Duration == -1) && !cacheSettings.IsParameterSet(OutputCacheParameter.Duration))
				{
					throw new HttpException(SR.GetString("Missing_output_cache_attr", new object[] { "duration" }));
				}
				if ((outputCacheProfile == null || (outputCacheProfile.VaryByParam == null && outputCacheProfile.VaryByControl == null)) && !cacheSettings.IsParameterSet(OutputCacheParameter.VaryByParam) && !cacheSettings.IsParameterSet(OutputCacheParameter.VaryByControl))
				{
					throw new HttpException(SR.GetString("Missing_output_cache_attr", new object[] { "varyByParam" }));
				}
			}
			if (flag)
			{
				this.Response.Cache.SetNoStore();
			}
			HttpCacheability httpCacheability;
			switch (outputCacheLocation)
			{
			case OutputCacheLocation.Any:
				httpCacheability = HttpCacheability.Public;
				break;
			case OutputCacheLocation.Client:
				httpCacheability = HttpCacheability.Private;
				break;
			case OutputCacheLocation.Downstream:
				httpCacheability = HttpCacheability.Public;
				cache.SetNoServerCaching();
				break;
			case OutputCacheLocation.Server:
				httpCacheability = HttpCacheability.Server;
				break;
			case OutputCacheLocation.None:
				httpCacheability = HttpCacheability.NoCache;
				break;
			case OutputCacheLocation.ServerAndClient:
				httpCacheability = HttpCacheability.ServerAndPrivate;
				break;
			default:
				throw new ArgumentOutOfRangeException("cacheSettings", SR.GetString("Invalid_cache_settings_location"));
			}
			cache.SetCacheability(httpCacheability);
			if (outputCacheLocation != OutputCacheLocation.None)
			{
				cache.SetExpires(this.Context.Timestamp.AddSeconds((double)num));
				cache.SetMaxAge(new TimeSpan(0, 0, num));
				cache.SetValidUntilExpires(true);
				cache.SetLastModified(this.Context.Timestamp);
				if (outputCacheLocation != OutputCacheLocation.Client)
				{
					if (text != null)
					{
						string[] array = text.Split(Page.s_varySeparator);
						foreach (string text7 in array)
						{
							cache.VaryByContentEncodings[text7.Trim()] = true;
						}
					}
					if (text2 != null)
					{
						string[] array3 = text2.Split(Page.s_varySeparator);
						foreach (string text8 in array3)
						{
							cache.VaryByHeaders[text8.Trim()] = true;
						}
					}
					if (this.PageAdapter != null)
					{
						StringCollection cacheVaryByHeaders = this.PageAdapter.CacheVaryByHeaders;
						if (cacheVaryByHeaders != null)
						{
							foreach (string text9 in cacheVaryByHeaders)
							{
								cache.VaryByHeaders[text9] = true;
							}
						}
					}
					if (outputCacheLocation != OutputCacheLocation.Downstream)
					{
						if (text3 != null)
						{
							cache.SetVaryByCustom(text3);
						}
						if (string.IsNullOrEmpty(text4) && string.IsNullOrEmpty(text6) && (this.PageAdapter == null || this.PageAdapter.CacheVaryByParams == null))
						{
							cache.VaryByParams.IgnoreParams = true;
						}
						else
						{
							if (!string.IsNullOrEmpty(text4))
							{
								string[] array5 = text4.Split(Page.s_varySeparator);
								foreach (string text10 in array5)
								{
									cache.VaryByParams[text10.Trim()] = true;
								}
							}
							if (!string.IsNullOrEmpty(text6))
							{
								string[] array7 = text6.Split(Page.s_varySeparator);
								foreach (string text11 in array7)
								{
									cache.VaryByParams[text11.Trim()] = true;
								}
							}
							if (this.PageAdapter != null)
							{
								IList cacheVaryByParams = this.PageAdapter.CacheVaryByParams;
								if (cacheVaryByParams != null)
								{
									foreach (object obj in cacheVaryByParams)
									{
										string text12 = (string)obj;
										cache.VaryByParams[text12] = true;
									}
								}
							}
						}
						if (!string.IsNullOrEmpty(text5))
						{
							this.Response.AddCacheDependency(new CacheDependency[] { SqlCacheDependency.CreateOutputCacheDependency(text5) });
						}
					}
				}
			}
		}

		/// <summary>Sets an array of files that the current <see cref="T:System.Web.HttpResponse" /> object is dependent upon.</summary>
		/// <returns>The array of files that the current <see cref="T:System.Web.HttpResponse" /> object is dependent upon.</returns>
		// Token: 0x17000947 RID: 2375
		// (set) Token: 0x06002130 RID: 8496 RVA: 0x0006B898 File Offset: 0x00069A98
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("The recommended alternative is HttpResponse.AddFileDependencies. http://go.microsoft.com/fwlink/?linkid=14202")]
		protected ArrayList FileDependencies
		{
			set
			{
				this.Response.AddFileDependencies(value);
			}
		}

		/// <summary>Returns a list of physical file names that correspond to a list of virtual file locations.</summary>
		/// <param name="virtualFileDependencies">A string array of virtual file locations.</param>
		/// <returns>An object containing a list of physical file locations.</returns>
		// Token: 0x06002131 RID: 8497 RVA: 0x000363DC File Offset: 0x000345DC
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected object GetWrappedFileDependencies(string[] virtualFileDependencies)
		{
			return virtualFileDependencies;
		}

		/// <summary>Adds a list of dependent files that make up the current page. This method is used internally by the ASP.NET page framework and is not intended to be used directly from your code.</summary>
		/// <param name="virtualFileDependencies">An <see cref="T:System.Object" /> containing the list of file names.</param>
		// Token: 0x06002132 RID: 8498 RVA: 0x0006B8A6 File Offset: 0x00069AA6
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal void AddWrappedFileDependencies(object virtualFileDependencies)
		{
			this.Response.AddVirtualPathDependencies((string[])virtualFileDependencies);
		}

		/// <summary>Sets a value indicating whether the page output is buffered.</summary>
		/// <returns>
		///     <see langword="true" /> if page output is buffered; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x0006B8C7 File Offset: 0x00069AC7
		// (set) Token: 0x06002133 RID: 8499 RVA: 0x0006B8B9 File Offset: 0x00069AB9
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Buffer
		{
			get
			{
				return this.Response.BufferOutput;
			}
			set
			{
				this.Response.BufferOutput = value;
			}
		}

		/// <summary>Sets the HTTP MIME type for the <see cref="T:System.Web.HttpResponse" /> object associated with the page.</summary>
		/// <returns>The HTTP MIME type associated with the current page.</returns>
		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06002136 RID: 8502 RVA: 0x0006B8E2 File Offset: 0x00069AE2
		// (set) Token: 0x06002135 RID: 8501 RVA: 0x0006B8D4 File Offset: 0x00069AD4
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ContentType
		{
			get
			{
				return this.Response.ContentType;
			}
			set
			{
				this.Response.ContentType = value;
			}
		}

		/// <summary>Sets the code page identifier for the current <see cref="T:System.Web.UI.Page" />.</summary>
		/// <returns>An integer that represents the code page identifier for the current <see cref="T:System.Web.UI.Page" />.</returns>
		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06002138 RID: 8504 RVA: 0x0006B902 File Offset: 0x00069B02
		// (set) Token: 0x06002137 RID: 8503 RVA: 0x0006B8EF File Offset: 0x00069AEF
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int CodePage
		{
			get
			{
				return this.Response.ContentEncoding.CodePage;
			}
			set
			{
				this.Response.ContentEncoding = Encoding.GetEncoding(value);
			}
		}

		/// <summary>Sets the encoding language for the current <see cref="T:System.Web.HttpResponse" /> object.</summary>
		/// <returns>A string that contains the encoding language for the current <see cref="T:System.Web.HttpResponse" />.</returns>
		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x0600213A RID: 8506 RVA: 0x0006B927 File Offset: 0x00069B27
		// (set) Token: 0x06002139 RID: 8505 RVA: 0x0006B914 File Offset: 0x00069B14
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ResponseEncoding
		{
			get
			{
				return this.Response.ContentEncoding.EncodingName;
			}
			set
			{
				this.Response.ContentEncoding = Encoding.GetEncoding(value);
			}
		}

		/// <summary>Sets the culture ID for the <see cref="T:System.Threading.Thread" /> object associated with the page.</summary>
		/// <returns>A valid culture ID.</returns>
		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x0006B9C4 File Offset: 0x00069BC4
		// (set) Token: 0x0600213B RID: 8507 RVA: 0x0006B93C File Offset: 0x00069B3C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Culture
		{
			get
			{
				return Thread.CurrentThread.CurrentCulture.DisplayName;
			}
			set
			{
				CultureInfo cultureInfo = null;
				if (StringUtil.EqualsIgnoreCase(value, HttpApplication.AutoCulture))
				{
					CultureInfo cultureInfo2 = this.CultureFromUserLanguages(true);
					if (cultureInfo2 != null)
					{
						cultureInfo = cultureInfo2;
					}
				}
				else
				{
					if (StringUtil.StringStartsWithIgnoreCase(value, HttpApplication.AutoCulture))
					{
						CultureInfo cultureInfo3 = this.CultureFromUserLanguages(true);
						if (cultureInfo3 != null)
						{
							cultureInfo = cultureInfo3;
							goto IL_0054;
						}
						try
						{
							cultureInfo = HttpServerUtility.CreateReadOnlyCultureInfo(value.Substring(5));
							goto IL_0054;
						}
						catch
						{
							goto IL_0054;
						}
					}
					cultureInfo = HttpServerUtility.CreateReadOnlyCultureInfo(value);
				}
				IL_0054:
				if (cultureInfo != null)
				{
					Thread.CurrentThread.CurrentCulture = cultureInfo;
					this._dynamicCulture = cultureInfo;
				}
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x0600213D RID: 8509 RVA: 0x0006B9D5 File Offset: 0x00069BD5
		internal CultureInfo DynamicCulture
		{
			get
			{
				return this._dynamicCulture;
			}
		}

		/// <summary>Sets the locale identifier for the <see cref="T:System.Threading.Thread" /> object associated with the page.</summary>
		/// <returns>The locale identifier to pass to the <see cref="T:System.Threading.Thread" />.</returns>
		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x0600213F RID: 8511 RVA: 0x00032432 File Offset: 0x00030632
		// (set) Token: 0x0600213E RID: 8510 RVA: 0x0006B9E0 File Offset: 0x00069BE0
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int LCID
		{
			get
			{
				return Thread.CurrentThread.CurrentCulture.LCID;
			}
			set
			{
				CultureInfo cultureInfo = HttpServerUtility.CreateReadOnlyCultureInfo(value);
				Thread.CurrentThread.CurrentCulture = cultureInfo;
				this._dynamicCulture = cultureInfo;
			}
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x0006BA08 File Offset: 0x00069C08
		private CultureInfo CultureFromUserLanguages(bool specific)
		{
			if (this._context != null && this._context.Request != null && this._context.Request.UserLanguages != null)
			{
				try
				{
					return CultureUtil.CreateReadOnlyCulture(this._context.Request.UserLanguages, specific);
				}
				catch
				{
				}
			}
			return null;
		}

		/// <summary>Sets the user interface (UI) ID for the <see cref="T:System.Threading.Thread" /> object associated with the page.</summary>
		/// <returns>The UI ID.</returns>
		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x0006BAF4 File Offset: 0x00069CF4
		// (set) Token: 0x06002141 RID: 8513 RVA: 0x0006BA6C File Offset: 0x00069C6C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string UICulture
		{
			get
			{
				return Thread.CurrentThread.CurrentUICulture.DisplayName;
			}
			set
			{
				CultureInfo cultureInfo = null;
				if (StringUtil.EqualsIgnoreCase(value, HttpApplication.AutoCulture))
				{
					CultureInfo cultureInfo2 = this.CultureFromUserLanguages(false);
					if (cultureInfo2 != null)
					{
						cultureInfo = cultureInfo2;
					}
				}
				else
				{
					if (StringUtil.StringStartsWithIgnoreCase(value, HttpApplication.AutoCulture))
					{
						CultureInfo cultureInfo3 = this.CultureFromUserLanguages(false);
						if (cultureInfo3 != null)
						{
							cultureInfo = cultureInfo3;
							goto IL_0054;
						}
						try
						{
							cultureInfo = HttpServerUtility.CreateReadOnlyCultureInfo(value.Substring(5));
							goto IL_0054;
						}
						catch
						{
							goto IL_0054;
						}
					}
					cultureInfo = HttpServerUtility.CreateReadOnlyCultureInfo(value);
				}
				IL_0054:
				if (cultureInfo != null)
				{
					Thread.CurrentThread.CurrentUICulture = cultureInfo;
					this._dynamicUICulture = cultureInfo;
				}
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06002143 RID: 8515 RVA: 0x0006BB05 File Offset: 0x00069D05
		internal CultureInfo DynamicUICulture
		{
			get
			{
				return this._dynamicUICulture;
			}
		}

		/// <summary>Gets or sets a value indicating the time-out interval used when processing asynchronous tasks.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> that contains the allowed time interval for completion of the asynchronous task. The default time interval is 45 seconds.</returns>
		/// <exception cref="T:System.ArgumentException">The property was set to a negative value.</exception>
		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06002145 RID: 8517 RVA: 0x0006BB40 File Offset: 0x00069D40
		// (set) Token: 0x06002144 RID: 8516 RVA: 0x0006BB0D File Offset: 0x00069D0D
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TimeSpan AsyncTimeout
		{
			get
			{
				if (!this._asyncTimeoutSet)
				{
					if (this.Context != null)
					{
						PagesSection pages = RuntimeConfig.GetConfig(this.Context).Pages;
						if (pages != null)
						{
							this.AsyncTimeout = pages.AsyncTimeout;
						}
					}
					if (!this._asyncTimeoutSet)
					{
						this.AsyncTimeout = TimeSpan.FromSeconds((double)Page.DefaultAsyncTimeoutSeconds);
					}
				}
				return this._asyncTimeout;
			}
			set
			{
				if (value < TimeSpan.Zero)
				{
					throw new ArgumentException(SR.GetString("Page_Illegal_AsyncTimeout"), "AsyncTimeout");
				}
				this._asyncTimeout = value;
				this._asyncTimeoutSet = true;
			}
		}

		/// <summary>Sets the level of transaction support for the page.</summary>
		/// <returns>An integer that represents one of the <see cref="T:System.EnterpriseServices.TransactionOption" /> enumeration members.</returns>
		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06002147 RID: 8519 RVA: 0x0006BBA5 File Offset: 0x00069DA5
		// (set) Token: 0x06002146 RID: 8518 RVA: 0x0006BB9C File Offset: 0x00069D9C
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected int TransactionMode
		{
			get
			{
				return this._transactionMode;
			}
			set
			{
				this._transactionMode = value;
			}
		}

		/// <summary>Sets a value indicating whether the page can be executed on a single-threaded apartment (STA) thread.</summary>
		/// <returns>
		///     <see langword="true" /> if the page supports Active Server Pages (ASP) code; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x0006BBB6 File Offset: 0x00069DB6
		// (set) Token: 0x06002148 RID: 8520 RVA: 0x0006BBAD File Offset: 0x00069DAD
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected bool AspCompatMode
		{
			get
			{
				return this._aspCompatMode;
			}
			set
			{
				this._aspCompatMode = value;
			}
		}

		/// <summary>Sets a value indicating whether the page is processed synchronously or asynchronously.</summary>
		/// <returns>
		///     <see langword="true" /> if the page is processed asynchronously; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x0006BBC7 File Offset: 0x00069DC7
		// (set) Token: 0x0600214A RID: 8522 RVA: 0x0006BBBE File Offset: 0x00069DBE
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected bool AsyncMode
		{
			get
			{
				return this._asyncMode;
			}
			set
			{
				this._asyncMode = value;
			}
		}

		/// <summary>Sets a value indicating whether tracing is enabled for the <see cref="T:System.Web.UI.Page" /> object.</summary>
		/// <returns>
		///     <see langword="true" /> if tracing is enabled for the page; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x0600214D RID: 8525 RVA: 0x0006BBDD File Offset: 0x00069DDD
		// (set) Token: 0x0600214C RID: 8524 RVA: 0x0006BBCF File Offset: 0x00069DCF
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool TraceEnabled
		{
			get
			{
				return this.Trace.IsEnabled;
			}
			set
			{
				this.Trace.IsEnabled = value;
			}
		}

		/// <summary>Sets the mode in which trace statements are displayed on the page.</summary>
		/// <returns>One of the <see cref="T:System.Web.TraceMode" /> enumeration members.</returns>
		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x0006BBF8 File Offset: 0x00069DF8
		// (set) Token: 0x0600214E RID: 8526 RVA: 0x0006BBEA File Offset: 0x00069DEA
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TraceMode TraceModeValue
		{
			get
			{
				return this.Trace.TraceMode;
			}
			set
			{
				this.Trace.TraceMode = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether ASP.NET should check message authentication codes (MAC) in the page's view state when the page is posted back from the client.</summary>
		/// <returns>
		///     <see langword="true" /> if the view state should be MAC checked and encoded; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06002150 RID: 8528 RVA: 0x0006BC05 File Offset: 0x00069E05
		// (set) Token: 0x06002151 RID: 8529 RVA: 0x0006BC0D File Offset: 0x00069E0D
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool EnableViewStateMac
		{
			get
			{
				return this._enableViewStateMac;
			}
			set
			{
				if (!EnableViewStateMacRegistryHelper.EnforceViewStateMac)
				{
					this._enableViewStateMac = value;
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether smart navigation is enabled. This property is deprecated.</summary>
		/// <returns>
		///     <see langword="true" /> if smart navigation is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06002152 RID: 8530 RVA: 0x0006BC20 File Offset: 0x00069E20
		// (set) Token: 0x06002153 RID: 8531 RVA: 0x0006BC94 File Offset: 0x00069E94
		[Browsable(false)]
		[Filterable(false)]
		[Obsolete("The recommended alternative is Page.SetFocus and Page.MaintainScrollPositionOnPostBack. http://go.microsoft.com/fwlink/?linkid=14202")]
		public bool SmartNavigation
		{
			get
			{
				if (this._smartNavSupport == SmartNavigationSupport.NotDesiredOrSupported)
				{
					return false;
				}
				if (this._smartNavSupport == SmartNavigationSupport.Desired)
				{
					HttpContext httpContext = HttpContext.Current;
					if (httpContext == null)
					{
						return false;
					}
					HttpBrowserCapabilities browser = httpContext.Request.Browser;
					if (!string.Equals(browser.Browser, "ie", StringComparison.OrdinalIgnoreCase) || browser.MajorVersion < 6 || !browser.Win32)
					{
						this._smartNavSupport = SmartNavigationSupport.NotDesiredOrSupported;
					}
					else
					{
						this._smartNavSupport = SmartNavigationSupport.IE6OrNewer;
					}
				}
				return this._smartNavSupport > SmartNavigationSupport.NotDesiredOrSupported;
			}
			set
			{
				if (value)
				{
					this._smartNavSupport = SmartNavigationSupport.Desired;
					return;
				}
				this._smartNavSupport = SmartNavigationSupport.NotDesiredOrSupported;
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06002154 RID: 8532 RVA: 0x0006BCA8 File Offset: 0x00069EA8
		internal bool IsTransacted
		{
			get
			{
				return this._transactionMode != 0;
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06002155 RID: 8533 RVA: 0x0006BBB6 File Offset: 0x00069DB6
		internal bool IsInAspCompatMode
		{
			get
			{
				return this._aspCompatMode;
			}
		}

		/// <summary>Gets a value indicating whether the page is processed asynchronously.</summary>
		/// <returns>
		///     <see langword="true" /> if the page is in asynchronous mode; otherwise, <see langword="false" />;</returns>
		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x0006BBC7 File Offset: 0x00069DC7
		public bool IsAsync
		{
			get
			{
				return this._asyncMode;
			}
		}

		/// <summary>Occurs at the end of the load stage of the page's life cycle.</summary>
		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06002157 RID: 8535 RVA: 0x0006BCB3 File Offset: 0x00069EB3
		// (remove) Token: 0x06002158 RID: 8536 RVA: 0x0006BCC6 File Offset: 0x00069EC6
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler LoadComplete
		{
			add
			{
				base.Events.AddHandler(Page.EventLoadComplete, value);
			}
			remove
			{
				base.Events.RemoveHandler(Page.EventLoadComplete, value);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Page.LoadComplete" /> event at the end of the page load stage.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002159 RID: 8537 RVA: 0x0006BCDC File Offset: 0x00069EDC
		protected virtual void OnLoadComplete(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Page.EventLoadComplete];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Page.PreRenderComplete" /> event after the <see cref="M:System.Web.UI.Page.OnPreRenderComplete(System.EventArgs)" /> event and before the page is rendered.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x0600215A RID: 8538 RVA: 0x0006BD0C File Offset: 0x00069F0C
		protected virtual void OnPreRenderComplete(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Page.EventPreRenderComplete];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x0006BD3A File Offset: 0x00069F3A
		private void PerformPreRenderComplete()
		{
			this.OnPreRenderComplete(EventArgs.Empty);
		}

		/// <summary>Occurs before page initialization.</summary>
		// Token: 0x14000034 RID: 52
		// (add) Token: 0x0600215C RID: 8540 RVA: 0x0006BD47 File Offset: 0x00069F47
		// (remove) Token: 0x0600215D RID: 8541 RVA: 0x0006BD5A File Offset: 0x00069F5A
		public event EventHandler PreInit
		{
			add
			{
				base.Events.AddHandler(Page.EventPreInit, value);
			}
			remove
			{
				base.Events.RemoveHandler(Page.EventPreInit, value);
			}
		}

		/// <summary>Occurs before the page <see cref="E:System.Web.UI.Control.Load" /> event.</summary>
		// Token: 0x14000035 RID: 53
		// (add) Token: 0x0600215E RID: 8542 RVA: 0x0006BD6D File Offset: 0x00069F6D
		// (remove) Token: 0x0600215F RID: 8543 RVA: 0x0006BD80 File Offset: 0x00069F80
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler PreLoad
		{
			add
			{
				base.Events.AddHandler(Page.EventPreLoad, value);
			}
			remove
			{
				base.Events.RemoveHandler(Page.EventPreLoad, value);
			}
		}

		/// <summary>Occurs before the page content is rendered.</summary>
		// Token: 0x14000036 RID: 54
		// (add) Token: 0x06002160 RID: 8544 RVA: 0x0006BD93 File Offset: 0x00069F93
		// (remove) Token: 0x06002161 RID: 8545 RVA: 0x0006BDA6 File Offset: 0x00069FA6
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler PreRenderComplete
		{
			add
			{
				base.Events.AddHandler(Page.EventPreRenderComplete, value);
			}
			remove
			{
				base.Events.RemoveHandler(Page.EventPreRenderComplete, value);
			}
		}

		/// <summary>Initializes the control tree during page generation based on the declarative nature of the page. </summary>
		// Token: 0x06002162 RID: 8546 RVA: 0x0006BDB9 File Offset: 0x00069FB9
		protected override void FrameworkInitialize()
		{
			base.FrameworkInitialize();
			this.InitializeStyleSheet();
		}

		/// <summary>Sets the <see cref="P:System.Web.UI.Page.Culture" /> and <see cref="P:System.Web.UI.Page.UICulture" /> for the current thread of the page.</summary>
		// Token: 0x06002163 RID: 8547 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void InitializeCulture()
		{
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event to initialize the page.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002164 RID: 8548 RVA: 0x0006BDC7 File Offset: 0x00069FC7
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this._theme != null)
			{
				this._theme.SetStyleSheet();
			}
			if (this._styleSheet != null)
			{
				this._styleSheet.SetStyleSheet();
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Page.PreInit" /> event at the beginning of page initialization.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002165 RID: 8549 RVA: 0x0006BDF8 File Offset: 0x00069FF8
		protected virtual void OnPreInit(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Page.EventPreInit];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x0006BE26 File Offset: 0x0006A026
		private void PerformPreInit()
		{
			this.OnPreInit(EventArgs.Empty);
			this.InitializeThemes();
			this.ApplyMasterPage();
			this._preInitWorkComplete = true;
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x0006BE48 File Offset: 0x0006A048
		private async Task PerformPreInitAsync()
		{
			using (this.Context.SyncContext.AllowVoidAsyncOperationsBlock())
			{
				this.OnPreInit(EventArgs.Empty);
				await this.GetWaitForPreviousStepCompletionAwaitable();
			}
			IDisposable disposable = null;
			this.InitializeThemes();
			this.ApplyMasterPage();
			this._preInitWorkComplete = true;
		}

		/// <summary>Occurs when page initialization is complete.</summary>
		// Token: 0x14000037 RID: 55
		// (add) Token: 0x06002168 RID: 8552 RVA: 0x0006BE8B File Offset: 0x0006A08B
		// (remove) Token: 0x06002169 RID: 8553 RVA: 0x0006BE9E File Offset: 0x0006A09E
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler InitComplete
		{
			add
			{
				base.Events.AddHandler(Page.EventInitComplete, value);
			}
			remove
			{
				base.Events.RemoveHandler(Page.EventInitComplete, value);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Page.InitComplete" /> event after page initialization.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x0600216A RID: 8554 RVA: 0x0006BEB4 File Offset: 0x0006A0B4
		protected virtual void OnInitComplete(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Page.EventInitComplete];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Page.PreLoad" /> event after postback data is loaded into the page server controls but before the <see cref="M:System.Web.UI.Control.OnLoad(System.EventArgs)" /> event. </summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x0600216B RID: 8555 RVA: 0x0006BEE4 File Offset: 0x0006A0E4
		protected virtual void OnPreLoad(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Page.EventPreLoad];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Registers a control with the page as one requiring view-state encryption. </summary>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.UI.Page.RegisterRequiresViewStateEncryption" /> method must be called before or during the page <see langword="PreRender" />phase in the page life cycle. </exception>
		// Token: 0x0600216C RID: 8556 RVA: 0x0006BF12 File Offset: 0x0006A112
		public void RegisterRequiresViewStateEncryption()
		{
			if (base.ControlState >= ControlState.PreRendered)
			{
				throw new InvalidOperationException(SR.GetString("Too_late_for_RegisterRequiresViewStateEncryption"));
			}
			this._viewStateEncryptionRequested = true;
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x0006BF34 File Offset: 0x0006A134
		internal bool RequiresViewStateEncryptionInternal
		{
			get
			{
				return this.ViewStateEncryptionMode == ViewStateEncryptionMode.Always || (this._viewStateEncryptionRequested && this.ViewStateEncryptionMode == ViewStateEncryptionMode.Auto);
			}
		}

		/// <summary>Occurs after the page has completed saving all view state and control state information for the page and controls on the page.</summary>
		// Token: 0x14000038 RID: 56
		// (add) Token: 0x0600216E RID: 8558 RVA: 0x0006BF54 File Offset: 0x0006A154
		// (remove) Token: 0x0600216F RID: 8559 RVA: 0x0006BF67 File Offset: 0x0006A167
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler SaveStateComplete
		{
			add
			{
				base.Events.AddHandler(Page.EventSaveStateComplete, value);
			}
			remove
			{
				base.Events.RemoveHandler(Page.EventSaveStateComplete, value);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Page.SaveStateComplete" /> event after the page state has been saved to the persistence medium.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> object containing the event data.</param>
		// Token: 0x06002170 RID: 8560 RVA: 0x0006BF7C File Offset: 0x0006A17C
		protected virtual void OnSaveStateComplete(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Page.EventSaveStateComplete];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Sets the intrinsic server objects of the <see cref="T:System.Web.UI.Page" /> object, such as the <see cref="P:System.Web.UI.Page.Context" />, <see cref="P:System.Web.UI.Page.Request" />, <see cref="P:System.Web.UI.Page.Response" />, and <see cref="P:System.Web.UI.Page.Application" /> properties.</summary>
		/// <param name="context">An <see cref="T:System.Web.HttpContext" /> object that provides references to the intrinsic server objects (for example, <see cref="P:System.Web.HttpContext.Request" />, <see cref="P:System.Web.HttpContext.Response" />, and <see cref="P:System.Web.HttpContext.Session" />) used to service HTTP requests. </param>
		// Token: 0x06002171 RID: 8561 RVA: 0x0006BFAA File Offset: 0x0006A1AA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void ProcessRequest(HttpContext context)
		{
			if (HttpRuntime.NamedPermissionSet != null && !HttpRuntime.DisableProcessRequestInApplicationTrust)
			{
				if (!HttpRuntime.ProcessRequestInApplicationTrust)
				{
					this.ProcessRequestWithAssert(context);
					return;
				}
				if (base.NoCompile)
				{
					HttpRuntime.NamedPermissionSet.PermitOnly();
				}
			}
			this.ProcessRequestWithNoAssert(context);
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x0006BFE4 File Offset: 0x0006A1E4
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private void ProcessRequestWithAssert(HttpContext context)
		{
			this.ProcessRequestWithNoAssert(context);
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x0006BFED File Offset: 0x0006A1ED
		private void ProcessRequestWithNoAssert(HttpContext context)
		{
			this.SetIntrinsics(context);
			this.ProcessRequest();
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x0006BFFC File Offset: 0x0006A1FC
		[SecurityPermission(SecurityAction.Assert, ControlThread = true)]
		private void SetCultureWithAssert(Thread currentThread, CultureInfo currentCulture, CultureInfo currentUICulture)
		{
			this.SetCulture(currentThread, currentCulture, currentUICulture);
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x0006C007 File Offset: 0x0006A207
		private void SetCulture(Thread currentThread, CultureInfo currentCulture, CultureInfo currentUICulture)
		{
			currentThread.CurrentCulture = currentCulture;
			currentThread.CurrentUICulture = currentUICulture;
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x0006C018 File Offset: 0x0006A218
		private void ProcessRequest()
		{
			Thread currentThread = Thread.CurrentThread;
			CultureInfo currentCulture = currentThread.CurrentCulture;
			CultureInfo currentUICulture = currentThread.CurrentUICulture;
			try
			{
				this.ProcessRequest(true, true);
			}
			finally
			{
				this.RestoreCultures(currentThread, currentCulture, currentUICulture);
			}
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x0006C060 File Offset: 0x0006A260
		private void ProcessRequest(bool includeStagesBeforeAsyncPoint, bool includeStagesAfterAsyncPoint)
		{
			if (includeStagesBeforeAsyncPoint)
			{
				this.FrameworkInitialize();
				base.ControlState = ControlState.FrameworkInitialized;
			}
			bool flag = this.Context.WorkerRequest is IIS7WorkerRequest;
			try
			{
				try
				{
					if (this.IsTransacted)
					{
						this.ProcessRequestTransacted();
					}
					else
					{
						this.ProcessRequestMain(includeStagesBeforeAsyncPoint, includeStagesAfterAsyncPoint);
					}
					if (includeStagesAfterAsyncPoint)
					{
						flag = false;
						this.ProcessRequestEndTrace();
					}
				}
				catch (ThreadAbortException)
				{
					try
					{
						if (flag)
						{
							this.ProcessRequestEndTrace();
						}
					}
					catch
					{
					}
				}
				finally
				{
					if (includeStagesAfterAsyncPoint)
					{
						this.ProcessRequestCleanup();
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x0006C10C File Offset: 0x0006A30C
		private async Task ProcessRequestAsync(bool includeStagesBeforeAsyncPoint, bool includeStagesAfterAsyncPoint)
		{
			if (includeStagesBeforeAsyncPoint)
			{
				this.FrameworkInitialize();
				base.ControlState = ControlState.FrameworkInitialized;
			}
			bool needToCallEndTrace = this.Context.WorkerRequest is IIS7WorkerRequest;
			try
			{
				try
				{
					if (this.IsTransacted)
					{
						this.ProcessRequestTransacted();
					}
					else
					{
						await this.ProcessRequestMainAsync(includeStagesBeforeAsyncPoint, includeStagesAfterAsyncPoint).WithinCancellableCallback(this.Context);
					}
					if (includeStagesAfterAsyncPoint)
					{
						needToCallEndTrace = false;
						this.ProcessRequestEndTrace();
					}
				}
				catch (ThreadAbortException)
				{
					try
					{
						if (needToCallEndTrace)
						{
							this.ProcessRequestEndTrace();
						}
					}
					catch
					{
					}
				}
				finally
				{
					if (includeStagesAfterAsyncPoint)
					{
						this.ProcessRequestCleanup();
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x0006C15F File Offset: 0x0006A35F
		private void RestoreCultures(Thread currentThread, CultureInfo prevCulture, CultureInfo prevUICulture)
		{
			if (prevCulture != currentThread.CurrentCulture || prevUICulture != currentThread.CurrentUICulture)
			{
				if (HttpRuntime.IsFullTrust)
				{
					this.SetCulture(currentThread, prevCulture, prevUICulture);
					return;
				}
				this.SetCultureWithAssert(currentThread, prevCulture, prevUICulture);
			}
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x0006C190 File Offset: 0x0006A390
		private void ProcessRequestTransacted()
		{
			bool flag = false;
			TransactedCallback transactedCallback = new TransactedCallback(this.ProcessRequestMain);
			Transactions.InvokeTransacted(transactedCallback, (TransactionOption)this._transactionMode, ref flag);
			try
			{
				if (flag)
				{
					this.OnAbortTransaction(EventArgs.Empty);
					WebBaseEvent.RaiseSystemEvent(this, 2002);
				}
				else
				{
					this.OnCommitTransaction(EventArgs.Empty);
					WebBaseEvent.RaiseSystemEvent(this, 2001);
				}
				this.ValidateRawUrlIfRequired();
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch (Exception ex)
			{
				PerfCounters.IncrementCounter(AppPerfCounter.ERRORS_DURING_REQUEST);
				PerfCounters.IncrementCounter(AppPerfCounter.ERRORS_TOTAL);
				if (!this.HandleError(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x0006C230 File Offset: 0x0006A430
		private void ProcessRequestCleanup()
		{
			if (this._request == null)
			{
				return;
			}
			this._request = null;
			this._response = null;
			if (!this.IsCrossPagePostBack)
			{
				this.UnloadRecursive(true);
			}
			if (this.Context.TraceIsEnabled)
			{
				this.Trace.StopTracing();
			}
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x0006C270 File Offset: 0x0006A470
		private void ProcessRequestEndTrace()
		{
			if (this.Context.TraceIsEnabled)
			{
				this.Trace.EndRequest();
				if (this.Trace.PageOutput && !this.IsCallback && (this.ScriptManager == null || !this.ScriptManager.IsInAsyncPostBack))
				{
					this.Trace.Render(this.CreateHtmlTextWriter(this.Response.Output));
					this.Response.Cache.SetCacheability(HttpCacheability.NoCache);
				}
			}
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x0006C2EC File Offset: 0x0006A4EC
		internal void SetPreviousPage(Page previousPage)
		{
			this._previousPage = previousPage;
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x0006C2F5 File Offset: 0x0006A4F5
		private void ProcessRequestMain()
		{
			this.ProcessRequestMain(true, true);
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x0006C300 File Offset: 0x0006A500
		private void ProcessRequestMain(bool includeStagesBeforeAsyncPoint, bool includeStagesAfterAsyncPoint)
		{
			try
			{
				HttpContext context = this.Context;
				string text = null;
				if (includeStagesBeforeAsyncPoint)
				{
					if (this.IsInAspCompatMode)
					{
						AspCompatApplicationStep.OnPageStartSessionObjects();
					}
					if (this.PageAdapter != null)
					{
						this._requestValueCollection = this.PageAdapter.DeterminePostBackMode();
						if (this._requestValueCollection != null)
						{
							this._unvalidatedRequestValueCollection = this.PageAdapter.DeterminePostBackModeUnvalidated();
						}
					}
					else
					{
						this._requestValueCollection = this.DeterminePostBackMode();
						if (this._requestValueCollection != null)
						{
							this._unvalidatedRequestValueCollection = this.DeterminePostBackModeUnvalidated();
						}
					}
					string text2 = string.Empty;
					if (this.DetermineIsExportingWebPart())
					{
						if (!RuntimeConfig.GetAppConfig().WebParts.EnableExport)
						{
							throw new InvalidOperationException(SR.GetString("WebPartExportHandler_DisabledExportHandler"));
						}
						text = this.Request.QueryString["webPart"];
						if (string.IsNullOrEmpty(text))
						{
							throw new InvalidOperationException(SR.GetString("WebPartExportHandler_InvalidArgument"));
						}
						if (string.Equals(this.Request.QueryString["scope"], "shared", StringComparison.OrdinalIgnoreCase))
						{
							this._pageFlags.Set(4);
						}
						string text3 = this.Request.QueryString["query"];
						if (text3 == null)
						{
							text3 = string.Empty;
						}
						this.Request.QueryStringText = text3;
						context.Trace.IsEnabled = false;
					}
					if (this._requestValueCollection != null)
					{
						if (this._requestValueCollection["__VIEWSTATEENCRYPTED"] != null)
						{
							this.ContainsEncryptedViewState = true;
						}
						text2 = this._requestValueCollection["__CALLBACKID"];
						if (text2 != null && this._request.HttpVerb == HttpVerb.POST)
						{
							this._isCallback = true;
						}
						else if (!this.IsCrossPagePostBack)
						{
							VirtualPath virtualPath = null;
							if (this._requestValueCollection["__PREVIOUSPAGE"] != null)
							{
								try
								{
									virtualPath = VirtualPath.CreateNonRelativeAllowNull(Page.DecryptString(this._requestValueCollection["__PREVIOUSPAGE"], Purpose.WebForms_Page_PreviousPageID));
								}
								catch
								{
									this._pageFlags[8] = true;
								}
								if (virtualPath != null && virtualPath != this.Request.CurrentExecutionFilePathObject)
								{
									this._pageFlags[8] = true;
									this._previousPagePath = virtualPath;
								}
							}
						}
					}
					if (this.MaintainScrollPositionOnPostBack)
					{
						this.LoadScrollPosition();
					}
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin PreInit");
					}
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_PRE_INIT_ENTER, this._context.WorkerRequest);
					}
					this.PerformPreInit();
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_PRE_INIT_LEAVE, this._context.WorkerRequest);
					}
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End PreInit");
					}
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin Init");
					}
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_INIT_ENTER, this._context.WorkerRequest);
					}
					this.InitRecursive(null);
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_INIT_LEAVE, this._context.WorkerRequest);
					}
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End Init");
					}
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin InitComplete");
					}
					this.OnInitComplete(EventArgs.Empty);
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End InitComplete");
					}
					if (this.IsPostBack)
					{
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "Begin LoadState");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_VIEWSTATE_ENTER, this._context.WorkerRequest);
						}
						this.LoadAllState();
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_VIEWSTATE_LEAVE, this._context.WorkerRequest);
						}
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End LoadState");
							this.Trace.Write("aspx.page", "Begin ProcessPostData");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_POSTDATA_ENTER, this._context.WorkerRequest);
						}
						this.ProcessPostData(this._requestValueCollection, true);
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_POSTDATA_LEAVE, this._context.WorkerRequest);
						}
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End ProcessPostData");
						}
					}
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin PreLoad");
					}
					this.OnPreLoad(EventArgs.Empty);
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End PreLoad");
					}
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin Load");
					}
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_ENTER, this._context.WorkerRequest);
					}
					this.LoadRecursive();
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_LEAVE, this._context.WorkerRequest);
					}
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End Load");
					}
					if (this.IsPostBack)
					{
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "Begin ProcessPostData Second Try");
						}
						this.ProcessPostData(this._leftoverPostData, false);
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End ProcessPostData Second Try");
							this.Trace.Write("aspx.page", "Begin Raise ChangedEvents");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_POST_DATA_CHANGED_ENTER, this._context.WorkerRequest);
						}
						this.RaiseChangedEvents();
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_POST_DATA_CHANGED_LEAVE, this._context.WorkerRequest);
						}
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End Raise ChangedEvents");
							this.Trace.Write("aspx.page", "Begin Raise PostBackEvent");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_RAISE_POSTBACK_ENTER, this._context.WorkerRequest);
						}
						this.RaisePostBackEvent(this._requestValueCollection);
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_RAISE_POSTBACK_LEAVE, this._context.WorkerRequest);
						}
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End Raise PostBackEvent");
						}
					}
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin LoadComplete");
					}
					this.OnLoadComplete(EventArgs.Empty);
					if (context.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End LoadComplete");
					}
					if (this.IsPostBack && this.IsCallback)
					{
						this.PrepareCallback(text2);
					}
					else if (!this.IsCrossPagePostBack)
					{
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "Begin PreRender");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_PRE_RENDER_ENTER, this._context.WorkerRequest);
						}
						this.PreRenderRecursiveInternal();
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_PRE_RENDER_LEAVE, this._context.WorkerRequest);
						}
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End PreRender");
						}
					}
				}
				if (this._legacyAsyncInfo == null || this._legacyAsyncInfo.CallerIsBlocking)
				{
					this.ExecuteRegisteredAsyncTasks();
				}
				this.ValidateRawUrlIfRequired();
				if (includeStagesAfterAsyncPoint)
				{
					if (this.IsCallback)
					{
						this.RenderCallback();
					}
					else if (!this.IsCrossPagePostBack)
					{
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "Begin PreRenderComplete");
						}
						this.PerformPreRenderComplete();
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End PreRenderComplete");
						}
						if (context.TraceIsEnabled)
						{
							this.BuildPageProfileTree(this.EnableViewState);
							this.Trace.Write("aspx.page", "Begin SaveState");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_SAVE_VIEWSTATE_ENTER, this._context.WorkerRequest);
						}
						this.SaveAllState();
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_SAVE_VIEWSTATE_LEAVE, this._context.WorkerRequest);
						}
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End SaveState");
							this.Trace.Write("aspx.page", "Begin SaveStateComplete");
						}
						this.OnSaveStateComplete(EventArgs.Empty);
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End SaveStateComplete");
							this.Trace.Write("aspx.page", "Begin Render");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_RENDER_ENTER, this._context.WorkerRequest);
						}
						if (text != null)
						{
							this.ExportWebPart(text);
						}
						else
						{
							this.RenderControl(this.CreateHtmlTextWriter(this.Response.Output));
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_RENDER_LEAVE, this._context.WorkerRequest);
						}
						if (context.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End Render");
						}
						this.CheckRemainingAsyncTasks(false);
					}
				}
			}
			catch (ThreadAbortException ex)
			{
				HttpApplication.CancelModuleException ex2 = ex.ExceptionState as HttpApplication.CancelModuleException;
				if (!includeStagesBeforeAsyncPoint || !includeStagesAfterAsyncPoint || this._context.Handler != this || this._context.ApplicationInstance == null || ex2 == null || ex2.Timeout)
				{
					this.CheckRemainingAsyncTasks(true);
					throw;
				}
				this._context.ApplicationInstance.CompleteRequest();
				Page.ThreadResetAbortWithAssert();
			}
			catch (ConfigurationException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				PerfCounters.IncrementCounter(AppPerfCounter.ERRORS_DURING_REQUEST);
				PerfCounters.IncrementCounter(AppPerfCounter.ERRORS_TOTAL);
				if (!this.HandleError(ex3))
				{
					throw;
				}
			}
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x0006CCDC File Offset: 0x0006AEDC
		private async Task ProcessRequestMainAsync(bool includeStagesBeforeAsyncPoint, bool includeStagesAfterAsyncPoint)
		{
			try
			{
				HttpContext con = this.Context;
				string exportedWebPartID = null;
				if (includeStagesBeforeAsyncPoint)
				{
					if (this.IsInAspCompatMode)
					{
						AspCompatApplicationStep.OnPageStartSessionObjects();
					}
					if (this.PageAdapter != null)
					{
						this._requestValueCollection = this.PageAdapter.DeterminePostBackMode();
						if (this._requestValueCollection != null)
						{
							this._unvalidatedRequestValueCollection = this.PageAdapter.DeterminePostBackModeUnvalidated();
						}
					}
					else
					{
						this._requestValueCollection = this.DeterminePostBackMode();
						if (this._requestValueCollection != null)
						{
							this._unvalidatedRequestValueCollection = this.DeterminePostBackModeUnvalidated();
						}
					}
					string callbackControlId = string.Empty;
					if (this.DetermineIsExportingWebPart())
					{
						if (!RuntimeConfig.GetAppConfig().WebParts.EnableExport)
						{
							throw new InvalidOperationException(SR.GetString("WebPartExportHandler_DisabledExportHandler"));
						}
						exportedWebPartID = this.Request.QueryString["webPart"];
						if (string.IsNullOrEmpty(exportedWebPartID))
						{
							throw new InvalidOperationException(SR.GetString("WebPartExportHandler_InvalidArgument"));
						}
						if (string.Equals(this.Request.QueryString["scope"], "shared", StringComparison.OrdinalIgnoreCase))
						{
							this._pageFlags.Set(4);
						}
						string text = this.Request.QueryString["query"];
						if (text == null)
						{
							text = string.Empty;
						}
						this.Request.QueryStringText = text;
						con.Trace.IsEnabled = false;
					}
					if (this._requestValueCollection != null)
					{
						if (this._requestValueCollection["__VIEWSTATEENCRYPTED"] != null)
						{
							this.ContainsEncryptedViewState = true;
						}
						callbackControlId = this._requestValueCollection["__CALLBACKID"];
						if (callbackControlId != null && this._request.HttpVerb == HttpVerb.POST)
						{
							this._isCallback = true;
						}
						else if (!this.IsCrossPagePostBack)
						{
							VirtualPath virtualPath = null;
							if (this._requestValueCollection["__PREVIOUSPAGE"] != null)
							{
								try
								{
									virtualPath = VirtualPath.CreateNonRelativeAllowNull(Page.DecryptString(this._requestValueCollection["__PREVIOUSPAGE"], Purpose.WebForms_Page_PreviousPageID));
								}
								catch
								{
									this._pageFlags[8] = true;
								}
								if (virtualPath != null && virtualPath != this.Request.CurrentExecutionFilePathObject)
								{
									this._pageFlags[8] = true;
									this._previousPagePath = virtualPath;
								}
							}
						}
					}
					if (this.MaintainScrollPositionOnPostBack)
					{
						this.LoadScrollPosition();
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin PreInit");
					}
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_PRE_INIT_ENTER, this._context.WorkerRequest);
					}
					await this.PerformPreInitAsync().WithinCancellableCallback(con);
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_PRE_INIT_LEAVE, this._context.WorkerRequest);
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End PreInit");
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin Init");
					}
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_INIT_ENTER, this._context.WorkerRequest);
					}
					Task task = base.InitRecursiveAsync(null, this);
					await task.WithinCancellableCallback(con);
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_INIT_LEAVE, this._context.WorkerRequest);
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End Init");
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin InitComplete");
					}
					using (con.SyncContext.AllowVoidAsyncOperationsBlock())
					{
						this.OnInitComplete(EventArgs.Empty);
						await this.GetWaitForPreviousStepCompletionAwaitable();
					}
					IDisposable disposable = null;
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End InitComplete");
					}
					if (this.IsPostBack)
					{
						if (con.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "Begin LoadState");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_VIEWSTATE_ENTER, this._context.WorkerRequest);
						}
						this.LoadAllState();
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_VIEWSTATE_LEAVE, this._context.WorkerRequest);
						}
						if (con.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End LoadState");
							this.Trace.Write("aspx.page", "Begin ProcessPostData");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_POSTDATA_ENTER, this._context.WorkerRequest);
						}
						if (AppSettings.EnableAsyncModelBinding)
						{
							await this.ProcessPostDataAsync(this._requestValueCollection, true).WithinCancellableCallback(con);
						}
						else
						{
							this.ProcessPostData(this._requestValueCollection, true);
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_POSTDATA_LEAVE, this._context.WorkerRequest);
						}
						if (con.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End ProcessPostData");
						}
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin PreLoad");
					}
					using (con.SyncContext.AllowVoidAsyncOperationsBlock())
					{
						this.OnPreLoad(EventArgs.Empty);
						await this.GetWaitForPreviousStepCompletionAwaitable();
					}
					disposable = null;
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End PreLoad");
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin Load");
					}
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_ENTER, this._context.WorkerRequest);
					}
					await base.LoadRecursiveAsync(this).WithinCancellableCallback(con);
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_LOAD_LEAVE, this._context.WorkerRequest);
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End Load");
					}
					if (this.IsPostBack)
					{
						if (con.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "Begin ProcessPostData Second Try");
						}
						if (AppSettings.EnableAsyncModelBinding)
						{
							await this.ProcessPostDataAsync(this._leftoverPostData, false).WithinCancellableCallback(con);
						}
						else
						{
							this.ProcessPostData(this._leftoverPostData, false);
						}
						if (con.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End ProcessPostData Second Try");
							this.Trace.Write("aspx.page", "Begin Raise ChangedEvents");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_POST_DATA_CHANGED_ENTER, this._context.WorkerRequest);
						}
						await this.RaiseChangedEventsAsync().WithinCancellableCallback(con);
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_POST_DATA_CHANGED_LEAVE, this._context.WorkerRequest);
						}
						if (con.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End Raise ChangedEvents");
							this.Trace.Write("aspx.page", "Begin Raise PostBackEvent");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_RAISE_POSTBACK_ENTER, this._context.WorkerRequest);
						}
						using (con.SyncContext.AllowVoidAsyncOperationsBlock())
						{
							this.RaisePostBackEvent(this._requestValueCollection);
							await this.GetWaitForPreviousStepCompletionAwaitable();
						}
						disposable = null;
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_RAISE_POSTBACK_LEAVE, this._context.WorkerRequest);
						}
						if (con.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End Raise PostBackEvent");
						}
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin LoadComplete");
					}
					using (con.SyncContext.AllowVoidAsyncOperationsBlock())
					{
						this.OnLoadComplete(EventArgs.Empty);
						await this.GetWaitForPreviousStepCompletionAwaitable();
					}
					disposable = null;
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End LoadComplete");
					}
					if (this.IsPostBack && this.IsCallback)
					{
						await this.PrepareCallbackAsync(callbackControlId).WithinCancellableCallback(con);
					}
					else if (!this.IsCrossPagePostBack)
					{
						if (con.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "Begin PreRender");
						}
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_PRE_RENDER_ENTER, this._context.WorkerRequest);
						}
						await base.PreRenderRecursiveInternalAsync(this).WithinCancellableCallback(con);
						if (EtwTrace.IsTraceEnabled(5, 4))
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_PRE_RENDER_LEAVE, this._context.WorkerRequest);
						}
						if (con.TraceIsEnabled)
						{
							this.Trace.Write("aspx.page", "End PreRender");
						}
					}
					callbackControlId = null;
				}
				if (this._legacyAsyncInfo == null || this._legacyAsyncInfo.CallerIsBlocking)
				{
					this.ExecuteRegisteredAsyncTasks();
				}
				this.ValidateRawUrlIfRequired();
				if (includeStagesAfterAsyncPoint)
				{
					if (this.IsCallback)
					{
						this.RenderCallback();
						return;
					}
					if (this.IsCrossPagePostBack)
					{
						return;
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "Begin PreRenderComplete");
					}
					this.PerformPreRenderComplete();
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End PreRenderComplete");
					}
					if (con.TraceIsEnabled)
					{
						this.BuildPageProfileTree(this.EnableViewState);
						this.Trace.Write("aspx.page", "Begin SaveState");
					}
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_SAVE_VIEWSTATE_ENTER, this._context.WorkerRequest);
					}
					this.SaveAllState();
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_SAVE_VIEWSTATE_LEAVE, this._context.WorkerRequest);
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End SaveState");
						this.Trace.Write("aspx.page", "Begin SaveStateComplete");
					}
					this.OnSaveStateComplete(EventArgs.Empty);
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End SaveStateComplete");
						this.Trace.Write("aspx.page", "Begin Render");
					}
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_RENDER_ENTER, this._context.WorkerRequest);
					}
					if (exportedWebPartID != null)
					{
						this.ExportWebPart(exportedWebPartID);
					}
					else
					{
						this.RenderControl(this.CreateHtmlTextWriter(this.Response.Output));
					}
					if (EtwTrace.IsTraceEnabled(5, 4))
					{
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_PAGE_RENDER_LEAVE, this._context.WorkerRequest);
					}
					if (con.TraceIsEnabled)
					{
						this.Trace.Write("aspx.page", "End Render");
					}
					this.CheckRemainingAsyncTasks(false);
				}
				con = null;
				exportedWebPartID = null;
			}
			catch (ThreadAbortException ex)
			{
				HttpApplication.CancelModuleException ex2 = ex.ExceptionState as HttpApplication.CancelModuleException;
				if (!includeStagesBeforeAsyncPoint || !includeStagesAfterAsyncPoint || this._context.Handler != this || this._context.ApplicationInstance == null || ex2 == null || ex2.Timeout)
				{
					this.CheckRemainingAsyncTasks(true);
					throw;
				}
				this._context.ApplicationInstance.CompleteRequest();
				Page.ThreadResetAbortWithAssert();
			}
			catch (ConfigurationException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				PerfCounters.IncrementCounter(AppPerfCounter.ERRORS_DURING_REQUEST);
				PerfCounters.IncrementCounter(AppPerfCounter.ERRORS_TOTAL);
				if (!this.HandleError(ex3))
				{
					throw;
				}
			}
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x0006CD30 File Offset: 0x0006AF30
		internal WithinCancellableCallbackTaskAwaitable GetWaitForPreviousStepCompletionAwaitable()
		{
			AspNetSynchronizationContext aspNetSynchronizationContext = SynchronizationContext.Current as AspNetSynchronizationContext;
			if (aspNetSynchronizationContext != null)
			{
				return aspNetSynchronizationContext.WaitForPendingOperationsAsync().WithinCancellableCallback(this.Context);
			}
			return WithinCancellableCallbackTaskAwaitable.Completed;
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x0006CD62 File Offset: 0x0006AF62
		private void BuildPageProfileTree(bool enableViewState)
		{
			if (!this._profileTreeBuilt)
			{
				this._profileTreeBuilt = true;
				base.BuildProfileTree("ROOT", enableViewState);
			}
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x0006CD80 File Offset: 0x0006AF80
		private void ExportWebPart(string exportedWebPartID)
		{
			WebPart webPart = null;
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(this);
			if (currentWebPartManager != null)
			{
				webPart = currentWebPartManager.WebParts[exportedWebPartID];
			}
			if (webPart == null || webPart.IsClosed || webPart is ProxyWebPart)
			{
				this.Response.Redirect(this.Request.RawUrl, false);
				return;
			}
			this.Response.Cache.SetCacheability(HttpCacheability.NoCache);
			this.Response.Expires = 0;
			this.Response.ContentType = "application/mswebpart";
			string text = webPart.DisplayTitle;
			if (string.IsNullOrEmpty(text))
			{
				text = SR.GetString("Part_Untitled");
			}
			NonWordRegex nonWordRegex = new NonWordRegex();
			this.Response.AddHeader("content-disposition", "attachment; filename=" + nonWordRegex.Replace(text, "") + ".WebPart");
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(this.Response.Output))
			{
				xmlTextWriter.Formatting = Formatting.Indented;
				xmlTextWriter.WriteStartDocument();
				currentWebPartManager.ExportWebPart(webPart, xmlTextWriter);
				xmlTextWriter.WriteEndDocument();
			}
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x0006CE98 File Offset: 0x0006B098
		private void InitializeWriter(HtmlTextWriter writer)
		{
			Html32TextWriter html32TextWriter = writer as Html32TextWriter;
			if (html32TextWriter != null && this.Request.Browser != null)
			{
				html32TextWriter.ShouldPerformDivTableSubstitution = this.Request.Browser.Tables;
			}
		}

		/// <summary>Initializes the <see cref="T:System.Web.UI.HtmlTextWriter" /> object and calls on the child controls of the <see cref="T:System.Web.UI.Page" /> to render.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the page content.</param>
		// Token: 0x06002185 RID: 8581 RVA: 0x0006CED2 File Offset: 0x0006B0D2
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.InitializeWriter(writer);
			base.Render(writer);
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x0006CEE4 File Offset: 0x0006B0E4
		private void PrepareCallback(string callbackControlID)
		{
			this.Response.Cache.SetNoStore();
			try
			{
				string text = this._requestValueCollection["__CALLBACKPARAM"];
				this._callbackControl = this.FindControl(callbackControlID) as ICallbackEventHandler;
				if (this._callbackControl == null)
				{
					throw new InvalidOperationException(SR.GetString("Page_CallBackTargetInvalid", new object[] { callbackControlID }));
				}
				this._callbackControl.RaiseCallbackEvent(text);
			}
			catch (Exception ex)
			{
				this.Response.Clear();
				this.Response.Write('e');
				if (this.Context.IsCustomErrorEnabled)
				{
					this.Response.Write(SR.GetString("Page_CallBackError"));
				}
				else
				{
					bool flag = !string.IsNullOrEmpty(this._requestValueCollection["__CALLBACKLOADSCRIPT"]);
					this.Response.Write(flag ? Util.QuoteJScriptString(HttpUtility.HtmlEncode(ex.Message)) : HttpUtility.HtmlEncode(ex.Message));
				}
			}
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x0006CFEC File Offset: 0x0006B1EC
		private async Task PrepareCallbackAsync(string callbackControlID)
		{
			this.Response.Cache.SetNoStore();
			try
			{
				string text = this._requestValueCollection["__CALLBACKPARAM"];
				this._callbackControl = this.FindControl(callbackControlID) as ICallbackEventHandler;
				if (this._callbackControl == null)
				{
					throw new InvalidOperationException(SR.GetString("Page_CallBackTargetInvalid", new object[] { callbackControlID }));
				}
				using (this.Context.SyncContext.AllowVoidAsyncOperationsBlock())
				{
					this._callbackControl.RaiseCallbackEvent(text);
					await this.GetWaitForPreviousStepCompletionAwaitable();
				}
				IDisposable disposable = null;
			}
			catch (Exception ex)
			{
				this.Response.Clear();
				this.Response.Write('e');
				if (this.Context.IsCustomErrorEnabled)
				{
					this.Response.Write(SR.GetString("Page_CallBackError"));
				}
				else
				{
					bool flag = !string.IsNullOrEmpty(this._requestValueCollection["__CALLBACKLOADSCRIPT"]);
					this.Response.Write(flag ? Util.QuoteJScriptString(HttpUtility.HtmlEncode(ex.Message)) : HttpUtility.HtmlEncode(ex.Message));
				}
			}
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x0006D038 File Offset: 0x0006B238
		private void RenderCallback()
		{
			bool flag = !string.IsNullOrEmpty(this._requestValueCollection["__CALLBACKLOADSCRIPT"]);
			try
			{
				string text = null;
				if (flag)
				{
					text = this._requestValueCollection["__CALLBACKINDEX"];
					if (string.IsNullOrEmpty(text))
					{
						throw new HttpException(SR.GetString("Page_CallBackInvalid"));
					}
					foreach (char c in text)
					{
						if (c < '0' || c > '9')
						{
							throw new HttpException(SR.GetString("Page_CallBackInvalid"));
						}
					}
					this.Response.Write("<script>parent.__pendingCallbacks[");
					this.Response.Write(text);
					this.Response.Write("].xmlRequest.responseText=\"");
				}
				if (this._callbackControl != null)
				{
					string callbackResult = this._callbackControl.GetCallbackResult();
					if (this.EnableEventValidation)
					{
						string eventValidationFieldValue = this.ClientScript.GetEventValidationFieldValue();
						this.Response.Write(eventValidationFieldValue.Length.ToString(CultureInfo.InvariantCulture));
						this.Response.Write('|');
						this.Response.Write(eventValidationFieldValue);
					}
					else
					{
						this.Response.Write('s');
					}
					this.Response.Write(flag ? Util.QuoteJScriptString(callbackResult) : callbackResult);
				}
				if (flag)
				{
					this.Response.Write("\";parent.__pendingCallbacks[");
					this.Response.Write(text);
					this.Response.Write("].xmlRequest.readyState=4;parent.WebForm_CallbackComplete();</script>");
				}
			}
			catch (Exception ex)
			{
				this.Response.Clear();
				this.Response.Write('e');
				if (this.Context.IsCustomErrorEnabled)
				{
					this.Response.Write(SR.GetString("Page_CallBackError"));
				}
				else
				{
					this.Response.Write(flag ? Util.QuoteJScriptString(HttpUtility.HtmlEncode(ex.Message)) : HttpUtility.HtmlEncode(ex.Message));
				}
			}
		}

		// Token: 0x06002189 RID: 8585 RVA: 0x0006D238 File Offset: 0x0006B438
		private bool RenderDivAroundHiddenInputs(HtmlTextWriter writer)
		{
			return writer.RenderDivAroundHiddenInputs && (!base.EnableLegacyRendering || this.RenderingCompatibility >= VersionUtil.Framework40);
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x0006D25E File Offset: 0x0006B45E
		internal void SetForm(HtmlForm form)
		{
			this._form = form;
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x0006D267 File Offset: 0x0006B467
		internal void SetPostFormRenderDelegate(RenderMethod renderMethod)
		{
			this._postFormRenderDelegate = renderMethod;
		}

		/// <summary>Gets the HTML form for the page.</summary>
		/// <returns>The <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> object associated with the page.</returns>
		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x0600218C RID: 8588 RVA: 0x0006D270 File Offset: 0x0006B470
		public HtmlForm Form
		{
			get
			{
				return this._form;
			}
		}

		/// <summary>Causes page view state to be persisted, if called.</summary>
		// Token: 0x0600218D RID: 8589 RVA: 0x0006D278 File Offset: 0x0006B478
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void RegisterViewStateHandler()
		{
			this._needToPersistViewState = true;
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x0006D284 File Offset: 0x0006B484
		private void SaveAllState()
		{
			if (!this._needToPersistViewState)
			{
				return;
			}
			Pair pair = new Pair();
			IDictionary dictionary = null;
			if (this._registeredControlsRequiringControlState != null && this._registeredControlsRequiringControlState.Count > 0)
			{
				dictionary = new HybridDictionary(this._registeredControlsRequiringControlState.Count + 1);
				foreach (object obj in ((IEnumerable)this._registeredControlsRequiringControlState))
				{
					Control control = (Control)obj;
					object obj2 = control.SaveControlStateInternal();
					if (dictionary[control.UniqueID] == null && obj2 != null)
					{
						dictionary.Add(control.UniqueID, obj2);
					}
				}
			}
			if (this._registeredControlsThatRequirePostBack != null && this._registeredControlsThatRequirePostBack.Count > 0)
			{
				if (dictionary == null)
				{
					dictionary = new HybridDictionary();
				}
				dictionary.Add("__ControlsRequirePostBackKey__", this._registeredControlsThatRequirePostBack);
			}
			if (dictionary != null && dictionary.Count > 0)
			{
				pair.First = dictionary;
			}
			ViewStateMode viewStateMode = this.ViewStateMode;
			if (viewStateMode == ViewStateMode.Inherit)
			{
				viewStateMode = ViewStateMode.Enabled;
			}
			Pair pair2 = new Pair(this.GetTypeHashCode().ToString(NumberFormatInfo.InvariantInfo), base.SaveViewStateRecursive(viewStateMode));
			if (this.Context.TraceIsEnabled)
			{
				int num = 0;
				if (pair2.Second is Pair)
				{
					num = base.EstimateStateSize(((Pair)pair2.Second).First);
				}
				else if (pair2.Second is Triplet)
				{
					num = base.EstimateStateSize(((Triplet)pair2.Second).First);
				}
				this.Trace.AddControlStateSize(this.UniqueID, num, (dictionary == null) ? 0 : base.EstimateStateSize(dictionary[this.UniqueID]));
			}
			pair.Second = pair2;
			this.SavePageStateToPersistenceMedium(pair);
		}

		/// <summary>Saves any view-state and control-state information for the page.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> in which to store the view-state information. </param>
		// Token: 0x0600218F RID: 8591 RVA: 0x0006D44C File Offset: 0x0006B64C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected internal virtual void SavePageStateToPersistenceMedium(object state)
		{
			PageStatePersister pageStatePersister = this.PageStatePersister;
			if (state is Pair)
			{
				Pair pair = (Pair)state;
				pageStatePersister.ControlState = pair.First;
				pageStatePersister.ViewState = pair.Second;
			}
			else
			{
				pageStatePersister.ViewState = state;
			}
			pageStatePersister.Save();
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x0006D496 File Offset: 0x0006B696
		private void SetIntrinsics(HttpContext context)
		{
			this.SetIntrinsics(context, false);
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x0006D4A0 File Offset: 0x0006B6A0
		private void SetIntrinsics(HttpContext context, bool allowAsync)
		{
			this._context = context;
			this._request = context.Request;
			this._response = context.Response;
			this._application = context.Application;
			this._cache = context.Cache;
			if (!allowAsync && this._context != null && this._context.ApplicationInstance != null)
			{
				this._context.SyncContext.Disable();
			}
			if (!string.IsNullOrEmpty(this._clientTarget))
			{
				this._request.ClientTarget = this._clientTarget;
			}
			HttpCapabilitiesBase browser = this._request.Browser;
			if (browser != null)
			{
				this._response.ContentType = browser.PreferredRenderingMime;
				string preferredResponseEncoding = browser.PreferredResponseEncoding;
				string preferredRequestEncoding = browser.PreferredRequestEncoding;
				if (!string.IsNullOrEmpty(preferredResponseEncoding))
				{
					this._response.ContentEncoding = Encoding.GetEncoding(preferredResponseEncoding);
				}
				if (!string.IsNullOrEmpty(preferredRequestEncoding))
				{
					this._request.ContentEncoding = Encoding.GetEncoding(preferredRequestEncoding);
				}
			}
			base.HookUpAutomaticHandlers();
		}

		// Token: 0x06002192 RID: 8594 RVA: 0x0006D590 File Offset: 0x0006B790
		internal void SetHeader(HtmlHead header)
		{
			this._header = header;
			if (!string.IsNullOrEmpty(this._titleToBeSet))
			{
				if (this._header == null)
				{
					throw new InvalidOperationException(SR.GetString("Page_Title_Requires_Head"));
				}
				this.Title = this._titleToBeSet;
				this._titleToBeSet = null;
			}
			if (!string.IsNullOrEmpty(this._descriptionToBeSet))
			{
				if (this._header == null)
				{
					throw new InvalidOperationException(SR.GetString("Page_Description_Requires_Head"));
				}
				this.MetaDescription = this._descriptionToBeSet;
				this._descriptionToBeSet = null;
			}
			if (!string.IsNullOrEmpty(this._keywordsToBeSet))
			{
				if (this._header == null)
				{
					throw new InvalidOperationException(SR.GetString("Page_Description_Requires_Head"));
				}
				this.MetaKeywords = this._keywordsToBeSet;
				this._keywordsToBeSet = null;
			}
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x0006D64C File Offset: 0x0006B84C
		internal override void UnloadRecursive(bool dispose)
		{
			base.UnloadRecursive(dispose);
			if (this._previousPage != null && this._previousPage.IsCrossPagePostBack)
			{
				this._previousPage.UnloadRecursive(dispose);
			}
		}

		/// <summary>Initiates a request for Active Server Page (ASP) resources. This method is provided for compatibility with legacy ASP applications.</summary>
		/// <param name="context">An <see cref="T:System.Web.HttpContext" /> with information about the current request. </param>
		/// <param name="cb">The callback method. </param>
		/// <param name="extraData">Any extra data needed to process the request in the same manner as an ASP request. </param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> object.</returns>
		// Token: 0x06002194 RID: 8596 RVA: 0x0006D676 File Offset: 0x0006B876
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected IAsyncResult AspCompatBeginProcessRequest(HttpContext context, AsyncCallback cb, object extraData)
		{
			this.SetIntrinsics(context);
			this._aspCompatStep = new AspCompatApplicationStep(context, new AspCompatCallback(this.ProcessRequest));
			return this._aspCompatStep.BeginAspCompatExecution(cb, extraData);
		}

		/// <summary>Terminates a request for Active Server Page (ASP) resources. This method is provided for compatibility with legacy ASP applications.</summary>
		/// <param name="result">The ASP page generated by the request. </param>
		// Token: 0x06002195 RID: 8597 RVA: 0x0006D6A4 File Offset: 0x0006B8A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void AspCompatEndProcessRequest(IAsyncResult result)
		{
			this._aspCompatStep.EndAspCompatExecution(result);
		}

		/// <summary>Starts the execution of an asynchronous task.</summary>
		/// <exception cref="T:System.Web.HttpException">There is an exception in the asynchronous task.</exception>
		// Token: 0x06002196 RID: 8598 RVA: 0x0006D6B4 File Offset: 0x0006B8B4
		public void ExecuteRegisteredAsyncTasks()
		{
			if (this._legacyAsyncTaskManager == null)
			{
				return;
			}
			if (this._legacyAsyncTaskManager.TaskExecutionInProgress)
			{
				return;
			}
			HttpAsyncResult httpAsyncResult = this._legacyAsyncTaskManager.ExecuteTasks(null, null);
			if (httpAsyncResult.Error != null)
			{
				throw new HttpException(null, httpAsyncResult.Error);
			}
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x0006D6FC File Offset: 0x0006B8FC
		private void CheckRemainingAsyncTasks(bool isThreadAbort)
		{
			if (this._legacyAsyncTaskManager != null)
			{
				this._legacyAsyncTaskManager.DisposeTimer();
				if (isThreadAbort)
				{
					this._legacyAsyncTaskManager.CompleteAllTasksNow(true);
					return;
				}
				if (!this._legacyAsyncTaskManager.FailedToStartTasks && this._legacyAsyncTaskManager.AnyTasksRemain)
				{
					throw new HttpException(SR.GetString("Registered_async_tasks_remain"));
				}
			}
		}

		/// <summary>Registers a new asynchronous task with the page.</summary>
		/// <param name="task">A <see cref="T:System.Web.UI.PageAsyncTask" /> that defines the asynchronous task.</param>
		/// <exception cref="T:System.ArgumentNullException">The asynchronous task is <see langword="null" />. </exception>
		// Token: 0x06002198 RID: 8600 RVA: 0x0006D758 File Offset: 0x0006B958
		public void RegisterAsyncTask(PageAsyncTask task)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			if (SynchronizationContextUtil.CurrentMode == SynchronizationContextMode.Legacy)
			{
				if (this._legacyAsyncTaskManager == null)
				{
					this._legacyAsyncTaskManager = new LegacyPageAsyncTaskManager(this);
				}
				LegacyPageAsyncTask legacyPageAsyncTask = new LegacyPageAsyncTask(task.BeginHandler, task.EndHandler, task.TimeoutHandler, task.State, task.ExecuteInParallel);
				this._legacyAsyncTaskManager.AddTask(legacyPageAsyncTask);
				return;
			}
			if (!(this is IHttpAsyncHandler))
			{
				throw new InvalidOperationException(SR.GetString("Async_required"));
			}
			if (this._asyncTaskManager == null)
			{
				this._asyncTaskManager = new PageAsyncTaskManager();
			}
			IPageAsyncTask pageAsyncTask2;
			if (task.TaskHandler == null)
			{
				IPageAsyncTask pageAsyncTask = new PageAsyncTaskApm(task.BeginHandler, task.EndHandler, task.State);
				pageAsyncTask2 = pageAsyncTask;
			}
			else
			{
				IPageAsyncTask pageAsyncTask = new PageAsyncTaskTap(task.TaskHandler);
				pageAsyncTask2 = pageAsyncTask;
			}
			IPageAsyncTask pageAsyncTask3 = pageAsyncTask2;
			this._asyncTaskManager.EnqueueTask(pageAsyncTask3);
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x0006D828 File Offset: 0x0006BA28
		private void AsyncPageProcessRequestBeforeAsyncPointCancellableCallback(object state)
		{
			this.ProcessRequest(true, false);
		}

		/// <summary>Begins processing an asynchronous page request.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> for the request.</param>
		/// <param name="callback">The callback method to notify when the process is complete.</param>
		/// <param name="extraData">State data for the asynchronous method.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous request.</returns>
		// Token: 0x0600219A RID: 8602 RVA: 0x0006D834 File Offset: 0x0006BA34
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected IAsyncResult AsyncPageBeginProcessRequest(HttpContext context, AsyncCallback callback, object extraData)
		{
			if (SynchronizationContextUtil.CurrentMode == SynchronizationContextMode.Legacy)
			{
				return this.LegacyAsyncPageBeginProcessRequest(context, callback, extraData);
			}
			return TaskAsyncHelper.BeginTask(() => this.ProcessRequestAsync(context), callback, extraData);
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x0006D880 File Offset: 0x0006BA80
		internal CancellationTokenSource CreateCancellationTokenFromAsyncTimeout()
		{
			TimeSpan asyncTimeout = this.AsyncTimeout;
			if (!(asyncTimeout <= Page._maxAsyncTimeout))
			{
				return new CancellationTokenSource();
			}
			return new CancellationTokenSource(asyncTimeout);
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x0006D8B0 File Offset: 0x0006BAB0
		private async Task ProcessRequestAsync(HttpContext context)
		{
			context.SyncContext.ProhibitVoidAsyncOperations();
			this.SetIntrinsics(context, true);
			if (this._asyncTaskManager == null)
			{
				this._asyncTaskManager = new PageAsyncTaskManager();
			}
			try
			{
				Task preWorkTask = null;
				this._context.InvokeCancellableCallback(delegate(object _)
				{
					preWorkTask = this.ProcessRequestAsync(true, false);
				}, null);
				await preWorkTask;
				try
				{
					using (CancellationTokenSource cancellationTokenSource = this.CreateCancellationTokenFromAsyncTimeout())
					{
						CancellationToken cancellationToken = cancellationTokenSource.Token;
						try
						{
							await this._asyncTaskManager.ExecuteTasksAsync(this, EventArgs.Empty, cancellationToken, this._context.SyncContext, this._context.ApplicationInstance);
						}
						finally
						{
							if (cancellationToken.IsCancellationRequested)
							{
								throw new TimeoutException(SR.GetString("Async_task_timed_out"));
							}
						}
						cancellationToken = default(CancellationToken);
					}
					CancellationTokenSource cancellationTokenSource = null;
				}
				catch (Exception ex)
				{
					PerfCounters.IncrementCounter(AppPerfCounter.ERRORS_DURING_REQUEST);
					PerfCounters.IncrementCounter(AppPerfCounter.ERRORS_TOTAL);
					if (!this.HandleError(ex))
					{
						throw;
					}
				}
				Task postWorkTask = null;
				this._context.InvokeCancellableCallback(delegate(object _)
				{
					postWorkTask = this.ProcessRequestAsync(false, true);
				}, null);
				await postWorkTask;
			}
			finally
			{
				this.ProcessRequestCleanup();
			}
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x0006D8FC File Offset: 0x0006BAFC
		private IAsyncResult LegacyAsyncPageBeginProcessRequest(HttpContext context, AsyncCallback callback, object extraData)
		{
			this.SetIntrinsics(context, true);
			if (this._legacyAsyncInfo == null)
			{
				this._legacyAsyncInfo = new Page.LegacyPageAsyncInfo(this);
			}
			this._legacyAsyncInfo.AsyncResult = new HttpAsyncResult(callback, extraData);
			this._legacyAsyncInfo.CallerIsBlocking = callback == null;
			try
			{
				this._context.InvokeCancellableCallback(new WaitCallback(this.AsyncPageProcessRequestBeforeAsyncPointCancellableCallback), null);
			}
			catch (Exception ex)
			{
				if (this._context.SyncContext.PendingOperationsCount == 0)
				{
					throw;
				}
				this._legacyAsyncInfo.SetError(ex);
			}
			if (this._legacyAsyncTaskManager != null && !this._legacyAsyncInfo.CallerIsBlocking)
			{
				this._legacyAsyncTaskManager.RegisterHandlersForPagePreRenderCompleteAsync();
			}
			this._legacyAsyncInfo.AsyncPointReached = true;
			this._context.SyncContext.Disable();
			this._legacyAsyncInfo.CallHandlers(true);
			return this._legacyAsyncInfo.AsyncResult;
		}

		/// <summary>Ends processing an asynchronous page request.</summary>
		/// <param name="result">An <see cref="T:System.IAsyncResult" /> referencing a pending asynchronous request.</param>
		// Token: 0x0600219E RID: 8606 RVA: 0x0006D9E8 File Offset: 0x0006BBE8
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void AsyncPageEndProcessRequest(IAsyncResult result)
		{
			if (SynchronizationContextUtil.CurrentMode == SynchronizationContextMode.Legacy)
			{
				this.LegacyAsyncPageEndProcessRequest(result);
				return;
			}
			TaskAsyncHelper.EndTask(result);
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x0006DA00 File Offset: 0x0006BC00
		private void LegacyAsyncPageEndProcessRequest(IAsyncResult result)
		{
			if (this._legacyAsyncInfo == null)
			{
				return;
			}
			this._legacyAsyncInfo.AsyncResult.End();
		}

		/// <summary>Registers beginning and ending event handler delegates that do not require state information for an asynchronous page.</summary>
		/// <param name="beginHandler">The delegate for the <see cref="T:System.Web.BeginEventHandler" /> method.</param>
		/// <param name="endHandler">The delegate for the <see cref="T:System.Web.EndEventHandler" /> method.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see langword="&lt;async&gt;" /> page directive is not set to <see langword="true" />.- or -The <see cref="M:System.Web.UI.Page.AddOnPreRenderCompleteAsync(System.Web.BeginEventHandler,System.Web.EndEventHandler)" /> method is called after the <see cref="E:System.Web.UI.Control.PreRender" /> event.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="P:System.Web.UI.PageAsyncTask.BeginHandler" /> or <see cref="P:System.Web.UI.PageAsyncTask.EndHandler" /> is <see langword="null" />. </exception>
		// Token: 0x060021A0 RID: 8608 RVA: 0x0006DA1C File Offset: 0x0006BC1C
		public void AddOnPreRenderCompleteAsync(BeginEventHandler beginHandler, EndEventHandler endHandler)
		{
			this.AddOnPreRenderCompleteAsync(beginHandler, endHandler, null);
		}

		/// <summary>Registers beginning and ending  event handler delegates for an asynchronous page.</summary>
		/// <param name="beginHandler">The delegate for the <see cref="T:System.Web.BeginEventHandler" /> method.</param>
		/// <param name="endHandler">The delegate for the <see cref="T:System.Web.EndEventHandler" /> method.</param>
		/// <param name="state">An object containing state information for the event handlers.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see langword="&lt;async&gt;" /> page directive is not set to <see langword="true" />.- or -The <see cref="M:System.Web.UI.Page.AddOnPreRenderCompleteAsync(System.Web.BeginEventHandler,System.Web.EndEventHandler)" /> method is called after the <see cref="E:System.Web.UI.Control.PreRender" /> event.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="P:System.Web.UI.PageAsyncTask.BeginHandler" /> or <see cref="P:System.Web.UI.PageAsyncTask.EndHandler" /> is <see langword="null" />. </exception>
		// Token: 0x060021A1 RID: 8609 RVA: 0x0006DA28 File Offset: 0x0006BC28
		public void AddOnPreRenderCompleteAsync(BeginEventHandler beginHandler, EndEventHandler endHandler, object state)
		{
			if (beginHandler == null)
			{
				throw new ArgumentNullException("beginHandler");
			}
			if (endHandler == null)
			{
				throw new ArgumentNullException("endHandler");
			}
			if (SynchronizationContextUtil.CurrentMode == SynchronizationContextMode.Normal)
			{
				this.RegisterAsyncTask(new PageAsyncTask(beginHandler, endHandler, null, state));
				return;
			}
			if (this._legacyAsyncInfo == null)
			{
				if (!(this is IHttpAsyncHandler))
				{
					throw new InvalidOperationException(SR.GetString("Async_required"));
				}
				this._legacyAsyncInfo = new Page.LegacyPageAsyncInfo(this);
			}
			if (this._legacyAsyncInfo.AsyncPointReached)
			{
				throw new InvalidOperationException(SR.GetString("Async_addhandler_too_late"));
			}
			this._legacyAsyncInfo.AddHandler(beginHandler, endHandler, state);
		}

		/// <summary>Instructs any validation controls included on the page to validate their assigned information.</summary>
		// Token: 0x060021A2 RID: 8610 RVA: 0x0006DAC4 File Offset: 0x0006BCC4
		public virtual void Validate()
		{
			this._validated = true;
			if (this._validators != null)
			{
				for (int i = 0; i < this.Validators.Count; i++)
				{
					this.Validators[i].Validate();
				}
			}
		}

		/// <summary>Instructs the validation controls in the specified validation group to validate their assigned information.</summary>
		/// <param name="validationGroup">The validation group name of the controls to validate.</param>
		// Token: 0x060021A3 RID: 8611 RVA: 0x0006DB08 File Offset: 0x0006BD08
		public virtual void Validate(string validationGroup)
		{
			this._validated = true;
			if (this._validators != null)
			{
				ValidatorCollection validators = this.GetValidators(validationGroup);
				if (string.IsNullOrEmpty(validationGroup) && this._validators.Count == validators.Count)
				{
					this.Validate();
					return;
				}
				for (int i = 0; i < validators.Count; i++)
				{
					validators[i].Validate();
				}
			}
		}

		/// <summary>Returns a collection of control validators for a specified validation group.</summary>
		/// <param name="validationGroup">The validation group to return, or <see langword="null" /> to return the default validation group.</param>
		/// <returns>A <see cref="T:System.Web.UI.ValidatorCollection" /> that contains the control validators for the specified validation group.</returns>
		// Token: 0x060021A4 RID: 8612 RVA: 0x0006DB6C File Offset: 0x0006BD6C
		public ValidatorCollection GetValidators(string validationGroup)
		{
			if (validationGroup == null)
			{
				validationGroup = string.Empty;
			}
			ValidatorCollection validatorCollection = new ValidatorCollection();
			if (this._validators != null)
			{
				for (int i = 0; i < this.Validators.Count; i++)
				{
					BaseValidator baseValidator = this.Validators[i] as BaseValidator;
					if (baseValidator != null)
					{
						if (string.Compare(baseValidator.ValidationGroup, validationGroup, StringComparison.Ordinal) == 0)
						{
							validatorCollection.Add(baseValidator);
						}
					}
					else if (validationGroup.Length == 0)
					{
						validatorCollection.Add(this.Validators[i]);
					}
				}
			}
			return validatorCollection;
		}

		/// <summary>Confirms that an <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control is rendered for the specified ASP.NET server control at run time.</summary>
		/// <param name="control">The ASP.NET server control that is required in the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> control. </param>
		/// <exception cref="T:System.Web.HttpException">The specified server control is not contained between the opening and closing tags of the <see cref="T:System.Web.UI.HtmlControls.HtmlForm" /> server control at run time. </exception>
		/// <exception cref="T:System.ArgumentNullException">The control to verify is <see langword="null" />.</exception>
		// Token: 0x060021A5 RID: 8613 RVA: 0x0006DBF0 File Offset: 0x0006BDF0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual void VerifyRenderingInServerForm(Control control)
		{
			if (this.Context == null || base.DesignMode)
			{
				return;
			}
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (!this._inOnFormRender && !this.IsCallback)
			{
				throw new HttpException(SR.GetString("ControlRenderedOutsideServerForm", new object[]
				{
					control.ClientID,
					control.GetType().Name
				}));
			}
		}

		/// <summary>Gets the adapter that renders the page for the specific requesting browser.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Adapters.PageAdapter" /> that renders the page.</returns>
		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x060021A6 RID: 8614 RVA: 0x0006DC59 File Offset: 0x0006BE59
		public PageAdapter PageAdapter
		{
			get
			{
				if (this._pageAdapter == null)
				{
					this.ResolveAdapter();
					this._pageAdapter = (PageAdapter)base.AdapterInternal;
				}
				return this._pageAdapter;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x0006DC84 File Offset: 0x0006BE84
		internal string RelativeFilePath
		{
			get
			{
				if (this._relativeFilePath == null)
				{
					string text = this.Context.Request.CurrentExecutionFilePath;
					string filePath = this.Context.Request.FilePath;
					if (filePath.Equals(text))
					{
						int num = text.LastIndexOf('/');
						if (num >= 0)
						{
							text = text.Substring(num + 1);
						}
						this._relativeFilePath = text;
					}
					else
					{
						this._relativeFilePath = this.Server.UrlDecode(UrlPath.MakeRelative(filePath, text));
					}
				}
				return this._relativeFilePath;
			}
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x0006DD02 File Offset: 0x0006BF02
		internal bool GetDesignModeInternal()
		{
			if (!this._designModeChecked)
			{
				this._designMode = base.Site != null && base.Site.DesignMode;
				this._designModeChecked = true;
			}
			return this._designMode;
		}

		/// <summary>Gets a list of objects stored in the page context.</summary>
		/// <returns>A reference to an <see cref="T:System.Collections.IDictionary" /> containing objects stored in the page context.</returns>
		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x060021A9 RID: 8617 RVA: 0x0006DD35 File Offset: 0x0006BF35
		[Browsable(false)]
		public IDictionary Items
		{
			get
			{
				if (this._items == null)
				{
					this._items = new HybridDictionary();
				}
				return this._items;
			}
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x0006DD50 File Offset: 0x0006BF50
		internal void PushDataBindingContext(object dataItem)
		{
			if (this._dataBindingContext == null)
			{
				this._dataBindingContext = new Stack();
			}
			this._dataBindingContext.Push(dataItem);
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x0006DD71 File Offset: 0x0006BF71
		internal void PopDataBindingContext()
		{
			this._dataBindingContext.Pop();
		}

		/// <summary>Gets the data item at the top of the data-binding context stack.</summary>
		/// <returns>The object at the top of the data binding context stack.</returns>
		/// <exception cref="T:System.InvalidOperationException">There is no data-binding context for the page.</exception>
		// Token: 0x060021AC RID: 8620 RVA: 0x0006DD7F File Offset: 0x0006BF7F
		public object GetDataItem()
		{
			if (this._dataBindingContext == null || this._dataBindingContext.Count == 0)
			{
				throw new InvalidOperationException(SR.GetString("Page_MissingDataBindingContext"));
			}
			return this._dataBindingContext.Peek();
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x0006DDB1 File Offset: 0x0006BFB1
		internal static bool IsSystemPostField(string field)
		{
			return Page.s_systemPostFields.Contains(field);
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x060021AE RID: 8622 RVA: 0x0006DDBE File Offset: 0x0006BFBE
		internal IScriptManager ScriptManager
		{
			get
			{
				return (IScriptManager)this.Items[typeof(IScriptManager)];
			}
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x0006DDDC File Offset: 0x0006BFDC
		private void ValidateRawUrlIfRequired()
		{
			bool flag = !this.SkipFormActionValidation && base.CalculateEffectiveValidateRequest();
			if (flag)
			{
				string rawUrl = this._request.RawUrl;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x060021B0 RID: 8624 RVA: 0x0006DE0C File Offset: 0x0006C00C
		internal bool IsPartialRenderingSupported
		{
			get
			{
				if (!this._pageFlags[32])
				{
					Type scriptManagerType = this.ScriptManagerType;
					if (scriptManagerType != null)
					{
						object obj = this.Page.Items[scriptManagerType];
						if (obj != null)
						{
							PropertyInfo property = scriptManagerType.GetProperty("SupportsPartialRendering");
							if (property != null)
							{
								object value = property.GetValue(obj, null);
								this._pageFlags[16] = (bool)value;
							}
						}
					}
					this._pageFlags[32] = true;
				}
				return this._pageFlags[16];
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x060021B1 RID: 8625 RVA: 0x0006DE99 File Offset: 0x0006C099
		// (set) Token: 0x060021B2 RID: 8626 RVA: 0x0006DEBD File Offset: 0x0006C0BD
		internal Type ScriptManagerType
		{
			get
			{
				if (Page._scriptManagerType == null)
				{
					Page._scriptManagerType = BuildManager.GetType("System.Web.UI.ScriptManager", false);
				}
				return Page._scriptManagerType;
			}
			set
			{
				Page._scriptManagerType = value;
			}
		}

		// Token: 0x04001B32 RID: 6962
		private const string HiddenClassName = "aspNetHidden";

		// Token: 0x04001B33 RID: 6963
		private const string PageID = "__Page";

		// Token: 0x04001B34 RID: 6964
		private const string PageScrollPositionScriptKey = "PageScrollPositionScript";

		// Token: 0x04001B35 RID: 6965
		private const string PageSubmitScriptKey = "PageSubmitScript";

		// Token: 0x04001B36 RID: 6966
		private const string PageReEnableControlsScriptKey = "PageReEnableControlsScript";

		// Token: 0x04001B37 RID: 6967
		private const string PageRegisteredControlsThatRequirePostBackKey = "__ControlsRequirePostBackKey__";

		// Token: 0x04001B38 RID: 6968
		private const string EnabledControlArray = "__enabledControlArray";

		// Token: 0x04001B39 RID: 6969
		internal static readonly object EventPreRenderComplete = new object();

		// Token: 0x04001B3A RID: 6970
		internal static readonly object EventPreLoad = new object();

		// Token: 0x04001B3B RID: 6971
		internal static readonly object EventLoadComplete = new object();

		// Token: 0x04001B3C RID: 6972
		internal static readonly object EventPreInit = new object();

		// Token: 0x04001B3D RID: 6973
		internal static readonly object EventInitComplete = new object();

		// Token: 0x04001B3E RID: 6974
		internal static readonly object EventSaveStateComplete = new object();

		// Token: 0x04001B3F RID: 6975
		private static readonly Version FocusMinimumEcmaVersion = new Version("1.4");

		// Token: 0x04001B40 RID: 6976
		private static readonly Version FocusMinimumJScriptVersion = new Version("3.0");

		// Token: 0x04001B41 RID: 6977
		private static readonly Version JavascriptMinimumVersion = new Version("1.0");

		// Token: 0x04001B42 RID: 6978
		private static readonly Version MSDomScrollMinimumVersion = new Version("4.0");

		// Token: 0x04001B43 RID: 6979
		private static readonly string UniqueFilePathSuffixID = "__ufps";

		// Token: 0x04001B44 RID: 6980
		private string _uniqueFilePathSuffix;

		// Token: 0x04001B45 RID: 6981
		internal static readonly int DefaultMaxPageStateFieldLength = -1;

		// Token: 0x04001B46 RID: 6982
		internal static readonly int DefaultAsyncTimeoutSeconds = 45;

		// Token: 0x04001B47 RID: 6983
		private int _maxPageStateFieldLength = Page.DefaultMaxPageStateFieldLength;

		// Token: 0x04001B48 RID: 6984
		private string _requestViewState;

		// Token: 0x04001B49 RID: 6985
		private bool _cachedRequestViewState;

		// Token: 0x04001B4A RID: 6986
		private PageAdapter _pageAdapter;

		// Token: 0x04001B4B RID: 6987
		private bool _fPageLayoutChanged;

		// Token: 0x04001B4C RID: 6988
		private bool _haveIdSeparator;

		// Token: 0x04001B4D RID: 6989
		private char _idSeparator;

		// Token: 0x04001B4E RID: 6990
		private bool _sessionRetrieved;

		// Token: 0x04001B4F RID: 6991
		private HttpSessionState _session;

		// Token: 0x04001B50 RID: 6992
		private int _transactionMode;

		// Token: 0x04001B51 RID: 6993
		private bool _aspCompatMode;

		// Token: 0x04001B52 RID: 6994
		private bool _asyncMode;

		// Token: 0x04001B53 RID: 6995
		private static readonly TimeSpan _maxAsyncTimeout = TimeSpan.FromMilliseconds(2147483647.0);

		// Token: 0x04001B54 RID: 6996
		private TimeSpan _asyncTimeout;

		// Token: 0x04001B55 RID: 6997
		private bool _asyncTimeoutSet;

		// Token: 0x04001B56 RID: 6998
		private PageAsyncTaskManager _asyncTaskManager;

		// Token: 0x04001B57 RID: 6999
		private LegacyPageAsyncTaskManager _legacyAsyncTaskManager;

		// Token: 0x04001B58 RID: 7000
		private Page.LegacyPageAsyncInfo _legacyAsyncInfo;

		// Token: 0x04001B59 RID: 7001
		private CultureInfo _dynamicCulture;

		// Token: 0x04001B5A RID: 7002
		private CultureInfo _dynamicUICulture;

		// Token: 0x04001B5B RID: 7003
		private string _clientState;

		// Token: 0x04001B5C RID: 7004
		private PageStatePersister _persister;

		// Token: 0x04001B5D RID: 7005
		internal ControlSet _registeredControlsRequiringControlState;

		// Token: 0x04001B5E RID: 7006
		private StringSet _controlStateLoadedControlIds;

		// Token: 0x04001B5F RID: 7007
		internal HybridDictionary _registeredControlsRequiringClearChildControlState;

		// Token: 0x04001B60 RID: 7008
		internal const ViewStateEncryptionMode EncryptionModeDefault = ViewStateEncryptionMode.Auto;

		// Token: 0x04001B61 RID: 7009
		private ViewStateEncryptionMode _encryptionMode;

		// Token: 0x04001B62 RID: 7010
		private bool _viewStateEncryptionRequested;

		// Token: 0x04001B63 RID: 7011
		private ArrayList _enabledControls;

		// Token: 0x04001B64 RID: 7012
		internal HttpRequest _request;

		// Token: 0x04001B65 RID: 7013
		internal HttpResponse _response;

		// Token: 0x04001B66 RID: 7014
		internal HttpApplicationState _application;

		// Token: 0x04001B67 RID: 7015
		internal Cache _cache;

		// Token: 0x04001B68 RID: 7016
		internal string _errorPage;

		// Token: 0x04001B69 RID: 7017
		private string _clientTarget;

		// Token: 0x04001B6A RID: 7018
		private HtmlForm _form;

		// Token: 0x04001B6B RID: 7019
		private bool _inOnFormRender;

		// Token: 0x04001B6C RID: 7020
		private bool _fOnFormRenderCalled;

		// Token: 0x04001B6D RID: 7021
		private bool _fRequireWebFormsScript;

		// Token: 0x04001B6E RID: 7022
		private bool _fWebFormsScriptRendered;

		// Token: 0x04001B6F RID: 7023
		private bool _fRequirePostBackScript;

		// Token: 0x04001B70 RID: 7024
		private bool _fPostBackScriptRendered;

		// Token: 0x04001B71 RID: 7025
		private bool _containsCrossPagePost;

		// Token: 0x04001B72 RID: 7026
		private RenderMethod _postFormRenderDelegate;

		// Token: 0x04001B73 RID: 7027
		internal Dictionary<string, string> _hiddenFieldsToRender;

		// Token: 0x04001B74 RID: 7028
		private bool _requireFocusScript;

		// Token: 0x04001B75 RID: 7029
		private bool _profileTreeBuilt;

		// Token: 0x04001B76 RID: 7030
		internal const bool MaintainScrollPositionOnPostBackDefault = false;

		// Token: 0x04001B77 RID: 7031
		private bool _maintainScrollPosition;

		// Token: 0x04001B78 RID: 7032
		private ClientScriptManager _clientScriptManager;

		// Token: 0x04001B79 RID: 7033
		private static Type _scriptManagerType;

		// Token: 0x04001B7A RID: 7034
		internal const bool EnableViewStateMacDefault = true;

		// Token: 0x04001B7B RID: 7035
		internal const bool EnableEventValidationDefault = true;

		// Token: 0x04001B7C RID: 7036
		internal const string systemPostFieldPrefix = "__";

		/// <summary>A string that defines the EVENTTARGET hidden field in the rendered page.</summary>
		// Token: 0x04001B7D RID: 7037
		[EditorBrowsable(EditorBrowsableState.Never)]
		public const string postEventSourceID = "__EVENTTARGET";

		// Token: 0x04001B7E RID: 7038
		private const string lastFocusID = "__LASTFOCUS";

		// Token: 0x04001B7F RID: 7039
		private const string _scrollPositionXID = "__SCROLLPOSITIONX";

		// Token: 0x04001B80 RID: 7040
		private const string _scrollPositionYID = "__SCROLLPOSITIONY";

		/// <summary>A string that defines the EVENTARGUMENT hidden field in the rendered page.</summary>
		// Token: 0x04001B81 RID: 7041
		[EditorBrowsable(EditorBrowsableState.Never)]
		public const string postEventArgumentID = "__EVENTARGUMENT";

		// Token: 0x04001B82 RID: 7042
		internal const string ViewStateFieldPrefixID = "__VIEWSTATE";

		// Token: 0x04001B83 RID: 7043
		internal const string ViewStateFieldCountID = "__VIEWSTATEFIELDCOUNT";

		// Token: 0x04001B84 RID: 7044
		internal const string ViewStateGeneratorFieldID = "__VIEWSTATEGENERATOR";

		// Token: 0x04001B85 RID: 7045
		internal const string ViewStateEncryptionID = "__VIEWSTATEENCRYPTED";

		// Token: 0x04001B86 RID: 7046
		internal const string EventValidationPrefixID = "__EVENTVALIDATION";

		// Token: 0x04001B87 RID: 7047
		internal const string WebPartExportID = "__WEBPARTEXPORT";

		// Token: 0x04001B88 RID: 7048
		private bool _requireScrollScript;

		// Token: 0x04001B89 RID: 7049
		private bool _isCallback;

		// Token: 0x04001B8A RID: 7050
		private bool _isCrossPagePostBack;

		// Token: 0x04001B8B RID: 7051
		private bool _containsEncryptedViewState;

		// Token: 0x04001B8C RID: 7052
		private bool _enableEventValidation = true;

		// Token: 0x04001B8D RID: 7053
		internal const string callbackID = "__CALLBACKID";

		// Token: 0x04001B8E RID: 7054
		internal const string callbackParameterID = "__CALLBACKPARAM";

		// Token: 0x04001B8F RID: 7055
		internal const string callbackLoadScriptID = "__CALLBACKLOADSCRIPT";

		// Token: 0x04001B90 RID: 7056
		internal const string callbackIndexID = "__CALLBACKINDEX";

		// Token: 0x04001B91 RID: 7057
		internal const string previousPageID = "__PREVIOUSPAGE";

		// Token: 0x04001B92 RID: 7058
		private Stack _partialCachingControlStack;

		// Token: 0x04001B93 RID: 7059
		private ArrayList _controlsRequiringPostBack;

		// Token: 0x04001B94 RID: 7060
		private ArrayList _registeredControlsThatRequirePostBack;

		// Token: 0x04001B95 RID: 7061
		private NameValueCollection _leftoverPostData;

		// Token: 0x04001B96 RID: 7062
		private IPostBackEventHandler _registeredControlThatRequireRaiseEvent;

		// Token: 0x04001B97 RID: 7063
		private ArrayList _changedPostDataConsumers;

		// Token: 0x04001B98 RID: 7064
		private bool _needToPersistViewState;

		// Token: 0x04001B99 RID: 7065
		private bool _enableViewStateMac;

		// Token: 0x04001B9A RID: 7066
		private string _viewStateUserKey;

		// Token: 0x04001B9B RID: 7067
		private string _themeName;

		// Token: 0x04001B9C RID: 7068
		private PageTheme _theme;

		// Token: 0x04001B9D RID: 7069
		private string _styleSheetName;

		// Token: 0x04001B9E RID: 7070
		private PageTheme _styleSheet;

		// Token: 0x04001B9F RID: 7071
		private VirtualPath _masterPageFile;

		// Token: 0x04001BA0 RID: 7072
		private MasterPage _master;

		// Token: 0x04001BA1 RID: 7073
		private IDictionary _contentTemplateCollection;

		// Token: 0x04001BA2 RID: 7074
		private SmartNavigationSupport _smartNavSupport;

		// Token: 0x04001BA3 RID: 7075
		internal HttpContext _context;

		// Token: 0x04001BA4 RID: 7076
		private ValidatorCollection _validators;

		// Token: 0x04001BA5 RID: 7077
		private bool _validated;

		// Token: 0x04001BA6 RID: 7078
		private HtmlHead _header;

		// Token: 0x04001BA7 RID: 7079
		private int _supportsStyleSheets;

		// Token: 0x04001BA8 RID: 7080
		private Control _autoPostBackControl;

		// Token: 0x04001BA9 RID: 7081
		private string _focusedControlID;

		// Token: 0x04001BAA RID: 7082
		private Control _focusedControl;

		// Token: 0x04001BAB RID: 7083
		private string _validatorInvalidControl;

		// Token: 0x04001BAC RID: 7084
		private int _scrollPositionX;

		// Token: 0x04001BAD RID: 7085
		private int _scrollPositionY;

		// Token: 0x04001BAE RID: 7086
		private Page _previousPage;

		// Token: 0x04001BAF RID: 7087
		private VirtualPath _previousPagePath;

		// Token: 0x04001BB0 RID: 7088
		private bool _preInitWorkComplete;

		// Token: 0x04001BB1 RID: 7089
		private bool _clientSupportsJavaScriptChecked;

		// Token: 0x04001BB2 RID: 7090
		private bool _clientSupportsJavaScript;

		// Token: 0x04001BB3 RID: 7091
		private string _titleToBeSet;

		// Token: 0x04001BB4 RID: 7092
		private string _descriptionToBeSet;

		// Token: 0x04001BB5 RID: 7093
		private string _keywordsToBeSet;

		// Token: 0x04001BB6 RID: 7094
		private ICallbackEventHandler _callbackControl;

		// Token: 0x04001BB7 RID: 7095
		private bool _xhtmlConformanceModeSet;

		// Token: 0x04001BB8 RID: 7096
		private XhtmlConformanceMode _xhtmlConformanceMode;

		// Token: 0x04001BB9 RID: 7097
		private const int styleSheetInitialized = 1;

		// Token: 0x04001BBA RID: 7098
		private const int isExportingWebPart = 2;

		// Token: 0x04001BBB RID: 7099
		private const int isExportingWebPartShared = 4;

		// Token: 0x04001BBC RID: 7100
		private const int isCrossPagePostRequest = 8;

		// Token: 0x04001BBD RID: 7101
		private const int isPartialRenderingSupported = 16;

		// Token: 0x04001BBE RID: 7102
		private const int isPartialRenderingSupportedSet = 32;

		// Token: 0x04001BBF RID: 7103
		private const int skipFormActionValidation = 64;

		// Token: 0x04001BC0 RID: 7104
		private const int wasViewStateMacErrorSuppressed = 128;

		// Token: 0x04001BC1 RID: 7105
		private SimpleBitVector32 _pageFlags;

		// Token: 0x04001BC2 RID: 7106
		private NameValueCollection _requestValueCollection;

		// Token: 0x04001BC3 RID: 7107
		private NameValueCollection _unvalidatedRequestValueCollection;

		// Token: 0x04001BC4 RID: 7108
		private ModelStateDictionary _modelState;

		// Token: 0x04001BC5 RID: 7109
		private ModelBindingExecutionContext _modelBindingExecutionContext;

		// Token: 0x04001BC6 RID: 7110
		private UnobtrusiveValidationMode? _unobtrusiveValidationMode;

		// Token: 0x04001BC7 RID: 7111
		private bool _executingAsyncTasks;

		// Token: 0x04001BC8 RID: 7112
		private static StringSet s_systemPostFields = new StringSet();

		// Token: 0x04001BCA RID: 7114
		private string _clientQueryString;

		// Token: 0x04001BCB RID: 7115
		private static char[] s_varySeparator = new char[] { ';' };

		// Token: 0x04001BCC RID: 7116
		internal const bool BufferDefault = true;

		// Token: 0x04001BCD RID: 7117
		internal const bool SmartNavigationDefault = false;

		// Token: 0x04001BCE RID: 7118
		private AspCompatApplicationStep _aspCompatStep;

		// Token: 0x04001BCF RID: 7119
		private string _relativeFilePath;

		// Token: 0x04001BD0 RID: 7120
		private bool _designModeChecked;

		// Token: 0x04001BD1 RID: 7121
		private bool _designMode;

		// Token: 0x04001BD2 RID: 7122
		private IDictionary _items;

		// Token: 0x04001BD3 RID: 7123
		private Stack _dataBindingContext;

		// Token: 0x02000971 RID: 2417
		private class LegacyPageAsyncInfo
		{
			// Token: 0x06006A03 RID: 27139 RVA: 0x001788DC File Offset: 0x00176ADC
			internal LegacyPageAsyncInfo(Page page)
			{
				this._page = page;
				this._app = page.Context.ApplicationInstance;
				this._syncContext = page.Context.SyncContext;
				this._completionCallback = new AsyncCallback(this.OnAsyncHandlerCompletion);
				this._callHandlersThreadpoolCallback = new WaitCallback(this.CallHandlersFromThreadpoolThread);
			}

			// Token: 0x17001D37 RID: 7479
			// (get) Token: 0x06006A04 RID: 27140 RVA: 0x0017893C File Offset: 0x00176B3C
			// (set) Token: 0x06006A05 RID: 27141 RVA: 0x00178944 File Offset: 0x00176B44
			internal HttpAsyncResult AsyncResult
			{
				get
				{
					return this._asyncResult;
				}
				set
				{
					this._asyncResult = value;
				}
			}

			// Token: 0x17001D38 RID: 7480
			// (get) Token: 0x06006A06 RID: 27142 RVA: 0x0017894D File Offset: 0x00176B4D
			// (set) Token: 0x06006A07 RID: 27143 RVA: 0x00178955 File Offset: 0x00176B55
			internal bool AsyncPointReached
			{
				get
				{
					return this._asyncPointReached;
				}
				set
				{
					this._asyncPointReached = value;
				}
			}

			// Token: 0x17001D39 RID: 7481
			// (get) Token: 0x06006A08 RID: 27144 RVA: 0x0017895E File Offset: 0x00176B5E
			// (set) Token: 0x06006A09 RID: 27145 RVA: 0x00178966 File Offset: 0x00176B66
			internal bool CallerIsBlocking
			{
				get
				{
					return this._callerIsBlocking;
				}
				set
				{
					this._callerIsBlocking = value;
				}
			}

			// Token: 0x06006A0A RID: 27146 RVA: 0x00178970 File Offset: 0x00176B70
			internal void AddHandler(BeginEventHandler beginHandler, EndEventHandler endHandler, object state)
			{
				if (this._handlerCount == 0)
				{
					this._beginHandlers = new ArrayList();
					this._endHandlers = new ArrayList();
					this._stateObjects = new ArrayList();
				}
				this._beginHandlers.Add(beginHandler);
				this._endHandlers.Add(endHandler);
				this._stateObjects.Add(state);
				this._handlerCount++;
			}

			// Token: 0x06006A0B RID: 27147 RVA: 0x001789DC File Offset: 0x00176BDC
			internal void CallHandlers(bool onPageThread)
			{
				try
				{
					if (this.CallerIsBlocking || onPageThread)
					{
						this.CallHandlersPossiblyUnderLock(onPageThread);
					}
					else
					{
						HttpApplication app = this._app;
						lock (app)
						{
							this.CallHandlersPossiblyUnderLock(onPageThread);
						}
					}
				}
				catch (Exception ex)
				{
					this._error = ex;
					this._completed = true;
					this._asyncResult.Complete(onPageThread, null, this._error);
					if (!onPageThread && ex is ThreadAbortException && ((ThreadAbortException)ex).ExceptionState is HttpApplication.CancelModuleException)
					{
						Page.ThreadResetAbortWithAssert();
					}
				}
			}

			// Token: 0x06006A0C RID: 27148 RVA: 0x00178A84 File Offset: 0x00176C84
			private void CallHandlersPossiblyUnderLock(bool onPageThread)
			{
				ThreadContext threadContext = null;
				if (!onPageThread)
				{
					threadContext = this._app.OnThreadEnter();
				}
				try
				{
					while (this._currentHandler < this._handlerCount && this._error == null)
					{
						try
						{
							IAsyncResult asyncResult = ((BeginEventHandler)this._beginHandlers[this._currentHandler])(this._page, EventArgs.Empty, this._completionCallback, this._stateObjects[this._currentHandler]);
							if (asyncResult == null)
							{
								throw new InvalidOperationException(SR.GetString("Async_null_asyncresult"));
							}
							if (!asyncResult.CompletedSynchronously)
							{
								return;
							}
							try
							{
								((EndEventHandler)this._endHandlers[this._currentHandler])(asyncResult);
							}
							finally
							{
								this._currentHandler++;
							}
						}
						catch (Exception ex)
						{
							if (onPageThread && this._syncContext.PendingOperationsCount == 0)
							{
								throw;
							}
							PerfCounters.IncrementCounter(AppPerfCounter.ERRORS_DURING_REQUEST);
							PerfCounters.IncrementCounter(AppPerfCounter.ERRORS_TOTAL);
							try
							{
								if (!this._page.HandleError(ex))
								{
									this._error = ex;
								}
							}
							catch (Exception ex2)
							{
								this._error = ex2;
							}
						}
					}
					if (!this._syncContext.PendingCompletion(this._callHandlersThreadpoolCallback))
					{
						if (this._error == null && this._syncContext.Error != null)
						{
							try
							{
								if (!this._page.HandleError(this._syncContext.Error))
								{
									this._error = this._syncContext.Error;
									this._syncContext.ClearError();
								}
							}
							catch (Exception ex3)
							{
								this._error = ex3;
							}
						}
						try
						{
							this._page.Context.InvokeCancellableCallback(delegate(object o)
							{
								this._page.ProcessRequest(false, true);
							}, null);
						}
						catch (Exception ex4)
						{
							if (onPageThread)
							{
								throw;
							}
							this._error = ex4;
						}
						if (threadContext != null)
						{
							try
							{
								threadContext.DisassociateFromCurrentThread();
							}
							finally
							{
								threadContext = null;
							}
						}
						this._completed = true;
						this._asyncResult.Complete(onPageThread, null, this._error);
					}
				}
				finally
				{
					if (threadContext != null)
					{
						threadContext.DisassociateFromCurrentThread();
					}
				}
			}

			// Token: 0x06006A0D RID: 27149 RVA: 0x00178D14 File Offset: 0x00176F14
			private void OnAsyncHandlerCompletion(IAsyncResult ar)
			{
				if (ar.CompletedSynchronously)
				{
					return;
				}
				try
				{
					((EndEventHandler)this._endHandlers[this._currentHandler])(ar);
				}
				catch (Exception ex)
				{
					this._error = ex;
				}
				if (this._completed)
				{
					return;
				}
				this._currentHandler++;
				if (Thread.CurrentThread.IsThreadPoolThread)
				{
					this.CallHandlers(false);
					return;
				}
				ThreadPool.QueueUserWorkItem(this._callHandlersThreadpoolCallback);
			}

			// Token: 0x06006A0E RID: 27150 RVA: 0x00178D9C File Offset: 0x00176F9C
			private void CallHandlersFromThreadpoolThread(object data)
			{
				this.CallHandlers(false);
			}

			// Token: 0x06006A0F RID: 27151 RVA: 0x00178DA5 File Offset: 0x00176FA5
			internal void SetError(Exception error)
			{
				this._error = error;
			}

			// Token: 0x04003859 RID: 14425
			private Page _page;

			// Token: 0x0400385A RID: 14426
			private bool _callerIsBlocking;

			// Token: 0x0400385B RID: 14427
			private HttpApplication _app;

			// Token: 0x0400385C RID: 14428
			private AspNetSynchronizationContextBase _syncContext;

			// Token: 0x0400385D RID: 14429
			private HttpAsyncResult _asyncResult;

			// Token: 0x0400385E RID: 14430
			private bool _asyncPointReached;

			// Token: 0x0400385F RID: 14431
			private int _handlerCount;

			// Token: 0x04003860 RID: 14432
			private ArrayList _beginHandlers;

			// Token: 0x04003861 RID: 14433
			private ArrayList _endHandlers;

			// Token: 0x04003862 RID: 14434
			private ArrayList _stateObjects;

			// Token: 0x04003863 RID: 14435
			private AsyncCallback _completionCallback;

			// Token: 0x04003864 RID: 14436
			private WaitCallback _callHandlersThreadpoolCallback;

			// Token: 0x04003865 RID: 14437
			private int _currentHandler;

			// Token: 0x04003866 RID: 14438
			private Exception _error;

			// Token: 0x04003867 RID: 14439
			private bool _completed;
		}
	}
}
