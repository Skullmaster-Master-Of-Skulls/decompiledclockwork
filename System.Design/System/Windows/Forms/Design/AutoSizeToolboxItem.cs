using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Runtime.Serialization;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000293 RID: 659
	[Serializable]
	internal class AutoSizeToolboxItem : ToolboxItem
	{
		// Token: 0x0600190C RID: 6412 RVA: 0x0008C06E File Offset: 0x0008A26E
		public AutoSizeToolboxItem()
		{
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x0008C076 File Offset: 0x0008A276
		public AutoSizeToolboxItem(Type toolType)
			: base(toolType)
		{
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x0008C07F File Offset: 0x0008A27F
		private AutoSizeToolboxItem(SerializationInfo info, StreamingContext context)
		{
			this.Deserialize(info, context);
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x0008C090 File Offset: 0x0008A290
		protected override IComponent[] CreateComponentsCore(IDesignerHost host)
		{
			IComponent[] array = base.CreateComponentsCore(host);
			if (array != null && array.Length != 0 && array[0] is Control)
			{
				Control control = array[0] as Control;
				control.AutoSize = true;
			}
			return array;
		}
	}
}
