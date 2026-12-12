using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration.Provider;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Implements low-level personalization operations.</summary>
	// Token: 0x020005AA RID: 1450
	[TypeConverter(typeof(EmptyStringExpandableObjectConverter))]
	public class WebPartPersonalization
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartPersonalization" /> class. </summary>
		/// <param name="owner">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> used to manage the personalization information</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="owner" /> is <see langword="null" />.</exception>
		// Token: 0x0600495B RID: 18779 RVA: 0x000F3C4B File Offset: 0x000F1E4B
		public WebPartPersonalization(WebPartManager owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
			this._enabled = true;
		}

		/// <summary>Returns a value indicating whether the user is authorized to enter <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope.</summary>
		/// <returns>
		///     <see langword="true" /> if the user is authorized to enter <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001589 RID: 5513
		// (get) Token: 0x0600495C RID: 18780 RVA: 0x000F3C70 File Offset: 0x000F1E70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool CanEnterSharedScope
		{
			get
			{
				IDictionary userCapabilities = this.UserCapabilities;
				return userCapabilities != null && userCapabilities.Contains(WebPartPersonalization.EnterSharedScopeUserCapability);
			}
		}

		/// <summary>Returns a value indicating whether personalization is requested to be enabled for the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if personalization is enabled; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set this property value after the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's <see cref="M:System.Web.UI.WebControls.WebParts.WebPartManager.OnInit(System.EventArgs)" /> method had completed.</exception>
		// Token: 0x1700158A RID: 5514
		// (get) Token: 0x0600495D RID: 18781 RVA: 0x000F3C97 File Offset: 0x000F1E97
		// (set) Token: 0x0600495E RID: 18782 RVA: 0x000F3CA0 File Offset: 0x000F1EA0
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[WebSysDescription("WebPartPersonalization_Enabled")]
		public virtual bool Enabled
		{
			get
			{
				return this._enabled;
			}
			set
			{
				if (!this.WebPartManager.DesignMode && this._initializedSet && value != this.Enabled)
				{
					throw new InvalidOperationException(SR.GetString("WebPartPersonalization_MustSetBeforeInit", new object[] { "Enabled", "WebPartPersonalization" }));
				}
				this._enabled = value;
			}
		}

		/// <summary>Returns a value indicating whether the current page and personalization scope have associated personalization data.</summary>
		/// <returns>
		///     <see langword="true" /> if the page has personalization data associated with it; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">There is no personalization provider associated with the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartPersonalization" /> instance. This can occur if the property is accessed prior to the completion of the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's <see cref="M:System.Web.UI.WebControls.WebParts.WebPartManager.OnInit(System.EventArgs)" /> method.- or -The value of the <see cref="P:System.Web.UI.Control.Page" /> property for the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> is <see langword="null" />.- or -The value of the <see cref="P:System.Web.UI.Page.Request" /> property on the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's associated <see cref="T:System.Web.UI.Page" /> instance is <see langword="null" />.</exception>
		// Token: 0x1700158B RID: 5515
		// (get) Token: 0x0600495F RID: 18783 RVA: 0x000F3CF8 File Offset: 0x000F1EF8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool HasPersonalizationState
		{
			get
			{
				if (this._provider == null)
				{
					throw new InvalidOperationException(SR.GetString("WebPartPersonalization_CantUsePropertyBeforeInit", new object[] { "HasPersonalizationState", "WebPartPersonalization" }));
				}
				Page page = this.WebPartManager.Page;
				if (page == null)
				{
					throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[] { "WebPartManager.Page" }));
				}
				HttpRequest requestInternal = page.RequestInternal;
				if (requestInternal == null)
				{
					throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[] { "WebPartManager.Page.Request" }));
				}
				PersonalizationStateQuery personalizationStateQuery = new PersonalizationStateQuery();
				personalizationStateQuery.PathToMatch = requestInternal.AppRelativeCurrentExecutionFilePath;
				if (this.Scope == PersonalizationScope.User && requestInternal.IsAuthenticated)
				{
					personalizationStateQuery.UsernameToMatch = page.User.Identity.Name;
				}
				return this._provider.GetCountOfState(this.Scope, personalizationStateQuery) > 0;
			}
		}

		/// <summary>Gets or sets the default personalization scope.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> indicating the default personalization scope of the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set this property to a value other than its current value after the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's <see cref="M:System.Web.UI.WebControls.WebParts.WebPartManager.OnInit(System.EventArgs)" /> method had completed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">An attempt was made to set a value of <see cref="P:System.Web.UI.WebControls.WebParts.WebPartPersonalization.InitialScope" /> that is not a member of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration.</exception>
		// Token: 0x1700158C RID: 5516
		// (get) Token: 0x06004960 RID: 18784 RVA: 0x000F3DD5 File Offset: 0x000F1FD5
		// (set) Token: 0x06004961 RID: 18785 RVA: 0x000F3DE0 File Offset: 0x000F1FE0
		[DefaultValue(PersonalizationScope.User)]
		[NotifyParentProperty(true)]
		[WebSysDescription("WebPartPersonalization_InitialScope")]
		public virtual PersonalizationScope InitialScope
		{
			get
			{
				return this._initialScope;
			}
			set
			{
				if (value < PersonalizationScope.User || value > PersonalizationScope.Shared)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (!this.WebPartManager.DesignMode && this._initializedSet && value != this.InitialScope)
				{
					throw new InvalidOperationException(SR.GetString("WebPartPersonalization_MustSetBeforeInit", new object[] { "InitialScope", "WebPartPersonalization" }));
				}
				this._initialScope = value;
			}
		}

		/// <summary>Gets a value that indicates whether personalization is enabled and has successfully loaded personalization data for this instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartPersonalization" /> class.</summary>
		/// <returns>
		///     <see langword="true" /> if personalization is enabled for the current <see cref="T:System.Web.UI.WebControls.WebParts.WebPartPersonalization" /> instance and personalization data has successfully loaded; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700158D RID: 5517
		// (get) Token: 0x06004962 RID: 18786 RVA: 0x000F3E4B File Offset: 0x000F204B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsEnabled
		{
			get
			{
				return this.IsInitialized;
			}
		}

		/// <summary>Gets a value that indicates whether personalization is enabled and has successfully loaded personalization data for this instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartPersonalization" /> class.</summary>
		/// <returns>
		///     <see langword="true" /> if personalization is initialized for this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700158E RID: 5518
		// (get) Token: 0x06004963 RID: 18787 RVA: 0x000F3E53 File Offset: 0x000F2053
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected bool IsInitialized
		{
			get
			{
				return this._initialized;
			}
		}

		/// <summary>Gets a value that indicates whether the current user is authorized to modify state information.</summary>
		/// <returns>
		///     <see langword="true" /> if the user is authorized to modify state information; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700158F RID: 5519
		// (get) Token: 0x06004964 RID: 18788 RVA: 0x000F3E5C File Offset: 0x000F205C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsModifiable
		{
			get
			{
				IDictionary userCapabilities = this.UserCapabilities;
				return userCapabilities != null && userCapabilities.Contains(WebPartPersonalization.ModifyStateUserCapability);
			}
		}

		/// <summary>Gets or sets the provider name for personalization.</summary>
		/// <returns>The name of the personalization provider.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set this property to a value other than its current value after the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's <see cref="M:System.Web.UI.WebControls.WebParts.WebPartManager.OnInit(System.EventArgs)" /> method has completed.</exception>
		// Token: 0x17001590 RID: 5520
		// (get) Token: 0x06004965 RID: 18789 RVA: 0x000F3E83 File Offset: 0x000F2083
		// (set) Token: 0x06004966 RID: 18790 RVA: 0x000F3E9C File Offset: 0x000F209C
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[WebSysDescription("WebPartPersonalization_ProviderName")]
		public virtual string ProviderName
		{
			get
			{
				if (this._providerName == null)
				{
					return string.Empty;
				}
				return this._providerName;
			}
			set
			{
				if (!this.WebPartManager.DesignMode && this._initializedSet && !string.Equals(value, this.ProviderName, StringComparison.Ordinal))
				{
					throw new InvalidOperationException(SR.GetString("WebPartPersonalization_MustSetBeforeInit", new object[] { "ProviderName", "WebPartPersonalization" }));
				}
				this._providerName = value;
			}
		}

		/// <summary>Gets the current personalization scope for the parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> instance indicating the scope of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" />.</returns>
		// Token: 0x17001591 RID: 5521
		// (get) Token: 0x06004967 RID: 18791 RVA: 0x000F3EFA File Offset: 0x000F20FA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public PersonalizationScope Scope
		{
			get
			{
				return this._currentScope;
			}
		}

		// Token: 0x17001592 RID: 5522
		// (get) Token: 0x06004968 RID: 18792 RVA: 0x000F3F02 File Offset: 0x000F2102
		internal bool ScopeToggled
		{
			get
			{
				return this._scopeToggled;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the personalization data of the current page has been reset (for example, a request was made to delete the personalization data from the underlying data store).</summary>
		/// <returns>
		///     <see langword="true" /> if the personalization state for the current page has been reset; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001593 RID: 5523
		// (get) Token: 0x06004969 RID: 18793 RVA: 0x000F3F0A File Offset: 0x000F210A
		// (set) Token: 0x0600496A RID: 18794 RVA: 0x000F3F12 File Offset: 0x000F2112
		protected bool ShouldResetPersonalizationState
		{
			get
			{
				return this._shouldResetPersonalizationState;
			}
			set
			{
				this._shouldResetPersonalizationState = value;
			}
		}

		/// <summary>Gets the set of user capabilities from <see cref="T:System.Web.UI.WebControls.WebParts.WebPartUserCapability" /> granted to the current user.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> containing the set of user capabilities granted to the current user, or an empty <see cref="T:System.Collections.Specialized.HybridDictionary" /> if the user is anonymous.</returns>
		// Token: 0x17001594 RID: 5524
		// (get) Token: 0x0600496B RID: 18795 RVA: 0x000F3F1B File Offset: 0x000F211B
		protected virtual IDictionary UserCapabilities
		{
			get
			{
				if (this._userCapabilities == null)
				{
					this._userCapabilities = new HybridDictionary();
				}
				return this._userCapabilities;
			}
		}

		/// <summary>Gets an instance of the current parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control associated with this <see cref="T:System.Web.UI.WebControls.WebParts.WebPartPersonalization" /> instance.</summary>
		/// <returns>The current parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" />.</returns>
		// Token: 0x17001595 RID: 5525
		// (get) Token: 0x0600496C RID: 18796 RVA: 0x000F3F36 File Offset: 0x000F2136
		protected WebPartManager WebPartManager
		{
			get
			{
				return this._owner;
			}
		}

		/// <summary>Applies personalization data to the parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control.</summary>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to apply personalization state prior to the state being loaded from the underlying data store.- or -The personalization state returned from the data store was <see langword="null" />.</exception>
		// Token: 0x0600496D RID: 18797 RVA: 0x000F3F3E File Offset: 0x000F213E
		protected internal virtual void ApplyPersonalizationState()
		{
			if (this.IsEnabled)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.ApplyWebPartManagerPersonalization();
			}
		}

		/// <summary>Applies personalization data to the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control when requested to do so by the parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control.</summary>
		/// <param name="webPart">The Web Parts control to which personalization data is to be applied.</param>
		/// <exception cref="T:System.ArgumentException">An attempt was made to apply personalization state to a Web Parts control that is not managed by the parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to apply personalization state prior to the state being loaded from the underlying data store.- or -The personalization state returned from the data store was <see langword="null" />.- or -An attempt was made to apply personalization data more than once to the same Web Parts control.</exception>
		// Token: 0x0600496E RID: 18798 RVA: 0x000F3F59 File Offset: 0x000F2159
		protected internal virtual void ApplyPersonalizationState(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (this.IsEnabled)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.ApplyWebPartPersonalization(webPart);
			}
		}

		// Token: 0x0600496F RID: 18799 RVA: 0x000F3F84 File Offset: 0x000F2184
		private void ApplyPersonalizationState(Control control, WebPartPersonalization.PersonalizationInfo info)
		{
			ITrackingPersonalizable trackingPersonalizable = control as ITrackingPersonalizable;
			IPersonalizable personalizable = control as IPersonalizable;
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.BeginLoad();
			}
			if (personalizable != null && info.CustomProperties != null && info.CustomProperties.Count > 0)
			{
				personalizable.Load(info.CustomProperties);
			}
			if (info.Properties != null && info.Properties.Count > 0)
			{
				BlobPersonalizationState.SetPersonalizedProperties(control, info.Properties);
			}
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.EndLoad();
			}
		}

		/// <summary>Changes the current page's <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> instance to the scope specified.</summary>
		/// <param name="scope">The new personalization scope for the current page.</param>
		/// <exception cref="T:System.InvalidOperationException">If attempting to switch from <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> scope to <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope, the current user does not have the user capability to enter <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="scope" /> is not a valid member of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration.</exception>
		// Token: 0x06004970 RID: 18800 RVA: 0x000F3FF9 File Offset: 0x000F21F9
		protected virtual void ChangeScope(PersonalizationScope scope)
		{
			PersonalizationProviderHelper.CheckPersonalizationScope(scope);
			if (scope == this._currentScope)
			{
				return;
			}
			if (scope == PersonalizationScope.Shared && !this.CanEnterSharedScope)
			{
				throw new InvalidOperationException(SR.GetString("WebPartPersonalization_CannotEnterSharedScope"));
			}
			this._currentScope = scope;
			this._scopeToggled = true;
		}

		/// <summary>Extracts the personalization state from one Web Parts control and applies it to a second Web Parts control.</summary>
		/// <param name="webPartA">The Web Parts control supplying the personalization data.</param>
		/// <param name="webPartB">The Web Parts control receiving the personalization data.</param>
		/// <exception cref="T:System.ArgumentNullException">Either <paramref name="webPartA" /> or <paramref name="webPartB" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="webPartA" /> and <paramref name="webPartB" /> are not of the same <see cref="T:System.Type" />.- or -
		///         <paramref name="webPartA" /> and <paramref name="webPartB" /> are <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> controls but one or both lack a child control.- or -
		///         <paramref name="webPartA" /> and <paramref name="webPartB" /> are <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> controls, but their child controls are not of the same <see cref="T:System.Type" />.</exception>
		// Token: 0x06004971 RID: 18801 RVA: 0x000F4038 File Offset: 0x000F2238
		protected internal virtual void CopyPersonalizationState(WebPart webPartA, WebPart webPartB)
		{
			if (webPartA == null)
			{
				throw new ArgumentNullException("webPartA");
			}
			if (webPartB == null)
			{
				throw new ArgumentNullException("webPartB");
			}
			if (webPartA.GetType() != webPartB.GetType())
			{
				throw new ArgumentException(SR.GetString("WebPartPersonalization_SameType", new object[] { "webPartA", "webPartB" }));
			}
			this.CopyPersonalizationState(webPartA, webPartB);
			GenericWebPart genericWebPart = webPartA as GenericWebPart;
			GenericWebPart genericWebPart2 = webPartB as GenericWebPart;
			if (genericWebPart != null && genericWebPart2 != null)
			{
				Control childControl = genericWebPart.ChildControl;
				Control childControl2 = genericWebPart2.ChildControl;
				if (childControl == null)
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[] { "ChildControl" }), "webPartA");
				}
				if (childControl2 == null)
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[] { "ChildControl" }), "webPartB");
				}
				if (childControl.GetType() != childControl2.GetType())
				{
					throw new ArgumentException(SR.GetString("WebPartPersonalization_SameType", new object[] { "webPartA.ChildControl", "webPartB.ChildControl" }));
				}
				this.CopyPersonalizationState(childControl, childControl2);
			}
			this.SetDirty(webPartB);
		}

		// Token: 0x06004972 RID: 18802 RVA: 0x000F4160 File Offset: 0x000F2360
		private void CopyPersonalizationState(Control controlA, Control controlB)
		{
			WebPartPersonalization.PersonalizationInfo personalizationInfo = this.ExtractPersonalizationState(controlA);
			this.ApplyPersonalizationState(controlB, personalizationInfo);
		}

		// Token: 0x06004973 RID: 18803 RVA: 0x000F4180 File Offset: 0x000F2380
		private void DeterminePersonalizationProvider()
		{
			string providerName = this.ProviderName;
			if (string.IsNullOrEmpty(providerName))
			{
				this._provider = PersonalizationAdministration.Provider;
				return;
			}
			PersonalizationProvider personalizationProvider = PersonalizationAdministration.Providers[providerName];
			if (personalizationProvider != null)
			{
				this._provider = personalizationProvider;
				return;
			}
			throw new ProviderException(SR.GetString("WebPartPersonalization_ProviderNotFound", new object[] { providerName }));
		}

		/// <summary>Ensures that the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartPersonalization" /> instance has completed initialization or that the current user has rights to modify personalization state.</summary>
		/// <param name="ensureModifiable">A Boolean value indicating which type of check should be made.</param>
		/// <exception cref="T:System.InvalidOperationException">The current user does not have rights to modify personalization information, or other checks failed.- or -
		///         <see cref="P:System.Web.UI.WebControls.WebParts.WebPartPersonalization.IsEnabled" /> returned <see langword="false" />.</exception>
		// Token: 0x06004974 RID: 18804 RVA: 0x000F41D8 File Offset: 0x000F23D8
		public void EnsureEnabled(bool ensureModifiable)
		{
			if (!(ensureModifiable ? this.IsModifiable : this.IsEnabled))
			{
				string text;
				if (ensureModifiable)
				{
					text = SR.GetString("WebPartPersonalization_PersonalizationNotModifiable");
				}
				else
				{
					text = SR.GetString("WebPartPersonalization_PersonalizationNotEnabled");
				}
				throw new InvalidOperationException(text);
			}
		}

		// Token: 0x06004975 RID: 18805 RVA: 0x000F421C File Offset: 0x000F241C
		private void EnsurePersonalizationState()
		{
			if (this._personalizationState == null)
			{
				throw new InvalidOperationException(SR.GetString("WebPartPersonalization_PersonalizationStateNotLoaded"));
			}
		}

		/// <summary>Extracts personalization data from the parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control.</summary>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to extract personalization state prior to the state being loaded from the underlying data store.- or -Personalization state has not been applied yet.- or -The <see cref="P:System.Web.UI.Control.ID" /> of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> has changed since personalization data was applied.- or - The personalization state returned from the data store was <see langword="null" />.</exception>
		// Token: 0x06004976 RID: 18806 RVA: 0x000F4236 File Offset: 0x000F2436
		protected internal virtual void ExtractPersonalizationState()
		{
			if (this.IsEnabled && !this.ShouldResetPersonalizationState)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.ExtractWebPartManagerPersonalization();
			}
		}

		/// <summary>Extracts personalization data from a Web Parts control when requested to do so by the parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control.</summary>
		/// <param name="webPart">The Web Parts control containing personalization data to be extracted.</param>
		/// <exception cref="T:System.ArgumentException">An attempt was made to extract personalization state from a Web Parts control that is not managed by the parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to extract personalization state prior to the state being loaded from the underlying data store.- or -Personalization state has not been applied yet.- or -The <see cref="P:System.Web.UI.Control.ID" /> of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> has changed since personalization data was applied.- or - The personalization state returned from the data store was <see langword="null" />.</exception>
		// Token: 0x06004977 RID: 18807 RVA: 0x000F4259 File Offset: 0x000F2459
		protected internal virtual void ExtractPersonalizationState(WebPart webPart)
		{
			if (this.IsEnabled && !this.ShouldResetPersonalizationState)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.ExtractWebPartPersonalization(webPart);
			}
		}

		// Token: 0x06004978 RID: 18808 RVA: 0x000F4280 File Offset: 0x000F2480
		private WebPartPersonalization.PersonalizationInfo ExtractPersonalizationState(Control control)
		{
			ITrackingPersonalizable trackingPersonalizable = control as ITrackingPersonalizable;
			IPersonalizable personalizable = control as IPersonalizable;
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.BeginSave();
			}
			WebPartPersonalization.PersonalizationInfo personalizationInfo = new WebPartPersonalization.PersonalizationInfo();
			if (personalizable != null)
			{
				personalizationInfo.CustomProperties = new PersonalizationDictionary();
				personalizable.Save(personalizationInfo.CustomProperties);
			}
			personalizationInfo.Properties = BlobPersonalizationState.GetPersonalizedProperties(control, PersonalizationScope.Shared);
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.EndSave();
			}
			return personalizationInfo;
		}

		/// <summary>Retrieves the authorization filter, if any, associated with the specified Web Parts control.</summary>
		/// <param name="webPartID">The ID of the Web Parts control associated with the filter to be retrieved.</param>
		/// <returns>The authorization filter for the specified Web Parts control.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to retrieve an authorization filter when <see cref="P:System.Web.UI.WebControls.WebParts.WebPartPersonalization.IsEnabled" /> is <see langword="false" /> by calling this method too early in the page life cycle.- or -An attempt was made to retrieve an authorization filter and no personalization state has been loaded.- or The personalization state returned from the data store was <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="webPartID" /> is <see langword="null" /> or an empty string ("").</exception>
		// Token: 0x06004979 RID: 18809 RVA: 0x000F42DB File Offset: 0x000F24DB
		protected internal virtual string GetAuthorizationFilter(string webPartID)
		{
			if (string.IsNullOrEmpty(webPartID))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("webPartID");
			}
			this.EnsureEnabled(false);
			this.EnsurePersonalizationState();
			return this._personalizationState.GetAuthorizationFilter(webPartID);
		}

		// Token: 0x0600497A RID: 18810 RVA: 0x000F4309 File Offset: 0x000F2509
		internal void LoadInternal()
		{
			if (this.Enabled)
			{
				this._currentScope = this.Load();
				this._initialized = true;
			}
			this._initializedSet = true;
		}

		/// <summary>Initializes personalization.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> instance for the parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">This method is called when personalization is not enabled (<see cref="P:System.Web.UI.WebControls.WebParts.WebPartPersonalization.Enabled" /> equals <see langword="false" />).- or -The value of the <see cref="P:System.Web.UI.Control.Page" /> property for the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> is <see langword="null" />.- or -The value of the <see cref="P:System.Web.UI.Page.Request" /> property on the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's associated <see cref="T:System.Web.UI.Page" /> instance is <see langword="null" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">A provider was explicitly set in either the page markup or the <see cref="P:System.Web.UI.WebControls.WebParts.WebPartPersonalization.ProviderName" />  property and the provider could not be found.- or - The object containing the personalization state data is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">A problem occurred while loading and deserializing data.- or -An error occurred in the definition of a personalization provider in the configuration file.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The underlying personalization providers failed to initialize because a default provider could not be found or because a failure occurred while attempting to initialize a personalization provider.</exception>
		// Token: 0x0600497B RID: 18811 RVA: 0x000F4330 File Offset: 0x000F2530
		protected virtual PersonalizationScope Load()
		{
			if (!this.Enabled)
			{
				throw new InvalidOperationException(SR.GetString("WebPartPersonalization_PersonalizationNotEnabled"));
			}
			this.DeterminePersonalizationProvider();
			Page page = this.WebPartManager.Page;
			if (page == null)
			{
				throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[] { "WebPartManager.Page" }));
			}
			HttpRequest requestInternal = page.RequestInternal;
			if (requestInternal == null)
			{
				throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[] { "WebPartManager.Page.Request" }));
			}
			if (requestInternal.IsAuthenticated)
			{
				this._userCapabilities = this._provider.DetermineUserCapabilities(this.WebPartManager);
			}
			this._personalizationState = this._provider.LoadPersonalizationState(this.WebPartManager, false);
			if (this._personalizationState == null)
			{
				throw new ProviderException(SR.GetString("WebPartPersonalization_CannotLoadPersonalization"));
			}
			return this._provider.DetermineInitialScope(this.WebPartManager, this._personalizationState);
		}

		/// <summary>Resets personalization data for the current page, scope, and user in the underlying data store.</summary>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to reset personalization data when the current user is not authorized to modify personalization state.- or -The <see cref="T:System.Web.UI.Page" /> instance for the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> is <see langword="null" />.- or -The value of the <see cref="P:System.Web.UI.Page.Request" /> property on the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's associated <see cref="T:System.Web.UI.Page" /> instance is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartPersonalization" /> instance cannot reference a valid personalization provider.</exception>
		// Token: 0x0600497C RID: 18812 RVA: 0x000F4418 File Offset: 0x000F2618
		public virtual void ResetPersonalizationState()
		{
			this.EnsureEnabled(true);
			if (this._provider == null)
			{
				throw new InvalidOperationException(SR.GetString("WebPartPersonalization_CantCallMethodBeforeInit", new object[] { "ResetPersonalizationState", "WebPartPersonalization" }));
			}
			this._provider.ResetPersonalizationState(this.WebPartManager);
			this.ShouldResetPersonalizationState = true;
			Page page = this.WebPartManager.Page;
			if (page == null)
			{
				throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[] { "WebPartManager.Page" }));
			}
			this.TransferToCurrentPage(page);
		}

		// Token: 0x0600497D RID: 18813 RVA: 0x000F44A6 File Offset: 0x000F26A6
		internal void SaveInternal()
		{
			if (this.IsModifiable)
			{
				this.Save();
			}
		}

		/// <summary>Saves personalization data for the current page, scope, and user to the underlying data store.</summary>
		/// <exception cref="T:System.InvalidOperationException">The current user does not have the capability called <see cref="F:System.Web.UI.WebControls.WebParts.WebPartPersonalization.ModifyStateUserCapability" />.- or -The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartPersonalization" /> instance cannot reference a valid personalization provider.- or -No personalization provider is currently associated with the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartPersonalization" /> instance. This can occur if this method is called prior to calling <see cref="M:System.Web.UI.WebControls.WebParts.WebPartPersonalization.Load" /> (the personalization provider reference is obtained during the call to <see cref="M:System.Web.UI.WebControls.WebParts.WebPartPersonalization.Load" />.- or - No personalization state has been loaded.- or -The <see cref="T:System.Web.UI.Page" /> instance for the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> is <see langword="null" />.- or -The value of the <see cref="P:System.Web.UI.Page.Request" /> property on the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's associated <see cref="T:System.Web.UI.Page" /> instance is <see langword="null" />.</exception>
		// Token: 0x0600497E RID: 18814 RVA: 0x000F44B8 File Offset: 0x000F26B8
		protected virtual void Save()
		{
			this.EnsureEnabled(true);
			this.EnsurePersonalizationState();
			if (this._provider == null)
			{
				throw new InvalidOperationException(SR.GetString("WebPartPersonalization_CantCallMethodBeforeInit", new object[] { "Save", "WebPartPersonalization" }));
			}
			if (this._personalizationState.IsDirty && !this.ShouldResetPersonalizationState)
			{
				this._provider.SavePersonalizationState(this._personalizationState);
			}
		}

		/// <summary>Marks the parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control as having personalization data that has changed (is "dirty").</summary>
		/// <exception cref="T:System.InvalidOperationException">No personalization data has been loaded.</exception>
		// Token: 0x0600497F RID: 18815 RVA: 0x000F4526 File Offset: 0x000F2726
		protected internal virtual void SetDirty()
		{
			if (this.IsEnabled)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.SetWebPartManagerDirty();
			}
		}

		/// <summary>Marks the specified Web Parts control as having personalization data that has changed (is "dirty").</summary>
		/// <param name="webPart">The Web Parts control to be marked "dirty".</param>
		/// <exception cref="T:System.ArgumentException">Attempted to mark as "dirty" a Web Parts control that is not managed by the parent <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">No personalization data has been loaded.</exception>
		// Token: 0x06004980 RID: 18816 RVA: 0x000F4541 File Offset: 0x000F2741
		protected internal virtual void SetDirty(WebPart webPart)
		{
			if (this.IsEnabled)
			{
				this.EnsurePersonalizationState();
				this._personalizationState.SetWebPartDirty(webPart);
			}
		}

		/// <summary>Switches the current page's personalization scope from <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> to <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> or from <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> to <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" />.</summary>
		/// <exception cref="T:System.InvalidOperationException">The current user does not have the user capability to enter <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope when attempting to switch from <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> scope to <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope.- or -The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartPersonalization" /> instance has not completed initialization.- or -The <see cref="T:System.Web.UI.Page" /> instance for the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> is <see langword="null" />.- or -The value of the <see cref="P:System.Web.UI.Page.Request" /> property on the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's associated <see cref="T:System.Web.UI.Page" /> instance is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">An attempt was made to toggle to a scope that is not defined in the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration. Technically, this situation should never occur.</exception>
		// Token: 0x06004981 RID: 18817 RVA: 0x000F4560 File Offset: 0x000F2760
		public virtual void ToggleScope()
		{
			this.EnsureEnabled(false);
			Page page = this.WebPartManager.Page;
			if (page == null)
			{
				throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[] { "WebPartManager.Page" }));
			}
			if (page.IsExportingWebPart)
			{
				return;
			}
			Page previousPage = page.PreviousPage;
			if (previousPage != null && !previousPage.IsCrossPagePostBack)
			{
				WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(previousPage);
				if (currentWebPartManager != null && currentWebPartManager.Personalization.ScopeToggled)
				{
					return;
				}
			}
			if (this._currentScope == PersonalizationScope.Shared)
			{
				this.ChangeScope(PersonalizationScope.User);
			}
			else
			{
				this.ChangeScope(PersonalizationScope.Shared);
			}
			this.TransferToCurrentPage(page);
		}

		// Token: 0x06004982 RID: 18818 RVA: 0x000F45F4 File Offset: 0x000F27F4
		private void TransferToCurrentPage(Page page)
		{
			HttpRequest requestInternal = page.RequestInternal;
			if (requestInternal == null)
			{
				throw new InvalidOperationException(SR.GetString("PropertyCannotBeNull", new object[] { "WebPartManager.Page.Request" }));
			}
			string text = requestInternal.CurrentExecutionFilePath;
			if (page.Form == null || string.Equals(page.Form.Method, "post", StringComparison.OrdinalIgnoreCase))
			{
				string clientQueryString = page.ClientQueryString;
				if (!string.IsNullOrEmpty(clientQueryString))
				{
					text = text + "?" + clientQueryString;
				}
			}
			IScriptManager scriptManager = page.ScriptManager;
			if (scriptManager != null && scriptManager.IsInAsyncPostBack)
			{
				requestInternal.Response.Redirect(text);
				return;
			}
			page.Server.Transfer(text, false);
		}

		/// <summary>Represents the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartUserCapability" /> instance of a user's authorization to modify personalization state.</summary>
		// Token: 0x0400279A RID: 10138
		public static readonly WebPartUserCapability ModifyStateUserCapability = new WebPartUserCapability("modifyState");

		/// <summary>Represents the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartUserCapability" /> instance of a user's authorization to enter <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope.</summary>
		// Token: 0x0400279B RID: 10139
		public static readonly WebPartUserCapability EnterSharedScopeUserCapability = new WebPartUserCapability("enterSharedScope");

		// Token: 0x0400279C RID: 10140
		private WebPartManager _owner;

		// Token: 0x0400279D RID: 10141
		private bool _enabled;

		// Token: 0x0400279E RID: 10142
		private string _providerName;

		// Token: 0x0400279F RID: 10143
		private PersonalizationScope _initialScope;

		// Token: 0x040027A0 RID: 10144
		private bool _initialized;

		// Token: 0x040027A1 RID: 10145
		private bool _initializedSet;

		// Token: 0x040027A2 RID: 10146
		private PersonalizationProvider _provider;

		// Token: 0x040027A3 RID: 10147
		private PersonalizationScope _currentScope;

		// Token: 0x040027A4 RID: 10148
		private IDictionary _userCapabilities;

		// Token: 0x040027A5 RID: 10149
		private PersonalizationState _personalizationState;

		// Token: 0x040027A6 RID: 10150
		private bool _scopeToggled;

		// Token: 0x040027A7 RID: 10151
		private bool _shouldResetPersonalizationState;

		// Token: 0x020009FA RID: 2554
		private sealed class PersonalizationInfo
		{
			// Token: 0x04003A29 RID: 14889
			public IDictionary Properties;

			// Token: 0x04003A2A RID: 14890
			public PersonalizationDictionary CustomProperties;
		}
	}
}
