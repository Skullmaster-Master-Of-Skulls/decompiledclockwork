using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Threading.Tasks;
using System.Web.Caching;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Routing;
using System.Web.UI.Adapters;
using System.Web.UI.WebControls;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Defines the properties, methods, and events that are shared by all ASP.NET server controls.</summary>
	// Token: 0x0200025E RID: 606
	[Bindable(true)]
	[DefaultProperty("ID")]
	[DesignerCategory("Code")]
	[Designer("System.Web.UI.Design.ControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DesignerSerializer("Microsoft.VisualStudio.Web.WebForms.ControlCodeDomSerializer, Microsoft.VisualStudio.Web, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.ComponentModel.Design.Serialization.CodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[Themeable(false)]
	[ToolboxItemFilter("System.Web.UI", ToolboxItemFilterType.Require)]
	[ToolboxItem("System.Web.UI.Design.WebControlToolboxItem, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class Control : IComponent, IDisposable, IParserAccessor, IUrlResolutionService, IDataBindingsAccessor, IControlBuilderAccessor, IControlDesignerAccessor, IExpressionsAccessor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Control" /> class.</summary>
		// Token: 0x06001BB6 RID: 7094 RVA: 0x00057251 File Offset: 0x00055451
		public Control()
		{
			if (this is INamingContainer)
			{
				this.flags.Set(128);
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001BB7 RID: 7095 RVA: 0x00057271 File Offset: 0x00055471
		// (set) Token: 0x06001BB8 RID: 7096 RVA: 0x00057285 File Offset: 0x00055485
		private ClientIDMode ClientIDModeValue
		{
			get
			{
				return (ClientIDMode)this.flags[100663296, 25];
			}
			set
			{
				this.flags[100663296, 25] = (int)value;
			}
		}

		/// <summary>Gets or sets the algorithm that is used to generate the value of the <see cref="P:System.Web.UI.Control.ClientID" /> property.</summary>
		/// <returns>A value that indicates how the <see cref="P:System.Web.UI.Control.ClientID" /> property is generated. The default is <see cref="F:System.Web.UI.ClientIDMode.Inherit" />.</returns>
		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x0005729A File Offset: 0x0005549A
		// (set) Token: 0x06001BBA RID: 7098 RVA: 0x000572A2 File Offset: 0x000554A2
		[DefaultValue(ClientIDMode.Inherit)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Control_ClientIDMode")]
		public virtual ClientIDMode ClientIDMode
		{
			get
			{
				return this.ClientIDModeValue;
			}
			set
			{
				if (this.ClientIDModeValue != value)
				{
					if (value != this.EffectiveClientIDModeValue)
					{
						this.ClearEffectiveClientIDMode();
						this.ClearCachedClientID();
					}
					this.ClientIDModeValue = value;
				}
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001BBB RID: 7099 RVA: 0x000572C9 File Offset: 0x000554C9
		// (set) Token: 0x06001BBC RID: 7100 RVA: 0x000572DD File Offset: 0x000554DD
		private ClientIDMode EffectiveClientIDModeValue
		{
			get
			{
				return (ClientIDMode)this.flags[402653184, 27];
			}
			set
			{
				this.flags[402653184, 27] = (int)value;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001BBD RID: 7101 RVA: 0x000572F4 File Offset: 0x000554F4
		internal virtual ClientIDMode EffectiveClientIDMode
		{
			get
			{
				if (this.EffectiveClientIDModeValue == ClientIDMode.Inherit)
				{
					this.EffectiveClientIDModeValue = this.ClientIDMode;
					if (this.EffectiveClientIDModeValue == ClientIDMode.Inherit)
					{
						if (this.NamingContainer != null)
						{
							this.EffectiveClientIDModeValue = this.NamingContainer.EffectiveClientIDMode;
						}
						else
						{
							HttpContext context = this.Context;
							if (context != null)
							{
								this.EffectiveClientIDModeValue = RuntimeConfig.GetConfig(context).Pages.ClientIDMode;
							}
							else
							{
								this.EffectiveClientIDModeValue = RuntimeConfig.GetConfig().Pages.ClientIDMode;
							}
						}
					}
				}
				return this.EffectiveClientIDModeValue;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001BBE RID: 7102 RVA: 0x00057378 File Offset: 0x00055578
		internal string UniqueClientID
		{
			get
			{
				string uniqueID = this.UniqueID;
				if (uniqueID != null && uniqueID.IndexOf(this.IdSeparator) >= 0)
				{
					return uniqueID.Replace(this.IdSeparator, '_');
				}
				return uniqueID;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001BBF RID: 7103 RVA: 0x000573AE File Offset: 0x000555AE
		internal string StaticClientID
		{
			get
			{
				string text;
				if (!this.flags[2097152])
				{
					if ((text = this.ID) == null)
					{
						return string.Empty;
					}
				}
				else
				{
					text = string.Empty;
				}
				return text;
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x000573D7 File Offset: 0x000555D7
		// (set) Token: 0x06001BC1 RID: 7105 RVA: 0x00057414 File Offset: 0x00055614
		internal ControlAdapter AdapterInternal
		{
			get
			{
				if (this._occasionalFields == null || this._occasionalFields.RareFields == null || this._occasionalFields.RareFields.Adapter == null)
				{
					return null;
				}
				return this._occasionalFields.RareFields.Adapter;
			}
			set
			{
				if (value != null)
				{
					this.RareFieldsEnsured.Adapter = value;
					return;
				}
				if (this._occasionalFields != null && this._occasionalFields.RareFields != null && this._occasionalFields.RareFields.Adapter != null)
				{
					this._occasionalFields.RareFields.Adapter = null;
				}
			}
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x0005746C File Offset: 0x0005566C
		private string GetClientID()
		{
			ClientIDMode clientIDMode = this.EffectiveClientIDMode;
			if (clientIDMode == ClientIDMode.Predictable)
			{
				return this.PredictableClientID;
			}
			if (clientIDMode != ClientIDMode.Static)
			{
				return this.UniqueClientID;
			}
			return this.StaticClientID;
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x000574A0 File Offset: 0x000556A0
		private string GetPredictableClientIDPrefix()
		{
			Control namingContainer = this.NamingContainer;
			string text;
			if (namingContainer != null)
			{
				if (this._id == null)
				{
					this.GenerateAutomaticID();
				}
				if (namingContainer is Page || namingContainer is MasterPage)
				{
					text = this._id;
				}
				else
				{
					text = namingContainer.GetClientID();
					if (string.IsNullOrEmpty(text))
					{
						text = this._id;
					}
					else if (!string.IsNullOrEmpty(this._id) && (!(this is IDataItemContainer) || this is IDataBoundItemControl))
					{
						text = text + "_" + this._id;
					}
				}
			}
			else
			{
				text = this._id;
			}
			return text;
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x00057530 File Offset: 0x00055730
		private string GetPredictableClientIDSuffix()
		{
			string text = null;
			Control dataItemContainer = this.DataItemContainer;
			if (dataItemContainer != null && !(dataItemContainer is IDataBoundItemControl) && (!(this is IDataItemContainer) || this is IDataBoundItemControl))
			{
				Control dataKeysContainer = dataItemContainer.DataKeysContainer;
				if (dataKeysContainer != null && ((IDataKeysControl)dataKeysContainer).ClientIDRowSuffix != null && ((IDataKeysControl)dataKeysContainer).ClientIDRowSuffix.Length != 0)
				{
					text = string.Empty;
					IOrderedDictionary values = ((IDataKeysControl)dataKeysContainer).ClientIDRowSuffixDataKeys[((IDataItemContainer)dataItemContainer).DisplayIndex].Values;
					foreach (string text2 in ((IDataKeysControl)dataKeysContainer).ClientIDRowSuffix)
					{
						text = text + "_" + values[text2].ToString();
					}
				}
				else
				{
					int displayIndex = ((IDataItemContainer)dataItemContainer).DisplayIndex;
					if (displayIndex >= 0)
					{
						text = "_" + displayIndex.ToString(CultureInfo.InvariantCulture);
					}
				}
			}
			return text;
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001BC5 RID: 7109 RVA: 0x00057628 File Offset: 0x00055828
		internal string PredictableClientID
		{
			get
			{
				if (this._cachedPredictableID != null)
				{
					return this._cachedPredictableID;
				}
				this._cachedPredictableID = this.GetPredictableClientIDPrefix();
				string predictableClientIDSuffix = this.GetPredictableClientIDSuffix();
				if (!string.IsNullOrEmpty(predictableClientIDSuffix))
				{
					if (!string.IsNullOrEmpty(this._cachedPredictableID))
					{
						this._cachedPredictableID += predictableClientIDSuffix;
					}
					else
					{
						this._cachedPredictableID = predictableClientIDSuffix.Substring(1);
					}
				}
				if (!string.IsNullOrEmpty(this._cachedPredictableID))
				{
					return this._cachedPredictableID;
				}
				return string.Empty;
			}
		}

		/// <summary>Gets the control ID for HTML markup that is generated by ASP.NET.</summary>
		/// <returns>The control ID for HTML markup that is generated by ASP.NET.</returns>
		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001BC6 RID: 7110 RVA: 0x000576A6 File Offset: 0x000558A6
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Control_ClientID")]
		public virtual string ClientID
		{
			get
			{
				if (this.EffectiveClientIDMode != ClientIDMode.Static)
				{
					this.EnsureID();
				}
				return this.GetClientID();
			}
		}

		/// <summary>Gets a character value representing the separator character used in the <see cref="P:System.Web.UI.Control.ClientID" /> property.</summary>
		/// <returns>Always returns the underscore character (_).</returns>
		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001BC7 RID: 7111 RVA: 0x000576BD File Offset: 0x000558BD
		protected char ClientIDSeparator
		{
			get
			{
				return '_';
			}
		}

		/// <summary>Occurs when a server control is released from memory, which is the last stage of the server control lifecycle when an ASP.NET page is requested.</summary>
		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06001BC8 RID: 7112 RVA: 0x000576C1 File Offset: 0x000558C1
		// (remove) Token: 0x06001BC9 RID: 7113 RVA: 0x000576D4 File Offset: 0x000558D4
		[WebSysDescription("Control_OnDisposed")]
		public event EventHandler Disposed
		{
			add
			{
				this.Events.AddHandler(Control.EventDisposed, value);
			}
			remove
			{
				this.Events.RemoveHandler(Control.EventDisposed, value);
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpContext" /> object associated with the server control for the current Web request.</summary>
		/// <returns>The specified <see cref="T:System.Web.HttpContext" /> object associated with the current request.</returns>
		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001BCA RID: 7114 RVA: 0x000576E8 File Offset: 0x000558E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected internal virtual HttpContext Context
		{
			get
			{
				Page page = this.Page;
				if (page != null)
				{
					return page.Context;
				}
				return HttpContext.Current;
			}
		}

		/// <summary>Gets the control adapter responsible for rendering the specified control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Adapters.ControlAdapter" /> that will render the control.</returns>
		// Token: 0x06001BCB RID: 7115 RVA: 0x0005770C File Offset: 0x0005590C
		protected virtual ControlAdapter ResolveAdapter()
		{
			if (this.flags[32768])
			{
				return this.AdapterInternal;
			}
			if (this.DesignMode)
			{
				this.flags.Set(32768);
				return null;
			}
			HttpContext context = this.Context;
			if (context != null && context.Request.Browser != null)
			{
				this.AdapterInternal = context.Request.Browser.GetAdapter(this);
			}
			this.flags.Set(32768);
			return this.AdapterInternal;
		}

		/// <summary>Gets the browser-specific adapter for the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Adapters.ControlAdapter" /> for this control. If the target browser does not require an adapter, returns <see langword="null" />.</returns>
		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001BCC RID: 7116 RVA: 0x00057790 File Offset: 0x00055990
		protected ControlAdapter Adapter
		{
			get
			{
				if (this.flags[32768])
				{
					return this.AdapterInternal;
				}
				this.AdapterInternal = this.ResolveAdapter();
				this.flags.Set(32768);
				return this.AdapterInternal;
			}
		}

		/// <summary>Gets a value indicating whether a control is being used on a design surface.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is being used in a designer; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x000577D0 File Offset: 0x000559D0
		protected internal bool DesignMode
		{
			get
			{
				if (!this.flags[131072])
				{
					Page page = this.Page;
					if (page != null)
					{
						if (page.GetDesignModeInternal())
						{
							this.flags.Set(65536);
						}
						else
						{
							this.flags.Clear(65536);
						}
					}
					else if (this.Site != null)
					{
						if (this.Site.DesignMode)
						{
							this.flags.Set(65536);
						}
						else
						{
							this.flags.Clear(65536);
						}
					}
					else if (this.Parent != null && this.Parent.DesignMode)
					{
						this.flags.Set(65536);
					}
					this.flags.Set(131072);
				}
				return this.flags[65536];
			}
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x000578A6 File Offset: 0x00055AA6
		internal void ValidateEvent(string uniqueID)
		{
			this.ValidateEvent(uniqueID, string.Empty);
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x000578B4 File Offset: 0x00055AB4
		internal void ValidateEvent(string uniqueID, string eventArgument)
		{
			if (this.Page != null && this.SupportsEventValidation)
			{
				this.Page.ClientScript.ValidateEvent(uniqueID, eventArgument);
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001BD0 RID: 7120 RVA: 0x000578D8 File Offset: 0x00055AD8
		private bool SupportsEventValidation
		{
			get
			{
				return SupportsEventValidationAttribute.SupportsEventValidation(base.GetType());
			}
		}

		/// <summary>Gets a list of event handler delegates for the control. This property is read-only.</summary>
		/// <returns>The list of event handler delegates.</returns>
		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001BD1 RID: 7121 RVA: 0x000578E5 File Offset: 0x00055AE5
		protected EventHandlerList Events
		{
			get
			{
				if (this._events == null)
				{
					this._events = new EventHandlerList();
				}
				return this._events;
			}
		}

		/// <summary>Returns a value indicating whether events are registered for the control or any child controls.</summary>
		/// <returns>
		///     <see langword="true" /> if events are registered; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001BD2 RID: 7122 RVA: 0x00057900 File Offset: 0x00055B00
		protected bool HasEvents()
		{
			return this._events != null;
		}

		/// <summary>Gets or sets the programmatic identifier assigned to the server control.</summary>
		/// <returns>The programmatic identifier assigned to the control.</returns>
		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001BD3 RID: 7123 RVA: 0x0005790B File Offset: 0x00055B0B
		// (set) Token: 0x06001BD4 RID: 7124 RVA: 0x00057938 File Offset: 0x00055B38
		[ParenthesizePropertyName(true)]
		[MergableProperty(false)]
		[Filterable(false)]
		[Themeable(false)]
		[WebSysDescription("Control_ID")]
		public virtual string ID
		{
			get
			{
				if (!this.flags[1] && !this.flags[2048])
				{
					return null;
				}
				return this._id;
			}
			set
			{
				if (value != null && value.Length == 0)
				{
					value = null;
				}
				string id = this._id;
				this._id = value;
				this.ClearCachedUniqueIDRecursive();
				this.flags.Set(1);
				this.flags.Clear(2097152);
				if (this._namingContainer != null && id != null)
				{
					this._namingContainer.DirtyNameTable();
				}
				if (id != null && id != this._id)
				{
					this.ClearCachedClientID();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether themes apply to this control.</summary>
		/// <returns>
		///     <see langword="true" /> to use themes; otherwise, <see langword="false" />. The default is <see langword="true" />. </returns>
		/// <exception cref="T:System.InvalidOperationException">The <see langword="Page_PreInit" /> event has already occurred.- or -The control has already been added to the <see langword="Controls" /> collection.</exception>
		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001BD5 RID: 7125 RVA: 0x000579B0 File Offset: 0x00055BB0
		// (set) Token: 0x06001BD6 RID: 7126 RVA: 0x00057A0C File Offset: 0x00055C0C
		[Browsable(false)]
		[DefaultValue(true)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Control_EnableTheming")]
		public virtual bool EnableTheming
		{
			get
			{
				if (this.flags[8192])
				{
					return !this.flags[4096];
				}
				if (this.Parent != null)
				{
					return this.Parent.EnableTheming;
				}
				return !this.flags[4096];
			}
			set
			{
				if (this._controlState >= ControlState.FrameworkInitialized && !this.DesignMode)
				{
					throw new InvalidOperationException(SR.GetString("PropertySetBeforePreInitOrAddToControls", new object[] { "EnableTheming" }));
				}
				if (!value)
				{
					this.flags.Set(4096);
				}
				else
				{
					this.flags.Clear(4096);
				}
				this.flags.Set(8192);
			}
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x00057A7D File Offset: 0x00055C7D
		internal bool ShouldSerializeEnableTheming()
		{
			return this.flags[8192];
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x00057A8F File Offset: 0x00055C8F
		internal bool IsBindingContainer
		{
			get
			{
				return this is INamingContainer && !(this is INonBindingContainer);
			}
		}

		/// <summary>Gets a value indicating whether controls contained within this control have control state.</summary>
		/// <returns>
		///     <see langword="true" /> if children of this control do not use control state; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06001BD9 RID: 7129 RVA: 0x00057AA7 File Offset: 0x00055CA7
		protected internal bool IsChildControlStateCleared
		{
			get
			{
				return this.flags[262144];
			}
		}

		/// <summary>Gets or sets the skin to apply to the control.</summary>
		/// <returns>The name of the skin to apply to the control. The default is <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The style sheet has already been applied.- or -The <see langword="Page_PreInit" /> event has already occurred.- or -The control was already added to the <see langword="Controls" /> collection.</exception>
		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001BDA RID: 7130 RVA: 0x00057AB9 File Offset: 0x00055CB9
		// (set) Token: 0x06001BDB RID: 7131 RVA: 0x00057AE8 File Offset: 0x00055CE8
		[Browsable(false)]
		[DefaultValue("")]
		[Filterable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Control_SkinId")]
		public virtual string SkinID
		{
			get
			{
				if (this._occasionalFields == null)
				{
					return string.Empty;
				}
				if (this._occasionalFields.SkinId != null)
				{
					return this._occasionalFields.SkinId;
				}
				return string.Empty;
			}
			set
			{
				if (!this.DesignMode)
				{
					if (this.flags[16384])
					{
						throw new InvalidOperationException(SR.GetString("PropertySetBeforeStyleSheetApplied", new object[] { "SkinId" }));
					}
					if (this._controlState >= ControlState.FrameworkInitialized)
					{
						throw new InvalidOperationException(SR.GetString("PropertySetBeforePreInitOrAddToControls", new object[] { "SkinId" }));
					}
				}
				this.EnsureOccasionalFields();
				this._occasionalFields.SkinId = value;
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06001BDC RID: 7132 RVA: 0x00057B68 File Offset: 0x00055D68
		private Control.ControlRareFields RareFieldsEnsured
		{
			get
			{
				this.EnsureOccasionalFields();
				Control.ControlRareFields controlRareFields = this._occasionalFields.RareFields;
				if (controlRareFields == null)
				{
					controlRareFields = new Control.ControlRareFields();
					this._occasionalFields.RareFields = controlRareFields;
				}
				return controlRareFields;
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06001BDD RID: 7133 RVA: 0x00057B9D File Offset: 0x00055D9D
		private Control.ControlRareFields RareFields
		{
			get
			{
				if (this._occasionalFields != null)
				{
					return this._occasionalFields.RareFields;
				}
				return null;
			}
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x00057BB4 File Offset: 0x00055DB4
		private void EnsureOccasionalFields()
		{
			if (this._occasionalFields == null)
			{
				this._occasionalFields = new Control.OccasionalFields();
			}
		}

		/// <summary>Gets or sets a value indicating whether the server control persists its view state, and the view state of any child controls it contains, to the requesting client.</summary>
		/// <returns>
		///     <see langword="true" /> if the server control maintains its view state; otherwise <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06001BDF RID: 7135 RVA: 0x00057BC9 File Offset: 0x00055DC9
		// (set) Token: 0x06001BE0 RID: 7136 RVA: 0x00057BDA File Offset: 0x00055DDA
		[DefaultValue(true)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Control_MaintainState")]
		public virtual bool EnableViewState
		{
			get
			{
				return !this.flags[4];
			}
			set
			{
				this.SetEnableViewStateInternal(value);
			}
		}

		/// <summary>Gets or sets the view-state mode of this control.</summary>
		/// <returns>The view-state mode of this control.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">An attempt was made to set this property to a value that is not in the <see cref="T:System.Web.UI.ViewStateMode" /> enumeration.</exception>
		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06001BE1 RID: 7137 RVA: 0x00057BE3 File Offset: 0x00055DE3
		// (set) Token: 0x06001BE2 RID: 7138 RVA: 0x00057C10 File Offset: 0x00055E10
		[DefaultValue(ViewStateMode.Inherit)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Control_ViewStateMode")]
		public virtual ViewStateMode ViewStateMode
		{
			get
			{
				if (!this.flags[8388608])
				{
					return ViewStateMode.Inherit;
				}
				if (!this.flags[16777216])
				{
					return ViewStateMode.Disabled;
				}
				return ViewStateMode.Enabled;
			}
			set
			{
				if (value < ViewStateMode.Inherit || value > ViewStateMode.Disabled)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (value == ViewStateMode.Inherit)
				{
					this.flags.Clear(8388608);
					return;
				}
				this.flags.Set(8388608);
				if (value == ViewStateMode.Enabled)
				{
					this.flags.Set(16777216);
					return;
				}
				this.flags.Clear(16777216);
			}
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x00057C79 File Offset: 0x00055E79
		internal void SetEnableViewStateInternal(bool value)
		{
			if (!value)
			{
				this.flags.Set(4);
				return;
			}
			this.flags.Clear(4);
		}

		/// <summary>Gets a value indicating whether view state is enabled for this control.</summary>
		/// <returns>
		///     <see langword="true" /> if view state is enabled for the control; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06001BE4 RID: 7140 RVA: 0x00057C98 File Offset: 0x00055E98
		protected internal bool IsViewStateEnabled
		{
			get
			{
				for (Control control = this; control != null; control = control.Parent)
				{
					if (!control.EnableViewState)
					{
						return false;
					}
					ViewStateMode viewStateMode = control.ViewStateMode;
					if (viewStateMode != ViewStateMode.Inherit)
					{
						return viewStateMode == ViewStateMode.Enabled;
					}
				}
				return true;
			}
		}

		/// <summary>Gets a reference to the server control's naming container, which creates a unique namespace for differentiating between server controls with the same <see cref="P:System.Web.UI.Control.ID" /> property value.</summary>
		/// <returns>The server control's naming container.</returns>
		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06001BE5 RID: 7141 RVA: 0x00057CD0 File Offset: 0x00055ED0
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Control_NamingContainer")]
		public virtual Control NamingContainer
		{
			get
			{
				if (this._namingContainer == null && this.Parent != null)
				{
					if (this.Parent.flags[128])
					{
						this._namingContainer = this.Parent;
					}
					else
					{
						this._namingContainer = this.Parent.NamingContainer;
					}
				}
				return this._namingContainer;
			}
		}

		/// <summary>Gets the control that contains this control's data binding.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Control" /> that contains this control's data binding.</returns>
		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x00057D2C File Offset: 0x00055F2C
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Control BindingContainer
		{
			get
			{
				Control control = this.NamingContainer;
				while (control is INonBindingContainer)
				{
					control = control.BindingContainer;
				}
				return control;
			}
		}

		/// <summary>Gets a reference to the naming container if the naming container implements <see cref="T:System.Web.UI.IDataItemContainer" />.</summary>
		/// <returns>The naming container. In a hierarchy of naming containers that implement <see cref="T:System.Web.UI.IDataItemContainer" />, this property returns the naming container at the top of the hierarchy, or <see langword="null" /> if the current <see cref="T:System.Web.UI.Control" /> object is not in a naming container that implements <see cref="T:System.Web.UI.IDataItemContainer" />.</returns>
		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06001BE7 RID: 7143 RVA: 0x00057D54 File Offset: 0x00055F54
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Control DataItemContainer
		{
			get
			{
				Control control = this.NamingContainer;
				while (control != null && !(control is IDataItemContainer))
				{
					control = control.DataItemContainer;
				}
				return control;
			}
		}

		/// <summary>Gets a reference to the naming container if the naming container implements <see cref="T:System.Web.UI.IDataKeysControl" />.</summary>
		/// <returns>The naming container. In a hierarchy of naming containers that implement <see cref="T:System.Web.UI.IDataKeysControl" />, the property returns the naming container at the top of the hierarchy, or <see langword="null" /> if the current <see cref="T:System.Web.UI.Control" /> object is not in a naming container that implements <see cref="T:System.Web.UI.IDataKeysControl" />.</returns>
		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x00057D80 File Offset: 0x00055F80
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Control DataKeysContainer
		{
			get
			{
				Control control = this.NamingContainer;
				while (control != null && !(control is IDataKeysControl))
				{
					control = control.DataKeysContainer;
				}
				return control;
			}
		}

		/// <summary>Gets the character used to separate control identifiers.</summary>
		/// <returns>The separator character. The default is "$".</returns>
		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x00057DA9 File Offset: 0x00055FA9
		protected char IdSeparator
		{
			get
			{
				if (this.Page != null)
				{
					return this.Page.IdSeparator;
				}
				return this.IdSeparatorFromConfig;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x00057DC5 File Offset: 0x00055FC5
		internal char IdSeparatorFromConfig
		{
			get
			{
				if (!this.EnableLegacyRendering)
				{
					return '$';
				}
				return ':';
			}
		}

		/// <summary>Gets a value indicating whether the control participates in loading its view state by <see cref="P:System.Web.UI.Control.ID" /> instead of index. </summary>
		/// <returns>
		///     <see langword="true" /> if the control loads its view state by <see cref="P:System.Web.UI.Control.ID" />; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x00057DD4 File Offset: 0x00055FD4
		protected bool LoadViewStateByID
		{
			get
			{
				return ViewStateModeByIdAttribute.IsEnabled(base.GetType());
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.Page" /> instance that contains the server control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Page" /> instance that contains the server control.</returns>
		/// <exception cref="T:System.InvalidOperationException">The control is a <see cref="T:System.Web.UI.WebControls.Substitution" /> control.</exception>
		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06001BEC RID: 7148 RVA: 0x00057DE1 File Offset: 0x00055FE1
		// (set) Token: 0x06001BED RID: 7149 RVA: 0x00057E0A File Offset: 0x0005600A
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Control_Page")]
		public virtual Page Page
		{
			get
			{
				if (this._page == null && this.Parent != null)
				{
					this._page = this.Parent.Page;
				}
				return this._page;
			}
			set
			{
				if (this.OwnerControl != null)
				{
					throw new InvalidOperationException();
				}
				this._page = value;
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06001BEE RID: 7150 RVA: 0x00057E21 File Offset: 0x00056021
		// (set) Token: 0x06001BEF RID: 7151 RVA: 0x00057E60 File Offset: 0x00056060
		internal RouteCollection RouteCollection
		{
			get
			{
				if (this._occasionalFields == null || this._occasionalFields.RareFields == null || this._occasionalFields.RareFields.RouteCollection == null)
				{
					return RouteTable.Routes;
				}
				return this._occasionalFields.RareFields.RouteCollection;
			}
			set
			{
				if (value != null)
				{
					this.RareFieldsEnsured.RouteCollection = value;
					return;
				}
				if (this._occasionalFields != null && this._occasionalFields.RareFields != null && this._occasionalFields.RareFields.RouteCollection != null)
				{
					this._occasionalFields.RareFields.RouteCollection = null;
				}
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06001BF0 RID: 7152 RVA: 0x00007722 File Offset: 0x00005922
		internal virtual bool IsReloadable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06001BF1 RID: 7153 RVA: 0x00057EB8 File Offset: 0x000560B8
		internal bool EnableLegacyRendering
		{
			get
			{
				Page page = this.Page;
				if (page != null)
				{
					return page.XhtmlConformanceMode == XhtmlConformanceMode.Legacy;
				}
				return !this.DesignMode && this.Adapter == null && this.GetXhtmlConformanceSection().Mode == XhtmlConformanceMode.Legacy;
			}
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x00057EFC File Offset: 0x000560FC
		internal XhtmlConformanceSection GetXhtmlConformanceSection()
		{
			HttpContext context = this.Context;
			XhtmlConformanceSection xhtmlConformanceSection;
			if (context != null)
			{
				xhtmlConformanceSection = RuntimeConfig.GetConfig(context).XhtmlConformance;
			}
			else
			{
				xhtmlConformanceSection = RuntimeConfig.GetConfig().XhtmlConformance;
			}
			return xhtmlConformanceSection;
		}

		/// <summary>Gets a value that specifies the ASP.NET version that rendered HTML will be compatible with.</summary>
		/// <returns>The ASP.NET version that rendered HTML will be compatible with.</returns>
		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06001BF3 RID: 7155 RVA: 0x00057F30 File Offset: 0x00056130
		// (set) Token: 0x06001BF4 RID: 7156 RVA: 0x00057F8C File Offset: 0x0005618C
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual Version RenderingCompatibility
		{
			get
			{
				if (this._occasionalFields == null || this._occasionalFields.RareFields == null || this._occasionalFields.RareFields.RenderingCompatibility == null)
				{
					return this.RuntimeConfig.Pages.ControlRenderingCompatibilityVersion;
				}
				return this._occasionalFields.RareFields.RenderingCompatibility;
			}
			set
			{
				if (value != null)
				{
					this.RareFieldsEnsured.RenderingCompatibility = value;
					return;
				}
				if (this._occasionalFields != null && this._occasionalFields.RareFields != null && this._occasionalFields.RareFields.RenderingCompatibility != null)
				{
					this._occasionalFields.RareFields.RenderingCompatibility = null;
				}
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06001BF5 RID: 7157 RVA: 0x00057FF0 File Offset: 0x000561F0
		private RuntimeConfig RuntimeConfig
		{
			get
			{
				HttpContext context = this.Context;
				if (context != null)
				{
					return RuntimeConfig.GetConfig(context);
				}
				return RuntimeConfig.GetConfig();
			}
		}

		/// <summary>Gets the URL that corresponds to a set of route parameters.</summary>
		/// <param name="routeParameters">The route parameters.</param>
		/// <returns>The URL that corresponds to the specified route parameters.</returns>
		// Token: 0x06001BF6 RID: 7158 RVA: 0x00058013 File Offset: 0x00056213
		public string GetRouteUrl(object routeParameters)
		{
			return this.GetRouteUrl(new RouteValueDictionary(routeParameters));
		}

		/// <summary>Gets the URL that corresponds to a set of route parameters and a route name.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeParameters">The route parameters.</param>
		/// <returns>The URL that corresponds to the specified route parameters and route name.</returns>
		// Token: 0x06001BF7 RID: 7159 RVA: 0x00058021 File Offset: 0x00056221
		public string GetRouteUrl(string routeName, object routeParameters)
		{
			return this.GetRouteUrl(routeName, new RouteValueDictionary(routeParameters));
		}

		/// <summary>Gets the URL that corresponds to a set of route parameters.</summary>
		/// <param name="routeParameters">The route parameters.</param>
		/// <returns>The URL that corresponds to the specified route parameters.</returns>
		// Token: 0x06001BF8 RID: 7160 RVA: 0x00058030 File Offset: 0x00056230
		public string GetRouteUrl(RouteValueDictionary routeParameters)
		{
			return this.GetRouteUrl(null, routeParameters);
		}

		/// <summary>Gets the URL that corresponds to a set of route parameters and a route name.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeParameters">The route parameters.</param>
		/// <returns>The URL that corresponds to the specified route parameters and route name.</returns>
		// Token: 0x06001BF9 RID: 7161 RVA: 0x0005803C File Offset: 0x0005623C
		public string GetRouteUrl(string routeName, RouteValueDictionary routeParameters)
		{
			VirtualPathData virtualPath = this.RouteCollection.GetVirtualPath(this.Context.Request.RequestContext, routeName, routeParameters);
			if (virtualPath != null)
			{
				return virtualPath.VirtualPath;
			}
			return null;
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x00058074 File Offset: 0x00056274
		internal virtual TemplateControl GetTemplateControl()
		{
			if ((this._occasionalFields == null || this._occasionalFields.TemplateControl == null) && this.Parent != null)
			{
				TemplateControl templateControl = this.Parent.GetTemplateControl();
				if (templateControl != null)
				{
					this.EnsureOccasionalFields();
					this._occasionalFields.TemplateControl = templateControl;
				}
			}
			if (this._occasionalFields == null)
			{
				return null;
			}
			return this._occasionalFields.TemplateControl;
		}

		/// <summary>Gets or sets a reference to the template that contains this control. </summary>
		/// <returns>The <see cref="T:System.Web.UI.TemplateControl" /> instance that contains this control. </returns>
		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06001BFB RID: 7163 RVA: 0x000580D4 File Offset: 0x000562D4
		// (set) Token: 0x06001BFC RID: 7164 RVA: 0x000580DC File Offset: 0x000562DC
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Control_TemplateControl")]
		public TemplateControl TemplateControl
		{
			get
			{
				return this.GetTemplateControl();
			}
			[EditorBrowsable(EditorBrowsableState.Never)]
			set
			{
				if (value != null)
				{
					this.EnsureOccasionalFields();
					this._occasionalFields.TemplateControl = value;
					return;
				}
				if (this._occasionalFields != null && this._occasionalFields.TemplateControl != null)
				{
					this._occasionalFields.TemplateControl = null;
				}
			}
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x00058118 File Offset: 0x00056318
		internal bool IsDescendentOf(Control ancestor)
		{
			Control control = this;
			while (control != ancestor && control.Parent != null)
			{
				control = control.Parent;
			}
			return control == ancestor;
		}

		/// <summary>Gets a reference to the server control's parent control in the page control hierarchy.</summary>
		/// <returns>A reference to the server control's parent control.</returns>
		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06001BFE RID: 7166 RVA: 0x00058140 File Offset: 0x00056340
		[Bindable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Control_Parent")]
		public virtual Control Parent
		{
			get
			{
				return this._parent;
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06001BFF RID: 7167 RVA: 0x00058148 File Offset: 0x00056348
		internal bool IsParentedToUpdatePanel
		{
			get
			{
				for (Control control = this.Parent; control != null; control = control.Parent)
				{
					if (control is IUpdatePanel)
					{
						return true;
					}
				}
				return false;
			}
		}

		/// <summary>Gets the virtual directory of the <see cref="T:System.Web.UI.Page" /> or <see cref="T:System.Web.UI.UserControl" /> that contains the current server control.</summary>
		/// <returns>The virtual directory of the page or user control that contains the server control.</returns>
		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06001C00 RID: 7168 RVA: 0x00058173 File Offset: 0x00056373
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Control_TemplateSourceDirectory")]
		public virtual string TemplateSourceDirectory
		{
			get
			{
				if (this.TemplateControlVirtualDirectory == null)
				{
					return string.Empty;
				}
				return this.TemplateControlVirtualDirectory.VirtualPathStringNoTrailingSlash;
			}
		}

		/// <summary>Gets or sets the application-relative virtual directory of the <see cref="T:System.Web.UI.Page" /> or <see cref="T:System.Web.UI.UserControl" /> object that contains this control.</summary>
		/// <returns>The application-relative virtual directory of the page or user control that contains this control.</returns>
		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001C01 RID: 7169 RVA: 0x00058194 File Offset: 0x00056394
		// (set) Token: 0x06001C02 RID: 7170 RVA: 0x000581A1 File Offset: 0x000563A1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Control_TemplateSourceDirectory")]
		public string AppRelativeTemplateSourceDirectory
		{
			get
			{
				return VirtualPath.GetAppRelativeVirtualPathStringOrEmpty(this.TemplateControlVirtualDirectory);
			}
			[EditorBrowsable(EditorBrowsableState.Never)]
			set
			{
				this.TemplateControlVirtualDirectory = VirtualPath.CreateNonRelativeAllowNull(value);
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001C03 RID: 7171 RVA: 0x000581B0 File Offset: 0x000563B0
		// (set) Token: 0x06001C04 RID: 7172 RVA: 0x00058278 File Offset: 0x00056478
		internal VirtualPath TemplateControlVirtualDirectory
		{
			get
			{
				if (this._occasionalFields != null && this._occasionalFields.TemplateSourceVirtualDirectory != null)
				{
					return this._occasionalFields.TemplateSourceVirtualDirectory;
				}
				TemplateControl templateControl = this.TemplateControl;
				if (templateControl == null)
				{
					HttpContext context = this.Context;
					if (context != null)
					{
						VirtualPath parent = context.Request.CurrentExecutionFilePathObject.Parent;
						if (parent != null)
						{
							this.EnsureOccasionalFields();
							this._occasionalFields.TemplateSourceVirtualDirectory = parent;
						}
					}
					if (this._occasionalFields == null)
					{
						return null;
					}
					return this._occasionalFields.TemplateSourceVirtualDirectory;
				}
				else
				{
					if (templateControl != this)
					{
						VirtualPath templateControlVirtualDirectory = templateControl.TemplateControlVirtualDirectory;
						if (templateControlVirtualDirectory != null)
						{
							this.EnsureOccasionalFields();
							this._occasionalFields.TemplateSourceVirtualDirectory = templateControlVirtualDirectory;
						}
					}
					if (this._occasionalFields == null)
					{
						return null;
					}
					return this._occasionalFields.TemplateSourceVirtualDirectory;
				}
			}
			set
			{
				if (value != null)
				{
					this.EnsureOccasionalFields();
					this._occasionalFields.TemplateSourceVirtualDirectory = value;
					return;
				}
				if (this._occasionalFields != null && this._occasionalFields.TemplateSourceVirtualDirectory != null)
				{
					this._occasionalFields.TemplateSourceVirtualDirectory = null;
				}
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001C05 RID: 7173 RVA: 0x000582C8 File Offset: 0x000564C8
		// (set) Token: 0x06001C06 RID: 7174 RVA: 0x000582D0 File Offset: 0x000564D0
		internal ControlState ControlState
		{
			get
			{
				return this._controlState;
			}
			set
			{
				this._controlState = value;
			}
		}

		/// <summary>Gets information about the container that hosts the current control when rendered on a design surface.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.ISite" /> that contains information about the container that the control is hosted in.</returns>
		/// <exception cref="T:System.InvalidOperationException">The control is a <see cref="T:System.Web.UI.WebControls.Substitution" /> control.</exception>
		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06001C07 RID: 7175 RVA: 0x000582D9 File Offset: 0x000564D9
		// (set) Token: 0x06001C08 RID: 7176 RVA: 0x00058304 File Offset: 0x00056504
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[WebSysDescription("Control_Site")]
		public ISite Site
		{
			get
			{
				if (this.OwnerControl != null)
				{
					return this.OwnerControl.Site;
				}
				if (this.RareFields != null)
				{
					return this.RareFields.Site;
				}
				return null;
			}
			set
			{
				if (this.OwnerControl != null)
				{
					throw new InvalidOperationException(SR.GetString("Substitution_SiteNotAllowed"));
				}
				this.RareFieldsEnsured.Site = value;
				this.flags.Clear(131072);
			}
		}

		/// <summary>Gets or sets a value that indicates whether a server control is rendered as UI on the page.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is visible on the page; otherwise <see langword="false" />.</returns>
		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001C09 RID: 7177 RVA: 0x0005833A File Offset: 0x0005653A
		// (set) Token: 0x06001C0A RID: 7178 RVA: 0x0005836C File Offset: 0x0005656C
		[Bindable(true)]
		[DefaultValue(true)]
		[WebCategory("Behavior")]
		[WebSysDescription("Control_Visible")]
		public virtual bool Visible
		{
			get
			{
				return !this.flags[16] && (this._parent == null || this.DesignMode || this._parent.Visible);
			}
			set
			{
				if (this.flags[2])
				{
					bool flag = !this.flags[16];
					if (flag != value)
					{
						this.flags.Set(32);
					}
				}
				if (!value)
				{
					this.flags.Set(16);
					return;
				}
				this.flags.Clear(16);
			}
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x000583C7 File Offset: 0x000565C7
		private void ResetVisible()
		{
			this.Visible = true;
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x000583D0 File Offset: 0x000565D0
		private bool ShouldSerializeVisible()
		{
			return this.flags[16];
		}

		/// <summary>Gets the unique, hierarchically qualified identifier for the server control.</summary>
		/// <returns>The fully qualified identifier for the server control.</returns>
		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06001C0D RID: 7181 RVA: 0x000583E0 File Offset: 0x000565E0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Control_UniqueID")]
		public virtual string UniqueID
		{
			get
			{
				if (this._cachedUniqueID != null)
				{
					return this._cachedUniqueID;
				}
				Control namingContainer = this.NamingContainer;
				if (namingContainer != null)
				{
					if (this._id == null)
					{
						this.GenerateAutomaticID();
					}
					if (this.Page == namingContainer)
					{
						this._cachedUniqueID = this._id;
					}
					else
					{
						string uniqueIDPrefix = namingContainer.GetUniqueIDPrefix();
						if (uniqueIDPrefix.Length == 0)
						{
							return this._id;
						}
						this._cachedUniqueID = uniqueIDPrefix + this._id;
					}
					return this._cachedUniqueID;
				}
				return this._id;
			}
		}

		/// <summary>Returns the prefixed portion of the <see cref="P:System.Web.UI.Control.UniqueID" /> property of the specified control.</summary>
		/// <param name="control">A control that is within a naming container.</param>
		/// <returns>The prefixed portion of the <see cref="P:System.Web.UI.Control.UniqueID" /> property of the specified control.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.Control.NamingContainer" /> property of <paramref name="control" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="control" /> is <see langword="null" />.</exception>
		// Token: 0x06001C0E RID: 7182 RVA: 0x00058460 File Offset: 0x00056660
		public string GetUniqueIDRelativeTo(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (!this.IsDescendentOf(control.NamingContainer))
			{
				throw new InvalidOperationException(SR.GetString("Control_NotADescendentOfNamingContainer", new object[] { control.ID }));
			}
			if (control.NamingContainer == this.Page)
			{
				return this.UniqueID;
			}
			return this.UniqueID.Substring(control.NamingContainer.UniqueID.Length + 1);
		}

		/// <summary>Occurs when the server control binds to a data source.</summary>
		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06001C0F RID: 7183 RVA: 0x000584DA File Offset: 0x000566DA
		// (remove) Token: 0x06001C10 RID: 7184 RVA: 0x000584ED File Offset: 0x000566ED
		[WebCategory("Data")]
		[WebSysDescription("Control_OnDataBind")]
		public event EventHandler DataBinding
		{
			add
			{
				this.Events.AddHandler(Control.EventDataBinding, value);
			}
			remove
			{
				this.Events.RemoveHandler(Control.EventDataBinding, value);
			}
		}

		/// <summary>Occurs when the server control is initialized, which is the first step in its lifecycle.</summary>
		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06001C11 RID: 7185 RVA: 0x00058500 File Offset: 0x00056700
		// (remove) Token: 0x06001C12 RID: 7186 RVA: 0x00058513 File Offset: 0x00056713
		[WebSysDescription("Control_OnInit")]
		public event EventHandler Init
		{
			add
			{
				this.Events.AddHandler(Control.EventInit, value);
			}
			remove
			{
				this.Events.RemoveHandler(Control.EventInit, value);
			}
		}

		/// <summary>Occurs when the server control is loaded into the <see cref="T:System.Web.UI.Page" /> object.</summary>
		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06001C13 RID: 7187 RVA: 0x00058526 File Offset: 0x00056726
		// (remove) Token: 0x06001C14 RID: 7188 RVA: 0x00058539 File Offset: 0x00056739
		[WebSysDescription("Control_OnLoad")]
		public event EventHandler Load
		{
			add
			{
				this.Events.AddHandler(Control.EventLoad, value);
			}
			remove
			{
				this.Events.RemoveHandler(Control.EventLoad, value);
			}
		}

		/// <summary>Occurs after the <see cref="T:System.Web.UI.Control" /> object is loaded but prior to rendering.</summary>
		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06001C15 RID: 7189 RVA: 0x0005854C File Offset: 0x0005674C
		// (remove) Token: 0x06001C16 RID: 7190 RVA: 0x0005855F File Offset: 0x0005675F
		[WebSysDescription("Control_OnPreRender")]
		public event EventHandler PreRender
		{
			add
			{
				this.Events.AddHandler(Control.EventPreRender, value);
			}
			remove
			{
				this.Events.RemoveHandler(Control.EventPreRender, value);
			}
		}

		/// <summary>Occurs when the server control is unloaded from memory.</summary>
		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06001C17 RID: 7191 RVA: 0x00058572 File Offset: 0x00056772
		// (remove) Token: 0x06001C18 RID: 7192 RVA: 0x00058585 File Offset: 0x00056785
		[WebSysDescription("Control_OnUnload")]
		public event EventHandler Unload
		{
			add
			{
				this.Events.AddHandler(Control.EventUnload, value);
			}
			remove
			{
				this.Events.RemoveHandler(Control.EventUnload, value);
			}
		}

		/// <summary>Applies the style properties defined in the page style sheet to the control.</summary>
		/// <param name="page">The <see cref="T:System.Web.UI.Page" /> containing the control.</param>
		/// <exception cref="T:System.InvalidOperationException">The style sheet is already applied.</exception>
		// Token: 0x06001C19 RID: 7193 RVA: 0x00058598 File Offset: 0x00056798
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual void ApplyStyleSheetSkin(Page page)
		{
			if (page == null)
			{
				return;
			}
			if (this.flags[16384])
			{
				throw new InvalidOperationException(SR.GetString("StyleSheetAreadyAppliedOnControl"));
			}
			if (page.ApplyControlStyleSheet(this))
			{
				this.flags.Set(16384);
			}
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x000585E4 File Offset: 0x000567E4
		private void ApplySkin(Page page)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			if (this.flags[1024])
			{
				return;
			}
			if (ThemeableAttribute.IsTypeThemeable(base.GetType()))
			{
				page.ApplyControlSkin(this);
				this.flags.Set(1024);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.DataBinding" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x06001C1B RID: 7195 RVA: 0x00058638 File Offset: 0x00056838
		protected virtual void OnDataBinding(EventArgs e)
		{
			if (this.HasEvents())
			{
				EventHandler eventHandler = this._events[Control.EventDataBinding] as EventHandler;
				if (eventHandler != null)
				{
					eventHandler(this, e);
				}
			}
		}

		/// <summary>Binds a data source to the invoked server control and all its child controls.</summary>
		// Token: 0x06001C1C RID: 7196 RVA: 0x0005866E File Offset: 0x0005686E
		public virtual void DataBind()
		{
			this.DataBind(true);
		}

		/// <summary>Binds a data source to the invoked server control and all its child controls with an option to raise the <see cref="E:System.Web.UI.Control.DataBinding" /> event. </summary>
		/// <param name="raiseOnDataBinding">
		///       <see langword="true" /> if the <see cref="E:System.Web.UI.Control.DataBinding" /> event is raised; otherwise, <see langword="false" />.</param>
		// Token: 0x06001C1D RID: 7197 RVA: 0x00058678 File Offset: 0x00056878
		protected virtual void DataBind(bool raiseOnDataBinding)
		{
			bool flag = false;
			if (this.IsBindingContainer)
			{
				bool flag2;
				object dataItem = DataBinder.GetDataItem(this, out flag2);
				if (flag2 && this.Page != null)
				{
					this.Page.PushDataBindingContext(dataItem);
					flag = true;
				}
			}
			try
			{
				if (raiseOnDataBinding)
				{
					this.OnDataBinding(EventArgs.Empty);
				}
				this.DataBindChildren();
			}
			finally
			{
				if (flag)
				{
					this.Page.PopDataBindingContext();
				}
			}
		}

		/// <summary>Binds a data source to the server control's child controls.</summary>
		// Token: 0x06001C1E RID: 7198 RVA: 0x000586E8 File Offset: 0x000568E8
		protected virtual void DataBindChildren()
		{
			if (this.HasControls())
			{
				string text = this._controls.SetCollectionReadOnly("Parent_collections_readonly");
				try
				{
					try
					{
						int count = this._controls.Count;
						for (int i = 0; i < count; i++)
						{
							this._controls[i].DataBind();
						}
					}
					finally
					{
						this._controls.SetCollectionReadOnly(text);
					}
				}
				catch
				{
					throw;
				}
			}
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x00058768 File Offset: 0x00056968
		internal void PreventAutoID()
		{
			if (!this.flags[128])
			{
				this.flags.Set(64);
			}
		}

		/// <summary>Notifies the server control that an element, either XML or HTML, was parsed, and adds the element to the server control's <see cref="T:System.Web.UI.ControlCollection" /> object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> that represents the parsed element. </param>
		// Token: 0x06001C20 RID: 7200 RVA: 0x0005878C File Offset: 0x0005698C
		protected virtual void AddParsedSubObject(object obj)
		{
			Control control = obj as Control;
			if (control != null)
			{
				this.Controls.Add(control);
			}
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x000587AF File Offset: 0x000569AF
		private void UpdateNamingContainer(Control namingContainer)
		{
			if (this._namingContainer == null || (this._namingContainer != null && this._namingContainer != namingContainer))
			{
				this.ClearCachedUniqueIDRecursive();
			}
			if (this.EffectiveClientIDModeValue != ClientIDMode.Inherit)
			{
				this.ClearCachedClientID();
				this.ClearEffectiveClientIDMode();
			}
			this._namingContainer = namingContainer;
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x000587EC File Offset: 0x000569EC
		private void ClearCachedUniqueIDRecursive()
		{
			this._cachedUniqueID = null;
			if (this._occasionalFields != null)
			{
				this._occasionalFields.UniqueIDPrefix = null;
			}
			if (this._controls != null)
			{
				int count = this._controls.Count;
				for (int i = 0; i < count; i++)
				{
					this._controls[i].ClearCachedUniqueIDRecursive();
				}
			}
		}

		/// <summary>Creates an identifier for controls that do not have an identifier assigned.</summary>
		// Token: 0x06001C23 RID: 7203 RVA: 0x00058845 File Offset: 0x00056A45
		protected void EnsureID()
		{
			if (this._namingContainer != null)
			{
				if (this._id == null)
				{
					this.GenerateAutomaticID();
				}
				this.flags.Set(2048);
			}
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x00058870 File Offset: 0x00056A70
		private void GenerateAutomaticID()
		{
			this.flags.Set(2097152);
			this._namingContainer.EnsureOccasionalFields();
			Control.OccasionalFields occasionalFields = this._namingContainer._occasionalFields;
			int namedControlsID = occasionalFields.NamedControlsID;
			occasionalFields.NamedControlsID = namedControlsID + 1;
			int num = namedControlsID;
			if (this.EnableLegacyRendering)
			{
				this._id = "_ctl" + num.ToString(NumberFormatInfo.InvariantInfo);
			}
			else if (num < 128)
			{
				this._id = Control.automaticIDs[num];
			}
			else
			{
				this._id = "ctl" + num.ToString(NumberFormatInfo.InvariantInfo);
			}
			this._namingContainer.DirtyNameTable();
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x00058918 File Offset: 0x00056B18
		internal virtual string GetUniqueIDPrefix()
		{
			this.EnsureOccasionalFields();
			if (this._occasionalFields.UniqueIDPrefix == null)
			{
				string uniqueID = this.UniqueID;
				if (!string.IsNullOrEmpty(uniqueID))
				{
					this._occasionalFields.UniqueIDPrefix = uniqueID + this.IdSeparator.ToString();
				}
				else
				{
					this._occasionalFields.UniqueIDPrefix = string.Empty;
				}
			}
			return this._occasionalFields.UniqueIDPrefix;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x06001C26 RID: 7206 RVA: 0x00058984 File Offset: 0x00056B84
		protected internal virtual void OnInit(EventArgs e)
		{
			if (this.HasEvents())
			{
				EventHandler eventHandler = this._events[Control.EventInit] as EventHandler;
				if (eventHandler != null)
				{
					eventHandler(this, e);
				}
			}
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x000589BC File Offset: 0x00056BBC
		internal virtual void InitRecursive(Control namingContainer)
		{
			this.ResolveAdapter();
			if (this._controls != null)
			{
				if (this.flags[128])
				{
					namingContainer = this;
				}
				string text = this._controls.SetCollectionReadOnly("Parent_collections_readonly");
				int count = this._controls.Count;
				for (int i = 0; i < count; i++)
				{
					Control control = this._controls[i];
					control.UpdateNamingContainer(namingContainer);
					if (control._id == null && namingContainer != null && !control.flags[64])
					{
						control.GenerateAutomaticID();
					}
					control._page = this.Page;
					control.InitRecursive(namingContainer);
				}
				this._controls.SetCollectionReadOnly(text);
			}
			if (this._controlState < ControlState.Initialized)
			{
				this._controlState = ControlState.ChildrenInitialized;
				if (this.Page != null && !this.DesignMode && this.Page.ContainsTheme && this.EnableTheming)
				{
					this.ApplySkin(this.Page);
				}
				if (this.AdapterInternal != null)
				{
					this.AdapterInternal.OnInit(EventArgs.Empty);
				}
				else
				{
					this.OnInit(EventArgs.Empty);
				}
				this._controlState = ControlState.Initialized;
			}
			this.TrackViewState();
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x00058AE0 File Offset: 0x00056CE0
		internal async Task InitRecursiveAsync(Control namingContainer, Page page)
		{
			this.ResolveAdapter();
			if (this._controls != null)
			{
				if (this.flags[128])
				{
					namingContainer = this;
				}
				string text = this._controls.SetCollectionReadOnly("Parent_collections_readonly");
				int count = this._controls.Count;
				for (int i = 0; i < count; i++)
				{
					Control control = this._controls[i];
					control.UpdateNamingContainer(namingContainer);
					if (control._id == null && namingContainer != null && !control.flags[64])
					{
						control.GenerateAutomaticID();
					}
					control._page = this.Page;
					control.InitRecursive(namingContainer);
				}
				this._controls.SetCollectionReadOnly(text);
			}
			if (this._controlState < ControlState.Initialized)
			{
				this._controlState = ControlState.ChildrenInitialized;
				if (this.Page != null && !this.DesignMode && this.Page.ContainsTheme && this.EnableTheming)
				{
					this.ApplySkin(this.Page);
				}
				using (page.Context.SyncContext.AllowVoidAsyncOperationsBlock())
				{
					if (this.AdapterInternal != null)
					{
						this.AdapterInternal.OnInit(EventArgs.Empty);
					}
					else
					{
						this.OnInit(EventArgs.Empty);
					}
					await page.GetWaitForPreviousStepCompletionAwaitable();
				}
				IDisposable disposable = null;
				this._controlState = ControlState.Initialized;
			}
			this.TrackViewState();
		}

		/// <summary>Deletes the view-state and control-state information for all the server control's child controls.</summary>
		// Token: 0x06001C29 RID: 7209 RVA: 0x00058B33 File Offset: 0x00056D33
		protected void ClearChildState()
		{
			this.ClearChildControlState();
			this.ClearChildViewState();
		}

		/// <summary>Deletes the control-state information for the server control's child controls. </summary>
		// Token: 0x06001C2A RID: 7210 RVA: 0x00058B41 File Offset: 0x00056D41
		protected void ClearChildControlState()
		{
			if (this.ControlState < ControlState.Initialized)
			{
				return;
			}
			this.flags.Set(262144);
			if (this.Page != null)
			{
				this.Page.RegisterRequiresClearChildControlState(this);
			}
		}

		/// <summary>Deletes the view-state information for all the server control's child controls.</summary>
		// Token: 0x06001C2B RID: 7211 RVA: 0x00058B71 File Offset: 0x00056D71
		protected void ClearChildViewState()
		{
			if (this._occasionalFields != null)
			{
				this._occasionalFields.ControlsViewState = null;
			}
		}

		/// <summary>Sets the <see cref="P:System.Web.UI.Control.ClientIDMode" /> property of the current control instance and of any child controls to <see cref="F:System.Web.UI.ClientIDMode.Inherit" />.</summary>
		// Token: 0x06001C2C RID: 7212 RVA: 0x00058B88 File Offset: 0x00056D88
		protected void ClearEffectiveClientIDMode()
		{
			this.EffectiveClientIDModeValue = ClientIDMode.Inherit;
			if (this.HasControls())
			{
				foreach (object obj in this.Controls)
				{
					Control control = (Control)obj;
					control.ClearEffectiveClientIDMode();
				}
			}
		}

		/// <summary>Sets the cached <see cref="P:System.Web.UI.Control.ClientID" /> value to <see langword="null" />.</summary>
		// Token: 0x06001C2D RID: 7213 RVA: 0x00058BF0 File Offset: 0x00056DF0
		protected void ClearCachedClientID()
		{
			this._cachedPredictableID = null;
			if (this.HasControls())
			{
				foreach (object obj in this.Controls)
				{
					Control control = (Control)obj;
					control.ClearCachedClientID();
				}
			}
		}

		/// <summary>Gets a value indicating whether the current server control's child controls have any saved view-state settings.</summary>
		/// <returns>
		///     <see langword="true" /> if any child controls have saved view state information; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001C2E RID: 7214 RVA: 0x00058C58 File Offset: 0x00056E58
		protected bool HasChildViewState
		{
			get
			{
				return this._occasionalFields != null && this._occasionalFields.ControlsViewState != null && this._occasionalFields.ControlsViewState.Count > 0;
			}
		}

		/// <summary>Sets input focus to a control.</summary>
		// Token: 0x06001C2F RID: 7215 RVA: 0x00058C84 File Offset: 0x00056E84
		public virtual void Focus()
		{
			this.Page.SetFocus(this);
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x00058C94 File Offset: 0x00056E94
		internal void LoadControlStateInternal(object savedStateObj)
		{
			if (this.flags[1048576])
			{
				return;
			}
			this.flags.Set(1048576);
			Pair pair = (Pair)savedStateObj;
			if (pair == null)
			{
				return;
			}
			Page page = this.Page;
			if (page != null && !page.ShouldLoadControlState(this))
			{
				return;
			}
			if (pair.First != null)
			{
				this.LoadControlState(pair.First);
			}
			if (this.AdapterInternal == null || pair.Second == null)
			{
				return;
			}
			this.AdapterInternal.LoadAdapterControlState(pair.Second);
		}

		/// <summary>Restores control-state information from a previous page request that was saved by the <see cref="M:System.Web.UI.Control.SaveControlState" /> method.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the control state to be restored. </param>
		// Token: 0x06001C31 RID: 7217 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void LoadControlState(object savedState)
		{
		}

		/// <summary>Restores view-state information from a previous page request that was saved by the <see cref="M:System.Web.UI.Control.SaveViewState" /> method.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the control state to be restored. </param>
		// Token: 0x06001C32 RID: 7218 RVA: 0x00058D1C File Offset: 0x00056F1C
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this.ViewState.LoadViewState(savedState);
				object obj = this.ViewState["Visible"];
				if (obj != null)
				{
					if (!(bool)obj)
					{
						this.flags.Set(16);
					}
					else
					{
						this.flags.Clear(16);
					}
					this.flags.Set(32);
				}
				object obj2 = this.ViewState["ValidateRequestMode"];
				if (obj2 != null)
				{
					this.flags[1610612736, 29] = (int)obj2;
					this.flags.Set(4194304);
				}
			}
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x00058DBC File Offset: 0x00056FBC
		internal void LoadViewStateRecursive(object savedState)
		{
			if (savedState == null || this.flags[4])
			{
				return;
			}
			if (this.Page != null && this.Page.IsPostBack)
			{
				object obj = null;
				Pair pair = savedState as Pair;
				object obj2;
				ArrayList arrayList;
				if (pair != null)
				{
					obj2 = pair.First;
					arrayList = (ArrayList)pair.Second;
				}
				else
				{
					Triplet triplet = (Triplet)savedState;
					obj2 = triplet.First;
					obj = triplet.Second;
					arrayList = (ArrayList)triplet.Third;
				}
				try
				{
					if (obj != null && this.AdapterInternal != null)
					{
						this.AdapterInternal.LoadAdapterViewState(obj);
					}
					if (obj2 != null)
					{
						this.LoadViewState(obj2);
					}
					if (arrayList != null)
					{
						if (this.LoadViewStateByID)
						{
							this.LoadChildViewStateByID(arrayList);
						}
						else
						{
							this.LoadChildViewStateByIndex(arrayList);
						}
					}
				}
				catch (InvalidCastException)
				{
					throw new HttpException(SR.GetString("Controls_Cant_Change_Between_Posts"));
				}
				catch (IndexOutOfRangeException)
				{
					throw new HttpException(SR.GetString("Controls_Cant_Change_Between_Posts"));
				}
			}
			this._controlState = ControlState.ViewStateLoaded;
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x00058EC4 File Offset: 0x000570C4
		internal void LoadChildViewStateByID(ArrayList childState)
		{
			int count = childState.Count;
			for (int i = 0; i < count; i += 2)
			{
				string text = (string)childState[i];
				object obj = childState[i + 1];
				Control control = this.FindControl(text);
				if (control != null)
				{
					control.LoadViewStateRecursive(obj);
				}
				else
				{
					this.EnsureOccasionalFields();
					if (this._occasionalFields.ControlsViewState == null)
					{
						this._occasionalFields.ControlsViewState = new Hashtable();
					}
					this._occasionalFields.ControlsViewState[text] = obj;
				}
			}
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x00058F48 File Offset: 0x00057148
		internal void LoadChildViewStateByIndex(ArrayList childState)
		{
			ControlCollection controls = this.Controls;
			int count = controls.Count;
			int count2 = childState.Count;
			for (int i = 0; i < count2; i += 2)
			{
				int num = (int)childState[i];
				object obj = childState[i + 1];
				if (num < count)
				{
					controls[num].LoadViewStateRecursive(obj);
				}
				else
				{
					this.EnsureOccasionalFields();
					if (this._occasionalFields.ControlsViewState == null)
					{
						this._occasionalFields.ControlsViewState = new Hashtable();
					}
					this._occasionalFields.ControlsViewState[num] = obj;
				}
			}
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x00058FE1 File Offset: 0x000571E1
		internal void ResolvePhysicalOrVirtualPath(string path, out VirtualPath virtualPath, out string physicalPath)
		{
			if (UrlPath.IsAbsolutePhysicalPath(path))
			{
				physicalPath = path;
				virtualPath = null;
				return;
			}
			physicalPath = null;
			virtualPath = this.TemplateControlVirtualDirectory.Combine(VirtualPath.Create(path));
		}

		/// <summary>Retrieves the physical path that a virtual path, either absolute or relative, maps to.</summary>
		/// <param name="virtualPath">A relative or root relative URL. </param>
		/// <returns>The physical path to the requested file.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is <see langword="null" /> or an empty string ("").</exception>
		// Token: 0x06001C37 RID: 7223 RVA: 0x00059008 File Offset: 0x00057208
		protected internal string MapPathSecure(string virtualPath)
		{
			if (string.IsNullOrEmpty(virtualPath))
			{
				throw new ArgumentNullException("virtualPath", SR.GetString("VirtualPath_Length_Zero"));
			}
			VirtualPath virtualPath2;
			string text;
			this.ResolvePhysicalOrVirtualPath(virtualPath, out virtualPath2, out text);
			if (text == null)
			{
				text = virtualPath2.MapPathInternal(this.TemplateControlVirtualDirectory, true);
			}
			HttpRuntime.CheckFilePermission(text);
			return text;
		}

		/// <summary>Gets a <see cref="T:System.IO.Stream" /> used to read a file.</summary>
		/// <param name="path">The path to the desired file.</param>
		/// <returns>A <see cref="T:System.IO.Stream" /> that references the desired file.</returns>
		/// <exception cref="T:System.Web.HttpException">Access to the specified file was denied.</exception>
		// Token: 0x06001C38 RID: 7224 RVA: 0x00059058 File Offset: 0x00057258
		protected internal Stream OpenFile(string path)
		{
			string text = null;
			VirtualFile virtualFile = null;
			path = path.Trim();
			if (UrlPath.IsAbsolutePhysicalPath(path))
			{
				text = path;
			}
			else
			{
				virtualFile = HostingEnvironment.VirtualPathProvider.GetFile(path);
				MapPathBasedVirtualFile mapPathBasedVirtualFile = virtualFile as MapPathBasedVirtualFile;
				if (mapPathBasedVirtualFile != null)
				{
					text = mapPathBasedVirtualFile.PhysicalPath;
				}
			}
			if (text != null)
			{
				HttpRuntime.CheckFilePermission(text);
			}
			if (virtualFile != null)
			{
				return virtualFile.Open();
			}
			return new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.Read);
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x000590B8 File Offset: 0x000572B8
		internal Stream OpenFileAndGetDependency(VirtualPath virtualPath, string physicalPath, out CacheDependency dependency)
		{
			if (physicalPath == null && HostingEnvironment.UsingMapPathBasedVirtualPathProvider)
			{
				physicalPath = virtualPath.MapPathInternal(this.TemplateControlVirtualDirectory, true);
			}
			Stream stream;
			if (physicalPath != null)
			{
				HttpRuntime.CheckFilePermission(physicalPath);
				stream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
				dependency = new CacheDependency(0, physicalPath);
			}
			else
			{
				stream = virtualPath.OpenFile();
				dependency = VirtualPathProvider.GetCacheDependency(virtualPath);
			}
			return stream;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Load" /> event.</summary>
		/// <param name="e">The <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x06001C3A RID: 7226 RVA: 0x0005910C File Offset: 0x0005730C
		protected internal virtual void OnLoad(EventArgs e)
		{
			if (this.HasEvents())
			{
				EventHandler eventHandler = this._events[Control.EventLoad] as EventHandler;
				if (eventHandler != null)
				{
					eventHandler(this, e);
				}
			}
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x00059144 File Offset: 0x00057344
		internal virtual void LoadRecursive()
		{
			if (this._controlState < ControlState.Loaded)
			{
				if (this.AdapterInternal != null)
				{
					this.AdapterInternal.OnLoad(EventArgs.Empty);
				}
				else
				{
					this.OnLoad(EventArgs.Empty);
				}
			}
			if (this._controls != null)
			{
				string text = this._controls.SetCollectionReadOnly("Parent_collections_readonly");
				int count = this._controls.Count;
				for (int i = 0; i < count; i++)
				{
					this._controls[i].LoadRecursive();
				}
				this._controls.SetCollectionReadOnly(text);
			}
			if (this._controlState < ControlState.Loaded)
			{
				this._controlState = ControlState.Loaded;
			}
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x000591E0 File Offset: 0x000573E0
		internal async Task LoadRecursiveAsync(Page page)
		{
			if (this._controlState < ControlState.Loaded)
			{
				using (page.Context.SyncContext.AllowVoidAsyncOperationsBlock())
				{
					if (this.AdapterInternal != null)
					{
						this.AdapterInternal.OnLoad(EventArgs.Empty);
					}
					else
					{
						this.OnLoad(EventArgs.Empty);
					}
					await page.GetWaitForPreviousStepCompletionAwaitable();
				}
				IDisposable disposable = null;
			}
			if (this._controls != null)
			{
				string text = this._controls.SetCollectionReadOnly("Parent_collections_readonly");
				int count = this._controls.Count;
				for (int i = 0; i < count; i++)
				{
					this._controls[i].LoadRecursive();
				}
				this._controls.SetCollectionReadOnly(text);
			}
			if (this._controlState < ControlState.Loaded)
			{
				this._controlState = ControlState.Loaded;
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x06001C3D RID: 7229 RVA: 0x0005922C File Offset: 0x0005742C
		protected internal virtual void OnPreRender(EventArgs e)
		{
			if (this.HasEvents())
			{
				EventHandler eventHandler = this._events[Control.EventPreRender] as EventHandler;
				if (eventHandler != null)
				{
					eventHandler(this, e);
				}
			}
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x00059264 File Offset: 0x00057464
		internal virtual void PreRenderRecursiveInternal()
		{
			if (!this.Visible)
			{
				this.flags.Set(16);
			}
			else
			{
				this.flags.Clear(16);
				this.EnsureChildControls();
				if (this.AdapterInternal != null)
				{
					this.AdapterInternal.OnPreRender(EventArgs.Empty);
				}
				else
				{
					this.OnPreRender(EventArgs.Empty);
				}
				if (this._controls != null)
				{
					string text = this._controls.SetCollectionReadOnly("Parent_collections_readonly");
					int count = this._controls.Count;
					for (int i = 0; i < count; i++)
					{
						this._controls[i].PreRenderRecursiveInternal();
					}
					this._controls.SetCollectionReadOnly(text);
				}
			}
			this._controlState = ControlState.PreRendered;
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x0005931C File Offset: 0x0005751C
		internal async Task PreRenderRecursiveInternalAsync(Page page)
		{
			if (!this.Visible)
			{
				this.flags.Set(16);
			}
			else
			{
				this.flags.Clear(16);
				IDisposable disposable;
				if (AppSettings.EnableAsyncModelBinding)
				{
					using (page.Context.SyncContext.AllowVoidAsyncOperationsBlock())
					{
						this.EnsureChildControls();
						await page.GetWaitForPreviousStepCompletionAwaitable();
					}
					disposable = null;
				}
				else
				{
					this.EnsureChildControls();
				}
				using (page.Context.SyncContext.AllowVoidAsyncOperationsBlock())
				{
					if (this.AdapterInternal != null)
					{
						this.AdapterInternal.OnPreRender(EventArgs.Empty);
					}
					else
					{
						this.OnPreRender(EventArgs.Empty);
					}
					await page.GetWaitForPreviousStepCompletionAwaitable();
				}
				disposable = null;
				if (this._controls != null)
				{
					string oldmsg = this._controls.SetCollectionReadOnly("Parent_collections_readonly");
					int controlCount = this._controls.Count;
					for (int i = 0; i < controlCount; i++)
					{
						if (AppSettings.EnableAsyncModelBinding)
						{
							await this._controls[i].PreRenderRecursiveInternalAsync(page);
						}
						else
						{
							this._controls[i].PreRenderRecursiveInternal();
						}
					}
					this._controls.SetCollectionReadOnly(oldmsg);
					oldmsg = null;
				}
			}
			this._controlState = ControlState.PreRendered;
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x00059367 File Offset: 0x00057567
		internal int EstimateStateSize(object state)
		{
			if (state == null)
			{
				return 0;
			}
			return Util.SerializeWithAssert(new ObjectStateFormatter(), state).Length;
		}

		/// <summary>Gathers information about the server control and delivers it to the <see cref="P:System.Web.UI.Page.Trace" /> property to be displayed when tracing is enabled for the page.</summary>
		/// <param name="parentId">The identifier of the control's parent. </param>
		/// <param name="calcViewState">A Boolean that indicates whether the view-state size is calculated. </param>
		// Token: 0x06001C41 RID: 7233 RVA: 0x00059380 File Offset: 0x00057580
		protected void BuildProfileTree(string parentId, bool calcViewState)
		{
			calcViewState = calcViewState && !this.flags[4];
			int num;
			if (calcViewState)
			{
				num = this.EstimateStateSize(this.SaveViewState());
			}
			else
			{
				num = 0;
			}
			int num2 = 0;
			if (this.Page != null && this.Page._registeredControlsRequiringControlState != null && this.Page._registeredControlsRequiringControlState.Contains(this))
			{
				num2 = this.EstimateStateSize(this.SaveControlStateInternal());
			}
			this.Page.Trace.AddNewControl(this.UniqueID, parentId, base.GetType().FullName, num, num2);
			if (this._controls != null)
			{
				int count = this._controls.Count;
				for (int i = 0; i < count; i++)
				{
					this._controls[i].BuildProfileTree(this.UniqueID, calcViewState);
				}
			}
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x0005944C File Offset: 0x0005764C
		internal object SaveControlStateInternal()
		{
			object obj = this.SaveControlState();
			object obj2 = null;
			if (this.AdapterInternal != null)
			{
				obj2 = this.AdapterInternal.SaveAdapterControlState();
			}
			if (obj != null || obj2 != null)
			{
				return new Pair(obj, obj2);
			}
			return null;
		}

		/// <summary>Saves any server control state changes that have occurred since the time the page was posted back to the server.</summary>
		/// <returns>Returns the server control's current state. If there is no state associated with the control, this method returns <see langword="null" />.</returns>
		// Token: 0x06001C43 RID: 7235 RVA: 0x0000298D File Offset: 0x00000B8D
		protected internal virtual object SaveControlState()
		{
			return null;
		}

		/// <summary>Saves any server control view-state changes that have occurred since the time the page was posted back to the server.</summary>
		/// <returns>Returns the server control's current view state. If there is no view state associated with the control, this method returns <see langword="null" />.</returns>
		// Token: 0x06001C44 RID: 7236 RVA: 0x00059488 File Offset: 0x00057688
		protected virtual object SaveViewState()
		{
			if (this.flags[32])
			{
				this.ViewState["Visible"] = !this.flags[16];
			}
			if (this.flags[4194304])
			{
				this.ViewState["ValidateRequestMode"] = (int)this.ValidateRequestMode;
			}
			if (this._viewState != null)
			{
				return this._viewState.SaveViewState();
			}
			return null;
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x0005950C File Offset: 0x0005770C
		internal object SaveViewStateRecursive(ViewStateMode inheritedMode)
		{
			if (this.flags[4])
			{
				return null;
			}
			bool flag;
			if (this.flags[8388608])
			{
				if (this.flags[16777216])
				{
					flag = true;
					inheritedMode = ViewStateMode.Enabled;
				}
				else
				{
					flag = false;
					inheritedMode = ViewStateMode.Disabled;
				}
			}
			else
			{
				flag = inheritedMode == ViewStateMode.Enabled;
			}
			object obj = null;
			object obj2 = null;
			if (flag)
			{
				if (this.AdapterInternal != null)
				{
					obj = this.AdapterInternal.SaveAdapterViewState();
				}
				obj2 = this.SaveViewState();
			}
			ArrayList arrayList = null;
			if (this.HasControls())
			{
				ControlCollection controls = this._controls;
				int count = controls.Count;
				bool loadViewStateByID = this.LoadViewStateByID;
				for (int i = 0; i < count; i++)
				{
					Control control = controls[i];
					object obj3 = control.SaveViewStateRecursive(inheritedMode);
					if (obj3 != null)
					{
						if (arrayList == null)
						{
							arrayList = new ArrayList(count);
						}
						if (loadViewStateByID)
						{
							control.EnsureID();
							arrayList.Add(control.ID);
						}
						else
						{
							arrayList.Add(i);
						}
						arrayList.Add(obj3);
					}
				}
			}
			if (this.AdapterInternal != null)
			{
				if (obj2 != null || obj != null || arrayList != null)
				{
					return new Triplet(obj2, obj, arrayList);
				}
			}
			else if (obj2 != null || arrayList != null)
			{
				return new Pair(obj2, arrayList);
			}
			return null;
		}

		/// <summary>Sends server control content to a provided <see cref="T:System.Web.UI.HtmlTextWriter" /> object, which writes the content to be rendered on the client.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> object that receives the server control content. </param>
		// Token: 0x06001C46 RID: 7238 RVA: 0x00059638 File Offset: 0x00057838
		protected internal virtual void Render(HtmlTextWriter writer)
		{
			this.RenderChildren(writer);
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x00059644 File Offset: 0x00057844
		internal void RenderChildrenInternal(HtmlTextWriter writer, ICollection children)
		{
			if (this.RareFields != null && this.RareFields.RenderMethod != null)
			{
				writer.BeginRender();
				this.RareFields.RenderMethod(writer, this);
				writer.EndRender();
				return;
			}
			if (children != null)
			{
				foreach (object obj in children)
				{
					Control control = (Control)obj;
					control.RenderControl(writer);
				}
			}
		}

		/// <summary>Outputs the content of a server control's children to a provided <see cref="T:System.Web.UI.HtmlTextWriter" /> object, which writes the content to be rendered on the client.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> object that receives the rendered content. </param>
		// Token: 0x06001C48 RID: 7240 RVA: 0x000596D0 File Offset: 0x000578D0
		protected internal virtual void RenderChildren(HtmlTextWriter writer)
		{
			ICollection controls = this._controls;
			this.RenderChildrenInternal(writer, controls);
		}

		/// <summary>Outputs server control content to a provided <see cref="T:System.Web.UI.HtmlTextWriter" /> object and stores tracing information about the control if tracing is enabled.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> object that receives the control content. </param>
		// Token: 0x06001C49 RID: 7241 RVA: 0x000596EC File Offset: 0x000578EC
		public virtual void RenderControl(HtmlTextWriter writer)
		{
			this.RenderControl(writer, this.Adapter);
		}

		/// <summary>Outputs server control content to a provided <see cref="T:System.Web.UI.HtmlTextWriter" /> object using a provided <see cref="T:System.Web.UI.Adapters.ControlAdapter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the control content.</param>
		/// <param name="adapter">The <see cref="T:System.Web.UI.Adapters.ControlAdapter" /> that defines the rendering.</param>
		// Token: 0x06001C4A RID: 7242 RVA: 0x000596FC File Offset: 0x000578FC
		protected void RenderControl(HtmlTextWriter writer, ControlAdapter adapter)
		{
			if (this.flags[16] || this.flags[512])
			{
				this.TraceNonRenderingControlInternal(writer);
				return;
			}
			HttpContext httpContext = ((this.Page == null) ? null : this.Page._context);
			if (httpContext != null && httpContext.TraceIsEnabled)
			{
				int bufferedLength = httpContext.Response.GetBufferedLength();
				this.RenderControlInternal(writer, adapter);
				int bufferedLength2 = httpContext.Response.GetBufferedLength();
				httpContext.Trace.AddControlSize(this.UniqueID, bufferedLength2 - bufferedLength);
				return;
			}
			this.RenderControlInternal(writer, adapter);
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x00059794 File Offset: 0x00057994
		private void RenderControlInternal(HtmlTextWriter writer, ControlAdapter adapter)
		{
			try
			{
				this.BeginRenderTracing(writer, this);
				if (adapter != null)
				{
					adapter.BeginRender(writer);
					adapter.Render(writer);
					adapter.EndRender(writer);
				}
				else
				{
					this.Render(writer);
				}
			}
			finally
			{
				this.EndRenderTracing(writer, this);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Unload" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains event data. </param>
		// Token: 0x06001C4C RID: 7244 RVA: 0x000597E8 File Offset: 0x000579E8
		protected internal virtual void OnUnload(EventArgs e)
		{
			if (this.HasEvents())
			{
				EventHandler eventHandler = this._events[Control.EventUnload] as EventHandler;
				if (eventHandler != null)
				{
					eventHandler(this, e);
				}
			}
		}

		/// <summary>Enables a server control to perform final clean up before it is released from memory.</summary>
		// Token: 0x06001C4D RID: 7245 RVA: 0x00059820 File Offset: 0x00057A20
		public virtual void Dispose()
		{
			if (this.Site != null)
			{
				IContainer container = (IContainer)this.Site.GetService(typeof(IContainer));
				if (container != null)
				{
					container.Remove(this);
					EventHandler eventHandler = this.Events[Control.EventDisposed] as EventHandler;
					if (eventHandler != null)
					{
						eventHandler(this, EventArgs.Empty);
					}
				}
			}
			if (this._occasionalFields != null)
			{
				this._occasionalFields.Dispose();
			}
			if (this._events != null)
			{
				this._events.Dispose();
				this._events = null;
			}
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x000598B0 File Offset: 0x00057AB0
		internal virtual void UnloadRecursive(bool dispose)
		{
			Page page = this.Page;
			if (page != null && page.RequiresControlState(this))
			{
				page.UnregisterRequiresControlState(this);
				this.RareFieldsEnsured.RequiredControlState = true;
			}
			if (this.flags[2097152])
			{
				this._id = null;
				this.flags.Clear(2097152);
			}
			if (this._controls != null)
			{
				string text = this._controls.SetCollectionReadOnly("Parent_collections_readonly");
				int count = this._controls.Count;
				for (int i = 0; i < count; i++)
				{
					this._controls[i].UnloadRecursive(dispose);
				}
				this._controls.SetCollectionReadOnly(text);
			}
			if (this.AdapterInternal != null)
			{
				this.AdapterInternal.OnUnload(EventArgs.Empty);
			}
			else
			{
				this.OnUnload(EventArgs.Empty);
			}
			if (dispose)
			{
				this.Dispose();
			}
			if (this.IsReloadable)
			{
				this._controlState = ControlState.Constructed;
			}
		}

		/// <summary>Assigns any sources of the event and its information to the control's parent.</summary>
		/// <param name="source">The source of the event. </param>
		/// <param name="args">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x06001C4F RID: 7247 RVA: 0x0005999C File Offset: 0x00057B9C
		protected void RaiseBubbleEvent(object source, EventArgs args)
		{
			for (Control control = this.Parent; control != null; control = control.Parent)
			{
				if (control.OnBubbleEvent(source, args))
				{
					return;
				}
			}
		}

		/// <summary>Determines whether the event for the server control is passed up the page's UI server control hierarchy.</summary>
		/// <param name="source">The source of the event. </param>
		/// <param name="args">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x06001C50 RID: 7248 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool OnBubbleEvent(object source, EventArgs args)
		{
			return false;
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.ControlCollection" /> object that represents the child controls for a specified server control in the UI hierarchy.</summary>
		/// <returns>The collection of child controls for the specified server control.</returns>
		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06001C51 RID: 7249 RVA: 0x000599C7 File Offset: 0x00057BC7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Control_Controls")]
		public virtual ControlCollection Controls
		{
			get
			{
				if (this._controls == null)
				{
					this._controls = this.CreateControlCollection();
				}
				return this._controls;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the control checks client input from the browser for potentially dangerous values.</summary>
		/// <returns>A value that determines whether the control checks client input. Values can include <see cref="F:System.Web.UI.ValidateRequestMode.Disabled" />, <see cref="F:System.Web.UI.ValidateRequestMode.Enabled" />, and <see cref="F:System.Web.UI.ValidateRequestMode.Inherit" />. The default is <see cref="F:System.Web.UI.ValidateRequestMode.Inherit" />, which means that the control gets the value from its parent.</returns>
		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06001C52 RID: 7250 RVA: 0x000599E3 File Offset: 0x00057BE3
		// (set) Token: 0x06001C53 RID: 7251 RVA: 0x000599F7 File Offset: 0x00057BF7
		[WebCategory("Behavior")]
		[WebSysDescription("Control_ValidateRequestMode")]
		[DefaultValue(ValidateRequestMode.Inherit)]
		public virtual ValidateRequestMode ValidateRequestMode
		{
			get
			{
				return (ValidateRequestMode)this.flags[1610612736, 29];
			}
			set
			{
				this.SetValidateRequestModeInternal(value, true);
			}
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x00059A04 File Offset: 0x00057C04
		internal void SetValidateRequestModeInternal(ValidateRequestMode value, bool setDirty)
		{
			if (value < ValidateRequestMode.Inherit || value > ValidateRequestMode.Enabled)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			int num = this.flags[1610612736, 29];
			if (setDirty && num != (int)value)
			{
				this.flags.Set(4194304);
			}
			this.flags[1610612736, 29] = (int)value;
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x00059A64 File Offset: 0x00057C64
		internal bool CalculateEffectiveValidateRequest()
		{
			RuntimeConfig config = RuntimeConfig.GetConfig();
			HttpRuntimeSection httpRuntime = config.HttpRuntime;
			if (httpRuntime.RequestValidationMode >= VersionUtil.Framework45)
			{
				for (Control control = this; control != null; control = control.Parent)
				{
					ValidateRequestMode validateRequestMode = control.ValidateRequestMode;
					if (validateRequestMode != ValidateRequestMode.Inherit)
					{
						return validateRequestMode == ValidateRequestMode.Enabled;
					}
				}
			}
			return true;
		}

		/// <summary>Gets a dictionary of state information that allows you to save and restore the view state of a server control across multiple requests for the same page.</summary>
		/// <returns>An instance of the <see cref="T:System.Web.UI.StateBag" /> class that contains the server control's view-state information.</returns>
		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001C56 RID: 7254 RVA: 0x00059AAE File Offset: 0x00057CAE
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Control_State")]
		protected virtual StateBag ViewState
		{
			get
			{
				if (this._viewState != null)
				{
					return this._viewState;
				}
				this._viewState = new StateBag(this.ViewStateIgnoresCase);
				if (this.IsTrackingViewState)
				{
					this._viewState.TrackViewState();
				}
				return this._viewState;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.StateBag" /> object is case-insensitive.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.StateBag" /> instance is case-insensitive; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06001C57 RID: 7255 RVA: 0x00007722 File Offset: 0x00005922
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected virtual bool ViewStateIgnoresCase
		{
			get
			{
				return false;
			}
		}

		/// <summary>Called after a child control is added to the <see cref="P:System.Web.UI.Control.Controls" /> collection of the <see cref="T:System.Web.UI.Control" /> object.</summary>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> that has been added. </param>
		/// <param name="index">The index of the control in the <see cref="P:System.Web.UI.Control.Controls" /> collection. </param>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="control" /> is a <see cref="T:System.Web.UI.WebControls.Substitution" />  control.</exception>
		// Token: 0x06001C58 RID: 7256 RVA: 0x00059AEC File Offset: 0x00057CEC
		protected internal virtual void AddedControl(Control control, int index)
		{
			if (control.OwnerControl != null)
			{
				throw new InvalidOperationException(SR.GetString("Substitution_NotAllowed"));
			}
			if (control._parent != null)
			{
				control._parent.Controls.Remove(control);
			}
			control._parent = this;
			control._page = this.Page;
			control.flags.Clear(131072);
			Control control2 = (this.flags[128] ? this : this._namingContainer);
			if (control2 != null)
			{
				control.UpdateNamingContainer(control2);
				if (control._id == null && !control.flags[64])
				{
					control.GenerateAutomaticID();
				}
				else if (control._id != null || control._controls != null)
				{
					control2.DirtyNameTable();
				}
			}
			if (this._controlState >= ControlState.ChildrenInitialized)
			{
				control.InitRecursive(control2);
				if (control._controlState >= ControlState.Initialized && control.RareFields != null && control.RareFields.RequiredControlState)
				{
					this.Page.RegisterRequiresControlState(control);
				}
				if (this._controlState >= ControlState.ViewStateLoaded)
				{
					object obj = null;
					if (this._occasionalFields != null && this._occasionalFields.ControlsViewState != null)
					{
						obj = this._occasionalFields.ControlsViewState[index];
						if (this.LoadViewStateByID)
						{
							control.EnsureID();
							obj = this._occasionalFields.ControlsViewState[control.ID];
							this._occasionalFields.ControlsViewState.Remove(control.ID);
						}
						else
						{
							obj = this._occasionalFields.ControlsViewState[index];
							this._occasionalFields.ControlsViewState.Remove(index);
						}
					}
					control.LoadViewStateRecursive(obj);
					if (this._controlState >= ControlState.Loaded)
					{
						control.LoadRecursive();
						if (this._controlState >= ControlState.PreRendered)
						{
							control.PreRenderRecursiveInternal();
						}
					}
				}
			}
		}

		/// <summary>Creates a new <see cref="T:System.Web.UI.ControlCollection" /> object to hold the child controls (both literal and server) of the server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> object to contain the current server control's child server controls.</returns>
		// Token: 0x06001C59 RID: 7257 RVA: 0x00059CB4 File Offset: 0x00057EB4
		protected virtual ControlCollection CreateControlCollection()
		{
			return new ControlCollection(this);
		}

		/// <summary>Called by the ASP.NET page framework to notify server controls that use composition-based implementation to create any child controls they contain in preparation for posting back or rendering.</summary>
		// Token: 0x06001C5A RID: 7258 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void CreateChildControls()
		{
		}

		/// <summary>Gets a value that indicates whether the server control's child controls have been created.</summary>
		/// <returns>
		///     <see langword="true" /> if child controls have been created; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06001C5B RID: 7259 RVA: 0x00059CBC File Offset: 0x00057EBC
		// (set) Token: 0x06001C5C RID: 7260 RVA: 0x00059CCA File Offset: 0x00057ECA
		protected bool ChildControlsCreated
		{
			get
			{
				return this.flags[8];
			}
			set
			{
				if (!value && this.flags[8])
				{
					this.Controls.Clear();
				}
				if (value)
				{
					this.flags.Set(8);
					return;
				}
				this.flags.Clear(8);
			}
		}

		/// <summary>Converts a URL into one that is usable on the requesting client.</summary>
		/// <param name="relativeUrl">The URL associated with the <see cref="P:System.Web.UI.Control.TemplateSourceDirectory" /> property. </param>
		/// <returns>The converted URL.</returns>
		/// <exception cref="T:System.ArgumentNullException">Occurs if the <paramref name="relativeUrl" /> parameter contains <see langword="null" />. </exception>
		// Token: 0x06001C5D RID: 7261 RVA: 0x00059D04 File Offset: 0x00057F04
		public string ResolveUrl(string relativeUrl)
		{
			if (relativeUrl == null)
			{
				throw new ArgumentNullException("relativeUrl");
			}
			if (relativeUrl.Length == 0 || !UrlPath.IsRelativeUrl(relativeUrl))
			{
				return relativeUrl;
			}
			string appRelativeTemplateSourceDirectory = this.AppRelativeTemplateSourceDirectory;
			if (string.IsNullOrEmpty(appRelativeTemplateSourceDirectory))
			{
				return relativeUrl;
			}
			string text = UrlPath.Combine(appRelativeTemplateSourceDirectory, relativeUrl);
			return this.Context.Response.ApplyAppPathModifier(text);
		}

		/// <summary>Gets a URL that can be used by the browser.</summary>
		/// <param name="relativeUrl">A URL relative to the current page.</param>
		/// <returns>A fully qualified URL to the specified resource suitable for use on the browser.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="relativeUrl" /> is <see langword="null" />.</exception>
		// Token: 0x06001C5E RID: 7262 RVA: 0x00059D5C File Offset: 0x00057F5C
		public string ResolveClientUrl(string relativeUrl)
		{
			if (this.DesignMode && this.Page != null && this.Page.Site != null)
			{
				IUrlResolutionService urlResolutionService = (IUrlResolutionService)this.Page.Site.GetService(typeof(IUrlResolutionService));
				if (urlResolutionService != null)
				{
					return urlResolutionService.ResolveClientUrl(relativeUrl);
				}
			}
			if (relativeUrl == null)
			{
				throw new ArgumentNullException("relativeUrl");
			}
			string virtualPathString = VirtualPath.GetVirtualPathString(this.TemplateControlVirtualDirectory);
			if (string.IsNullOrEmpty(virtualPathString))
			{
				return relativeUrl;
			}
			string text = this.Context.Request.ClientBaseDir.VirtualPathString;
			if (!UrlPath.IsAppRelativePath(relativeUrl))
			{
				if (StringUtil.EqualsIgnoreCase(text, virtualPathString))
				{
					return relativeUrl;
				}
				if (relativeUrl.Length == 0 || !UrlPath.IsRelativeUrl(relativeUrl))
				{
					return relativeUrl;
				}
			}
			string text2 = UrlPath.Combine(virtualPathString, relativeUrl);
			text = UrlPath.AppendSlashToPathIfNeeded(text);
			return HttpUtility.UrlPathEncode(UrlPath.MakeRelative(text, text2));
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x00059E2D File Offset: 0x0005802D
		internal void DirtyNameTable()
		{
			if (this._occasionalFields != null)
			{
				this._occasionalFields.NamedControls = null;
			}
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x00059E43 File Offset: 0x00058043
		private void EnsureNamedControlsTable()
		{
			this._occasionalFields.NamedControls = new HybridDictionary(this._occasionalFields.NamedControlsID, true);
			this.FillNamedControlsTable(this, this._controls);
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x00059E70 File Offset: 0x00058070
		private void FillNamedControlsTable(Control namingContainer, ControlCollection controls)
		{
			int count = controls.Count;
			for (int i = 0; i < count; i++)
			{
				Control control = controls[i];
				if (control._id != null)
				{
					try
					{
						namingContainer.EnsureOccasionalFields();
						namingContainer._occasionalFields.NamedControls.Add(control._id, control);
					}
					catch
					{
						throw new HttpException(SR.GetString("Duplicate_id_used", new object[] { control._id, "FindControl" }));
					}
				}
				if (control.HasControls() && !control.flags[128])
				{
					this.FillNamedControlsTable(namingContainer, control.Controls);
				}
			}
		}

		/// <summary>Searches the current naming container for a server control with the specified <paramref name="id" /> parameter.</summary>
		/// <param name="id">The identifier for the control to be found. </param>
		/// <returns>The specified control, or <see langword="null" /> if the specified control does not exist.</returns>
		// Token: 0x06001C62 RID: 7266 RVA: 0x00059F24 File Offset: 0x00058124
		public virtual Control FindControl(string id)
		{
			return this.FindControl(id, 0);
		}

		/// <summary>Searches the current naming container for a server control with the specified <paramref name="id" /> and an integer, specified in the <paramref name="pathOffset" /> parameter, which aids in the search. You should not override this version of the <see cref="Overload:System.Web.UI.Control.FindControl" /> method.</summary>
		/// <param name="id">The identifier for the control to be found. </param>
		/// <param name="pathOffset">The number of controls up the page control hierarchy needed to reach a naming container. </param>
		/// <returns>The specified control, or <see langword="null" /> if the specified control does not exist.</returns>
		// Token: 0x06001C63 RID: 7267 RVA: 0x00059F30 File Offset: 0x00058130
		protected virtual Control FindControl(string id, int pathOffset)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			this.EnsureChildControls();
			if (!this.flags[128])
			{
				Control namingContainer = this.NamingContainer;
				if (namingContainer != null)
				{
					return namingContainer.FindControl(id, pathOffset);
				}
				return null;
			}
			else
			{
				if (this.HasControls())
				{
					this.EnsureOccasionalFields();
					if (this._occasionalFields.NamedControls == null)
					{
						this.EnsureNamedControlsTable();
					}
				}
				if (this._occasionalFields == null || this._occasionalFields.NamedControls == null)
				{
					return null;
				}
				char[] array = new char[] { '$', ':' };
				int num = id.IndexOfAny(array, pathOffset);
				string text;
				if (num == -1)
				{
					text = id.Substring(pathOffset);
					return this._occasionalFields.NamedControls[text] as Control;
				}
				text = id.Substring(pathOffset, num - pathOffset);
				Control control = this._occasionalFields.NamedControls[text] as Control;
				if (control == null)
				{
					return null;
				}
				return control.FindControl(id, num + 1);
			}
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x0005A018 File Offset: 0x00058218
		internal Control FindControlFromPageIfNecessary(string id)
		{
			Control control = this.FindControl(id);
			if (control == null && this.Page != null)
			{
				char[] array = new char[] { '$', ':' };
				if (id.IndexOfAny(array) != -1)
				{
					control = this.Page.FindControl(id);
				}
			}
			return control;
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x0005A061 File Offset: 0x00058261
		internal void ClearNamingContainer()
		{
			this.EnsureOccasionalFields();
			this._occasionalFields.NamedControlsID = 0;
			this.DirtyNameTable();
		}

		/// <summary>Gets design-time data for a control.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> containing the design-time data for the control.</returns>
		// Token: 0x06001C66 RID: 7270 RVA: 0x0005A07C File Offset: 0x0005827C
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected virtual IDictionary GetDesignModeState()
		{
			Control.ControlRareFields rareFieldsEnsured = this.RareFieldsEnsured;
			if (rareFieldsEnsured.DesignModeState == null)
			{
				rareFieldsEnsured.DesignModeState = new HybridDictionary();
			}
			return rareFieldsEnsured.DesignModeState;
		}

		/// <summary>Determines if the server control contains any child controls.</summary>
		/// <returns>
		///     <see langword="true" /> if the control contains other controls; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001C67 RID: 7271 RVA: 0x0005A0A9 File Offset: 0x000582A9
		public virtual bool HasControls()
		{
			return this._controls != null && this._controls.Count > 0;
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x0005A0C3 File Offset: 0x000582C3
		internal bool HasRenderingData()
		{
			return this.HasControls() || this.HasRenderDelegate();
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x0005A0D5 File Offset: 0x000582D5
		internal bool HasRenderDelegate()
		{
			return this.RareFields != null && this.RareFields.RenderMethod != null;
		}

		/// <summary>Determines if the server control holds only literal content.</summary>
		/// <returns>
		///     <see langword="true" /> if the server control contains solely literal content; otherwise <see langword="false" />.</returns>
		// Token: 0x06001C6A RID: 7274 RVA: 0x0005A0EF File Offset: 0x000582EF
		protected bool IsLiteralContent()
		{
			return this._controls != null && this._controls.Count == 1 && this._controls[0] is LiteralControl;
		}

		/// <summary>Gets a value that indicates whether the server control is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06001C6B RID: 7275 RVA: 0x0005A11D File Offset: 0x0005831D
		protected bool IsTrackingViewState
		{
			get
			{
				return this.flags[2];
			}
		}

		/// <summary>Causes tracking of view-state changes to the server control so they can be stored in the server control's <see cref="T:System.Web.UI.StateBag" /> object. This object is accessible through the <see cref="P:System.Web.UI.Control.ViewState" /> property.</summary>
		// Token: 0x06001C6C RID: 7276 RVA: 0x0005A12B File Offset: 0x0005832B
		protected virtual void TrackViewState()
		{
			if (this._viewState != null)
			{
				this._viewState.TrackViewState();
			}
			this.flags.Set(2);
		}

		/// <summary>Determines whether the server control contains child controls. If it does not, it creates child controls.</summary>
		// Token: 0x06001C6D RID: 7277 RVA: 0x0005A14C File Offset: 0x0005834C
		protected virtual void EnsureChildControls()
		{
			if (!this.ChildControlsCreated && !this.flags[256])
			{
				this.flags.Set(256);
				try
				{
					this.ResolveAdapter();
					if (this.AdapterInternal != null)
					{
						this.AdapterInternal.CreateChildControls();
					}
					else
					{
						this.CreateChildControls();
					}
					this.ChildControlsCreated = true;
				}
				finally
				{
					this.flags.Clear(256);
				}
			}
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x0005A1D0 File Offset: 0x000583D0
		internal void SetControlBuilder(ControlBuilder controlBuilder)
		{
			this.RareFieldsEnsured.ControlBuilder = controlBuilder;
		}

		/// <summary>Called after a child control is removed from the <see cref="P:System.Web.UI.Control.Controls" /> collection of the <see cref="T:System.Web.UI.Control" /> object.</summary>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> that has been removed. </param>
		/// <exception cref="T:System.InvalidOperationException">The control is a <see cref="T:System.Web.UI.WebControls.Substitution" /> control.</exception>
		// Token: 0x06001C6F RID: 7279 RVA: 0x0005A1E0 File Offset: 0x000583E0
		protected internal virtual void RemovedControl(Control control)
		{
			if (control.OwnerControl != null)
			{
				throw new InvalidOperationException(SR.GetString("Substitution_NotAllowed"));
			}
			if (this._namingContainer != null && control._id != null)
			{
				this._namingContainer.DirtyNameTable();
			}
			control.UnloadRecursive(false);
			control._parent = null;
			control._page = null;
			control._namingContainer = null;
			if (!(control is TemplateControl) && control._occasionalFields != null)
			{
				control._occasionalFields.TemplateSourceVirtualDirectory = null;
			}
			if (control._occasionalFields != null)
			{
				control._occasionalFields.TemplateControl = null;
			}
			control.flags.Clear(2048);
			control.ClearCachedUniqueIDRecursive();
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x0005A282 File Offset: 0x00058482
		internal void SetDesignMode()
		{
			this.flags.Set(65536);
			this.flags.Set(131072);
		}

		/// <summary>Sets design-time data for a control.</summary>
		/// <param name="data">An <see cref="T:System.Collections.IDictionary" /> containing the design-time data for the control. </param>
		// Token: 0x06001C71 RID: 7281 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void SetDesignModeState(IDictionary data)
		{
		}

		/// <summary>Assigns an event handler delegate to render the server control and its content into its parent control.</summary>
		/// <param name="renderMethod">The information necessary to pass to the delegate so that it can render the server control. </param>
		// Token: 0x06001C72 RID: 7282 RVA: 0x0005A2A4 File Offset: 0x000584A4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void SetRenderMethodDelegate(RenderMethod renderMethod)
		{
			this.RareFieldsEnsured.RenderMethod = renderMethod;
			this.Controls.SetCollectionReadOnly("Collection_readonly_Codeblocks");
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataBindingsAccessor.HasDataBindings" />. </summary>
		/// <returns>
		///     <see langword="true" /> if the control contains data-binding logic; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06001C73 RID: 7283 RVA: 0x0005A2C3 File Offset: 0x000584C3
		bool IDataBindingsAccessor.HasDataBindings
		{
			get
			{
				return this.RareFields != null && this.RareFields.DataBindings != null && this.RareFields.DataBindings.Count != 0;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataBindingsAccessor.DataBindings" />. </summary>
		/// <returns>The collection of data bindings.</returns>
		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001C74 RID: 7284 RVA: 0x0005A2F0 File Offset: 0x000584F0
		DataBindingCollection IDataBindingsAccessor.DataBindings
		{
			get
			{
				Control.ControlRareFields rareFieldsEnsured = this.RareFieldsEnsured;
				if (rareFieldsEnsured.DataBindings == null)
				{
					rareFieldsEnsured.DataBindings = new DataBindingCollection();
				}
				return rareFieldsEnsured.DataBindings;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IParserAccessor.AddParsedSubObject(System.Object)" />. </summary>
		/// <param name="obj">The object to add.</param>
		// Token: 0x06001C75 RID: 7285 RVA: 0x0005A31D File Offset: 0x0005851D
		void IParserAccessor.AddParsedSubObject(object obj)
		{
			this.AddParsedSubObject(obj);
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001C76 RID: 7286 RVA: 0x0005A328 File Offset: 0x00058528
		internal string SpacerImageUrl
		{
			get
			{
				this.EnsureOccasionalFields();
				if (this._occasionalFields.SpacerImageUrl == null)
				{
					this._occasionalFields.SpacerImageUrl = this.Page.ClientScript.GetWebResourceUrl(typeof(WebControl), "Spacer.gif");
				}
				return this._occasionalFields.SpacerImageUrl;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001C77 RID: 7287 RVA: 0x0005A37D File Offset: 0x0005857D
		// (set) Token: 0x06001C78 RID: 7288 RVA: 0x0005A394 File Offset: 0x00058594
		private Control OwnerControl
		{
			get
			{
				if (this.RareFields == null)
				{
					return null;
				}
				return this.RareFields.OwnerControl;
			}
			set
			{
				this.RareFieldsEnsured.OwnerControl = value;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001C79 RID: 7289 RVA: 0x0005A3A4 File Offset: 0x000585A4
		internal IPostBackDataHandler PostBackDataHandler
		{
			get
			{
				IPostBackDataHandler postBackDataHandler = this.AdapterInternal as IPostBackDataHandler;
				if (postBackDataHandler != null)
				{
					return postBackDataHandler;
				}
				return this as IPostBackDataHandler;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06001C7A RID: 7290 RVA: 0x0005A3CC File Offset: 0x000585CC
		internal IPostBackEventHandler PostBackEventHandler
		{
			get
			{
				IPostBackEventHandler postBackEventHandler = this.AdapterInternal as IPostBackEventHandler;
				if (postBackEventHandler != null)
				{
					return postBackEventHandler;
				}
				return this as IPostBackEventHandler;
			}
		}

		/// <summary>Begins design-time tracing of rendering data.</summary>
		/// <param name="writer">The object that writes trace data.</param>
		/// <param name="traceObject">The trace object.</param>
		// Token: 0x06001C7B RID: 7291 RVA: 0x0005A3F2 File Offset: 0x000585F2
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void BeginRenderTracing(TextWriter writer, object traceObject)
		{
			RenderTraceListener.CurrentListeners.BeginRendering(writer, traceObject);
		}

		/// <summary>Ends design-time tracing of rendering data.</summary>
		/// <param name="writer">The object that writes trace data.</param>
		/// <param name="traceObject">The trace object.</param>
		// Token: 0x06001C7C RID: 7292 RVA: 0x0005A400 File Offset: 0x00058600
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void EndRenderTracing(TextWriter writer, object traceObject)
		{
			RenderTraceListener.CurrentListeners.EndRendering(writer, traceObject);
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x0005A40E File Offset: 0x0005860E
		private void TraceNonRenderingControlInternal(TextWriter writer)
		{
			this.BeginRenderTracing(writer, this);
			this.EndRenderTracing(writer, this);
		}

		/// <summary>Sets trace data for design-time tracing of rendering data, using the trace data key and the trace data value.</summary>
		/// <param name="traceDataKey">The trace data key.</param>
		/// <param name="traceDataValue">The trace data value.</param>
		// Token: 0x06001C7E RID: 7294 RVA: 0x0005A420 File Offset: 0x00058620
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetTraceData(object traceDataKey, object traceDataValue)
		{
			this.SetTraceData(this, traceDataKey, traceDataValue);
		}

		/// <summary>Sets trace data for design-time tracing of rendering data, using the traced object, the trace data key, and the trace data value.</summary>
		/// <param name="tracedObject">The traced object.</param>
		/// <param name="traceDataKey">The trace data key.</param>
		/// <param name="traceDataValue">The trace data value.</param>
		// Token: 0x06001C7F RID: 7295 RVA: 0x0005A42B File Offset: 0x0005862B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetTraceData(object tracedObject, object traceDataKey, object traceDataValue)
		{
			RenderTraceListener.CurrentListeners.SetTraceData(tracedObject, traceDataKey, traceDataValue);
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IControlDesignerAccessor.UserData" />. </summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> containing information about the control.</returns>
		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06001C80 RID: 7296 RVA: 0x0005A43C File Offset: 0x0005863C
		IDictionary IControlDesignerAccessor.UserData
		{
			get
			{
				Control.ControlRareFields rareFieldsEnsured = this.RareFieldsEnsured;
				if (rareFieldsEnsured.ControlDesignerAccessorUserData == null)
				{
					rareFieldsEnsured.ControlDesignerAccessorUserData = new HybridDictionary();
				}
				return rareFieldsEnsured.ControlDesignerAccessorUserData;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IControlDesignerAccessor.GetDesignModeState" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> of the control state.</returns>
		// Token: 0x06001C81 RID: 7297 RVA: 0x0005A469 File Offset: 0x00058669
		IDictionary IControlDesignerAccessor.GetDesignModeState()
		{
			return this.GetDesignModeState();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IControlDesignerAccessor.SetDesignModeState(System.Collections.IDictionary)" />. </summary>
		/// <param name="data">An <see cref="T:System.Collections.IDictionary" /> containing the design-time data for the control. </param>
		// Token: 0x06001C82 RID: 7298 RVA: 0x0005A471 File Offset: 0x00058671
		void IControlDesignerAccessor.SetDesignModeState(IDictionary data)
		{
			this.SetDesignModeState(data);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IControlDesignerAccessor.SetOwnerControl(System.Web.UI.Control)" />. </summary>
		/// <param name="owner">The owner of the control. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="owner" /> is set to the current control.</exception>
		// Token: 0x06001C83 RID: 7299 RVA: 0x0005A47A File Offset: 0x0005867A
		void IControlDesignerAccessor.SetOwnerControl(Control owner)
		{
			if (owner == this)
			{
				throw new ArgumentException(SR.GetString("Control_CannotOwnSelf"), "owner");
			}
			this.OwnerControl = owner;
			this._parent = owner.Parent;
			this._page = owner.Page;
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IControlBuilderAccessor.ControlBuilder" />. </summary>
		/// <returns>The <see cref="T:System.Web.UI.ControlBuilder" /> that built the control; otherwise, <see langword="null" /> if no builder was used.</returns>
		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001C84 RID: 7300 RVA: 0x0005A4B4 File Offset: 0x000586B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		ControlBuilder IControlBuilderAccessor.ControlBuilder
		{
			get
			{
				if (this.RareFields == null)
				{
					return null;
				}
				return this.RareFields.ControlBuilder;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IExpressionsAccessor.HasExpressions" />. </summary>
		/// <returns>
		///     <see langword="true" /> if the control has properties set through expressions; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001C85 RID: 7301 RVA: 0x0005A4CC File Offset: 0x000586CC
		bool IExpressionsAccessor.HasExpressions
		{
			get
			{
				if (this.RareFields == null)
				{
					return false;
				}
				ExpressionBindingCollection expressionBindings = this.RareFields.ExpressionBindings;
				return expressionBindings != null && expressionBindings.Count > 0;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IExpressionsAccessor.Expressions" />. </summary>
		/// <returns>An <see cref="T:System.Web.UI.ExpressionBindingCollection" /> containing <see cref="T:System.Web.UI.ExpressionBinding" /> objects that represent the properties and expressions for a control.</returns>
		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001C86 RID: 7302 RVA: 0x0005A500 File Offset: 0x00058700
		ExpressionBindingCollection IExpressionsAccessor.Expressions
		{
			get
			{
				ExpressionBindingCollection expressionBindingCollection = this.RareFieldsEnsured.ExpressionBindings;
				if (expressionBindingCollection == null)
				{
					expressionBindingCollection = new ExpressionBindingCollection();
					this.RareFields.ExpressionBindings = expressionBindingCollection;
				}
				return expressionBindingCollection;
			}
		}

		// Token: 0x040018D1 RID: 6353
		internal static readonly object EventDataBinding = new object();

		// Token: 0x040018D2 RID: 6354
		internal static readonly object EventInit = new object();

		// Token: 0x040018D3 RID: 6355
		internal static readonly object EventLoad = new object();

		// Token: 0x040018D4 RID: 6356
		internal static readonly object EventUnload = new object();

		// Token: 0x040018D5 RID: 6357
		internal static readonly object EventPreRender = new object();

		// Token: 0x040018D6 RID: 6358
		private static readonly object EventDisposed = new object();

		// Token: 0x040018D7 RID: 6359
		internal const bool EnableViewStateDefault = true;

		// Token: 0x040018D8 RID: 6360
		internal const char ID_SEPARATOR = '$';

		// Token: 0x040018D9 RID: 6361
		private const char ID_RENDER_SEPARATOR = '_';

		// Token: 0x040018DA RID: 6362
		internal const char LEGACY_ID_SEPARATOR = ':';

		// Token: 0x040018DB RID: 6363
		private string _id;

		// Token: 0x040018DC RID: 6364
		private string _cachedUniqueID;

		// Token: 0x040018DD RID: 6365
		private string _cachedPredictableID;

		// Token: 0x040018DE RID: 6366
		private Control _parent;

		// Token: 0x040018DF RID: 6367
		private ControlState _controlState;

		// Token: 0x040018E0 RID: 6368
		private StateBag _viewState;

		// Token: 0x040018E1 RID: 6369
		private EventHandlerList _events;

		// Token: 0x040018E2 RID: 6370
		private ControlCollection _controls;

		// Token: 0x040018E3 RID: 6371
		private Control _namingContainer;

		// Token: 0x040018E4 RID: 6372
		internal Page _page;

		// Token: 0x040018E5 RID: 6373
		private Control.OccasionalFields _occasionalFields;

		// Token: 0x040018E6 RID: 6374
		private const int idNotCalculated = 1;

		// Token: 0x040018E7 RID: 6375
		private const int marked = 2;

		// Token: 0x040018E8 RID: 6376
		private const int disableViewState = 4;

		// Token: 0x040018E9 RID: 6377
		private const int controlsCreated = 8;

		// Token: 0x040018EA RID: 6378
		private const int invisible = 16;

		// Token: 0x040018EB RID: 6379
		private const int visibleDirty = 32;

		// Token: 0x040018EC RID: 6380
		private const int idNotRequired = 64;

		// Token: 0x040018ED RID: 6381
		private const int isNamingContainer = 128;

		// Token: 0x040018EE RID: 6382
		private const int creatingControls = 256;

		// Token: 0x040018EF RID: 6383
		private const int notVisibleOnPage = 512;

		// Token: 0x040018F0 RID: 6384
		private const int themeApplied = 1024;

		// Token: 0x040018F1 RID: 6385
		private const int mustRenderID = 2048;

		// Token: 0x040018F2 RID: 6386
		private const int disableTheming = 4096;

		// Token: 0x040018F3 RID: 6387
		private const int enableThemingSet = 8192;

		// Token: 0x040018F4 RID: 6388
		private const int styleSheetApplied = 16384;

		// Token: 0x040018F5 RID: 6389
		private const int controlAdapterResolved = 32768;

		// Token: 0x040018F6 RID: 6390
		private const int designMode = 65536;

		// Token: 0x040018F7 RID: 6391
		private const int designModeChecked = 131072;

		// Token: 0x040018F8 RID: 6392
		private const int disableChildControlState = 262144;

		// Token: 0x040018F9 RID: 6393
		internal const int isWebControlDisabled = 524288;

		// Token: 0x040018FA RID: 6394
		private const int controlStateApplied = 1048576;

		// Token: 0x040018FB RID: 6395
		private const int useGeneratedID = 2097152;

		// Token: 0x040018FC RID: 6396
		private const int validateRequestModeDirty = 4194304;

		// Token: 0x040018FD RID: 6397
		private const int viewStateNotInherited = 8388608;

		// Token: 0x040018FE RID: 6398
		private const int viewStateMode = 16777216;

		// Token: 0x040018FF RID: 6399
		private const int clientIDMode = 100663296;

		// Token: 0x04001900 RID: 6400
		private const int clientIDModeOffset = 25;

		// Token: 0x04001901 RID: 6401
		private const int effectiveClientIDMode = 402653184;

		// Token: 0x04001902 RID: 6402
		private const int effectiveClientIDModeOffset = 27;

		// Token: 0x04001903 RID: 6403
		private const int validateRequestMode = 1610612736;

		// Token: 0x04001904 RID: 6404
		private const int validateRequestModeOffset = 29;

		// Token: 0x04001905 RID: 6405
		internal SimpleBitVector32 flags;

		// Token: 0x04001906 RID: 6406
		private const string automaticIDPrefix = "ctl";

		// Token: 0x04001907 RID: 6407
		private const string automaticLegacyIDPrefix = "_ctl";

		// Token: 0x04001908 RID: 6408
		private const int automaticIDCount = 128;

		// Token: 0x04001909 RID: 6409
		private static readonly string[] automaticIDs = new string[]
		{
			"ctl00", "ctl01", "ctl02", "ctl03", "ctl04", "ctl05", "ctl06", "ctl07", "ctl08", "ctl09",
			"ctl10", "ctl11", "ctl12", "ctl13", "ctl14", "ctl15", "ctl16", "ctl17", "ctl18", "ctl19",
			"ctl20", "ctl21", "ctl22", "ctl23", "ctl24", "ctl25", "ctl26", "ctl27", "ctl28", "ctl29",
			"ctl30", "ctl31", "ctl32", "ctl33", "ctl34", "ctl35", "ctl36", "ctl37", "ctl38", "ctl39",
			"ctl40", "ctl41", "ctl42", "ctl43", "ctl44", "ctl45", "ctl46", "ctl47", "ctl48", "ctl49",
			"ctl50", "ctl51", "ctl52", "ctl53", "ctl54", "ctl55", "ctl56", "ctl57", "ctl58", "ctl59",
			"ctl60", "ctl61", "ctl62", "ctl63", "ctl64", "ctl65", "ctl66", "ctl67", "ctl68", "ctl69",
			"ctl70", "ctl71", "ctl72", "ctl73", "ctl74", "ctl75", "ctl76", "ctl77", "ctl78", "ctl79",
			"ctl80", "ctl81", "ctl82", "ctl83", "ctl84", "ctl85", "ctl86", "ctl87", "ctl88", "ctl89",
			"ctl90", "ctl91", "ctl92", "ctl93", "ctl94", "ctl95", "ctl96", "ctl97", "ctl98", "ctl99",
			"ctl100", "ctl101", "ctl102", "ctl103", "ctl104", "ctl105", "ctl106", "ctl107", "ctl108", "ctl109",
			"ctl110", "ctl111", "ctl112", "ctl113", "ctl114", "ctl115", "ctl116", "ctl117", "ctl118", "ctl119",
			"ctl120", "ctl121", "ctl122", "ctl123", "ctl124", "ctl125", "ctl126", "ctl127"
		};

		// Token: 0x02000958 RID: 2392
		private sealed class ControlRareFields : IDisposable
		{
			// Token: 0x060069B8 RID: 27064 RVA: 0x000030B5 File Offset: 0x000012B5
			internal ControlRareFields()
			{
			}

			// Token: 0x060069B9 RID: 27065 RVA: 0x00177AFF File Offset: 0x00175CFF
			public void Dispose()
			{
				this.ControlBuilder = null;
				if (this.OwnerControl != null)
				{
					this.OwnerControl.Dispose();
				}
				this.ControlDesignerAccessorUserData = null;
				this.DesignModeState = null;
				this.RenderingCompatibility = null;
				this.RouteCollection = null;
			}

			// Token: 0x040037EB RID: 14315
			public ISite Site;

			// Token: 0x040037EC RID: 14316
			public RenderMethod RenderMethod;

			// Token: 0x040037ED RID: 14317
			public ControlBuilder ControlBuilder;

			// Token: 0x040037EE RID: 14318
			public DataBindingCollection DataBindings;

			// Token: 0x040037EF RID: 14319
			public Control OwnerControl;

			// Token: 0x040037F0 RID: 14320
			public ExpressionBindingCollection ExpressionBindings;

			// Token: 0x040037F1 RID: 14321
			public bool RequiredControlState;

			// Token: 0x040037F2 RID: 14322
			public IDictionary ControlDesignerAccessorUserData;

			// Token: 0x040037F3 RID: 14323
			public IDictionary DesignModeState;

			// Token: 0x040037F4 RID: 14324
			public Version RenderingCompatibility;

			// Token: 0x040037F5 RID: 14325
			public RouteCollection RouteCollection;

			// Token: 0x040037F6 RID: 14326
			public ControlAdapter Adapter;
		}

		// Token: 0x02000959 RID: 2393
		private sealed class OccasionalFields : IDisposable
		{
			// Token: 0x060069BA RID: 27066 RVA: 0x000030B5 File Offset: 0x000012B5
			internal OccasionalFields()
			{
			}

			// Token: 0x060069BB RID: 27067 RVA: 0x00177B37 File Offset: 0x00175D37
			public void Dispose()
			{
				if (this.RareFields != null)
				{
					this.RareFields.Dispose();
				}
				this.ControlsViewState = null;
			}

			// Token: 0x040037F7 RID: 14327
			public string SkinId;

			// Token: 0x040037F8 RID: 14328
			public IDictionary ControlsViewState;

			// Token: 0x040037F9 RID: 14329
			public int NamedControlsID;

			// Token: 0x040037FA RID: 14330
			public IDictionary NamedControls;

			// Token: 0x040037FB RID: 14331
			public Control.ControlRareFields RareFields;

			// Token: 0x040037FC RID: 14332
			public string UniqueIDPrefix;

			// Token: 0x040037FD RID: 14333
			public string SpacerImageUrl;

			// Token: 0x040037FE RID: 14334
			public TemplateControl TemplateControl;

			// Token: 0x040037FF RID: 14335
			public VirtualPath TemplateSourceVirtualDirectory;
		}
	}
}
