using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Configuration;
using System.Design;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000356 RID: 854
	internal class ToolStripDropDownDesigner : ComponentDesigner
	{
		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06002240 RID: 8768 RVA: 0x000D22ED File Offset: 0x000D04ED
		// (set) Token: 0x06002241 RID: 8769 RVA: 0x000D2304 File Offset: 0x000D0504
		private bool AutoClose
		{
			get
			{
				return (bool)base.ShadowProperties["AutoClose"];
			}
			set
			{
				base.ShadowProperties["AutoClose"] = value;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06002242 RID: 8770 RVA: 0x0009EEFD File Offset: 0x0009D0FD
		// (set) Token: 0x06002243 RID: 8771 RVA: 0x0009EF14 File Offset: 0x0009D114
		private bool AllowDrop
		{
			get
			{
				return (bool)base.ShadowProperties["AllowDrop"];
			}
			set
			{
				base.ShadowProperties["AllowDrop"] = value;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06002244 RID: 8772 RVA: 0x000D231C File Offset: 0x000D051C
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
				designerActionListCollection.AddRange(base.ActionLists);
				ContextMenuStripActionList contextMenuStripActionList = new ContextMenuStripActionList(this);
				if (contextMenuStripActionList != null)
				{
					designerActionListCollection.Add(contextMenuStripActionList);
				}
				DesignerVerbCollection verbs = this.Verbs;
				if (verbs != null && verbs.Count != 0)
				{
					DesignerVerb[] array = new DesignerVerb[verbs.Count];
					verbs.CopyTo(array, 0);
					designerActionListCollection.Add(new DesignerActionVerbList(array));
				}
				return designerActionListCollection;
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06002245 RID: 8773 RVA: 0x000D2381 File Offset: 0x000D0581
		public override ICollection AssociatedComponents
		{
			get
			{
				return ((ToolStrip)base.Component).Items;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06002246 RID: 8774 RVA: 0x000D2393 File Offset: 0x000D0593
		public ToolStripMenuItem DesignerMenuItem
		{
			get
			{
				return this.menuItem;
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06002247 RID: 8775 RVA: 0x000D239B File Offset: 0x000D059B
		// (set) Token: 0x06002248 RID: 8776 RVA: 0x000D23A6 File Offset: 0x000D05A6
		internal bool EditingCollection
		{
			get
			{
				return this._editingCollection > 0U;
			}
			set
			{
				if (value)
				{
					this._editingCollection += 1U;
					return;
				}
				this._editingCollection -= 1U;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06002249 RID: 8777 RVA: 0x000D23C8 File Offset: 0x000D05C8
		protected override InheritanceAttribute InheritanceAttribute
		{
			get
			{
				if (base.InheritanceAttribute == InheritanceAttribute.Inherited)
				{
					return InheritanceAttribute.InheritedReadOnly;
				}
				return base.InheritanceAttribute;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x0600224A RID: 8778 RVA: 0x000D23E3 File Offset: 0x000D05E3
		// (set) Token: 0x0600224B RID: 8779 RVA: 0x000D23F0 File Offset: 0x000D05F0
		private RightToLeft RightToLeft
		{
			get
			{
				return this.dropDown.RightToLeft;
			}
			set
			{
				if (this.menuItem != null && this.designMenu != null && value != this.RightToLeft)
				{
					Rectangle rectangle = Rectangle.Empty;
					try
					{
						rectangle = this.dropDown.Bounds;
						this.menuItem.HideDropDown();
						this.designMenu.RightToLeft = value;
						this.dropDown.RightToLeft = value;
					}
					finally
					{
						BehaviorService behaviorService = (BehaviorService)this.GetService(typeof(BehaviorService));
						if (behaviorService != null && rectangle != Rectangle.Empty)
						{
							behaviorService.Invalidate(rectangle);
						}
						ToolStripMenuItemDesigner toolStripMenuItemDesigner = (ToolStripMenuItemDesigner)this.host.GetDesigner(this.menuItem);
						if (toolStripMenuItemDesigner != null)
						{
							toolStripMenuItemDesigner.InitializeDropDown();
						}
					}
				}
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x0600224C RID: 8780 RVA: 0x000D24B4 File Offset: 0x000D06B4
		// (set) Token: 0x0600224D RID: 8781 RVA: 0x000D25B8 File Offset: 0x000D07B8
		private string SettingsKey
		{
			get
			{
				if (string.IsNullOrEmpty((string)base.ShadowProperties["SettingsKey"]))
				{
					IPersistComponentSettings persistComponentSettings = base.Component as IPersistComponentSettings;
					if (persistComponentSettings != null && this.host != null)
					{
						if (persistComponentSettings.SettingsKey == null)
						{
							IComponent rootComponent = this.host.RootComponent;
							if (rootComponent != null && rootComponent != persistComponentSettings)
							{
								base.ShadowProperties["SettingsKey"] = string.Format(CultureInfo.CurrentCulture, "{0}.{1}", new object[]
								{
									rootComponent.Site.Name,
									base.Component.Site.Name
								});
							}
							else
							{
								base.ShadowProperties["SettingsKey"] = base.Component.Site.Name;
							}
						}
						persistComponentSettings.SettingsKey = base.ShadowProperties["SettingsKey"] as string;
						return persistComponentSettings.SettingsKey;
					}
				}
				return base.ShadowProperties["SettingsKey"] as string;
			}
			set
			{
				base.ShadowProperties["SettingsKey"] = value;
				IPersistComponentSettings persistComponentSettings = base.Component as IPersistComponentSettings;
				if (persistComponentSettings != null)
				{
					persistComponentSettings.SettingsKey = value;
				}
			}
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x000D25EC File Offset: 0x000D07EC
		private void AddSelectionGlyphs(SelectionManager selMgr, ISelectionService selectionService)
		{
			ICollection selectedComponents = selectionService.GetSelectedComponents();
			GlyphCollection glyphCollection = new GlyphCollection();
			foreach (object obj in selectedComponents)
			{
				ToolStripItem toolStripItem = obj as ToolStripItem;
				if (toolStripItem != null)
				{
					ToolStripItemDesigner toolStripItemDesigner = (ToolStripItemDesigner)this.host.GetDesigner(toolStripItem);
					if (toolStripItemDesigner != null)
					{
						toolStripItemDesigner.GetGlyphs(ref glyphCollection, new ResizeBehavior(toolStripItem.Site));
					}
				}
			}
			if (glyphCollection.Count > 0)
			{
				selMgr.SelectionGlyphAdorner.Glyphs.AddRange(glyphCollection);
			}
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x000D2698 File Offset: 0x000D0898
		internal void AddSelectionGlyphs()
		{
			SelectionManager selectionManager = (SelectionManager)this.GetService(typeof(SelectionManager));
			if (selectionManager != null)
			{
				this.AddSelectionGlyphs(selectionManager, this.selSvc);
			}
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x000D26CC File Offset: 0x000D08CC
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.selSvc != null)
				{
					this.selSvc.SelectionChanged -= this.OnSelectionChanged;
					this.selSvc.SelectionChanging -= this.OnSelectionChanging;
				}
				this.DisposeMenu();
				if (this.designMenu != null)
				{
					this.designMenu.Dispose();
					this.designMenu = null;
				}
				if (this.dummyToolStripGlyph != null)
				{
					this.dummyToolStripGlyph = null;
				}
				if (this.undoEngine != null)
				{
					this.undoEngine.Undone -= this.OnUndone;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x000D276C File Offset: 0x000D096C
		private void DisposeMenu()
		{
			this.HideMenu();
			Control control = this.host.RootComponent as Control;
			if (control != null)
			{
				if (this.designMenu != null)
				{
					control.Controls.Remove(this.designMenu);
				}
				if (this.menuItem != null)
				{
					if (this.nestedContainer != null)
					{
						this.nestedContainer.Dispose();
						this.nestedContainer = null;
					}
					this.menuItem.Dispose();
					this.menuItem = null;
				}
			}
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x000D27E0 File Offset: 0x000D09E0
		private void HideMenu()
		{
			if (this.menuItem == null)
			{
				return;
			}
			if (this.parentMenu != null && this.parentFormDesigner != null)
			{
				this.parentFormDesigner.Menu = this.parentMenu;
			}
			this.selected = false;
			Control control = this.host.RootComponent as Control;
			if (control != null)
			{
				this.menuItem.DropDown.AutoClose = true;
				this.menuItem.HideDropDown();
				this.menuItem.Visible = false;
				this.designMenu.Visible = false;
				ToolStripAdornerWindowService toolStripAdornerWindowService = (ToolStripAdornerWindowService)this.GetService(typeof(ToolStripAdornerWindowService));
				if (toolStripAdornerWindowService != null)
				{
					toolStripAdornerWindowService.Invalidate();
				}
				BehaviorService behaviorService = (BehaviorService)this.GetService(typeof(BehaviorService));
				if (behaviorService != null)
				{
					if (this.dummyToolStripGlyph != null)
					{
						SelectionManager selectionManager = (SelectionManager)this.GetService(typeof(SelectionManager));
						if (selectionManager != null)
						{
							if (selectionManager.BodyGlyphAdorner.Glyphs.Contains(this.dummyToolStripGlyph))
							{
								selectionManager.BodyGlyphAdorner.Glyphs.Remove(this.dummyToolStripGlyph);
							}
							selectionManager.Refresh();
						}
					}
					this.dummyToolStripGlyph = null;
				}
				if (this.menuItem != null)
				{
					ToolStripMenuItemDesigner toolStripMenuItemDesigner = this.host.GetDesigner(this.menuItem) as ToolStripMenuItemDesigner;
					if (toolStripMenuItemDesigner != null)
					{
						toolStripMenuItemDesigner.UnHookEvents();
						toolStripMenuItemDesigner.RemoveTypeHereNode(this.menuItem);
					}
				}
			}
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x000D2938 File Offset: 0x000D0B38
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.host = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if ((ToolStripKeyboardHandlingService)this.GetService(typeof(ToolStripKeyboardHandlingService)) == null)
			{
				ToolStripKeyboardHandlingService toolStripKeyboardHandlingService = new ToolStripKeyboardHandlingService(component.Site);
			}
			if ((ISupportInSituService)this.GetService(typeof(ISupportInSituService)) == null)
			{
				ISupportInSituService supportInSituService = new ToolStripInSituService(base.Component.Site);
			}
			this.dropDown = (ToolStripDropDown)base.Component;
			this.dropDown.Visible = false;
			this.AutoClose = this.dropDown.AutoClose;
			this.AllowDrop = this.dropDown.AllowDrop;
			this.selSvc = (ISelectionService)this.GetService(typeof(ISelectionService));
			if (this.selSvc != null)
			{
				if (this.host != null && !this.host.Loading)
				{
					this.selSvc.SetSelectedComponents(new IComponent[] { this.host.RootComponent }, SelectionTypes.Replace);
				}
				this.selSvc.SelectionChanging += this.OnSelectionChanging;
				this.selSvc.SelectionChanged += this.OnSelectionChanged;
			}
			this.designMenu = new MenuStrip();
			this.designMenu.Visible = false;
			this.designMenu.AutoSize = false;
			this.designMenu.Dock = DockStyle.Top;
			if (DpiHelper.IsScalingRequired)
			{
				this.designMenu.Height = DpiHelper.LogicalToDeviceUnitsY(this.designMenu.Height);
			}
			Control control = this.host.RootComponent as Control;
			if (control != null)
			{
				this.menuItem = new ToolStripMenuItem();
				this.menuItem.BackColor = SystemColors.Window;
				this.menuItem.Name = base.Component.Site.Name;
				this.menuItem.Text = ((this.dropDown != null) ? this.dropDown.GetType().Name : this.menuItem.Name);
				this.designMenu.Items.Add(this.menuItem);
				control.Controls.Add(this.designMenu);
				this.designMenu.SendToBack();
				this.nestedContainer = this.GetService(typeof(INestedContainer)) as INestedContainer;
				if (this.nestedContainer != null)
				{
					this.nestedContainer.Add(this.menuItem, "ContextMenuStrip");
				}
			}
			new EditorServiceContext(this, TypeDescriptor.GetProperties(base.Component)["Items"], SR.GetString("ToolStripItemCollectionEditorVerb"));
			if (this.undoEngine == null)
			{
				this.undoEngine = this.GetService(typeof(UndoEngine)) as UndoEngine;
				if (this.undoEngine != null)
				{
					this.undoEngine.Undone += this.OnUndone;
				}
			}
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x000D2C20 File Offset: 0x000D0E20
		private bool IsContextMenuStripItemSelected(ISelectionService selectionService)
		{
			bool flag = false;
			if (this.menuItem == null)
			{
				return flag;
			}
			ToolStripDropDown toolStripDropDown = null;
			IComponent component = (IComponent)selectionService.PrimarySelection;
			if (component == null && this.dropDown.Visible)
			{
				ToolStripKeyboardHandlingService toolStripKeyboardHandlingService = (ToolStripKeyboardHandlingService)this.GetService(typeof(ToolStripKeyboardHandlingService));
				if (toolStripKeyboardHandlingService != null)
				{
					component = (IComponent)toolStripKeyboardHandlingService.SelectedDesignerControl;
				}
			}
			if (component is ToolStripDropDownItem)
			{
				ToolStripDropDownItem toolStripDropDownItem = component as ToolStripDropDownItem;
				if (toolStripDropDownItem != null && toolStripDropDownItem == this.menuItem)
				{
					toolStripDropDown = this.menuItem.DropDown;
				}
				else
				{
					ToolStripMenuItemDesigner toolStripMenuItemDesigner = (ToolStripMenuItemDesigner)this.host.GetDesigner(component);
					if (toolStripMenuItemDesigner != null)
					{
						toolStripDropDown = toolStripMenuItemDesigner.GetFirstDropDown((ToolStripDropDownItem)component);
					}
				}
			}
			else if (component is ToolStripItem)
			{
				ToolStripDropDown toolStripDropDown2 = ((ToolStripItem)component).GetCurrentParent() as ToolStripDropDown;
				if (toolStripDropDown2 == null)
				{
					toolStripDropDown2 = ((ToolStripItem)component).Owner as ToolStripDropDown;
				}
				if (toolStripDropDown2 != null && toolStripDropDown2.Visible)
				{
					ToolStripItem ownerItem = toolStripDropDown2.OwnerItem;
					if (ownerItem != null && ownerItem == this.menuItem)
					{
						toolStripDropDown = this.menuItem.DropDown;
					}
					else
					{
						ToolStripMenuItemDesigner toolStripMenuItemDesigner2 = (ToolStripMenuItemDesigner)this.host.GetDesigner(ownerItem);
						if (toolStripMenuItemDesigner2 != null)
						{
							toolStripDropDown = toolStripMenuItemDesigner2.GetFirstDropDown((ToolStripDropDownItem)ownerItem);
						}
					}
				}
			}
			if (toolStripDropDown != null)
			{
				ToolStripItem ownerItem2 = toolStripDropDown.OwnerItem;
				if (ownerItem2 == this.menuItem)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x000D2D7C File Offset: 0x000D0F7C
		private void OnSelectionChanging(object sender, EventArgs e)
		{
			ISelectionService selectionService = (ISelectionService)sender;
			bool flag = this.IsContextMenuStripItemSelected(selectionService) || base.Component.Equals(selectionService.PrimarySelection);
			if (this.selected && !flag)
			{
				this.HideMenu();
			}
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x000D2DC0 File Offset: 0x000D0FC0
		private void OnSelectionChanged(object sender, EventArgs e)
		{
			if (base.Component == null || this.menuItem == null)
			{
				return;
			}
			ISelectionService selectionService = (ISelectionService)sender;
			if (selectionService.GetComponentSelected(this.menuItem))
			{
				selectionService.SetSelectedComponents(new IComponent[] { base.Component }, SelectionTypes.Replace);
			}
			if (base.Component.Equals(selectionService.PrimarySelection) && this.selected)
			{
				return;
			}
			bool flag = this.IsContextMenuStripItemSelected(selectionService) || base.Component.Equals(selectionService.PrimarySelection);
			if (flag)
			{
				if (!this.dropDown.Visible)
				{
					this.ShowMenu();
				}
				SelectionManager selectionManager = (SelectionManager)this.GetService(typeof(SelectionManager));
				if (selectionManager != null)
				{
					if (this.dummyToolStripGlyph != null)
					{
						selectionManager.BodyGlyphAdorner.Glyphs.Insert(0, this.dummyToolStripGlyph);
					}
					this.AddSelectionGlyphs(selectionManager, selectionService);
				}
			}
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x000D2E9C File Offset: 0x000D109C
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			string[] array = new string[] { "AutoClose", "SettingsKey", "RightToLeft", "AllowDrop" };
			Attribute[] array2 = new Attribute[0];
			for (int i = 0; i < array.Length; i++)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[array[i]];
				if (propertyDescriptor != null)
				{
					properties[array[i]] = TypeDescriptor.CreateProperty(typeof(ToolStripDropDownDesigner), propertyDescriptor, array2);
				}
			}
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x000D2F18 File Offset: 0x000D1118
		public void ResetSettingsKey()
		{
			IPersistComponentSettings persistComponentSettings = base.Component as IPersistComponentSettings;
			if (persistComponentSettings != null)
			{
				this.SettingsKey = null;
			}
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x000D2F3B File Offset: 0x000D113B
		private void ResetAutoClose()
		{
			base.ShadowProperties["AutoClose"] = true;
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x000D2F53 File Offset: 0x000D1153
		private void RestoreAutoClose()
		{
			this.dropDown.AutoClose = (bool)base.ShadowProperties["AutoClose"];
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x000D2F75 File Offset: 0x000D1175
		private void ResetAllowDrop()
		{
			base.ShadowProperties["AllowDrop"] = false;
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x000D2F8D File Offset: 0x000D118D
		private void RestoreAllowDrop()
		{
			this.dropDown.AutoClose = (bool)base.ShadowProperties["AllowDrop"];
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x000D2FAF File Offset: 0x000D11AF
		private void ResetRightToLeft()
		{
			this.RightToLeft = RightToLeft.No;
		}

		// Token: 0x0600225E RID: 8798 RVA: 0x000D2FB8 File Offset: 0x000D11B8
		public void ShowMenu()
		{
			int num = this.dropDown.Items.Count - 1;
			if (num >= 0)
			{
				this.ShowMenu(this.dropDown.Items[num]);
				return;
			}
			this.ShowMenu(null);
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x000D2FFC File Offset: 0x000D11FC
		public void ShowMenu(ToolStripItem selectedItem)
		{
			if (this.menuItem == null)
			{
				return;
			}
			Control parent = this.designMenu.Parent;
			Form form = parent as Form;
			if (form != null)
			{
				this.parentFormDesigner = this.host.GetDesigner(form) as FormDocumentDesigner;
				if (this.parentFormDesigner != null && this.parentFormDesigner.Menu != null)
				{
					this.parentMenu = this.parentFormDesigner.Menu;
					this.parentFormDesigner.Menu = null;
				}
			}
			this.selected = true;
			this.designMenu.Visible = true;
			this.designMenu.BringToFront();
			this.menuItem.Visible = true;
			if (this.currentParent != null && this.currentParent != this.menuItem)
			{
				ToolStripMenuItemDesigner toolStripMenuItemDesigner = this.host.GetDesigner(this.currentParent) as ToolStripMenuItemDesigner;
				if (toolStripMenuItemDesigner != null)
				{
					toolStripMenuItemDesigner.RemoveTypeHereNode(this.currentParent);
				}
			}
			this.menuItem.DropDown = this.dropDown;
			this.menuItem.DropDown.OwnerItem = this.menuItem;
			if (this.dropDown.Items.Count > 0)
			{
				ToolStripItem[] array = new ToolStripItem[this.dropDown.Items.Count];
				this.dropDown.Items.CopyTo(array, 0);
				foreach (ToolStripItem toolStripItem in array)
				{
					if (toolStripItem is DesignerToolStripControlHost)
					{
						this.dropDown.Items.Remove(toolStripItem);
					}
				}
			}
			ToolStripMenuItemDesigner toolStripMenuItemDesigner2 = (ToolStripMenuItemDesigner)this.host.GetDesigner(this.menuItem);
			BehaviorService behaviorService = (BehaviorService)this.GetService(typeof(BehaviorService));
			if (behaviorService != null)
			{
				if (toolStripMenuItemDesigner2 != null && parent != null)
				{
					Rectangle rectangle = behaviorService.ControlRectInAdornerWindow(parent);
					Rectangle rectangle2 = behaviorService.ControlRectInAdornerWindow(this.designMenu);
					if (ToolStripDesigner.IsGlyphTotallyVisible(rectangle2, rectangle))
					{
						toolStripMenuItemDesigner2.InitializeDropDown();
					}
				}
				if (this.dummyToolStripGlyph == null)
				{
					Point point = behaviorService.ControlToAdornerWindow(this.designMenu);
					Rectangle bounds = this.designMenu.Bounds;
					bounds.Offset(point);
					this.dummyToolStripGlyph = new ControlBodyGlyph(bounds, Cursor.Current, this.menuItem, new ToolStripDropDownDesigner.ContextMenuStripBehavior(this.menuItem));
					SelectionManager selectionManager = (SelectionManager)this.GetService(typeof(SelectionManager));
					if (selectionManager != null)
					{
						selectionManager.BodyGlyphAdorner.Glyphs.Insert(0, this.dummyToolStripGlyph);
					}
				}
				if (selectedItem != null)
				{
					ToolStripKeyboardHandlingService toolStripKeyboardHandlingService = (ToolStripKeyboardHandlingService)this.GetService(typeof(ToolStripKeyboardHandlingService));
					if (toolStripKeyboardHandlingService != null)
					{
						toolStripKeyboardHandlingService.SelectedDesignerControl = selectedItem;
					}
				}
			}
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x000D3280 File Offset: 0x000D1480
		private bool ShouldSerializeSettingsKey()
		{
			IPersistComponentSettings persistComponentSettings = base.Component as IPersistComponentSettings;
			return persistComponentSettings != null && persistComponentSettings.SaveSettings && this.SettingsKey != null;
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x000D32B0 File Offset: 0x000D14B0
		private bool ShouldSerializeAutoClose()
		{
			bool flag = (bool)base.ShadowProperties["AutoClose"];
			return !flag;
		}

		// Token: 0x06002262 RID: 8802 RVA: 0x000D32D7 File Offset: 0x000D14D7
		private bool ShouldSerializeAllowDrop()
		{
			return this.AllowDrop;
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x000D32DF File Offset: 0x000D14DF
		private bool ShouldSerializeRightToLeft()
		{
			return this.RightToLeft > RightToLeft.No;
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x000D32EA File Offset: 0x000D14EA
		private void OnUndone(object source, EventArgs e)
		{
			if (this.selSvc != null && base.Component.Equals(this.selSvc.PrimarySelection))
			{
				this.HideMenu();
				this.ShowMenu();
			}
		}

		// Token: 0x04001996 RID: 6550
		private ISelectionService selSvc;

		// Token: 0x04001997 RID: 6551
		private MenuStrip designMenu;

		// Token: 0x04001998 RID: 6552
		private ToolStripMenuItem menuItem;

		// Token: 0x04001999 RID: 6553
		private IDesignerHost host;

		// Token: 0x0400199A RID: 6554
		private ToolStripDropDown dropDown;

		// Token: 0x0400199B RID: 6555
		private bool selected;

		// Token: 0x0400199C RID: 6556
		private ControlBodyGlyph dummyToolStripGlyph;

		// Token: 0x0400199D RID: 6557
		private uint _editingCollection;

		// Token: 0x0400199E RID: 6558
		private MainMenu parentMenu;

		// Token: 0x0400199F RID: 6559
		private FormDocumentDesigner parentFormDesigner;

		// Token: 0x040019A0 RID: 6560
		internal ToolStripMenuItem currentParent;

		// Token: 0x040019A1 RID: 6561
		private INestedContainer nestedContainer;

		// Token: 0x040019A2 RID: 6562
		private UndoEngine undoEngine;

		// Token: 0x02000599 RID: 1433
		internal class ContextMenuStripBehavior : Behavior
		{
			// Token: 0x0600334B RID: 13131 RVA: 0x00118434 File Offset: 0x00116634
			internal ContextMenuStripBehavior(ToolStripMenuItem menuItem)
			{
				this.item = menuItem;
			}

			// Token: 0x0600334C RID: 13132 RVA: 0x00118443 File Offset: 0x00116643
			public override bool OnMouseUp(Glyph g, MouseButtons button)
			{
				return button == MouseButtons.Left;
			}

			// Token: 0x04002259 RID: 8793
			private ToolStripMenuItem item;
		}
	}
}
