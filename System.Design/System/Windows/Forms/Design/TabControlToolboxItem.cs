using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Runtime.Serialization;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200033D RID: 829
	[Serializable]
	internal class TabControlToolboxItem : ToolboxItem
	{
		// Token: 0x060020A7 RID: 8359 RVA: 0x000C6670 File Offset: 0x000C4870
		public TabControlToolboxItem()
			: base(typeof(TabControl))
		{
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x0008C07F File Offset: 0x0008A27F
		private TabControlToolboxItem(SerializationInfo info, StreamingContext context)
		{
			this.Deserialize(info, context);
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x000C6684 File Offset: 0x000C4884
		protected override IComponent[] CreateComponentsCore(IDesignerHost host)
		{
			IComponent[] array = base.CreateComponentsCore(host);
			if (array != null && array.Length != 0 && array[0] is TabControl)
			{
				TabControl tabControl = (TabControl)array[0];
				tabControl.ShowToolTips = true;
			}
			return array;
		}
	}
}
