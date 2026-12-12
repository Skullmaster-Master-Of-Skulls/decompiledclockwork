using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002A6 RID: 678
	internal class CompositionCommandSet : CommandSet
	{
		// Token: 0x06001A8F RID: 6799 RVA: 0x0009B90C File Offset: 0x00099B0C
		public CompositionCommandSet(Control compositionUI, ISite site)
			: base(site)
		{
			this.compositionUI = compositionUI;
			this.commandSet = new CommandSet.CommandSetItem[]
			{
				new CommandSet.CommandSetItem(this, new EventHandler(base.OnStatusAlways), new EventHandler(this.OnKeySelect), MenuCommands.KeySelectNext),
				new CommandSet.CommandSetItem(this, new EventHandler(base.OnStatusAlways), new EventHandler(this.OnKeySelect), MenuCommands.KeySelectPrevious)
			};
			if (base.MenuService != null)
			{
				for (int i = 0; i < this.commandSet.Length; i++)
				{
					base.MenuService.AddCommand(this.commandSet[i]);
				}
			}
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x0009B9B0 File Offset: 0x00099BB0
		public override void Dispose()
		{
			if (base.MenuService != null)
			{
				for (int i = 0; i < this.commandSet.Length; i++)
				{
					base.MenuService.RemoveCommand(this.commandSet[i]);
					this.commandSet[i].Dispose();
				}
			}
			base.Dispose();
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x0009BA00 File Offset: 0x00099C00
		protected override bool OnKeyCancel(object sender)
		{
			if (base.OnKeyCancel(sender))
			{
				return false;
			}
			ISelectionService selectionService = base.SelectionService;
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (selectionService == null || designerHost == null)
			{
				return true;
			}
			IComponent rootComponent = designerHost.RootComponent;
			selectionService.SetSelectedComponents(new object[] { rootComponent }, SelectionTypes.Replace);
			return true;
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x0009BA58 File Offset: 0x00099C58
		protected void OnKeySelect(object sender, EventArgs e)
		{
			MenuCommand menuCommand = (MenuCommand)sender;
			bool flag = menuCommand.CommandID.Equals(MenuCommands.KeySelectPrevious);
			this.RotateTabSelection(flag);
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x0009BA84 File Offset: 0x00099C84
		protected override void OnUpdateCommandStatus()
		{
			for (int i = 0; i < this.commandSet.Length; i++)
			{
				this.commandSet[i].UpdateStatus();
			}
			base.OnUpdateCommandStatus();
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x0009BAB8 File Offset: 0x00099CB8
		private void RotateTabSelection(bool backwards)
		{
			ComponentTray.TrayControl trayControl = null;
			ISelectionService selectionService = base.SelectionService;
			if (selectionService == null)
			{
				return;
			}
			IComponent component = selectionService.PrimarySelection as IComponent;
			IComponent component2;
			if (component != null)
			{
				component2 = component;
			}
			else
			{
				component2 = null;
				ICollection selectedComponents = selectionService.GetSelectedComponents();
				foreach (object obj in selectedComponents)
				{
					IComponent component3 = obj as IComponent;
					if (component3 != null)
					{
						component2 = component3;
						break;
					}
				}
			}
			Control control;
			if (component2 != null)
			{
				control = ComponentTray.TrayControl.FromComponent(component2);
			}
			else
			{
				control = null;
			}
			if (control != null)
			{
				for (int i = 1; i < this.compositionUI.Controls.Count; i++)
				{
					if (this.compositionUI.Controls[i] == control)
					{
						int num = i + 1;
						if (num >= this.compositionUI.Controls.Count)
						{
							num = 1;
						}
						ComponentTray.TrayControl trayControl2 = this.compositionUI.Controls[num] as ComponentTray.TrayControl;
						if (trayControl2 != null)
						{
							trayControl = trayControl2;
							break;
						}
					}
				}
			}
			else if (this.compositionUI.Controls.Count > 1)
			{
				ComponentTray.TrayControl trayControl3 = this.compositionUI.Controls[1] as ComponentTray.TrayControl;
				if (trayControl3 != null)
				{
					trayControl = trayControl3;
				}
			}
			if (trayControl != null)
			{
				selectionService.SetSelectedComponents(new object[] { trayControl.Component }, SelectionTypes.Replace);
			}
		}

		// Token: 0x040015F9 RID: 5625
		private Control compositionUI;

		// Token: 0x040015FA RID: 5626
		private CommandSet.CommandSetItem[] commandSet;
	}
}
