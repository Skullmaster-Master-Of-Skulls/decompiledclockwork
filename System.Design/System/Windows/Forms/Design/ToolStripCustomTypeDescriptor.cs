using System;
using System.ComponentModel;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000353 RID: 851
	internal class ToolStripCustomTypeDescriptor : CustomTypeDescriptor
	{
		// Token: 0x060021C4 RID: 8644 RVA: 0x000CE1C9 File Offset: 0x000CC3C9
		public ToolStripCustomTypeDescriptor(ToolStrip instance)
		{
			this.instance = instance;
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x000CE1D8 File Offset: 0x000CC3D8
		public override object GetPropertyOwner(PropertyDescriptor pd)
		{
			return this.instance;
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x000CE1E0 File Offset: 0x000CC3E0
		public override PropertyDescriptorCollection GetProperties()
		{
			if (this.instance != null && this.collection == null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(this.instance);
				PropertyDescriptor[] array = new PropertyDescriptor[properties.Count];
				properties.CopyTo(array, 0);
				this.collection = new PropertyDescriptorCollection(array, false);
			}
			if (this.collection.Count > 0)
			{
				this.propItems = this.collection["Items"];
				if (this.propItems != null)
				{
					this.collection.Remove(this.propItems);
				}
			}
			return this.collection;
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x000CE270 File Offset: 0x000CC470
		public override PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			if (this.instance != null && this.collection == null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(this.instance);
				PropertyDescriptor[] array = new PropertyDescriptor[properties.Count];
				properties.CopyTo(array, 0);
				this.collection = new PropertyDescriptorCollection(array, false);
			}
			if (this.collection.Count > 0)
			{
				this.propItems = this.collection["Items"];
				if (this.propItems != null)
				{
					this.collection.Remove(this.propItems);
				}
			}
			return this.collection;
		}

		// Token: 0x04001963 RID: 6499
		private ToolStrip instance;

		// Token: 0x04001964 RID: 6500
		private PropertyDescriptor propItems;

		// Token: 0x04001965 RID: 6501
		private PropertyDescriptorCollection collection;
	}
}
