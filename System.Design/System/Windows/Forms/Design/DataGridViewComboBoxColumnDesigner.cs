using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002C1 RID: 705
	internal class DataGridViewComboBoxColumnDesigner : DataGridViewColumnDesigner
	{
		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001BF9 RID: 7161 RVA: 0x000A8DEC File Offset: 0x000A6FEC
		// (set) Token: 0x06001BFA RID: 7162 RVA: 0x000A8E0C File Offset: 0x000A700C
		private string ValueMember
		{
			get
			{
				DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
				return dataGridViewComboBoxColumn.ValueMember;
			}
			set
			{
				DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
				if (dataGridViewComboBoxColumn.DataSource == null)
				{
					return;
				}
				if (DataGridViewComboBoxColumnDesigner.ValidDataMember(dataGridViewComboBoxColumn.DataSource, value))
				{
					dataGridViewComboBoxColumn.ValueMember = value;
				}
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001BFB RID: 7163 RVA: 0x000A8E44 File Offset: 0x000A7044
		// (set) Token: 0x06001BFC RID: 7164 RVA: 0x000A8E64 File Offset: 0x000A7064
		private string DisplayMember
		{
			get
			{
				DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
				return dataGridViewComboBoxColumn.DisplayMember;
			}
			set
			{
				DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
				if (dataGridViewComboBoxColumn.DataSource == null)
				{
					return;
				}
				if (DataGridViewComboBoxColumnDesigner.ValidDataMember(dataGridViewComboBoxColumn.DataSource, value))
				{
					dataGridViewComboBoxColumn.DisplayMember = value;
				}
			}
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x000A8E9C File Offset: 0x000A709C
		private bool ShouldSerializeDisplayMember()
		{
			DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
			return !string.IsNullOrEmpty(dataGridViewComboBoxColumn.DisplayMember);
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x000A8EC4 File Offset: 0x000A70C4
		private bool ShouldSerializeValueMember()
		{
			DataGridViewComboBoxColumn dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)base.Component;
			return !string.IsNullOrEmpty(dataGridViewComboBoxColumn.ValueMember);
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x000A8EEC File Offset: 0x000A70EC
		private static bool ValidDataMember(object dataSource, string dataMember)
		{
			if (string.IsNullOrEmpty(dataMember))
			{
				return true;
			}
			if (DataGridViewComboBoxColumnDesigner.bc == null)
			{
				DataGridViewComboBoxColumnDesigner.bc = new BindingContext();
			}
			BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(dataMember);
			BindingManagerBase bindingManagerBase;
			try
			{
				bindingManagerBase = DataGridViewComboBoxColumnDesigner.bc[dataSource, bindingMemberInfo.BindingPath];
			}
			catch (ArgumentException)
			{
				return false;
			}
			if (bindingManagerBase == null)
			{
				return false;
			}
			PropertyDescriptorCollection itemProperties = bindingManagerBase.GetItemProperties();
			return itemProperties != null && itemProperties[bindingMemberInfo.BindingField] != null;
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x000A8F70 File Offset: 0x000A7170
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties["ValueMember"];
			if (propertyDescriptor != null)
			{
				properties["ValueMember"] = TypeDescriptor.CreateProperty(typeof(DataGridViewComboBoxColumnDesigner), propertyDescriptor, new Attribute[0]);
			}
			propertyDescriptor = (PropertyDescriptor)properties["DisplayMember"];
			if (propertyDescriptor != null)
			{
				properties["DisplayMember"] = TypeDescriptor.CreateProperty(typeof(DataGridViewComboBoxColumnDesigner), propertyDescriptor, new Attribute[0]);
			}
		}

		// Token: 0x040016BE RID: 5822
		private static BindingContext bc;
	}
}
