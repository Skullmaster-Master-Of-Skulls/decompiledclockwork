using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000348 RID: 840
	internal class TextBoxActionList : DesignerActionList
	{
		// Token: 0x06002145 RID: 8517 RVA: 0x000CB4CF File Offset: 0x000C96CF
		public TextBoxActionList(TextBoxDesigner designer)
			: base(designer.Component)
		{
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x000CB4DD File Offset: 0x000C96DD
		// (set) Token: 0x06002147 RID: 8519 RVA: 0x000CB4EF File Offset: 0x000C96EF
		public bool Multiline
		{
			get
			{
				return ((TextBox)base.Component).Multiline;
			}
			set
			{
				TypeDescriptor.GetProperties(base.Component)["Multiline"].SetValue(base.Component, value);
			}
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x000CB518 File Offset: 0x000C9718
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionPropertyItem("Multiline", SR.GetString("MultiLineDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("MultiLineDescription"))
			};
		}
	}
}
