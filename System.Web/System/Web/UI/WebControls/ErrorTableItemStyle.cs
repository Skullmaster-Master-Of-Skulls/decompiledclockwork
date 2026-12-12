using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003F3 RID: 1011
	internal sealed class ErrorTableItemStyle : TableItemStyle, ICustomTypeDescriptor
	{
		// Token: 0x060030C2 RID: 12482 RVA: 0x0009EAD0 File Offset: 0x0009CCD0
		public ErrorTableItemStyle()
		{
			base.ForeColor = Color.Red;
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x0009E9E6 File Offset: 0x0009CBE6
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x060030C4 RID: 12484 RVA: 0x0009E9EF File Offset: 0x0009CBEF
		string ICustomTypeDescriptor.GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x060030C5 RID: 12485 RVA: 0x0009E9F8 File Offset: 0x0009CBF8
		string ICustomTypeDescriptor.GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x060030C6 RID: 12486 RVA: 0x0009EA01 File Offset: 0x0009CC01
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x060030C7 RID: 12487 RVA: 0x0009EA0A File Offset: 0x0009CC0A
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x0009EA13 File Offset: 0x0009CC13
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x060030C9 RID: 12489 RVA: 0x0009EA1C File Offset: 0x0009CC1C
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x060030CA RID: 12490 RVA: 0x0009EA26 File Offset: 0x0009CC26
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x060030CB RID: 12491 RVA: 0x0009EA2F File Offset: 0x0009CC2F
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x060030CC RID: 12492 RVA: 0x0009EA39 File Offset: 0x0009CC39
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x060030CD RID: 12493 RVA: 0x0009EAE4 File Offset: 0x0009CCE4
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

		// Token: 0x060030CE RID: 12494 RVA: 0x00004335 File Offset: 0x00002535
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}
	}
}
