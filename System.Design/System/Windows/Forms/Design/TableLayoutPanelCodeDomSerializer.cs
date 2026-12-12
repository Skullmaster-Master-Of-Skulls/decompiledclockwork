using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200033F RID: 831
	internal class TableLayoutPanelCodeDomSerializer : CodeDomSerializer
	{
		// Token: 0x060020AC RID: 8364 RVA: 0x000C68E4 File Offset: 0x000C4AE4
		public override object Deserialize(IDesignerSerializationManager manager, object codeObject)
		{
			return this.GetBaseSerializer(manager).Deserialize(manager, codeObject);
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x000C68F4 File Offset: 0x000C4AF4
		private CodeDomSerializer GetBaseSerializer(IDesignerSerializationManager manager)
		{
			return (CodeDomSerializer)manager.GetSerializer(typeof(TableLayoutPanel).BaseType, typeof(CodeDomSerializer));
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x000C691C File Offset: 0x000C4B1C
		public override object Serialize(IDesignerSerializationManager manager, object value)
		{
			object obj = this.GetBaseSerializer(manager).Serialize(manager, value);
			TableLayoutPanel tableLayoutPanel = value as TableLayoutPanel;
			if (tableLayoutPanel != null)
			{
				InheritanceAttribute inheritanceAttribute = (InheritanceAttribute)TypeDescriptor.GetAttributes(tableLayoutPanel)[typeof(InheritanceAttribute)];
				if (inheritanceAttribute == null || inheritanceAttribute.InheritanceLevel != InheritanceLevel.InheritedReadOnly)
				{
					IDesignerHost designerHost = (IDesignerHost)manager.GetService(typeof(IDesignerHost));
					if (this.IsLocalizable(designerHost))
					{
						PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(tableLayoutPanel)[TableLayoutPanelCodeDomSerializer.LayoutSettingsPropName];
						object obj2 = ((propertyDescriptor != null) ? propertyDescriptor.GetValue(tableLayoutPanel) : null);
						if (obj2 != null)
						{
							string text = manager.GetName(tableLayoutPanel) + "." + TableLayoutPanelCodeDomSerializer.LayoutSettingsPropName;
							base.SerializeResourceInvariant(manager, text, obj2);
						}
					}
				}
			}
			return obj;
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x000C69D8 File Offset: 0x000C4BD8
		private bool IsLocalizable(IDesignerHost host)
		{
			if (host != null)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(host.RootComponent)["Localizable"];
				if (propertyDescriptor != null && propertyDescriptor.PropertyType == typeof(bool))
				{
					return (bool)propertyDescriptor.GetValue(host.RootComponent);
				}
			}
			return false;
		}

		// Token: 0x040018FB RID: 6395
		private static readonly string LayoutSettingsPropName = "LayoutSettings";
	}
}
