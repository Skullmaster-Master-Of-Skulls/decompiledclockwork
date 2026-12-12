using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000576 RID: 1398
	internal sealed class ErrorStyle : Style, ICustomTypeDescriptor
	{
		// Token: 0x0600449A RID: 17562 RVA: 0x0011A136 File Offset: 0x00119136
		public ErrorStyle()
		{
			base.ForeColor = Color.Red;
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x0011A149 File Offset: 0x00119149
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x0011A152 File Offset: 0x00119152
		string ICustomTypeDescriptor.GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x0011A15B File Offset: 0x0011915B
		string ICustomTypeDescriptor.GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x0011A164 File Offset: 0x00119164
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x0600449F RID: 17567 RVA: 0x0011A16D File Offset: 0x0011916D
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x060044A0 RID: 17568 RVA: 0x0011A176 File Offset: 0x00119176
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x060044A1 RID: 17569 RVA: 0x0011A17F File Offset: 0x0011917F
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x060044A2 RID: 17570 RVA: 0x0011A189 File Offset: 0x00119189
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x060044A3 RID: 17571 RVA: 0x0011A192 File Offset: 0x00119192
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x060044A4 RID: 17572 RVA: 0x0011A19C File Offset: 0x0011919C
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x060044A5 RID: 17573 RVA: 0x0011A1A8 File Offset: 0x001191A8
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(base.GetType(), attributes);
			PropertyDescriptor[] array = new PropertyDescriptor[properties.Count];
			PropertyDescriptor propertyDescriptor = properties["ForeColor"];
			for (int i = 0; i < properties.Count; i++)
			{
				PropertyDescriptor propertyDescriptor2 = properties[i];
				if (propertyDescriptor2 == propertyDescriptor)
				{
					array[i] = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor2, new Attribute[]
					{
						new DefaultValueAttribute(typeof(Color), "Red")
					});
				}
				else
				{
					array[i] = propertyDescriptor2;
				}
			}
			return new PropertyDescriptorCollection(array, true);
		}

		// Token: 0x060044A6 RID: 17574 RVA: 0x0011A239 File Offset: 0x00119239
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}
	}
}
