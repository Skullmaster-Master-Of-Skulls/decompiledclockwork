using System;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000359 RID: 857
	internal class ToolStripInSituService : ISupportInSituService, IDisposable
	{
		// Token: 0x0600226D RID: 8813 RVA: 0x000D3548 File Offset: 0x000D1748
		public ToolStripInSituService(IServiceProvider provider)
		{
			this.sp = provider;
			this.designerHost = (IDesignerHost)provider.GetService(typeof(IDesignerHost));
			if (this.designerHost != null)
			{
				this.designerHost.AddService(typeof(ISupportInSituService), this);
			}
			this.componentChangeSvc = (IComponentChangeService)this.designerHost.GetService(typeof(IComponentChangeService));
			if (this.componentChangeSvc != null)
			{
				this.componentChangeSvc.ComponentRemoved += this.OnComponentRemoved;
			}
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x000D35DC File Offset: 0x000D17DC
		public void Dispose()
		{
			if (this.toolDesigner != null)
			{
				this.toolDesigner.Dispose();
				this.toolDesigner = null;
			}
			if (this.toolItemDesigner != null)
			{
				this.toolItemDesigner.Dispose();
				this.toolItemDesigner = null;
			}
			if (this.componentChangeSvc != null)
			{
				this.componentChangeSvc.ComponentRemoved -= this.OnComponentRemoved;
				this.componentChangeSvc = null;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x0600226F RID: 8815 RVA: 0x000D3643 File Offset: 0x000D1843
		private ToolStripKeyboardHandlingService ToolStripKeyBoardService
		{
			get
			{
				if (this.toolStripKeyBoardService == null)
				{
					this.toolStripKeyBoardService = (ToolStripKeyboardHandlingService)this.sp.GetService(typeof(ToolStripKeyboardHandlingService));
				}
				return this.toolStripKeyBoardService;
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06002270 RID: 8816 RVA: 0x000D3674 File Offset: 0x000D1874
		public bool IgnoreMessages
		{
			get
			{
				ISelectionService selectionService = (ISelectionService)this.sp.GetService(typeof(ISelectionService));
				IDesignerHost designerHost = (IDesignerHost)this.sp.GetService(typeof(IDesignerHost));
				if (selectionService != null && designerHost != null)
				{
					IComponent component = selectionService.PrimarySelection as IComponent;
					if (component == null)
					{
						component = (IComponent)this.ToolStripKeyBoardService.SelectedDesignerControl;
					}
					if (component != null)
					{
						DesignerToolStripControlHost designerToolStripControlHost = component as DesignerToolStripControlHost;
						if (designerToolStripControlHost != null)
						{
							ToolStripDropDown toolStripDropDown = designerToolStripControlHost.GetCurrentParent() as ToolStripDropDown;
							if (toolStripDropDown != null)
							{
								ToolStripDropDownItem toolStripDropDownItem = toolStripDropDown.OwnerItem as ToolStripDropDownItem;
								if (toolStripDropDownItem != null)
								{
									ToolStripOverflowButton toolStripOverflowButton = toolStripDropDownItem as ToolStripOverflowButton;
									if (toolStripOverflowButton != null)
									{
										return false;
									}
									this.toolItemDesigner = designerHost.GetDesigner(toolStripDropDownItem) as ToolStripMenuItemDesigner;
									if (this.toolItemDesigner != null)
									{
										this.toolDesigner = null;
										return true;
									}
								}
							}
							else
							{
								MenuStrip menuStrip = designerToolStripControlHost.GetCurrentParent() as MenuStrip;
								if (menuStrip != null)
								{
									this.toolDesigner = designerHost.GetDesigner(menuStrip) as ToolStripDesigner;
									if (this.toolDesigner != null)
									{
										this.toolItemDesigner = null;
										return true;
									}
								}
							}
						}
						else if (component is ToolStripDropDown)
						{
							ToolStripDropDownDesigner toolStripDropDownDesigner = designerHost.GetDesigner(component) as ToolStripDropDownDesigner;
							if (toolStripDropDownDesigner != null)
							{
								ToolStripMenuItem designerMenuItem = toolStripDropDownDesigner.DesignerMenuItem;
								if (designerMenuItem != null)
								{
									this.toolItemDesigner = designerHost.GetDesigner(designerMenuItem) as ToolStripItemDesigner;
									if (this.toolItemDesigner != null)
									{
										this.toolDesigner = null;
										return true;
									}
								}
							}
						}
						else if (component is MenuStrip)
						{
							this.toolDesigner = designerHost.GetDesigner(component) as ToolStripDesigner;
							if (this.toolDesigner != null)
							{
								this.toolItemDesigner = null;
								return true;
							}
						}
						else if (component is ToolStripMenuItem)
						{
							this.toolItemDesigner = designerHost.GetDesigner(component) as ToolStripItemDesigner;
							if (this.toolItemDesigner != null)
							{
								this.toolDesigner = null;
								return true;
							}
						}
					}
				}
				return false;
			}
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x000D3834 File Offset: 0x000D1A34
		public void HandleKeyChar()
		{
			if (this.toolDesigner != null || this.toolItemDesigner != null)
			{
				if (this.toolDesigner != null)
				{
					this.toolDesigner.ShowEditNode(false);
					return;
				}
				if (this.toolItemDesigner != null)
				{
					ToolStripMenuItemDesigner toolStripMenuItemDesigner = this.toolItemDesigner as ToolStripMenuItemDesigner;
					if (toolStripMenuItemDesigner != null)
					{
						ISelectionService selectionService = (ISelectionService)this.sp.GetService(typeof(ISelectionService));
						if (selectionService != null)
						{
							object obj = selectionService.PrimarySelection;
							if (obj == null)
							{
								obj = this.ToolStripKeyBoardService.SelectedDesignerControl;
							}
							if (obj is DesignerToolStripControlHost || obj is ToolStripDropDown)
							{
								toolStripMenuItemDesigner.EditTemplateNode(false);
								return;
							}
							toolStripMenuItemDesigner.ShowEditNode(false);
							return;
						}
					}
					else
					{
						this.toolItemDesigner.ShowEditNode(false);
					}
				}
			}
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x000D38E4 File Offset: 0x000D1AE4
		public IntPtr GetEditWindow()
		{
			IntPtr intPtr = IntPtr.Zero;
			if (this.toolDesigner != null && this.toolDesigner.Editor != null && this.toolDesigner.Editor.EditBox != null)
			{
				intPtr = (this.toolDesigner.Editor.EditBox.Visible ? this.toolDesigner.Editor.EditBox.Handle : intPtr);
			}
			else if (this.toolItemDesigner != null && this.toolItemDesigner.Editor != null && this.toolItemDesigner.Editor.EditBox != null)
			{
				intPtr = (this.toolItemDesigner.Editor.EditBox.Visible ? this.toolItemDesigner.Editor.EditBox.Handle : intPtr);
			}
			return intPtr;
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x000D39A8 File Offset: 0x000D1BA8
		private void OnComponentRemoved(object sender, ComponentEventArgs e)
		{
			bool flag = false;
			ComponentCollection components = this.designerHost.Container.Components;
			foreach (object obj in components)
			{
				IComponent component = (IComponent)obj;
				if (component is ToolStrip)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ToolStripInSituService toolStripInSituService = (ToolStripInSituService)this.sp.GetService(typeof(ISupportInSituService));
				if (toolStripInSituService != null)
				{
					this.designerHost.RemoveService(typeof(ISupportInSituService));
				}
			}
		}

		// Token: 0x040019AB RID: 6571
		private IServiceProvider sp;

		// Token: 0x040019AC RID: 6572
		private IDesignerHost designerHost;

		// Token: 0x040019AD RID: 6573
		private IComponentChangeService componentChangeSvc;

		// Token: 0x040019AE RID: 6574
		private ToolStripDesigner toolDesigner;

		// Token: 0x040019AF RID: 6575
		private ToolStripItemDesigner toolItemDesigner;

		// Token: 0x040019B0 RID: 6576
		private ToolStripKeyboardHandlingService toolStripKeyBoardService;
	}
}
