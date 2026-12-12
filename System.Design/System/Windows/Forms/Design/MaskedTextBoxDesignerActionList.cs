using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000314 RID: 788
	internal class MaskedTextBoxDesignerActionList : DesignerActionList
	{
		// Token: 0x06001F29 RID: 7977 RVA: 0x000BB460 File Offset: 0x000B9660
		public MaskedTextBoxDesignerActionList(MaskedTextBoxDesigner designer)
			: base(designer.Component)
		{
			this.maskedTextBox = (MaskedTextBox)designer.Component;
			this.discoverySvc = base.GetService(typeof(ITypeDiscoveryService)) as ITypeDiscoveryService;
			this.uiSvc = base.GetService(typeof(IUIService)) as IUIService;
			this.helpService = base.GetService(typeof(IHelpService)) as IHelpService;
			if (this.discoverySvc != null)
			{
				IUIService iuiservice = this.uiSvc;
			}
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x000BB4EC File Offset: 0x000B96EC
		public void SetMask()
		{
			string text = MaskPropertyEditor.EditMask(this.discoverySvc, this.uiSvc, this.maskedTextBox, this.helpService);
			if (text != null)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this.maskedTextBox)["Mask"];
				if (propertyDescriptor != null)
				{
					propertyDescriptor.SetValue(this.maskedTextBox, text);
				}
			}
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x000BB540 File Offset: 0x000B9740
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "SetMask", SR.GetString("MaskedTextBoxDesignerVerbsSetMaskDesc"))
			};
		}

		// Token: 0x040017FF RID: 6143
		private MaskedTextBox maskedTextBox;

		// Token: 0x04001800 RID: 6144
		private ITypeDiscoveryService discoverySvc;

		// Token: 0x04001801 RID: 6145
		private IUIService uiSvc;

		// Token: 0x04001802 RID: 6146
		private IHelpService helpService;
	}
}
