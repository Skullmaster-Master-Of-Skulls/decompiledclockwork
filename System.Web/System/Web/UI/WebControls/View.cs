using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a control that acts as a container for a group of controls within a <see cref="T:System.Web.UI.WebControls.MultiView" /> control.</summary>
	// Token: 0x02000511 RID: 1297
	[ParseChildren(false)]
	[Designer("System.Web.UI.Design.WebControls.ViewDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxData("<{0}:View runat=\"server\"></{0}:View>")]
	public class View : Control
	{
		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x0600411C RID: 16668 RVA: 0x000D4FD2 File Offset: 0x000D31D2
		// (set) Token: 0x0600411D RID: 16669 RVA: 0x000D4FDA File Offset: 0x000D31DA
		internal bool Active
		{
			get
			{
				return this._active;
			}
			set
			{
				this._active = value;
				base.Visible = true;
			}
		}

		/// <summary>Gets or sets a value indicating whether themes apply to this control.</summary>
		/// <returns>
		///     <see langword="true" /> to use themes; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x0600411E RID: 16670 RVA: 0x00075AE5 File Offset: 0x00073CE5
		// (set) Token: 0x0600411F RID: 16671 RVA: 0x00075AED File Offset: 0x00073CED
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

		/// <summary>Occurs when the current <see cref="T:System.Web.UI.WebControls.View" /> control becomes the active view.</summary>
		// Token: 0x14000104 RID: 260
		// (add) Token: 0x06004120 RID: 16672 RVA: 0x000D4FEA File Offset: 0x000D31EA
		// (remove) Token: 0x06004121 RID: 16673 RVA: 0x000D4FFD File Offset: 0x000D31FD
		[WebCategory("Action")]
		[WebSysDescription("View_Activate")]
		public event EventHandler Activate
		{
			add
			{
				base.Events.AddHandler(View._eventActivate, value);
			}
			remove
			{
				base.Events.RemoveHandler(View._eventActivate, value);
			}
		}

		/// <summary>Occurs when the current active <see cref="T:System.Web.UI.WebControls.View" /> control becomes inactive.</summary>
		// Token: 0x14000105 RID: 261
		// (add) Token: 0x06004122 RID: 16674 RVA: 0x000D5010 File Offset: 0x000D3210
		// (remove) Token: 0x06004123 RID: 16675 RVA: 0x000D5023 File Offset: 0x000D3223
		[WebCategory("Action")]
		[WebSysDescription("View_Deactivate")]
		public event EventHandler Deactivate
		{
			add
			{
				base.Events.AddHandler(View._eventDeactivate, value);
			}
			remove
			{
				base.Events.RemoveHandler(View._eventDeactivate, value);
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.View" /> control is visible. </summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.View" /> control is visible; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set this property at run time.</exception>
		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x06004124 RID: 16676 RVA: 0x000D5036 File Offset: 0x000D3236
		// (set) Token: 0x06004125 RID: 16677 RVA: 0x000D505C File Offset: 0x000D325C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebCategory("Behavior")]
		[WebSysDescription("Control_Visible")]
		public override bool Visible
		{
			get
			{
				if (this.Parent == null)
				{
					return this.Active;
				}
				return this.Active && this.Parent.Visible;
			}
			set
			{
				if (base.DesignMode)
				{
					return;
				}
				throw new InvalidOperationException(SR.GetString("View_CannotSetVisible"));
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.View.Activate" /> event of the <see cref="T:System.Web.UI.WebControls.View" /> control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004126 RID: 16678 RVA: 0x000D5078 File Offset: 0x000D3278
		protected internal virtual void OnActivate(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[View._eventActivate];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.View.Deactivate" /> event of the <see cref="T:System.Web.UI.WebControls.View" /> control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004127 RID: 16679 RVA: 0x000D50A8 File Offset: 0x000D32A8
		protected internal virtual void OnDeactivate(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[View._eventDeactivate];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x04002501 RID: 9473
		private static readonly object _eventActivate = new object();

		// Token: 0x04002502 RID: 9474
		private static readonly object _eventDeactivate = new object();

		// Token: 0x04002503 RID: 9475
		private bool _active;
	}
}
