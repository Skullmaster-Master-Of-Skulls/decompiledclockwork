using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Drawing.Design;
using System.Globalization;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000308 RID: 776
	[ComplexBindingProperties("DataSource", "DataMember")]
	internal class ListControlBoundActionList : DesignerActionList
	{
		// Token: 0x06001EB3 RID: 7859 RVA: 0x000B7BEC File Offset: 0x000B5DEC
		public ListControlBoundActionList(ControlDesigner owner)
			: base(owner.Component)
		{
			this._owner = owner;
			ListControl listControl = (ListControl)base.Component;
			if (listControl.DataSource != null)
			{
				this._boundMode = true;
			}
			this.uiService = base.GetService(typeof(DesignerActionUIService)) as DesignerActionUIService;
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x000B7C42 File Offset: 0x000B5E42
		private void RefreshPanelContent()
		{
			if (this.uiService != null)
			{
				this.uiService.Refresh(this._owner.Component);
			}
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x000B7C64 File Offset: 0x000B5E64
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
			designerActionItemCollection.Add(new DesignerActionPropertyItem("BoundMode", SR.GetString("BoundModeDisplayName"), SR.GetString("DataCategoryName"), SR.GetString("BoundModeDescription")));
			ListControl listControl = base.Component as ListControl;
			if (this._boundMode || (listControl != null && listControl.DataSource != null))
			{
				this._boundMode = true;
				designerActionItemCollection.Add(new DesignerActionHeaderItem(SR.GetString("BoundModeHeader"), SR.GetString("DataCategoryName")));
				designerActionItemCollection.Add(new DesignerActionPropertyItem("DataSource", SR.GetString("DataSourceDisplayName"), SR.GetString("DataCategoryName"), SR.GetString("DataSourceDescription")));
				designerActionItemCollection.Add(new DesignerActionPropertyItem("DisplayMember", SR.GetString("DisplayMemberDisplayName"), SR.GetString("DataCategoryName"), SR.GetString("DisplayMemberDescription")));
				designerActionItemCollection.Add(new DesignerActionPropertyItem("ValueMember", SR.GetString("ValueMemberDisplayName"), SR.GetString("DataCategoryName"), SR.GetString("ValueMemberDescription")));
				designerActionItemCollection.Add(new DesignerActionPropertyItem("BoundSelectedValue", SR.GetString("BoundSelectedValueDisplayName"), SR.GetString("DataCategoryName"), SR.GetString("BoundSelectedValueDescription")));
				return designerActionItemCollection;
			}
			designerActionItemCollection.Add(new DesignerActionHeaderItem(SR.GetString("UnBoundModeHeader"), SR.GetString("DataCategoryName")));
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "InvokeItemsDialog", SR.GetString("EditItemDisplayName"), SR.GetString("DataCategoryName"), SR.GetString("EditItemDescription"), true));
			return designerActionItemCollection;
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x000B7E02 File Offset: 0x000B6002
		// (set) Token: 0x06001EB7 RID: 7863 RVA: 0x000B7E0A File Offset: 0x000B600A
		public bool BoundMode
		{
			get
			{
				return this._boundMode;
			}
			set
			{
				if (!value)
				{
					this.DataSource = null;
				}
				if (this.DataSource == null)
				{
					this._boundMode = value;
				}
				this.RefreshPanelContent();
			}
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x000B7E2B File Offset: 0x000B602B
		public void InvokeItemsDialog()
		{
			EditorServiceContext.EditValue(this._owner, base.Component, "Items");
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001EB9 RID: 7865 RVA: 0x000B7E44 File Offset: 0x000B6044
		// (set) Token: 0x06001EBA RID: 7866 RVA: 0x000B7E58 File Offset: 0x000B6058
		[AttributeProvider(typeof(IListSource))]
		public object DataSource
		{
			get
			{
				return ((ListControl)base.Component).DataSource;
			}
			set
			{
				ListControl listControl = (ListControl)base.Component;
				IDesignerHost designerHost = base.GetService(typeof(IDesignerHost)) as IDesignerHost;
				IComponentChangeService componentChangeService = base.GetService(typeof(IComponentChangeService)) as IComponentChangeService;
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(listControl)["DataSource"];
				if (designerHost != null && componentChangeService != null)
				{
					using (DesignerTransaction designerTransaction = designerHost.CreateTransaction("DGV DataSource TX Name"))
					{
						componentChangeService.OnComponentChanging(base.Component, propertyDescriptor);
						listControl.DataSource = value;
						if (value == null)
						{
							listControl.DisplayMember = "";
							listControl.ValueMember = "";
						}
						componentChangeService.OnComponentChanged(base.Component, propertyDescriptor, null, null);
						designerTransaction.Commit();
						this.RefreshPanelContent();
					}
				}
			}
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x000B7F28 File Offset: 0x000B6128
		private Binding GetSelectedValueBinding()
		{
			ListControl listControl = (ListControl)base.Component;
			Binding binding = null;
			if (listControl.DataBindings != null)
			{
				foreach (object obj in listControl.DataBindings)
				{
					Binding binding2 = (Binding)obj;
					if (binding2.PropertyName == "SelectedValue")
					{
						binding = binding2;
					}
				}
			}
			return binding;
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000B7FA8 File Offset: 0x000B61A8
		private void SetSelectedValueBinding(object dataSource, string dataMember)
		{
			ListControl listControl = (ListControl)base.Component;
			IDesignerHost designerHost = base.GetService(typeof(IDesignerHost)) as IDesignerHost;
			IComponentChangeService componentChangeService = base.GetService(typeof(IComponentChangeService)) as IComponentChangeService;
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(listControl)["DataBindings"];
			if (designerHost != null && componentChangeService != null)
			{
				using (DesignerTransaction designerTransaction = designerHost.CreateTransaction("TextBox DataSource RESX"))
				{
					componentChangeService.OnComponentChanging(this._owner.Component, propertyDescriptor);
					Binding selectedValueBinding = this.GetSelectedValueBinding();
					if (selectedValueBinding != null)
					{
						listControl.DataBindings.Remove(selectedValueBinding);
					}
					if (listControl.DataBindings != null && dataSource != null && !string.IsNullOrEmpty(dataMember))
					{
						listControl.DataBindings.Add("SelectedValue", dataSource, dataMember);
					}
					componentChangeService.OnComponentChanged(this._owner.Component, propertyDescriptor, null, null);
					designerTransaction.Commit();
				}
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001EBD RID: 7869 RVA: 0x000B80A4 File Offset: 0x000B62A4
		// (set) Token: 0x06001EBE RID: 7870 RVA: 0x000B80B8 File Offset: 0x000B62B8
		[Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string DisplayMember
		{
			get
			{
				return ((ListControl)base.Component).DisplayMember;
			}
			set
			{
				ListControl listControl = (ListControl)base.Component;
				IDesignerHost designerHost = base.GetService(typeof(IDesignerHost)) as IDesignerHost;
				IComponentChangeService componentChangeService = base.GetService(typeof(IComponentChangeService)) as IComponentChangeService;
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(listControl)["DisplayMember"];
				if (designerHost != null && componentChangeService != null)
				{
					using (DesignerTransaction designerTransaction = designerHost.CreateTransaction("DGV DataSource TX Name"))
					{
						componentChangeService.OnComponentChanging(base.Component, propertyDescriptor);
						listControl.DisplayMember = value;
						componentChangeService.OnComponentChanged(base.Component, propertyDescriptor, null, null);
						designerTransaction.Commit();
					}
				}
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001EBF RID: 7871 RVA: 0x000B816C File Offset: 0x000B636C
		// (set) Token: 0x06001EC0 RID: 7872 RVA: 0x000B8180 File Offset: 0x000B6380
		[Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string ValueMember
		{
			get
			{
				return ((ListControl)base.Component).ValueMember;
			}
			set
			{
				ListControl listControl = (ListControl)this._owner.Component;
				IDesignerHost designerHost = base.GetService(typeof(IDesignerHost)) as IDesignerHost;
				IComponentChangeService componentChangeService = base.GetService(typeof(IComponentChangeService)) as IComponentChangeService;
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(listControl)["ValueMember"];
				if (designerHost != null && componentChangeService != null)
				{
					using (DesignerTransaction designerTransaction = designerHost.CreateTransaction("DGV DataSource TX Name"))
					{
						componentChangeService.OnComponentChanging(base.Component, propertyDescriptor);
						listControl.ValueMember = value;
						componentChangeService.OnComponentChanged(base.Component, propertyDescriptor, null, null);
						designerTransaction.Commit();
					}
				}
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x000B8238 File Offset: 0x000B6438
		// (set) Token: 0x06001EC2 RID: 7874 RVA: 0x000B82E0 File Offset: 0x000B64E0
		[TypeConverter("System.Windows.Forms.Design.DesignBindingConverter")]
		[Editor("System.Windows.Forms.Design.DesignBindingEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public object BoundSelectedValue
		{
			get
			{
				Binding selectedValueBinding = this.GetSelectedValueBinding();
				string text;
				object obj;
				if (selectedValueBinding == null)
				{
					text = null;
					obj = null;
				}
				else
				{
					text = selectedValueBinding.BindingMemberInfo.BindingMember;
					obj = selectedValueBinding.DataSource;
				}
				string text2 = string.Format(CultureInfo.InvariantCulture, "System.Windows.Forms.Design.DesignBinding, {0}", new object[] { typeof(ControlDesigner).Assembly.FullName });
				this._boundSelectedValue = TypeDescriptor.CreateInstance(null, Type.GetType(text2), new Type[]
				{
					typeof(object),
					typeof(string)
				}, new object[] { obj, text });
				return this._boundSelectedValue;
			}
			set
			{
				if (value is string)
				{
					PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this)["BoundSelectedValue"];
					TypeConverter converter = propertyDescriptor.Converter;
					this._boundSelectedValue = converter.ConvertFrom(new EditorServiceContext(this._owner), CultureInfo.InvariantCulture, value);
					return;
				}
				this._boundSelectedValue = value;
				if (value != null)
				{
					object value2 = TypeDescriptor.GetProperties(this._boundSelectedValue)["DataSource"].GetValue(this._boundSelectedValue);
					string text = (string)TypeDescriptor.GetProperties(this._boundSelectedValue)["DataMember"].GetValue(this._boundSelectedValue);
					this.SetSelectedValueBinding(value2, text);
				}
			}
		}

		// Token: 0x040017D5 RID: 6101
		private ControlDesigner _owner;

		// Token: 0x040017D6 RID: 6102
		private bool _boundMode;

		// Token: 0x040017D7 RID: 6103
		private object _boundSelectedValue;

		// Token: 0x040017D8 RID: 6104
		private DesignerActionUIService uiService;
	}
}
