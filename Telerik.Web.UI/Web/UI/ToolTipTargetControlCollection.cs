using System;

namespace Telerik.Web.UI
{
	// Token: 0x0200133F RID: 4927
	public class ToolTipTargetControlCollection : StronglyTypedStateManagedCollection<ToolTipTargetControl>
	{
		/// <summary>
		/// Adds a new target control for the ToolTipManager.
		/// </summary>
		/// <param name="control">A parameter of type <see cref="T:Telerik.Web.UI.ToolTipTargetControl" />.</param>
		// Token: 0x0600CD72 RID: 52594 RVA: 0x002DBE35 File Offset: 0x002DA035
		public new virtual void Add(ToolTipTargetControl control)
		{
			base.Add(control);
		}

		/// <summary>
		/// Adds a new target control for the ToolTipManager.
		/// </summary>
		/// <param name="controlID">The server ID of the targeted control.</param>
		// Token: 0x0600CD73 RID: 52595 RVA: 0x002DBE40 File Offset: 0x002DA040
		public virtual void Add(string controlID)
		{
			ToolTipTargetControl toolTipTargetControl = new ToolTipTargetControl(controlID);
			base.Add(toolTipTargetControl);
		}

		/// <summary>
		/// Adds a new target control for the ToolTipManager.
		/// </summary>
		/// <param name="controlID">The ID of the control that will be added. Set the isClientID property according to whether this ID is the server or ClientID.</param>
		/// <param name="isClientID">A boolean value that indicates whether the ClientID was passed for the target control. Set it according to the controlID parameter.</param>
		// Token: 0x0600CD74 RID: 52596 RVA: 0x002DBE5C File Offset: 0x002DA05C
		public virtual void Add(string controlID, bool isClientID)
		{
			ToolTipTargetControl toolTipTargetControl = new ToolTipTargetControl(controlID, isClientID);
			base.Add(toolTipTargetControl);
		}

		/// <summary>
		/// Adds a new target control for the ToolTipManager.
		/// </summary>
		/// <param name="controlID">The ID of the control that will be added. Set the isClientID property according to whether this ID is the server or ClientID.</param>
		/// <param name="val">An arbitrary value that can be used to provide additional information when loading the content.</param>
		/// <param name="isClientID">A boolean value that indicates whether the ClientID was passed for the target control. Set it according to the controlID parameter.</param>
		// Token: 0x0600CD75 RID: 52597 RVA: 0x002DBE78 File Offset: 0x002DA078
		public virtual void Add(string controlID, string val, bool isClientID)
		{
			ToolTipTargetControl toolTipTargetControl = new ToolTipTargetControl(controlID, val, isClientID);
			base.Add(toolTipTargetControl);
		}

		/// <summary>
		/// Adds a new target control for the ToolTipManager.
		/// </summary>
		/// <param name="controlID">The server ID of the targeted control.</param>
		/// <param name="val">An arbitrary value that can be used to provide additional information when loading the content.</param>
		// Token: 0x0600CD76 RID: 52598 RVA: 0x002DBE98 File Offset: 0x002DA098
		public virtual void Add(string controlID, string val)
		{
			ToolTipTargetControl toolTipTargetControl = new ToolTipTargetControl(controlID, val);
			base.Add(toolTipTargetControl);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600CD77 RID: 52599 RVA: 0x002DBEB4 File Offset: 0x002DA0B4
		protected override void SetDirtyObject(object o)
		{
			if (o is ToolTipTargetControl)
			{
				((StateManager)o).SetDirty();
			}
		}
	}
}
