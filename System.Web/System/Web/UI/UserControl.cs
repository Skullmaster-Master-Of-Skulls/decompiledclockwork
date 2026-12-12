using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Web.Caching;
using System.Web.ModelBinding;
using System.Web.SessionState;

namespace System.Web.UI
{
	/// <summary>
	///     Represents an .ascx file, also known as a user control, requested from a server that hosts an ASP.NET Web application. The file must be called from a Web Forms page or a parser error will occur.</summary>
	// Token: 0x0200031F RID: 799
	[ControlBuilder(typeof(UserControlControlBuilder))]
	[DefaultEvent("Load")]
	[Designer("System.Web.UI.Design.UserControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(IDesigner))]
	[Designer("Microsoft.VisualStudio.Web.WebForms.WebFormDesigner, Microsoft.VisualStudio.Web, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(IRootDesigner))]
	[DesignerCategory("ASPXCodeBehind")]
	[DesignerSerializer("Microsoft.VisualStudio.Web.WebForms.WebFormCodeDomSerializer, Microsoft.VisualStudio.Web, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.ComponentModel.Design.Serialization.TypeCodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[ToolboxItem(false)]
	public class UserControl : TemplateControl, IAttributeAccessor, INonBindingContainer, INamingContainer, IUserControlDesignerAccessor
	{
		/// <summary>Gets a collection of all attribute name and value pairs declared in the user control tag within the .aspx file.</summary>
		/// <returns>An <see cref="T:System.Web.UI.AttributeCollection" /> object that contains all the name and value pairs declared in the user control tag.</returns>
		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06002515 RID: 9493 RVA: 0x0007A4F0 File Offset: 0x000786F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public AttributeCollection Attributes
		{
			get
			{
				if (this.attributes == null)
				{
					if (this.attributeStorage == null)
					{
						this.attributeStorage = new StateBag(true);
						if (base.IsTrackingViewState)
						{
							this.attributeStorage.TrackViewState();
						}
					}
					this.attributes = new AttributeCollection(this.attributeStorage);
				}
				return this.attributes;
			}
		}

		/// <summary>Gets the <see cref="P:System.Web.HttpContext.Application" /> object for the current Web request.</summary>
		/// <returns>The <see cref="T:System.Web.HttpApplicationState" /> object for the current Web request.</returns>
		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06002516 RID: 9494 RVA: 0x0007A543 File Offset: 0x00078743
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpApplicationState Application
		{
			get
			{
				return this.Page.Application;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.TraceContext" /> object for the current Web request.</summary>
		/// <returns>The data from the <see cref="T:System.Web.TraceContext" /> object for the current Web request.</returns>
		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06002517 RID: 9495 RVA: 0x0007A550 File Offset: 0x00078750
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TraceContext Trace
		{
			get
			{
				return this.Page.Trace;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpRequest" /> object for the current Web request.</summary>
		/// <returns>The <see cref="T:System.Web.HttpRequest" /> object associated with the <see cref="T:System.Web.UI.Page" /> that contains the <see cref="T:System.Web.UI.UserControl" /> instance.</returns>
		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06002518 RID: 9496 RVA: 0x0007A55D File Offset: 0x0007875D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpRequest Request
		{
			get
			{
				return this.Page.Request;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpResponse" /> object for the current Web request.</summary>
		/// <returns>The <see cref="T:System.Web.HttpResponse" /> object associated with the <see cref="T:System.Web.UI.Page" /> that contains the <see cref="T:System.Web.UI.UserControl" /> instance.</returns>
		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06002519 RID: 9497 RVA: 0x0007A56A File Offset: 0x0007876A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpResponse Response
		{
			get
			{
				return this.Page.Response;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.HttpServerUtility" /> object for the current Web request.</summary>
		/// <returns>The <see cref="T:System.Web.HttpServerUtility" /> object associated with the <see cref="T:System.Web.UI.Page" /> that contains the <see cref="T:System.Web.UI.UserControl" /> instance.</returns>
		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x0600251A RID: 9498 RVA: 0x0007A577 File Offset: 0x00078777
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpServerUtility Server
		{
			get
			{
				return this.Page.Server;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Caching.Cache" /> object that is associated with the application that contains the user control.</summary>
		/// <returns>The <see cref="T:System.Web.Caching.Cache" /> object in which to store the user control's data.</returns>
		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x0600251B RID: 9499 RVA: 0x0007A584 File Offset: 0x00078784
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Cache Cache
		{
			get
			{
				return this.Page.Cache;
			}
		}

		/// <summary>Gets a reference to a collection of caching parameters for this user control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCachePolicy" /> containing properties that define the caching parameters for this <see cref="T:System.Web.UI.UserControl" />.</returns>
		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x0600251C RID: 9500 RVA: 0x0007A594 File Offset: 0x00078794
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ControlCachePolicy CachePolicy
		{
			get
			{
				BasePartialCachingControl basePartialCachingControl = this.Parent as BasePartialCachingControl;
				if (basePartialCachingControl != null)
				{
					return basePartialCachingControl.CachePolicy;
				}
				return ControlCachePolicy.GetCachePolicyStub();
			}
		}

		/// <summary>Gets a value indicating whether the user control is being loaded in response to a client postback, or if it is being loaded and accessed for the first time.</summary>
		/// <returns>
		///     <see langword="true" /> if the user control is being loaded in response to a client postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x0600251D RID: 9501 RVA: 0x0007A5BC File Offset: 0x000787BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsPostBack
		{
			get
			{
				return this.Page.IsPostBack;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.SessionState.HttpSessionState" /> object for the current Web request.</summary>
		/// <returns>An <see cref="T:System.Web.SessionState.HttpSessionState" /> object associated with the <see cref="T:System.Web.UI.Page" /> that contains the <see cref="T:System.Web.UI.UserControl" /> instance.</returns>
		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x0600251E RID: 9502 RVA: 0x0007A5C9 File Offset: 0x000787C9
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public HttpSessionState Session
		{
			get
			{
				return this.Page.Session;
			}
		}

		/// <summary>Performs any initialization steps on the user control that are required by RAD designers.</summary>
		// Token: 0x0600251F RID: 9503 RVA: 0x00069637 File Offset: 0x00067837
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void DesignerInitialize()
		{
			this.InitRecursive(null);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x06002520 RID: 9504 RVA: 0x0007A5D8 File Offset: 0x000787D8
		protected internal override void OnInit(EventArgs e)
		{
			bool flag = base.DesignMode;
			if (!flag && this.Page != null && this.Page.Site != null)
			{
				flag = this.Page.Site.DesignMode;
			}
			if (!flag)
			{
				this.InitializeAsUserControlInternal();
			}
			base.OnInit(e);
		}

		/// <summary>Initializes the <see cref="T:System.Web.UI.UserControl" /> object that has been created declaratively. Since there are some differences between pages and user controls, this method makes sure that the user control is initialized properly.</summary>
		/// <param name="page">The <see cref="T:System.Web.UI.Page" /> object that contains the user control. </param>
		// Token: 0x06002521 RID: 9505 RVA: 0x0007A625 File Offset: 0x00078825
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void InitializeAsUserControl(Page page)
		{
			this._page = page;
			this.InitializeAsUserControlInternal();
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x0007A634 File Offset: 0x00078834
		internal void InitializeAsUserControlInternal()
		{
			if (this._fUserControlInitialized)
			{
				return;
			}
			this._fUserControlInitialized = true;
			base.HookUpAutomaticHandlers();
			this.FrameworkInitialize();
		}

		/// <summary>Restores the view-state information from a previous user control request that was saved by the <see cref="M:System.Web.UI.UserControl.SaveViewState" /> method.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the user control state to be restored. </param>
		// Token: 0x06002523 RID: 9507 RVA: 0x0007A654 File Offset: 0x00078854
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				Pair pair = (Pair)savedState;
				base.LoadViewState(pair.First);
				if (pair.Second != null)
				{
					if (this.attributeStorage == null)
					{
						this.attributeStorage = new StateBag(true);
						this.attributeStorage.TrackViewState();
					}
					this.attributeStorage.LoadViewState(pair.Second);
				}
			}
		}

		/// <summary>Saves any user control view-state changes that have occurred since the last page postback.</summary>
		/// <returns>Returns the user control's current view state. If there is no view state associated with the control, it returns <see langword="null" />.</returns>
		// Token: 0x06002524 RID: 9508 RVA: 0x0007A6B0 File Offset: 0x000788B0
		protected override object SaveViewState()
		{
			Pair pair = null;
			object obj = base.SaveViewState();
			object obj2 = null;
			if (this.attributeStorage != null)
			{
				obj2 = this.attributeStorage.SaveViewState();
			}
			if (obj != null || obj2 != null)
			{
				pair = new Pair(obj, obj2);
			}
			return pair;
		}

		/// <summary>Returns the value of the specified user control attribute.</summary>
		/// <param name="name">The name of the attribute to get the value of.</param>
		/// <returns>The value of the specified user control attribute.</returns>
		// Token: 0x06002525 RID: 9509 RVA: 0x0007A6EB File Offset: 0x000788EB
		string IAttributeAccessor.GetAttribute(string name)
		{
			if (this.attributeStorage == null)
			{
				return null;
			}
			return (string)this.attributeStorage[name];
		}

		/// <summary>Sets the value of the specified user control attribute.</summary>
		/// <param name="name">The name of the attribute to set.</param>
		/// <param name="value">The value of the attribute to set.</param>
		// Token: 0x06002526 RID: 9510 RVA: 0x0007A708 File Offset: 0x00078908
		void IAttributeAccessor.SetAttribute(string name, string value)
		{
			this.Attributes[name] = value;
		}

		/// <summary>Assigns a virtual file path, either absolute or relative, to a physical file path.</summary>
		/// <param name="virtualPath">The virtual file path to map. </param>
		/// <returns>The physical path to the file.</returns>
		// Token: 0x06002527 RID: 9511 RVA: 0x0007A717 File Offset: 0x00078917
		public string MapPath(string virtualPath)
		{
			return this.Request.MapPath(VirtualPath.CreateAllowNull(virtualPath), base.TemplateControlVirtualDirectory, true);
		}

		/// <summary>Gets or sets the full tag name of the user control.</summary>
		/// <returns>The full tag name of the user control.</returns>
		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06002528 RID: 9512 RVA: 0x0007A734 File Offset: 0x00078934
		// (set) Token: 0x06002529 RID: 9513 RVA: 0x0007A761 File Offset: 0x00078961
		string IUserControlDesignerAccessor.TagName
		{
			get
			{
				string text = (string)this.ViewState["!DesignTimeTagName"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["!DesignTimeTagName"] = value;
			}
		}

		/// <summary>Gets or sets the text that appears between the opening and closing tags of a user control.</summary>
		/// <returns>The text that appears between the opening and closing tabs of a user control.</returns>
		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x0600252A RID: 9514 RVA: 0x0007A774 File Offset: 0x00078974
		// (set) Token: 0x0600252B RID: 9515 RVA: 0x0007A7A1 File Offset: 0x000789A1
		string IUserControlDesignerAccessor.InnerText
		{
			get
			{
				string text = (string)this.ViewState["!DesignTimeInnerText"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["!DesignTimeInnerText"] = value;
			}
		}

		/// <summary>Updates the model instance by using values from the data-bound control.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		/// <exception cref="T:System.InvalidOperationException">The model instance was not updated successfully.</exception>
		// Token: 0x0600252C RID: 9516 RVA: 0x0007A7B4 File Offset: 0x000789B4
		public virtual void UpdateModel<TModel>(TModel model) where TModel : class
		{
			this.Page.UpdateModel<TModel>(model);
		}

		/// <summary>Updates the specified model instance using values from the value provider of the user control.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <param name="valueProvider">A dictionary of values to use to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		/// <exception cref="T:System.InvalidOperationException">The model instance was not updated successfully.</exception>
		// Token: 0x0600252D RID: 9517 RVA: 0x0007A7C2 File Offset: 0x000789C2
		public virtual void UpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			this.Page.UpdateModel<TModel>(model, valueProvider);
		}

		/// <summary>Attempts to update the model instance by using the values from the data-bound control.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		/// <returns>
		///     <see langword="true" /> if the model instance was updated successfully; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600252E RID: 9518 RVA: 0x0007A7D1 File Offset: 0x000789D1
		public virtual bool TryUpdateModel<TModel>(TModel model) where TModel : class
		{
			return this.Page.TryUpdateModel<TModel>(model);
		}

		/// <summary>Attempts to update the model instance using values from the value provider.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <param name="valueProvider">A dictionary of values to use to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		/// <returns>
		///     <see langword="true" /> if the model instance was updated successfully; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600252F RID: 9519 RVA: 0x0007A7DF File Offset: 0x000789DF
		public virtual bool TryUpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			return this.Page.TryUpdateModel<TModel>(model, valueProvider);
		}

		// Token: 0x04001D6B RID: 7531
		private StateBag attributeStorage;

		// Token: 0x04001D6C RID: 7532
		private AttributeCollection attributes;

		// Token: 0x04001D6D RID: 7533
		private bool _fUserControlInitialized;
	}
}
