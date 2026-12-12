using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000305 RID: 773
	internal class LinkedDataMemberFieldEditor : UITypeEditor
	{
		// Token: 0x06001E9F RID: 7839 RVA: 0x000B7704 File Offset: 0x000B5904
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null && context != null && context.Instance != null)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(context.Instance)["LinkedDataSource"];
				if (propertyDescriptor != null)
				{
					object value2 = propertyDescriptor.GetValue(context.Instance);
					if (value2 != null)
					{
						if (this.designBindingPicker == null)
						{
							this.designBindingPicker = new DesignBindingPicker();
						}
						DesignBinding designBinding = new DesignBinding(null, (string)value);
						DesignBinding designBinding2 = this.designBindingPicker.Pick(context, provider, false, true, false, value2, string.Empty, designBinding);
						if (designBinding2 != null)
						{
							value = designBinding2.DataMember;
						}
					}
				}
			}
			return value;
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x0003DFAE File Offset: 0x0003C1AE
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		// Token: 0x040017D2 RID: 6098
		private DesignBindingPicker designBindingPicker;
	}
}
