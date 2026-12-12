using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000393 RID: 915
	[ToolboxItem(false)]
	[SupportsEventValidation]
	internal class ChildTable : Table
	{
		// Token: 0x06002BAA RID: 11178 RVA: 0x0008E9FC File Offset: 0x0008CBFC
		internal ChildTable()
			: this(1)
		{
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x0008EA05 File Offset: 0x0008CC05
		internal ChildTable(int parentLevel)
		{
			this._parentLevel = parentLevel;
			this._parentIDSet = false;
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x0008EA1B File Offset: 0x0008CC1B
		internal ChildTable(string parentID)
		{
			this._parentID = parentID;
			this._parentIDSet = true;
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x0008EA34 File Offset: 0x0008CC34
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			string text = this._parentID;
			if (!this._parentIDSet)
			{
				text = this.GetParentID();
			}
			if (text != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
			}
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x0008EA6C File Offset: 0x0008CC6C
		private string GetParentID()
		{
			if (this.ID != null)
			{
				return null;
			}
			Control control = this;
			for (int i = 0; i < this._parentLevel; i++)
			{
				control = control.Parent;
				if (control == null)
				{
					break;
				}
			}
			if (control != null)
			{
				string id = control.ID;
				if (!string.IsNullOrEmpty(id))
				{
					return control.ClientID;
				}
			}
			return null;
		}

		// Token: 0x04001F19 RID: 7961
		private int _parentLevel;

		// Token: 0x04001F1A RID: 7962
		private string _parentID;

		// Token: 0x04001F1B RID: 7963
		private bool _parentIDSet;
	}
}
