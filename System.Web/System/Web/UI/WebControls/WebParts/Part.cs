using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the base class for all Web Parts part controls, which render a modular user interface on a Web Forms page. </summary>
	// Token: 0x02000550 RID: 1360
	[Designer("System.Web.UI.Design.WebControls.WebParts.PartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	public abstract class Part : Panel, INamingContainer, ICompositeControlDesignerAccessor
	{
		// Token: 0x0600453B RID: 17723 RVA: 0x000E4700 File Offset: 0x000E2900
		internal Part()
		{
		}

		/// <summary>Gets or sets whether a part control is in a minimized or normal state.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeState" /> values. The default is <see cref="F:System.Web.UI.WebControls.WebParts.PartChromeState.Normal" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified is not one of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeState" /> values. </exception>
		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x0600453C RID: 17724 RVA: 0x000E4708 File Offset: 0x000E2908
		// (set) Token: 0x0600453D RID: 17725 RVA: 0x000E4731 File Offset: 0x000E2931
		[DefaultValue(PartChromeState.Normal)]
		[WebCategory("WebPartAppearance")]
		[WebSysDescription("Part_ChromeState")]
		public virtual PartChromeState ChromeState
		{
			get
			{
				object obj = this.ViewState["ChromeState"];
				if (obj == null)
				{
					return PartChromeState.Normal;
				}
				return (PartChromeState)obj;
			}
			set
			{
				if (value < PartChromeState.Normal || value > PartChromeState.Minimized)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["ChromeState"] = value;
			}
		}

		/// <summary>Gets or sets the type of border that frames a Web Parts control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> values. The default is <see cref="F:System.Web.UI.WebControls.WebParts.PartChromeType.Default" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value is not one of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> values. </exception>
		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x0600453E RID: 17726 RVA: 0x000E475C File Offset: 0x000E295C
		// (set) Token: 0x0600453F RID: 17727 RVA: 0x000E4785 File Offset: 0x000E2985
		[DefaultValue(PartChromeType.Default)]
		[WebCategory("WebPartAppearance")]
		[WebSysDescription("Part_ChromeType")]
		public virtual PartChromeType ChromeType
		{
			get
			{
				object obj = this.ViewState["ChromeType"];
				if (obj == null)
				{
					return PartChromeType.Default;
				}
				return (PartChromeType)((int)obj);
			}
			set
			{
				if (value < PartChromeType.Default || value > PartChromeType.BorderOnly)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["ChromeType"] = (int)value;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.ControlCollection" /> object that contains the child controls for a specified server control in the user interface hierarchy.</summary>
		/// <returns>The collection of child controls for the specified server control.</returns>
		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x06004540 RID: 17728 RVA: 0x0008538E File Offset: 0x0008358E
		public override ControlCollection Controls
		{
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		/// <summary>Gets or sets a brief phrase that summarizes what the part control does, for use in ToolTips and catalogs of part controls.</summary>
		/// <returns>A string that briefly summarizes the part control's functionality. The default value is an empty string ("").</returns>
		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x06004541 RID: 17729 RVA: 0x000E47B0 File Offset: 0x000E29B0
		// (set) Token: 0x06004542 RID: 17730 RVA: 0x000E47DD File Offset: 0x000E29DD
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("WebPartAppearance")]
		[WebSysDescription("Part_Description")]
		public virtual string Description
		{
			get
			{
				string text = (string)this.ViewState["Description"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Description"] = value;
			}
		}

		/// <summary>Gets or sets the title of a part control.</summary>
		/// <returns>A string that represents the title of the part control. The default value is an empty string ("").</returns>
		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x06004543 RID: 17731 RVA: 0x000E47F0 File Offset: 0x000E29F0
		// (set) Token: 0x06004544 RID: 17732 RVA: 0x000D9B5E File Offset: 0x000D7D5E
		[Localizable(true)]
		[WebSysDefaultValue("")]
		[WebCategory("WebPartAppearance")]
		[WebSysDescription("Part_Title")]
		public virtual string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		/// <summary>Binds a data source to the invoked server control and all its child controls.</summary>
		// Token: 0x06004545 RID: 17733 RVA: 0x000903B8 File Offset: 0x0008E5B8
		public override void DataBind()
		{
			this.OnDataBinding(EventArgs.Empty);
			this.EnsureChildControls();
			this.DataBindChildren();
		}

		/// <summary>Allows the developer of a designer for a composite part control to recreate the control's child controls on the design surface.</summary>
		// Token: 0x06004546 RID: 17734 RVA: 0x000903D1 File Offset: 0x0008E5D1
		void ICompositeControlDesignerAccessor.RecreateChildControls()
		{
			base.ChildControlsCreated = false;
			this.EnsureChildControls();
		}
	}
}
