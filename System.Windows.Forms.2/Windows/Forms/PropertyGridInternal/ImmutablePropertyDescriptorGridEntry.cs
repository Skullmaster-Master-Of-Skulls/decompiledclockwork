using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x0200050B RID: 1291
	internal class ImmutablePropertyDescriptorGridEntry : PropertyDescriptorGridEntry
	{
		// Token: 0x060054B7 RID: 21687 RVA: 0x001630BE File Offset: 0x001612BE
		internal ImmutablePropertyDescriptorGridEntry(PropertyGrid ownerGrid, GridEntry peParent, PropertyDescriptor propInfo, bool hide)
			: base(ownerGrid, peParent, propInfo, hide)
		{
		}

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x060054B8 RID: 21688 RVA: 0x001630CB File Offset: 0x001612CB
		internal override bool IsPropertyReadOnly
		{
			get
			{
				return this.ShouldRenderReadOnly;
			}
		}

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x060054B9 RID: 21689 RVA: 0x001630D3 File Offset: 0x001612D3
		// (set) Token: 0x060054BA RID: 21690 RVA: 0x001630DC File Offset: 0x001612DC
		public override object PropertyValue
		{
			get
			{
				return base.PropertyValue;
			}
			set
			{
				object valueOwner = this.GetValueOwner();
				GridEntry instanceParentGridEntry = this.InstanceParentGridEntry;
				TypeConverter typeConverter = instanceParentGridEntry.TypeConverter;
				PropertyDescriptorCollection properties = typeConverter.GetProperties(instanceParentGridEntry, valueOwner);
				IDictionary dictionary = new Hashtable(properties.Count);
				object obj = null;
				for (int i = 0; i < properties.Count; i++)
				{
					if (this.propertyInfo.Name != null && this.propertyInfo.Name.Equals(properties[i].Name))
					{
						dictionary[properties[i].Name] = value;
					}
					else
					{
						dictionary[properties[i].Name] = properties[i].GetValue(valueOwner);
					}
				}
				try
				{
					obj = typeConverter.CreateInstance(instanceParentGridEntry, dictionary);
				}
				catch (Exception ex)
				{
					if (string.IsNullOrEmpty(ex.Message))
					{
						throw new TargetInvocationException(SR.GetString("ExceptionCreatingObject", new object[]
						{
							this.InstanceParentGridEntry.PropertyType.FullName,
							ex.ToString()
						}), ex);
					}
					throw;
				}
				if (obj != null)
				{
					instanceParentGridEntry.PropertyValue = obj;
				}
			}
		}

		// Token: 0x060054BB RID: 21691 RVA: 0x00163204 File Offset: 0x00161404
		internal override bool NotifyValueGivenParent(object obj, int type)
		{
			return this.ParentGridEntry.NotifyValue(type);
		}

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x060054BC RID: 21692 RVA: 0x00163212 File Offset: 0x00161412
		public override bool ShouldRenderReadOnly
		{
			get
			{
				return this.InstanceParentGridEntry.ShouldRenderReadOnly;
			}
		}

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x060054BD RID: 21693 RVA: 0x00163220 File Offset: 0x00161420
		private GridEntry InstanceParentGridEntry
		{
			get
			{
				GridEntry gridEntry = this.ParentGridEntry;
				if (gridEntry is CategoryGridEntry)
				{
					gridEntry = gridEntry.ParentGridEntry;
				}
				return gridEntry;
			}
		}
	}
}
