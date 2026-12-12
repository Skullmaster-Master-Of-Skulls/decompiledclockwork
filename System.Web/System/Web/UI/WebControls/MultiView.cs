using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a control that acts as a container for a group of <see cref="T:System.Web.UI.WebControls.View" /> controls.</summary>
	// Token: 0x02000480 RID: 1152
	[ControlBuilder(typeof(MultiViewControlBuilder))]
	[Designer("System.Web.UI.Design.WebControls.MultiViewDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("ActiveViewChanged")]
	[ParseChildren(typeof(View))]
	[ToolboxData("<{0}:MultiView runat=\"server\"></{0}:MultiView>")]
	public class MultiView : Control
	{
		/// <summary>Gets or sets the index of the active <see cref="T:System.Web.UI.WebControls.View" /> control within a <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <returns>The zero-based index of the active <see cref="T:System.Web.UI.WebControls.View" /> control within a <see cref="T:System.Web.UI.WebControls.MultiView" /> control. The default is -1, indicating that no view is set as active.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index was set to less than -1, or greater than or equal to the number of items on the list. </exception>
		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06003918 RID: 14616 RVA: 0x000B9A8E File Offset: 0x000B7C8E
		// (set) Token: 0x06003919 RID: 14617 RVA: 0x000B9AA8 File Offset: 0x000B7CA8
		[DefaultValue(-1)]
		[WebCategory("Behavior")]
		[WebSysDescription("MultiView_ActiveView")]
		public virtual int ActiveViewIndex
		{
			get
			{
				if (this._cachedActiveViewIndex > -1)
				{
					return this._cachedActiveViewIndex;
				}
				return this._activeViewIndex;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("MultiView_ActiveViewIndex_less_than_minus_one", new object[] { value }));
				}
				if (this.Views.Count == 0 && base.ControlState < ControlState.FrameworkInitialized)
				{
					this._cachedActiveViewIndex = value;
					return;
				}
				if (value >= this.Views.Count)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("MultiView_ActiveViewIndex_equal_or_greater_than_count", new object[]
					{
						value,
						this.Views.Count
					}));
				}
				int num = ((this._cachedActiveViewIndex != -1) ? (-1) : this._activeViewIndex);
				this._activeViewIndex = value;
				this._cachedActiveViewIndex = -1;
				if (num != value && num != -1 && num < this.Views.Count)
				{
					this.Views[num].Active = false;
					if (this.ShouldTriggerViewEvent)
					{
						this.Views[num].OnDeactivate(EventArgs.Empty);
					}
				}
				if (num != value && this.Views.Count != 0 && value != -1)
				{
					this.Views[value].Active = true;
					if (this.ShouldTriggerViewEvent)
					{
						this.Views[value].OnActivate(EventArgs.Empty);
						this.OnActiveViewChanged(EventArgs.Empty);
					}
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether themes apply to the <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if themes are to be used; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x0600391A RID: 14618 RVA: 0x00075AE5 File Offset: 0x00073CE5
		// (set) Token: 0x0600391B RID: 14619 RVA: 0x00075AED File Offset: 0x00073CED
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

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x0600391C RID: 14620 RVA: 0x000B9BF7 File Offset: 0x000B7DF7
		private bool ShouldTriggerViewEvent
		{
			get
			{
				return this._controlStateApplied || (this.Page != null && !this.Page.IsPostBack);
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.UI.WebControls.View" /> controls in the <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ViewCollection" /> that represents a collection of <see cref="T:System.Web.UI.WebControls.View" /> controls within a <see cref="T:System.Web.UI.WebControls.MultiView" /> control. The default is <see langword="null" />.</returns>
		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x0600391D RID: 14621 RVA: 0x000B9C1B File Offset: 0x000B7E1B
		[Browsable(false)]
		[WebSysDescription("MultiView_Views")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual ViewCollection Views
		{
			get
			{
				return (ViewCollection)this.Controls;
			}
		}

		/// <summary>Occurs when the active <see cref="T:System.Web.UI.WebControls.View" /> control of a <see cref="T:System.Web.UI.WebControls.MultiView" /> control changes between posts to the server.</summary>
		// Token: 0x140000C0 RID: 192
		// (add) Token: 0x0600391E RID: 14622 RVA: 0x000B9C28 File Offset: 0x000B7E28
		// (remove) Token: 0x0600391F RID: 14623 RVA: 0x000B9C3B File Offset: 0x000B7E3B
		[WebCategory("Action")]
		[WebSysDescription("MultiView_ActiveViewChanged")]
		public event EventHandler ActiveViewChanged
		{
			add
			{
				base.Events.AddHandler(MultiView._eventActiveViewChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(MultiView._eventActiveViewChanged, value);
			}
		}

		/// <summary>Notifies the <see cref="T:System.Web.UI.WebControls.MultiView" /> control that an XML or HTML element was parsed, and adds the element to the <see cref="T:System.Web.UI.WebControls.ViewCollection" /> collection of the <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> that represents the parsed element. </param>
		/// <exception cref="T:System.Web.HttpException">The specified <see cref="T:System.Object" /> is not a <see cref="T:System.Web.UI.WebControls.View" /> control. </exception>
		// Token: 0x06003920 RID: 14624 RVA: 0x000B9C50 File Offset: 0x000B7E50
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is View)
			{
				this.Controls.Add((Control)obj);
				return;
			}
			if (!(obj is LiteralControl))
			{
				throw new HttpException(SR.GetString("MultiView_cannot_have_children_of_type", new object[] { obj.GetType().Name }));
			}
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.ControlCollection" /> to hold the child controls of the <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ViewCollection" /> to contain the <see cref="T:System.Web.UI.WebControls.View" /> controls of the current <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</returns>
		// Token: 0x06003921 RID: 14625 RVA: 0x000B9CA3 File Offset: 0x000B7EA3
		protected override ControlCollection CreateControlCollection()
		{
			return new ViewCollection(this);
		}

		/// <summary>Returns the current active <see cref="T:System.Web.UI.WebControls.View" /> control within a <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.View" /> control that represents the active view within a <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</returns>
		/// <exception cref="T:System.Exception">The <see cref="P:System.Web.UI.WebControls.MultiView.ActiveViewIndex" /> property is not set to a valid <see cref="T:System.Web.UI.WebControls.View" /> control within the <see cref="T:System.Web.UI.WebControls.MultiView" /> control. </exception>
		// Token: 0x06003922 RID: 14626 RVA: 0x000B9CAC File Offset: 0x000B7EAC
		public View GetActiveView()
		{
			int activeViewIndex = this.ActiveViewIndex;
			if (activeViewIndex >= this.Views.Count)
			{
				throw new Exception(SR.GetString("MultiView_ActiveViewIndex_out_of_range"));
			}
			if (activeViewIndex < 0)
			{
				return null;
			}
			View view = this.Views[activeViewIndex];
			if (!view.Active)
			{
				this.UpdateActiveView(activeViewIndex);
			}
			return view;
		}

		// Token: 0x06003923 RID: 14627 RVA: 0x000B9D01 File Offset: 0x000B7F01
		internal void IgnoreBubbleEvents()
		{
			this._ignoreBubbleEvents = true;
		}

		// Token: 0x06003924 RID: 14628 RVA: 0x000B9D0C File Offset: 0x000B7F0C
		private void UpdateActiveView(int activeViewIndex)
		{
			for (int i = 0; i < this.Views.Count; i++)
			{
				View view = this.Views[i];
				if (i == activeViewIndex)
				{
					view.Active = true;
					if (this.ShouldTriggerViewEvent)
					{
						view.OnActivate(EventArgs.Empty);
					}
				}
				else if (view.Active)
				{
					view.Active = false;
					if (this.ShouldTriggerViewEvent)
					{
						view.OnDeactivate(EventArgs.Empty);
					}
				}
			}
		}

		/// <summary>Loads the current state of the <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> that represents the state of the <see cref="T:System.Web.UI.WebControls.MultiView" /> control. </param>
		// Token: 0x06003925 RID: 14629 RVA: 0x000B9D80 File Offset: 0x000B7F80
		protected internal override void LoadControlState(object state)
		{
			Pair pair = state as Pair;
			if (pair != null)
			{
				base.LoadControlState(pair.First);
				this.ActiveViewIndex = (int)pair.Second;
			}
			this._controlStateApplied = true;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.MultiView.ActiveViewChanged" /> event of a <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003926 RID: 14630 RVA: 0x000B9DBC File Offset: 0x000B7FBC
		protected virtual void OnActiveViewChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[MultiView._eventActiveViewChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Determines whether the event for the <see cref="T:System.Web.UI.WebControls.MultiView" /> control is passed to the page's UI server control hierarchy.</summary>
		/// <param name="source">The source of the event. </param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.UI.WebControls.MultiView" /> control cannot find the <see cref="T:System.Web.UI.WebControls.View" /> specified in the <see cref="P:System.Web.UI.WebControls.CommandEventArgs.CommandArgument" /> property of <paramref name="e" />.</exception>
		/// <exception cref="T:System.FormatException">The <see cref="P:System.Web.UI.WebControls.CommandEventArgs.CommandArgument" /> property of <paramref name="e" /> cannot be parsed as an integer.</exception>
		// Token: 0x06003927 RID: 14631 RVA: 0x000B9DEC File Offset: 0x000B7FEC
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (this._ignoreBubbleEvents)
			{
				return false;
			}
			if (e is CommandEventArgs)
			{
				CommandEventArgs e2 = (CommandEventArgs)e;
				string commandName = e2.CommandName;
				if (commandName == MultiView.NextViewCommandName)
				{
					if (this.ActiveViewIndex < this.Views.Count - 1)
					{
						this.ActiveViewIndex++;
					}
					else
					{
						this.ActiveViewIndex = -1;
					}
					return true;
				}
				if (commandName == MultiView.PreviousViewCommandName)
				{
					if (this.ActiveViewIndex > -1)
					{
						this.ActiveViewIndex--;
					}
					return true;
				}
				if (commandName == MultiView.SwitchViewByIDCommandName)
				{
					View view = this.FindControl((string)e2.CommandArgument) as View;
					if (view != null && view.Parent == this)
					{
						this.SetActiveView(view);
						return true;
					}
					throw new HttpException(SR.GetString("MultiView_invalid_view_id", new object[]
					{
						this.ID,
						(string)e2.CommandArgument,
						MultiView.SwitchViewByIDCommandName
					}));
				}
				else if (commandName == MultiView.SwitchViewByIndexCommandName)
				{
					int num;
					try
					{
						num = int.Parse((string)e2.CommandArgument, CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
						throw new FormatException(SR.GetString("MultiView_invalid_view_index_format", new object[]
						{
							(string)e2.CommandArgument,
							MultiView.SwitchViewByIndexCommandName
						}));
					}
					this.ActiveViewIndex = num;
					return true;
				}
			}
			return false;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x06003928 RID: 14632 RVA: 0x000B9F58 File Offset: 0x000B8158
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.RegisterRequiresControlState(this);
			if (this._cachedActiveViewIndex > -1)
			{
				this.ActiveViewIndex = this._cachedActiveViewIndex;
				this._cachedActiveViewIndex = -1;
				this.GetActiveView();
			}
		}

		/// <summary>Called after a <see cref="T:System.Web.UI.WebControls.View" /> control is removed from the <see cref="P:System.Web.UI.Control.Controls" /> collection of a <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <param name="ctl">The <see cref="T:System.Web.UI.WebControls.View" /> control that has been removed. </param>
		// Token: 0x06003929 RID: 14633 RVA: 0x000B9F90 File Offset: 0x000B8190
		protected internal override void RemovedControl(Control ctl)
		{
			if (((View)ctl).Active && this.ActiveViewIndex < this.Views.Count)
			{
				this.GetActiveView();
			}
			base.RemovedControl(ctl);
		}

		/// <summary>Writes the <see cref="T:System.Web.UI.WebControls.MultiView" /> control content to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object, for display on the client. </summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x0600392A RID: 14634 RVA: 0x000B9FC0 File Offset: 0x000B81C0
		protected internal override void Render(HtmlTextWriter writer)
		{
			View activeView = this.GetActiveView();
			if (activeView != null)
			{
				activeView.RenderControl(writer);
			}
		}

		/// <summary>Saves the current state of the <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the state of the <see cref="T:System.Web.UI.WebControls.MultiView" /> control. If there is no state associated with the <see cref="T:System.Web.UI.WebControls.MultiView" /> control, this method returns <see langword="null" />.</returns>
		// Token: 0x0600392B RID: 14635 RVA: 0x000B9FE0 File Offset: 0x000B81E0
		protected internal override object SaveControlState()
		{
			int activeViewIndex = this.ActiveViewIndex;
			object obj = base.SaveControlState();
			if (obj != null || activeViewIndex != -1)
			{
				return new Pair(obj, activeViewIndex);
			}
			return null;
		}

		/// <summary>Sets the specified <see cref="T:System.Web.UI.WebControls.View" /> control to the active view within a <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
		/// <param name="view">A <see cref="T:System.Web.UI.WebControls.View" /> control to set as the active view within a <see cref="T:System.Web.UI.WebControls.MultiView" /> control. </param>
		/// <exception cref="T:System.Web.HttpException">The specified <paramref name="view" /> parameter value was not contained in the <see cref="T:System.Web.UI.WebControls.MultiView" /> control. </exception>
		// Token: 0x0600392C RID: 14636 RVA: 0x000BA010 File Offset: 0x000B8210
		public void SetActiveView(View view)
		{
			int num = this.Views.IndexOf(view);
			if (num < 0)
			{
				throw new HttpException(SR.GetString("MultiView_view_not_found", new object[]
				{
					(view == null) ? "null" : view.ID,
					this.ID
				}));
			}
			this.ActiveViewIndex = num;
		}

		// Token: 0x040022A4 RID: 8868
		private static readonly object _eventActiveViewChanged = new object();

		// Token: 0x040022A5 RID: 8869
		private int _activeViewIndex = -1;

		// Token: 0x040022A6 RID: 8870
		private int _cachedActiveViewIndex = -1;

		// Token: 0x040022A7 RID: 8871
		private bool _ignoreBubbleEvents;

		// Token: 0x040022A8 RID: 8872
		private bool _controlStateApplied;

		/// <summary>Represents the command name associated with the next <see cref="T:System.Web.UI.WebControls.View" /> control to display in a <see cref="T:System.Web.UI.WebControls.MultiView" /> control. This field is read-only.</summary>
		// Token: 0x040022A9 RID: 8873
		public static readonly string NextViewCommandName = "NextView";

		/// <summary>Represents the command name associated with the previous <see cref="T:System.Web.UI.WebControls.View" /> control to display in a <see cref="T:System.Web.UI.WebControls.MultiView" /> control. This field is read-only.</summary>
		// Token: 0x040022AA RID: 8874
		public static readonly string PreviousViewCommandName = "PrevView";

		/// <summary>Represents the command name associated with changing the active <see cref="T:System.Web.UI.WebControls.View" /> control in a <see cref="T:System.Web.UI.WebControls.MultiView" /> control, based on a specified <see cref="T:System.Web.UI.WebControls.View" /> id. This field is read-only.</summary>
		// Token: 0x040022AB RID: 8875
		public static readonly string SwitchViewByIDCommandName = "SwitchViewByID";

		/// <summary>Represents the command name associated with changing the active <see cref="T:System.Web.UI.WebControls.View" /> control in a <see cref="T:System.Web.UI.WebControls.MultiView" /> control based on a specified <see cref="T:System.Web.UI.WebControls.View" /> index. This field is read-only.</summary>
		// Token: 0x040022AC RID: 8876
		public static readonly string SwitchViewByIndexCommandName = "SwitchViewByIndex";
	}
}
