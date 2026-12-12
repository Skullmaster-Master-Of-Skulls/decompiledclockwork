using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays the appropriate content template for a given user, based on the user's authentication status and role membership.</summary>
	// Token: 0x02000465 RID: 1125
	[Bindable(false)]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[Designer("System.Web.UI.Design.WebControls.LoginViewDesigner,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("CurrentView")]
	[DefaultEvent("ViewChanged")]
	[Themeable(true)]
	public class LoginView : Control, INamingContainer
	{
		/// <summary>Gets or sets the template to display to users who are not logged in to the Web site.</summary>
		/// <returns>The <see cref="T:System.Web.UI.ITemplate" /> to display.</returns>
		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x060036AA RID: 13994 RVA: 0x000B0E0F File Offset: 0x000AF00F
		// (set) Token: 0x060036AB RID: 13995 RVA: 0x000B0E17 File Offset: 0x000AF017
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(LoginView))]
		public virtual ITemplate AnonymousTemplate
		{
			get
			{
				return this._anonymousTemplate;
			}
			set
			{
				this._anonymousTemplate = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether themes can be applied to the <see cref="T:System.Web.UI.WebControls.LoginView" /> control. </summary>
		/// <returns>
		///     <see langword="true" /> to use themes; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x060036AC RID: 13996 RVA: 0x00075AE5 File Offset: 0x00073CE5
		// (set) Token: 0x060036AD RID: 13997 RVA: 0x00075AED File Offset: 0x00073CED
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

		/// <summary>Gets or sets the skin to apply to the <see cref="T:System.Web.UI.WebControls.LoginView" /> control.</summary>
		/// <returns>The name of the skin to apply to the <see cref="T:System.Web.UI.WebControls.LoginView" /> control. The default value is an empty string ("").</returns>
		/// <exception cref="T:System.ArgumentException">The skin specified in the <see cref="P:System.Web.UI.WebControls.LoginView.SkinID" /> property does not exist in the theme. </exception>
		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x060036AE RID: 13998 RVA: 0x000B0E20 File Offset: 0x000AF020
		// (set) Token: 0x060036AF RID: 13999 RVA: 0x000B0E28 File Offset: 0x000AF028
		[Browsable(true)]
		public override string SkinID
		{
			get
			{
				return base.SkinID;
			}
			set
			{
				base.SkinID = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.ControlCollection" /> object that contains the child controls for the <see cref="T:System.Web.UI.WebControls.LoginView" /> control.</summary>
		/// <returns>The collection of child controls for the <see cref="T:System.Web.UI.WebControls.LoginView" /> control.</returns>
		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x060036B0 RID: 14000 RVA: 0x0008538E File Offset: 0x0008358E
		public override ControlCollection Controls
		{
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		/// <summary>Binds a data source to <see cref="T:System.Web.UI.WebControls.LoginView" /> and all its child controls.</summary>
		// Token: 0x060036B1 RID: 14001 RVA: 0x000903B8 File Offset: 0x0008E5B8
		public override void DataBind()
		{
			this.OnDataBinding(EventArgs.Empty);
			this.EnsureChildControls();
			this.DataBindChildren();
		}

		/// <summary>Gets or sets the template to display to Web site users who are logged in to the Web site but are not members of one of the role groups specified in the <see cref="P:System.Web.UI.WebControls.LoginView.RoleGroups" /> property.</summary>
		/// <returns>The <see cref="T:System.Web.UI.ITemplate" /> to display.</returns>
		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x060036B2 RID: 14002 RVA: 0x000B0E31 File Offset: 0x000AF031
		// (set) Token: 0x060036B3 RID: 14003 RVA: 0x000B0E39 File Offset: 0x000AF039
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(LoginView))]
		public virtual ITemplate LoggedInTemplate
		{
			get
			{
				return this._loggedInTemplate;
			}
			set
			{
				this._loggedInTemplate = value;
			}
		}

		/// <summary>Gets a collection of role groups that associate content templates with particular roles.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.RoleGroupCollection" /> object that contains the defined role-group templates.</returns>
		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x060036B4 RID: 14004 RVA: 0x000B0E42 File Offset: 0x000AF042
		[WebCategory("Behavior")]
		[MergableProperty(false)]
		[Themeable(false)]
		[Filterable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("LoginView_RoleGroups")]
		public virtual RoleGroupCollection RoleGroups
		{
			get
			{
				if (this._roleGroups == null)
				{
					this._roleGroups = new RoleGroupCollection();
				}
				return this._roleGroups;
			}
		}

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x060036B5 RID: 14005 RVA: 0x000B0E5D File Offset: 0x000AF05D
		// (set) Token: 0x060036B6 RID: 14006 RVA: 0x000B0E65 File Offset: 0x000AF065
		private int TemplateIndex
		{
			get
			{
				return this._templateIndex;
			}
			set
			{
				if (value != this.TemplateIndex)
				{
					this.OnViewChanging(EventArgs.Empty);
					this._templateIndex = value;
					base.ChildControlsCreated = false;
					this.OnViewChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Occurs after the view is changed.</summary>
		// Token: 0x140000B8 RID: 184
		// (add) Token: 0x060036B7 RID: 14007 RVA: 0x000B0E94 File Offset: 0x000AF094
		// (remove) Token: 0x060036B8 RID: 14008 RVA: 0x000B0EA7 File Offset: 0x000AF0A7
		[WebCategory("Action")]
		[WebSysDescription("LoginView_ViewChanged")]
		public event EventHandler ViewChanged
		{
			add
			{
				base.Events.AddHandler(LoginView.EventViewChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(LoginView.EventViewChanged, value);
			}
		}

		/// <summary>Occurs before the view is changed.</summary>
		// Token: 0x140000B9 RID: 185
		// (add) Token: 0x060036B9 RID: 14009 RVA: 0x000B0EBA File Offset: 0x000AF0BA
		// (remove) Token: 0x060036BA RID: 14010 RVA: 0x000B0ECD File Offset: 0x000AF0CD
		[WebCategory("Action")]
		[WebSysDescription("LoginView_ViewChanging")]
		public event EventHandler ViewChanging
		{
			add
			{
				base.Events.AddHandler(LoginView.EventViewChanging, value);
			}
			remove
			{
				base.Events.RemoveHandler(LoginView.EventViewChanging, value);
			}
		}

		/// <summary>Creates the child controls that make up the <see cref="T:System.Web.UI.WebControls.LoginView" /> control.</summary>
		// Token: 0x060036BB RID: 14011 RVA: 0x000B0EE0 File Offset: 0x000AF0E0
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			Page page = this.Page;
			if (page != null && !page.IsPostBack && !base.DesignMode)
			{
				this._templateIndex = this.GetTemplateIndex();
			}
			int templateIndex = this.TemplateIndex;
			ITemplate template = null;
			if (templateIndex != 0)
			{
				if (templateIndex != 1)
				{
					int num = templateIndex - 2;
					RoleGroupCollection roleGroups = this.RoleGroups;
					if (0 <= num && num < roleGroups.Count)
					{
						template = roleGroups[num].ContentTemplate;
					}
				}
				else
				{
					template = this.LoggedInTemplate;
				}
			}
			else
			{
				template = this.AnonymousTemplate;
			}
			if (template != null)
			{
				Control control = new Control();
				template.InstantiateIn(control);
				this.Controls.Add(control);
			}
		}

		/// <summary>Sets input focus to a control.</summary>
		/// <exception cref="T:System.NotSupportedException">You call the <see cref="M:System.Web.UI.WebControls.LoginView.Focus" /> method.</exception>
		// Token: 0x060036BC RID: 14012 RVA: 0x00060E49 File Offset: 0x0005F049
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Focus()
		{
			throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[] { base.GetType().Name }));
		}

		/// <summary>This method implements <see cref="M:System.Web.UI.Control.LoadControlState(System.Object)" />.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the control state to be restored.</param>
		// Token: 0x060036BD RID: 14013 RVA: 0x000B0F8C File Offset: 0x000AF18C
		protected internal override void LoadControlState(object savedState)
		{
			if (savedState != null)
			{
				Pair pair = (Pair)savedState;
				if (pair.First != null)
				{
					base.LoadControlState(pair.First);
				}
				if (pair.Second != null)
				{
					this._templateIndex = (int)pair.Second;
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event. </summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x060036BE RID: 14014 RVA: 0x000B0FD0 File Offset: 0x000AF1D0
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null)
			{
				this.Page.RegisterRequiresControlState(this);
			}
		}

		/// <summary>Determines which role-group template to display, based on the roles of the logged-in user.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x060036BF RID: 14015 RVA: 0x000B0FED File Offset: 0x000AF1ED
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.TemplateIndex = this.GetTemplateIndex();
			this.EnsureChildControls();
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.LoginView.ViewChanged" /> event after the <see cref="T:System.Web.UI.WebControls.LoginView" /> control switches views.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x060036C0 RID: 14016 RVA: 0x000B1008 File Offset: 0x000AF208
		protected virtual void OnViewChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[LoginView.EventViewChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.LoginView.ViewChanging" /> event before the <see cref="T:System.Web.UI.WebControls.LoginView" /> control switches views.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x060036C1 RID: 14017 RVA: 0x000B1038 File Offset: 0x000AF238
		protected virtual void OnViewChanging(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[LoginView.EventViewChanging];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Renders the Web server control content to the client's browser using the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> used to render the server control content on the client's browser.</param>
		// Token: 0x060036C2 RID: 14018 RVA: 0x000B1066 File Offset: 0x000AF266
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.EnsureChildControls();
			base.Render(writer);
		}

		/// <summary>Saves any server control state changes that have occurred since the time the page was posted back to the server.</summary>
		/// <returns>Returns the server control's current state. If there is no state associated with the control, this method returns <see langword="null" />.
		/// </returns>
		// Token: 0x060036C3 RID: 14019 RVA: 0x000B1078 File Offset: 0x000AF278
		protected internal override object SaveControlState()
		{
			object obj = base.SaveControlState();
			if (obj != null || this._templateIndex != 0)
			{
				object obj2 = null;
				if (this._templateIndex != 0)
				{
					obj2 = this._templateIndex;
				}
				return new Pair(obj, obj2);
			}
			return null;
		}

		/// <summary>Sets design-time data for a control.</summary>
		/// <param name="data">An <see cref="T:System.Collections.IDictionary" /> containing the design-time data for the control.</param>
		// Token: 0x060036C4 RID: 14020 RVA: 0x000B10B8 File Offset: 0x000AF2B8
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override void SetDesignModeState(IDictionary data)
		{
			if (data != null)
			{
				object obj = data["TemplateIndex"];
				if (obj != null)
				{
					this.TemplateIndex = (int)obj;
					base.ChildControlsCreated = false;
				}
			}
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x000B10EC File Offset: 0x000AF2EC
		private int GetTemplateIndex()
		{
			if (base.DesignMode || this.Page == null || !this.Page.Request.IsAuthenticated)
			{
				return 0;
			}
			IPrincipal user = LoginUtil.GetUser(this);
			int num = -1;
			if (user != null)
			{
				num = this.RoleGroups.GetMatchingRoleGroupInternal(user);
			}
			if (num >= 0)
			{
				return num + 2;
			}
			return 1;
		}

		// Token: 0x04002214 RID: 8724
		private RoleGroupCollection _roleGroups;

		// Token: 0x04002215 RID: 8725
		private ITemplate _loggedInTemplate;

		// Token: 0x04002216 RID: 8726
		private ITemplate _anonymousTemplate;

		// Token: 0x04002217 RID: 8727
		private int _templateIndex;

		// Token: 0x04002218 RID: 8728
		private const int anonymousTemplateIndex = 0;

		// Token: 0x04002219 RID: 8729
		private const int loggedInTemplateIndex = 1;

		// Token: 0x0400221A RID: 8730
		private const int roleGroupStartingIndex = 2;

		// Token: 0x0400221B RID: 8731
		private static readonly object EventViewChanging = new object();

		// Token: 0x0400221C RID: 8732
		private static readonly object EventViewChanged = new object();
	}
}
