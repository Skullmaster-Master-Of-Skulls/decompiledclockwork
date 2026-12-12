using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003F2 RID: 1010
	internal sealed class ErrorStyle : Style, ICustomTypeDescriptor
	{
		// Token: 0x060030B5 RID: 12469 RVA: 0x0009E9D3 File Offset: 0x0009CBD3
		public ErrorStyle()
		{
			base.ForeColor = Color.Red;
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x0009E9E6 File Offset: 0x0009CBE6
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x060030B7 RID: 12471 RVA: 0x0009E9EF File Offset: 0x0009CBEF
		string ICustomTypeDescriptor.GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x060030B8 RID: 12472 RVA: 0x0009E9F8 File Offset: 0x0009CBF8
		string ICustomTypeDescriptor.GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x060030B9 RID: 12473 RVA: 0x0009EA01 File Offset: 0x0009CC01
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x0009EA0A File Offset: 0x0009CC0A
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x060030BB RID: 12475 RVA: 0x0009EA13 File Offset: 0x0009CC13
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x0009EA1C File Offset: 0x0009CC1C
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x0009EA26 File Offset: 0x0009CC26
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x0009EA2F File Offset: 0x0009CC2F
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x0009EA39 File Offset: 0x0009CC39
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x0009EA44 File Offset: 0x0009CC44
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

		// Token: 0x060030C1 RID: 12481 RVA: 0x00004335 File Offset: 0x00002535
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}
	}
}
