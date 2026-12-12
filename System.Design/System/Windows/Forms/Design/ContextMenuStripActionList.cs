using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002AB RID: 683
	internal class ContextMenuStripActionList : DesignerActionList
	{
		// Token: 0x06001AB3 RID: 6835 RVA: 0x0009C220 File Offset: 0x0009A420
		public ContextMenuStripActionList(ToolStripDropDownDesigner designer)
			: base(designer.Component)
		{
			this._toolStripDropDown = (ToolStripDropDown)designer.Component;
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x0009C240 File Offset: 0x0009A440
		private object GetProperty(string propertyName)
		{
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this._toolStripDropDown)[propertyName];
			if (propertyDescriptor != null)
			{
				return propertyDescriptor.GetValue(this._toolStripDropDown);
			}
			return null;
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x0009C270 File Offset: 0x0009A470
		private void ChangeProperty(string propertyName, object value)
		{
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this._toolStripDropDown)[propertyName];
			if (propertyDescriptor != null)
			{
				propertyDescriptor.SetValue(this._toolStripDropDown, value);
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001AB6 RID: 6838 RVA: 0x0009C29F File Offset: 0x0009A49F
		// (set) Token: 0x06001AB7 RID: 6839 RVA: 0x0009C2A7 File Offset: 0x0009A4A7
		public override bool AutoShow
		{
			get
			{
				return this._autoShow;
			}
			set
			{
				if (this._autoShow != value)
				{
					this._autoShow = value;
				}
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001AB8 RID: 6840 RVA: 0x0009C2B9 File Offset: 0x0009A4B9
		// (set) Token: 0x06001AB9 RID: 6841 RVA: 0x0009C2CB File Offset: 0x0009A4CB
		public bool ShowImageMargin
		{
			get
			{
				return (bool)this.GetProperty("ShowImageMargin");
			}
			set
			{
				if (value != this.ShowImageMargin)
				{
					this.ChangeProperty("ShowImageMargin", value);
				}
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x0009C2E7 File Offset: 0x0009A4E7
		// (set) Token: 0x06001ABB RID: 6843 RVA: 0x0009C2F9 File Offset: 0x0009A4F9
		public bool ShowCheckMargin
		{
			get
			{
				return (bool)this.GetProperty("ShowCheckMargin");
			}
			set
			{
				if (value != this.ShowCheckMargin)
				{
					this.ChangeProperty("ShowCheckMargin", value);
				}
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x0009C315 File Offset: 0x0009A515
		// (set) Token: 0x06001ABD RID: 6845 RVA: 0x0009C327 File Offset: 0x0009A527
		public ToolStripRenderMode RenderMode
		{
			get
			{
				return (ToolStripRenderMode)this.GetProperty("RenderMode");
			}
			set
			{
				if (value != this.RenderMode)
				{
					this.ChangeProperty("RenderMode", value);
				}
			}
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x0009C344 File Offset: 0x0009A544
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
			designerActionItemCollection.Add(new DesignerActionPropertyItem("RenderMode", SR.GetString("ToolStripActionList_RenderMode"), SR.GetString("ToolStripActionList_Layout"), SR.GetString("ToolStripActionList_RenderModeDesc")));
			if (this._toolStripDropDown is ToolStripDropDownMenu)
			{
				designerActionItemCollection.Add(new DesignerActionPropertyItem("ShowImageMargin", SR.GetString("ContextMenuStripActionList_ShowImageMargin"), SR.GetString("ToolStripActionList_Layout"), SR.GetString("ContextMenuStripActionList_ShowImageMarginDesc")));
				designerActionItemCollection.Add(new DesignerActionPropertyItem("ShowCheckMargin", SR.GetString("ContextMenuStripActionList_ShowCheckMargin"), SR.GetString("ToolStripActionList_Layout"), SR.GetString("ContextMenuStripActionList_ShowCheckMarginDesc")));
			}
			return designerActionItemCollection;
		}

		// Token: 0x0400160A RID: 5642
		private ToolStripDropDown _toolStripDropDown;

		// Token: 0x0400160B RID: 5643
		private bool _autoShow;
	}
}
