using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000306 RID: 774
	internal class ListBoxDesigner : ControlDesigner
	{
		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x000B778C File Offset: 0x000B598C
		// (set) Token: 0x06001EA3 RID: 7843 RVA: 0x000B77A4 File Offset: 0x000B59A4
		public bool IntegralHeight
		{
			get
			{
				return (bool)base.ShadowProperties["IntegralHeight"];
			}
			set
			{
				base.ShadowProperties["IntegralHeight"] = value;
				ListBox listBox = (ListBox)base.Component;
				if (listBox.Dock != DockStyle.Fill && listBox.Dock != DockStyle.Left && listBox.Dock != DockStyle.Right)
				{
					listBox.IntegralHeight = value;
				}
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x000B77F5 File Offset: 0x000B59F5
		// (set) Token: 0x06001EA5 RID: 7845 RVA: 0x000B7808 File Offset: 0x000B5A08
		public DockStyle Dock
		{
			get
			{
				return ((ListBox)base.Component).Dock;
			}
			set
			{
				ListBox listBox = (ListBox)base.Component;
				if (value == DockStyle.Fill || value == DockStyle.Left || value == DockStyle.Right)
				{
					listBox.IntegralHeight = false;
					listBox.Dock = value;
					return;
				}
				listBox.Dock = value;
				listBox.IntegralHeight = (bool)base.ShadowProperties["IntegralHeight"];
			}
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x000B7860 File Offset: 0x000B5A60
		protected override void PreFilterProperties(IDictionary properties)
		{
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties["IntegralHeight"];
			if (propertyDescriptor != null)
			{
				properties["IntegralHeight"] = TypeDescriptor.CreateProperty(typeof(ListBoxDesigner), propertyDescriptor, new Attribute[0]);
			}
			PropertyDescriptor propertyDescriptor2 = (PropertyDescriptor)properties["Dock"];
			if (propertyDescriptor2 != null)
			{
				properties["Dock"] = TypeDescriptor.CreateProperty(typeof(ListBoxDesigner), propertyDescriptor2, new Attribute[0]);
			}
			base.PreFilterProperties(properties);
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x000B78E0 File Offset: 0x000B5AE0
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					componentChangeService.ComponentRename -= this.OnComponentRename;
					componentChangeService.ComponentChanged -= this.OnComponentChanged;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x000B7934 File Offset: 0x000B5B34
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			ListBox listBox = component as ListBox;
			if (listBox != null)
			{
				this.IntegralHeight = listBox.IntegralHeight;
			}
			base.AutoResizeHandles = true;
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentRename += this.OnComponentRename;
				componentChangeService.ComponentChanged += this.OnComponentChanged;
			}
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x000B79A4 File Offset: 0x000B5BA4
		public override void InitializeNewComponent(IDictionary defaultValues)
		{
			base.InitializeNewComponent(defaultValues);
			((ListBox)base.Component).FormattingEnabled = true;
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Component)["Name"];
			if (propertyDescriptor != null)
			{
				this.UpdateControlName(propertyDescriptor.GetValue(base.Component).ToString());
			}
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x000B79F9 File Offset: 0x000B5BF9
		private void OnComponentRename(object sender, ComponentRenameEventArgs e)
		{
			if (e.Component == base.Component)
			{
				this.UpdateControlName(e.NewName);
			}
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x000B7A18 File Offset: 0x000B5C18
		private void OnComponentChanged(object sender, ComponentChangedEventArgs e)
		{
			if (e.Component == base.Component && e.Member != null && e.Member.Name == "Items")
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Component)["Name"];
				if (propertyDescriptor != null)
				{
					this.UpdateControlName(propertyDescriptor.GetValue(base.Component).ToString());
				}
			}
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x000B7A84 File Offset: 0x000B5C84
		protected override void OnCreateHandle()
		{
			base.OnCreateHandle();
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Component)["Name"];
			if (propertyDescriptor != null)
			{
				this.UpdateControlName(propertyDescriptor.GetValue(base.Component).ToString());
			}
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x000B7AC8 File Offset: 0x000B5CC8
		private void UpdateControlName(string name)
		{
			ListBox listBox = (ListBox)this.Control;
			if (listBox.IsHandleCreated && listBox.Items.Count == 0)
			{
				NativeMethods.SendMessage(listBox.Handle, 388, 0, 0);
				NativeMethods.SendMessage(listBox.Handle, 384, 0, name);
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001EAE RID: 7854 RVA: 0x000B7B1C File Offset: 0x000B5D1C
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				if (this._actionLists == null)
				{
					this._actionLists = new DesignerActionListCollection();
					if (base.Component is CheckedListBox)
					{
						this._actionLists.Add(new ListControlUnboundActionList(this));
					}
					else
					{
						this._actionLists.Add(new ListControlBoundActionList(this));
					}
				}
				return this._actionLists;
			}
		}

		// Token: 0x040017D3 RID: 6099
		private DesignerActionListCollection _actionLists;
	}
}
