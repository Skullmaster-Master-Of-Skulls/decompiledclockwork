using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Design;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms.Design.Behavior;
using Microsoft.Win32;

namespace System.Windows.Forms.Design
{
	/// <summary>Provides behavior for the component tray of a designer.</summary>
	// Token: 0x020002A5 RID: 677
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	[ProvideProperty("Location", typeof(IComponent))]
	[ProvideProperty("TrayLocation", typeof(IComponent))]
	public class ComponentTray : ScrollableControl, IExtenderProvider, ISelectionUIHandler, IOleDragClient
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.ComponentTray" /> class using the specified designer and service provider.</summary>
		/// <param name="mainDesigner">The <see cref="T:System.ComponentModel.Design.IDesigner" /> that is the main or document designer for the current project.</param>
		/// <param name="serviceProvider">An <see cref="T:System.IServiceProvider" /> that can be used to obtain design-time services.</param>
		// Token: 0x06001A39 RID: 6713 RVA: 0x0009926C File Offset: 0x0009746C
		public ComponentTray(IDesigner mainDesigner, IServiceProvider serviceProvider)
		{
			this.AutoScroll = true;
			this.mainDesigner = mainDesigner;
			this.serviceProvider = serviceProvider;
			this.AllowDrop = true;
			this.Text = "ComponentTray";
			base.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
			this.controls = new ArrayList();
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			IExtenderProviderService extenderProviderService = (IExtenderProviderService)this.GetService(typeof(IExtenderProviderService));
			if (extenderProviderService != null)
			{
				extenderProviderService.AddExtenderProvider(this);
			}
			if (this.GetService(typeof(IEventHandlerService)) == null && designerHost != null)
			{
				this.eventHandlerService = new EventHandlerService(this);
				designerHost.AddService(typeof(IEventHandlerService), this.eventHandlerService);
			}
			IMenuCommandService menuService = this.MenuService;
			if (menuService != null)
			{
				this.menucmdArrangeIcons = new MenuCommand(new EventHandler(this.OnMenuArrangeIcons), StandardCommands.ArrangeIcons);
				this.menucmdLineupIcons = new MenuCommand(new EventHandler(this.OnMenuLineupIcons), StandardCommands.LineupIcons);
				this.menucmdLargeIcons = new MenuCommand(new EventHandler(this.OnMenuShowLargeIcons), StandardCommands.ShowLargeIcons);
				this.menucmdArrangeIcons.Checked = this.AutoArrange;
				this.menucmdLargeIcons.Checked = this.ShowLargeIcons;
				menuService.AddCommand(this.menucmdArrangeIcons);
				menuService.AddCommand(this.menucmdLineupIcons);
				menuService.AddCommand(this.menucmdLargeIcons);
			}
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentRemoved += this.OnComponentRemoved;
			}
			IUIService iuiservice = this.GetService(typeof(IUIService)) as IUIService;
			if (iuiservice != null)
			{
				Color color;
				if (iuiservice.Styles["ArtboardBackground"] is Color)
				{
					color = (Color)iuiservice.Styles["ArtboardBackground"];
				}
				else if (iuiservice.Styles["VsColorDesignerTray"] is Color)
				{
					color = (Color)iuiservice.Styles["VsColorDesignerTray"];
				}
				else if (iuiservice.Styles["HighlightColor"] is Color)
				{
					color = (Color)iuiservice.Styles["HighlightColor"];
				}
				else
				{
					color = SystemColors.Info;
				}
				if (iuiservice.Styles["ArtboardBackgroundText"] is Color)
				{
					this.ForeColor = (Color)iuiservice.Styles["ArtboardBackgroundText"];
				}
				else if (iuiservice.Styles["VsColorPanelText"] is Color)
				{
					this.ForeColor = (Color)iuiservice.Styles["VsColorPanelText"];
				}
				this.BackColor = color;
				this.Font = (Font)iuiservice.Styles["DialogFont"];
			}
			ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
			if (selectionService != null)
			{
				selectionService.SelectionChanged += this.OnSelectionChanged;
			}
			SystemEvents.DisplaySettingsChanged += this.OnSystemSettingChanged;
			SystemEvents.InstalledFontsChanged += this.OnSystemSettingChanged;
			SystemEvents.UserPreferenceChanged += this.OnUserPreferenceChanged;
			TypeDescriptor.Refreshed += this.OnComponentRefresh;
			BehaviorService behaviorService = this.GetService(typeof(BehaviorService)) as BehaviorService;
			if (behaviorService != null)
			{
				this.glyphManager = new ComponentTray.ComponentTrayGlyphManager(selectionService, behaviorService);
			}
		}

		/// <summary>Gets or sets a value indicating whether the tray items are automatically aligned.</summary>
		/// <returns>
		///   <see langword="true" /> if the tray items are automatically arranged; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001A3A RID: 6714 RVA: 0x0009962E File Offset: 0x0009782E
		// (set) Token: 0x06001A3B RID: 6715 RVA: 0x00099636 File Offset: 0x00097836
		public bool AutoArrange
		{
			get
			{
				return this.autoArrange;
			}
			set
			{
				if (this.autoArrange != value)
				{
					this.autoArrange = value;
					this.menucmdArrangeIcons.Checked = value;
					if (this.autoArrange)
					{
						this.DoAutoArrange(true);
					}
				}
			}
		}

		/// <summary>Gets the number of components contained in the tray.</summary>
		/// <returns>The number of components in the tray.</returns>
		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001A3C RID: 6716 RVA: 0x00099663 File Offset: 0x00097863
		public int ComponentCount
		{
			get
			{
				return base.Controls.Count;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001A3D RID: 6717 RVA: 0x00099670 File Offset: 0x00097870
		internal virtual SelectionUIHandler DragHandler
		{
			get
			{
				if (this.dragHandler == null)
				{
					this.dragHandler = new ComponentTray.TraySelectionUIHandler(this);
				}
				return this.dragHandler;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001A3E RID: 6718 RVA: 0x0009968C File Offset: 0x0009788C
		internal GlyphCollection SelectionGlyphs
		{
			get
			{
				if (this.glyphManager != null)
				{
					return this.glyphManager.SelectionGlyphs;
				}
				return null;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001A3F RID: 6719 RVA: 0x000996A3 File Offset: 0x000978A3
		private InheritanceUI InheritanceUI
		{
			get
			{
				if (this.inheritanceUI == null)
				{
					this.inheritanceUI = new InheritanceUI();
				}
				return this.inheritanceUI;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001A40 RID: 6720 RVA: 0x000996BE File Offset: 0x000978BE
		private IMenuCommandService MenuService
		{
			get
			{
				if (this.menuCommandService == null)
				{
					this.menuCommandService = (IMenuCommandService)this.GetService(typeof(IMenuCommandService));
				}
				return this.menuCommandService;
			}
		}

		/// <summary>Gets or sets a value indicating whether the tray displays a large icon to represent each component in the tray.</summary>
		/// <returns>
		///   <see langword="true" /> if large icons are displayed; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001A41 RID: 6721 RVA: 0x000996E9 File Offset: 0x000978E9
		// (set) Token: 0x06001A42 RID: 6722 RVA: 0x000996F1 File Offset: 0x000978F1
		public bool ShowLargeIcons
		{
			get
			{
				return this.showLargeIcons;
			}
			set
			{
				if (this.showLargeIcons != value)
				{
					this.showLargeIcons = value;
					this.menucmdLargeIcons.Checked = this.ShowLargeIcons;
					this.ResetTrayControls();
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001A43 RID: 6723 RVA: 0x00099724 File Offset: 0x00097924
		private bool TabOrderActive
		{
			get
			{
				if (!this.queriedTabOrder)
				{
					this.queriedTabOrder = true;
					IMenuCommandService menuService = this.MenuService;
					if (menuService != null)
					{
						this.tabOrderCommand = menuService.FindCommand(StandardCommands.TabOrder);
					}
				}
				return this.tabOrderCommand != null && this.tabOrderCommand.Checked;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x00099770 File Offset: 0x00097970
		internal bool IsWindowVisible
		{
			get
			{
				return base.IsHandleCreated && NativeMethods.IsWindowVisible(base.Handle);
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001A45 RID: 6725 RVA: 0x00099788 File Offset: 0x00097988
		internal Size ParentGridSize
		{
			get
			{
				ParentControlDesigner parentControlDesigner = this.mainDesigner as ParentControlDesigner;
				if (parentControlDesigner != null)
				{
					return parentControlDesigner.ParentGridSize;
				}
				return new Size(8, 8);
			}
		}

		/// <summary>Adds a component to the tray.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> to add to the tray.</param>
		// Token: 0x06001A46 RID: 6726 RVA: 0x000997B4 File Offset: 0x000979B4
		public virtual void AddComponent(IComponent component)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (!this.CanDisplayComponent(component))
			{
				return;
			}
			if (this.selectionUISvc == null)
			{
				this.selectionUISvc = (ISelectionUIService)this.GetService(typeof(ISelectionUIService));
				if (this.selectionUISvc == null)
				{
					this.selectionUISvc = new SelectionUIService(designerHost);
					designerHost.AddService(typeof(ISelectionUIService), this.selectionUISvc);
				}
				this.grabHandle = this.selectionUISvc.GetAdornmentDimensions(AdornmentType.GrabHandle);
			}
			ComponentTray.TrayControl trayControl = new ComponentTray.TrayControl(this, component);
			base.SuspendLayout();
			try
			{
				base.Controls.Add(trayControl);
				this.controls.Add(trayControl);
				TypeDescriptor.Refresh(component);
				if (designerHost != null && !designerHost.Loading)
				{
					this.PositionControl(trayControl);
				}
				if (this.selectionUISvc != null)
				{
					this.selectionUISvc.AssignSelectionUIHandler(component, this);
				}
				InheritanceAttribute inheritanceAttribute = trayControl.InheritanceAttribute;
				if (inheritanceAttribute.InheritanceLevel != InheritanceLevel.NotInherited)
				{
					InheritanceUI inheritanceUI = this.InheritanceUI;
					if (inheritanceUI != null)
					{
						inheritanceUI.AddInheritedControl(trayControl, inheritanceAttribute.InheritanceLevel);
					}
				}
			}
			finally
			{
				base.ResumeLayout();
			}
			if (designerHost != null && !designerHost.Loading)
			{
				base.ScrollControlIntoView(trayControl);
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.IExtenderProvider.CanExtend(System.Object)" />.</summary>
		/// <param name="component">The <see cref="T:System.Object" /> to receive the extender properties.</param>
		/// <returns>
		///   <see langword="true" /> if this object can provide extender properties to the specified object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001A47 RID: 6727 RVA: 0x000998E8 File Offset: 0x00097AE8
		bool IExtenderProvider.CanExtend(object component)
		{
			IComponent component2 = component as IComponent;
			return component2 != null && ComponentTray.TrayControl.FromComponent(component2) != null;
		}

		/// <summary>Gets a value indicating whether the specified tool can be used to create a new component.</summary>
		/// <param name="tool">The <see cref="T:System.Drawing.Design.ToolboxItem" /> to test.</param>
		/// <returns>
		///   <see langword="true" /> if the specified tool can be used to create a component; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001A48 RID: 6728 RVA: 0x0009990C File Offset: 0x00097B0C
		protected virtual bool CanCreateComponentFromTool(ToolboxItem tool)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			Type type = designerHost.GetType(tool.TypeName);
			if (type == null)
			{
				return true;
			}
			if (!type.IsSubclassOf(typeof(Control)))
			{
				return true;
			}
			Type designerType = this.GetDesignerType(type, typeof(IDesigner));
			return !typeof(ControlDesigner).IsAssignableFrom(designerType);
		}

		/// <summary>Gets a value indicating whether the specified component can be displayed.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> to test.</param>
		/// <returns>
		///   <see langword="true" /> if the component can be displayed; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001A49 RID: 6729 RVA: 0x00099982 File Offset: 0x00097B82
		protected virtual bool CanDisplayComponent(IComponent component)
		{
			return TypeDescriptor.GetAttributes(component).Contains(DesignTimeVisibleAttribute.Yes);
		}

		/// <summary>Creates a component from the specified toolbox item, adds the component to the current document, and displays a representation for the component in the component tray.</summary>
		/// <param name="tool">The <see cref="T:System.Drawing.Design.ToolboxItem" /> to create a component from.</param>
		// Token: 0x06001A4A RID: 6730 RVA: 0x00099994 File Offset: 0x00097B94
		public void CreateComponentFromTool(ToolboxItem tool)
		{
			if (!this.CanCreateComponentFromTool(tool))
			{
				return;
			}
			this.GetOleDragHandler().CreateTool(tool, null, 0, 0, 0, 0, false, false);
		}

		/// <summary>Displays an error message to the user with information about the specified exception.</summary>
		/// <param name="e">The exception about which to display information.</param>
		// Token: 0x06001A4B RID: 6731 RVA: 0x000999C0 File Offset: 0x00097BC0
		protected void DisplayError(Exception e)
		{
			IUIService iuiservice = (IUIService)this.GetService(typeof(IUIService));
			if (iuiservice != null)
			{
				iuiservice.ShowError(e);
				return;
			}
			string text = e.Message;
			if (text == null || text.Length == 0)
			{
				text = e.ToString();
			}
			RTLAwareMessageBox.Show(null, text, null, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0);
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Windows.Forms.Design.ComponentTray" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001A4C RID: 6732 RVA: 0x00099A18 File Offset: 0x00097C18
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.controls != null)
			{
				IExtenderProviderService extenderProviderService = (IExtenderProviderService)this.GetService(typeof(IExtenderProviderService));
				bool enabled = CompModSwitches.CommonDesignerServices.Enabled;
				if (extenderProviderService != null)
				{
					extenderProviderService.RemoveExtenderProvider(this);
				}
				IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
				if (this.eventHandlerService != null && designerHost != null)
				{
					designerHost.RemoveService(typeof(IEventHandlerService));
					this.eventHandlerService = null;
				}
				IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					componentChangeService.ComponentRemoved -= this.OnComponentRemoved;
				}
				TypeDescriptor.Refreshed -= this.OnComponentRefresh;
				SystemEvents.DisplaySettingsChanged -= this.OnSystemSettingChanged;
				SystemEvents.InstalledFontsChanged -= this.OnSystemSettingChanged;
				SystemEvents.UserPreferenceChanged -= this.OnUserPreferenceChanged;
				IMenuCommandService menuService = this.MenuService;
				if (menuService != null)
				{
					menuService.RemoveCommand(this.menucmdArrangeIcons);
					menuService.RemoveCommand(this.menucmdLineupIcons);
					menuService.RemoveCommand(this.menucmdLargeIcons);
				}
				if (this.privateCommandSet != null)
				{
					this.privateCommandSet.Dispose();
					if (designerHost != null)
					{
						designerHost.RemoveService(typeof(ISelectionUIService));
					}
				}
				this.selectionUISvc = null;
				if (this.inheritanceUI != null)
				{
					this.inheritanceUI.Dispose();
					this.inheritanceUI = null;
				}
				this.serviceProvider = null;
				this.controls.Clear();
				this.controls = null;
				if (this.glyphManager != null)
				{
					this.glyphManager.Dispose();
					this.glyphManager = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x00099BB8 File Offset: 0x00097DB8
		private void DoAutoArrange(bool dirtyDesigner)
		{
			if (this.controls == null || this.controls.Count <= 0)
			{
				return;
			}
			this.controls.Sort(new ComponentTray.AutoArrangeComparer());
			base.SuspendLayout();
			base.AutoScrollPosition = new Point(0, 0);
			try
			{
				Control control = null;
				bool flag = true;
				foreach (object obj in this.controls)
				{
					Control control2 = (Control)obj;
					if (control2.Visible)
					{
						if (this.autoArrange)
						{
							this.PositionInNextAutoSlot(control2 as ComponentTray.TrayControl, control, dirtyDesigner);
						}
						else if (!((ComponentTray.TrayControl)control2).Positioned || !flag)
						{
							this.PositionInNextAutoSlot(control2 as ComponentTray.TrayControl, control, false);
							flag = false;
						}
						control = control2;
					}
				}
				if (this.selectionUISvc != null)
				{
					this.selectionUISvc.SyncSelection();
				}
			}
			finally
			{
				base.ResumeLayout();
			}
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x00099CB8 File Offset: 0x00097EB8
		private void DoLineupIcons()
		{
			if (this.autoArrange)
			{
				return;
			}
			bool flag = this.autoArrange;
			this.autoArrange = true;
			try
			{
				this.DoAutoArrange(true);
			}
			finally
			{
				this.autoArrange = flag;
			}
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x00099D00 File Offset: 0x00097F00
		private void DrawRubber(Point start, Point end)
		{
			this.mouseDragWorkspace.X = Math.Min(start.X, end.X);
			this.mouseDragWorkspace.Y = Math.Min(start.Y, end.Y);
			this.mouseDragWorkspace.Width = Math.Abs(end.X - start.X);
			this.mouseDragWorkspace.Height = Math.Abs(end.Y - start.Y);
			this.mouseDragWorkspace = base.RectangleToScreen(this.mouseDragWorkspace);
			ControlPaint.DrawReversibleFrame(this.mouseDragWorkspace, this.BackColor, FrameStyle.Dashed);
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x00099DAC File Offset: 0x00097FAC
		internal void FocusDesigner()
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (designerHost != null && designerHost.RootComponent != null)
			{
				IRootDesigner rootDesigner = designerHost.GetDesigner(designerHost.RootComponent) as IRootDesigner;
				if (rootDesigner != null)
				{
					ViewTechnology[] supportedTechnologies = rootDesigner.SupportedTechnologies;
					if (supportedTechnologies.Length != 0)
					{
						Control control = rootDesigner.GetView(supportedTechnologies[0]) as Control;
						if (control != null)
						{
							control.Focus();
						}
					}
				}
			}
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x00099E14 File Offset: 0x00098014
		private object[] GetComponentsInRect(Rectangle rect)
		{
			ArrayList arrayList = new ArrayList();
			int count = base.Controls.Count;
			for (int i = 0; i < count; i++)
			{
				Control control = base.Controls[i];
				Rectangle bounds = control.Bounds;
				ComponentTray.TrayControl trayControl = control as ComponentTray.TrayControl;
				if (trayControl != null && bounds.IntersectsWith(rect))
				{
					arrayList.Add(trayControl.Component);
				}
			}
			return arrayList.ToArray();
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x00099E80 File Offset: 0x00098080
		private Type GetDesignerType(Type t, Type designerBaseType)
		{
			Type type = null;
			AttributeCollection attributes = TypeDescriptor.GetAttributes(t);
			for (int i = 0; i < attributes.Count; i++)
			{
				DesignerAttribute designerAttribute = attributes[i] as DesignerAttribute;
				if (designerAttribute != null)
				{
					Type type2 = Type.GetType(designerAttribute.DesignerBaseTypeName);
					if (type2 != null && type2 == designerBaseType)
					{
						bool flag = false;
						ITypeResolutionService typeResolutionService = (ITypeResolutionService)this.GetService(typeof(ITypeResolutionService));
						if (typeResolutionService != null)
						{
							flag = true;
							type = typeResolutionService.GetType(designerAttribute.DesignerTypeName);
						}
						if (!flag)
						{
							type = Type.GetType(designerAttribute.DesignerTypeName);
						}
						if (type != null)
						{
							break;
						}
					}
				}
			}
			return type;
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x00099F24 File Offset: 0x00098124
		internal Size GetDragDimensions()
		{
			if (this.AutoArrange)
			{
				ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
				IComponent component = null;
				if (selectionService != null)
				{
					component = (IComponent)selectionService.PrimarySelection;
				}
				Control control = null;
				if (component != null)
				{
					control = ((IOleDragClient)this).GetControlForComponent(component);
				}
				if (control == null && this.controls.Count > 0)
				{
					control = (Control)this.controls[0];
				}
				if (control != null)
				{
					Size size = control.Size;
					size.Width += 2 * this.whiteSpace.X;
					size.Height += 2 * this.whiteSpace.Y;
					return size;
				}
			}
			return new Size(10, 10);
		}

		/// <summary>Similar to <see cref="M:System.Windows.Forms.Control.GetNextControl(System.Windows.Forms.Control,System.Boolean)" />, this method returns the next component in the tray, given a starting component.</summary>
		/// <param name="component">The component from which to start enumerating.</param>
		/// <param name="forward">
		///   <see langword="true" /> to enumerate forward through the list; otherwise, <see langword="false" /> to enumerate backward.</param>
		/// <returns>The next component in the component tray, or <see langword="null" />, if the end of the list is encountered (or the beginning, if <paramref name="forward" /> is <see langword="false" />).</returns>
		// Token: 0x06001A54 RID: 6740 RVA: 0x00099FE0 File Offset: 0x000981E0
		public IComponent GetNextComponent(IComponent component, bool forward)
		{
			int i = 0;
			while (i < this.controls.Count)
			{
				ComponentTray.TrayControl trayControl = (ComponentTray.TrayControl)this.controls[i];
				if (trayControl.Component == component)
				{
					int num = (forward ? (i + 1) : (i - 1));
					if (num >= 0 && num < this.controls.Count)
					{
						return ((ComponentTray.TrayControl)this.controls[num]).Component;
					}
					return null;
				}
				else
				{
					i++;
				}
			}
			if (this.controls.Count > 0)
			{
				int num2 = (forward ? 0 : (this.controls.Count - 1));
				return ((ComponentTray.TrayControl)this.controls[num2]).Component;
			}
			return null;
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x0009A08F File Offset: 0x0009828F
		internal virtual OleDragDropHandler GetOleDragHandler()
		{
			if (this.oleDragDropHandler == null)
			{
				this.oleDragDropHandler = new ComponentTray.TrayOleDragDropHandler(this.DragHandler, this.serviceProvider, this);
			}
			return this.oleDragDropHandler;
		}

		/// <summary>Gets the location of the specified component, relative to the upper-left corner of the component tray.</summary>
		/// <param name="receiver">The <see cref="T:System.ComponentModel.IComponent" /> to retrieve the location of.</param>
		/// <returns>A <see cref="T:System.Drawing.Point" /> indicating the coordinates of the specified component, or an empty <see cref="T:System.Drawing.Point" /> if the specified component could not be found in the component tray. An empty <see cref="T:System.Drawing.Point" /> has an <see cref="P:System.Drawing.Point.IsEmpty" /> property equal to <see langword="true" /> and typically has <see cref="P:System.Drawing.Point.X" /> and <see cref="P:System.Drawing.Point.Y" /> properties that are each equal to zero.</returns>
		// Token: 0x06001A56 RID: 6742 RVA: 0x0009A0B8 File Offset: 0x000982B8
		[Category("Layout")]
		[Localizable(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ControlLocationDescr")]
		[DesignOnly(true)]
		public Point GetLocation(IComponent receiver)
		{
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(receiver.GetType())["Location"];
			if (propertyDescriptor != null)
			{
				return (Point)propertyDescriptor.GetValue(receiver);
			}
			return this.GetTrayLocation(receiver);
		}

		/// <summary>Gets the value of the <see langword="Location" /> extender property.</summary>
		/// <param name="receiver">The <see cref="T:System.ComponentModel.IComponent" /> that receives the location extender property.</param>
		/// <returns>A <see cref="T:System.Drawing.Point" /> representing the location of <paramref name="receiver" />.</returns>
		// Token: 0x06001A57 RID: 6743 RVA: 0x0009A0F4 File Offset: 0x000982F4
		[Category("Layout")]
		[Localizable(false)]
		[Browsable(false)]
		[SRDescription("ControlLocationDescr")]
		[DesignOnly(true)]
		public Point GetTrayLocation(IComponent receiver)
		{
			Control control = ComponentTray.TrayControl.FromComponent(receiver);
			if (control == null)
			{
				return default(Point);
			}
			Point location = control.Location;
			Point autoScrollPosition = base.AutoScrollPosition;
			return new Point(location.X - autoScrollPosition.X, location.Y - autoScrollPosition.Y);
		}

		/// <summary>Gets the requested service type.</summary>
		/// <param name="serviceType">The type of the service to retrieve.</param>
		/// <returns>An instance of the requested service, or <see langword="null" /> if the service could not be found.</returns>
		// Token: 0x06001A58 RID: 6744 RVA: 0x0009A148 File Offset: 0x00098348
		protected override object GetService(Type serviceType)
		{
			object obj = null;
			if (this.serviceProvider != null)
			{
				obj = this.serviceProvider.GetService(serviceType);
			}
			return obj;
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x0009A16D File Offset: 0x0009836D
		internal ComponentTray.TrayControl GetTrayControlFromComponent(IComponent comp)
		{
			return ComponentTray.TrayControl.FromComponent(comp);
		}

		/// <summary>Tests a component for presence in the component tray.</summary>
		/// <param name="comp">The component to test for presence in the component tray.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="comp" /> is being shown on the tray; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001A5A RID: 6746 RVA: 0x0009A178 File Offset: 0x00098378
		public bool IsTrayComponent(IComponent comp)
		{
			if (ComponentTray.TrayControl.FromComponent(comp) == null)
			{
				return false;
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				ComponentTray.TrayControl trayControl = control as ComponentTray.TrayControl;
				if (trayControl != null && trayControl.Component == comp)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x0009A1F4 File Offset: 0x000983F4
		private void OnComponentRefresh(RefreshEventArgs e)
		{
			IComponent component = e.ComponentChanged as IComponent;
			if (component != null)
			{
				ComponentTray.TrayControl trayControl = ComponentTray.TrayControl.FromComponent(component);
				if (trayControl != null)
				{
					bool flag = this.CanDisplayComponent(component);
					if (flag != trayControl.Visible || !flag)
					{
						trayControl.Visible = flag;
						Rectangle bounds = trayControl.Bounds;
						bounds.Inflate(this.grabHandle);
						bounds.Inflate(this.grabHandle);
						base.Invalidate(bounds);
						base.PerformLayout();
					}
				}
			}
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x0009A263 File Offset: 0x00098463
		private void OnComponentRemoved(object sender, ComponentEventArgs cevent)
		{
			this.RemoveComponent(cevent.Component);
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x0009A274 File Offset: 0x00098474
		internal void UpdatePastePositions(ArrayList components)
		{
			foreach (object obj in components)
			{
				ComponentTray.TrayControl trayControl = (ComponentTray.TrayControl)obj;
				if (!this.CanDisplayComponent(trayControl.Component))
				{
					break;
				}
				if (this.mouseDropLocation == ComponentTray.InvalidPoint)
				{
					Control control = null;
					if (this.controls.Count > 1)
					{
						control = (Control)this.controls[this.controls.Count - 1];
					}
					this.PositionInNextAutoSlot(trayControl, control, true);
				}
				else
				{
					this.PositionControl(trayControl);
				}
				trayControl.BringToFront();
			}
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x0009A32C File Offset: 0x0009852C
		private void OnContextMenu(int x, int y, bool useSelection)
		{
			if (!this.TabOrderActive)
			{
				base.Capture = false;
				IMenuCommandService menuService = this.MenuService;
				if (menuService != null)
				{
					base.Capture = false;
					Cursor.Clip = Rectangle.Empty;
					ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
					if (useSelection && selectionService != null && (1 != selectionService.SelectionCount || selectionService.PrimarySelection != this.mainDesigner.Component))
					{
						menuService.ShowContextMenu(MenuCommands.TraySelectionMenu, x, y);
						return;
					}
					menuService.ShowContextMenu(MenuCommands.ComponentTrayMenu, x, y);
				}
			}
		}

		/// <summary>Called when the mouse is double clicked over the component tray.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that provides data for the event.</param>
		// Token: 0x06001A5F RID: 6751 RVA: 0x0009A3B8 File Offset: 0x000985B8
		protected override void OnMouseDoubleClick(MouseEventArgs e)
		{
			if (this.glyphManager != null && this.glyphManager.OnMouseDoubleClick(e))
			{
				return;
			}
			base.OnDoubleClick(e);
			if (!this.TabOrderActive)
			{
				this.OnLostCapture();
				IEventBindingService eventBindingService = (IEventBindingService)this.GetService(typeof(IEventBindingService));
				bool enabled = CompModSwitches.CommonDesignerServices.Enabled;
				if (eventBindingService != null)
				{
					eventBindingService.ShowCode();
				}
			}
		}

		/// <summary>Called during an OLE drag and drop operation to provide an opportunity for the component tray to give feedback to the user about the results of dropping the object at a specific point.</summary>
		/// <param name="gfevent">A <see cref="T:System.Windows.Forms.GiveFeedbackEventArgs" /> that provides data for the event.</param>
		// Token: 0x06001A60 RID: 6752 RVA: 0x0009A41C File Offset: 0x0009861C
		protected override void OnGiveFeedback(GiveFeedbackEventArgs gfevent)
		{
			base.OnGiveFeedback(gfevent);
			this.GetOleDragHandler().DoOleGiveFeedback(gfevent);
		}

		/// <summary>Called when an object that has been dragged is dropped on the component tray.</summary>
		/// <param name="de">A <see cref="T:System.Windows.Forms.DragEventArgs" /> that provides data for the event.</param>
		// Token: 0x06001A61 RID: 6753 RVA: 0x0009A434 File Offset: 0x00098634
		protected override void OnDragDrop(DragEventArgs de)
		{
			this.mouseDropLocation = base.PointToClient(new Point(de.X, de.Y));
			this.autoScrollPosBeforeDragging = base.AutoScrollPosition;
			if (this.mouseDragTool != null)
			{
				ToolboxItem toolboxItem = this.mouseDragTool;
				this.mouseDragTool = null;
				bool enabled = CompModSwitches.CommonDesignerServices.Enabled;
				try
				{
					IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
					IDesigner designer = designerHost.GetDesigner(designerHost.RootComponent);
					IToolboxUser toolboxUser = designer as IToolboxUser;
					if (toolboxUser != null)
					{
						toolboxUser.ToolPicked(toolboxItem);
					}
					else
					{
						this.CreateComponentFromTool(toolboxItem);
					}
				}
				catch (Exception ex)
				{
					this.DisplayError(ex);
					if (ClientUtils.IsCriticalException(ex))
					{
						throw;
					}
				}
				de.Effect = DragDropEffects.Copy;
			}
			else
			{
				this.GetOleDragHandler().DoOleDragDrop(de);
			}
			this.mouseDropLocation = ComponentTray.InvalidPoint;
			base.ResumeLayout();
		}

		/// <summary>Called when an object is dragged over, and has entered the area over, the component tray.</summary>
		/// <param name="de">A <see cref="T:System.Windows.Forms.DragEventArgs" /> that provides data for the event.</param>
		// Token: 0x06001A62 RID: 6754 RVA: 0x0009A518 File Offset: 0x00098718
		protected override void OnDragEnter(DragEventArgs de)
		{
			if (!this.TabOrderActive)
			{
				base.SuspendLayout();
				if (this.toolboxService == null)
				{
					this.toolboxService = (IToolboxService)this.GetService(typeof(IToolboxService));
				}
				OleDragDropHandler oleDragHandler = this.GetOleDragHandler();
				object[] draggingObjects = oleDragHandler.GetDraggingObjects(de);
				if (this.toolboxService != null && draggingObjects == null)
				{
					this.mouseDragTool = this.toolboxService.DeserializeToolboxItem(de.Data, (IDesignerHost)this.GetService(typeof(IDesignerHost)));
				}
				if (this.mouseDragTool != null)
				{
					if ((de.AllowedEffect & DragDropEffects.Move) != DragDropEffects.None)
					{
						de.Effect = DragDropEffects.Move;
						return;
					}
					de.Effect = DragDropEffects.Copy;
					return;
				}
				else
				{
					oleDragHandler.DoOleDragEnter(de);
				}
			}
		}

		/// <summary>Called when an object is dragged out of the area over the component tray.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that provides data for the event.</param>
		// Token: 0x06001A63 RID: 6755 RVA: 0x0009A5C8 File Offset: 0x000987C8
		protected override void OnDragLeave(EventArgs e)
		{
			this.mouseDragTool = null;
			this.GetOleDragHandler().DoOleDragLeave();
			base.ResumeLayout();
		}

		/// <summary>Called when an object is dragged over the component tray.</summary>
		/// <param name="de">A <see cref="T:System.Windows.Forms.DragEventArgs" /> that provides data for the event.</param>
		// Token: 0x06001A64 RID: 6756 RVA: 0x0009A5E2 File Offset: 0x000987E2
		protected override void OnDragOver(DragEventArgs de)
		{
			if (this.mouseDragTool != null)
			{
				de.Effect = DragDropEffects.Copy;
				return;
			}
			this.GetOleDragHandler().DoOleDragOver(de);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.Control.Layout" /> event.</summary>
		/// <param name="levent">A <see cref="T:System.Windows.Forms.LayoutEventArgs" /> that contains the event data.</param>
		// Token: 0x06001A65 RID: 6757 RVA: 0x0009A600 File Offset: 0x00098800
		protected override void OnLayout(LayoutEventArgs levent)
		{
			this.DoAutoArrange(false);
			base.Invalidate(true);
			base.OnLayout(levent);
		}

		/// <summary>Called when a mouse drag selection operation is canceled.</summary>
		// Token: 0x06001A66 RID: 6758 RVA: 0x0009A618 File Offset: 0x00098818
		protected virtual void OnLostCapture()
		{
			if (this.mouseDragStart != ComponentTray.InvalidPoint)
			{
				Cursor.Clip = Rectangle.Empty;
				if (this.mouseDragEnd != ComponentTray.InvalidPoint)
				{
					this.DrawRubber(this.mouseDragStart, this.mouseDragEnd);
					this.mouseDragEnd = ComponentTray.InvalidPoint;
				}
				this.mouseDragStart = ComponentTray.InvalidPoint;
			}
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x0009A67C File Offset: 0x0009887C
		private void OnMenuArrangeIcons(object sender, EventArgs e)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			DesignerTransaction designerTransaction = null;
			try
			{
				designerTransaction = designerHost.CreateTransaction(SR.GetString("TrayAutoArrange"));
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this.mainDesigner.Component)["TrayAutoArrange"];
				if (propertyDescriptor != null)
				{
					propertyDescriptor.SetValue(this.mainDesigner.Component, !this.AutoArrange);
				}
			}
			finally
			{
				if (designerTransaction != null)
				{
					designerTransaction.Commit();
				}
			}
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x0009A70C File Offset: 0x0009890C
		private void OnMenuShowLargeIcons(object sender, EventArgs e)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			DesignerTransaction designerTransaction = null;
			try
			{
				designerTransaction = designerHost.CreateTransaction(SR.GetString("TrayShowLargeIcons"));
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this.mainDesigner.Component)["TrayLargeIcon"];
				if (propertyDescriptor != null)
				{
					propertyDescriptor.SetValue(this.mainDesigner.Component, !this.ShowLargeIcons);
				}
			}
			finally
			{
				if (designerTransaction != null)
				{
					designerTransaction.Commit();
				}
			}
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x0009A79C File Offset: 0x0009899C
		private void OnMenuLineupIcons(object sender, EventArgs e)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			DesignerTransaction designerTransaction = null;
			try
			{
				designerTransaction = designerHost.CreateTransaction(SR.GetString("TrayLineUpIcons"));
				this.DoLineupIcons();
			}
			finally
			{
				if (designerTransaction != null)
				{
					designerTransaction.Commit();
				}
			}
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x0009A7F4 File Offset: 0x000989F4
		internal void OnMessage(ref Message m)
		{
			this.WndProc(ref m);
		}

		/// <summary>Called when the mouse button is pressed.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.MouseEventArgs" /> that provides data for the event.</param>
		// Token: 0x06001A6B RID: 6763 RVA: 0x0009A800 File Offset: 0x00098A00
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (this.glyphManager != null && this.glyphManager.OnMouseDown(e))
			{
				return;
			}
			base.OnMouseDown(e);
			if (!this.TabOrderActive)
			{
				if (this.toolboxService == null)
				{
					this.toolboxService = (IToolboxService)this.GetService(typeof(IToolboxService));
				}
				this.FocusDesigner();
				if (e.Button == MouseButtons.Left && this.toolboxService != null)
				{
					ToolboxItem selectedToolboxItem = this.toolboxService.GetSelectedToolboxItem((IDesignerHost)this.GetService(typeof(IDesignerHost)));
					if (selectedToolboxItem != null)
					{
						this.mouseDropLocation = new Point(e.X, e.Y);
						try
						{
							this.CreateComponentFromTool(selectedToolboxItem);
							this.toolboxService.SelectedToolboxItemUsed();
						}
						catch (Exception ex)
						{
							this.DisplayError(ex);
							if (ClientUtils.IsCriticalException(ex))
							{
								throw;
							}
						}
						this.mouseDropLocation = ComponentTray.InvalidPoint;
						return;
					}
				}
				if (e.Button == MouseButtons.Left)
				{
					this.mouseDragStart = new Point(e.X, e.Y);
					base.Capture = true;
					Cursor.Clip = base.RectangleToScreen(base.ClientRectangle);
					return;
				}
				try
				{
					ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
					bool enabled = CompModSwitches.CommonDesignerServices.Enabled;
					if (selectionService != null)
					{
						selectionService.SetSelectedComponents(new object[] { this.mainDesigner.Component });
					}
				}
				catch (Exception ex2)
				{
					if (ClientUtils.IsCriticalException(ex2))
					{
						throw;
					}
				}
			}
		}

		/// <summary>Called when the mouse cursor position has changed.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.MouseEventArgs" /> that provides data for the event.</param>
		// Token: 0x06001A6C RID: 6764 RVA: 0x0009A98C File Offset: 0x00098B8C
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.glyphManager != null && this.glyphManager.OnMouseMove(e))
			{
				return;
			}
			base.OnMouseMove(e);
			if (this.mouseDragStart != ComponentTray.InvalidPoint)
			{
				if (this.mouseDragEnd != ComponentTray.InvalidPoint)
				{
					this.DrawRubber(this.mouseDragStart, this.mouseDragEnd);
				}
				else
				{
					this.mouseDragEnd = new Point(0, 0);
				}
				this.mouseDragEnd.X = e.X;
				this.mouseDragEnd.Y = e.Y;
				this.DrawRubber(this.mouseDragStart, this.mouseDragEnd);
			}
		}

		/// <summary>Called when the mouse button has been released.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.MouseEventArgs" /> that provides data for the event.</param>
		// Token: 0x06001A6D RID: 6765 RVA: 0x0009AA30 File Offset: 0x00098C30
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (this.glyphManager != null && this.glyphManager.OnMouseUp(e))
			{
				return;
			}
			if (this.mouseDragStart != ComponentTray.InvalidPoint && e.Button == MouseButtons.Left)
			{
				base.Capture = false;
				Cursor.Clip = Rectangle.Empty;
				object[] array;
				if (this.mouseDragEnd != ComponentTray.InvalidPoint)
				{
					this.DrawRubber(this.mouseDragStart, this.mouseDragEnd);
					array = this.GetComponentsInRect(new Rectangle
					{
						X = Math.Min(this.mouseDragStart.X, e.X),
						Y = Math.Min(this.mouseDragStart.Y, e.Y),
						Width = Math.Abs(e.X - this.mouseDragStart.X),
						Height = Math.Abs(e.Y - this.mouseDragStart.Y)
					});
					this.mouseDragEnd = ComponentTray.InvalidPoint;
				}
				else
				{
					array = new object[0];
				}
				if (array.Length == 0)
				{
					array = new object[] { this.mainDesigner.Component };
				}
				try
				{
					ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
					bool enabled = CompModSwitches.CommonDesignerServices.Enabled;
					if (selectionService != null)
					{
						selectionService.SetSelectedComponents(array);
					}
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsCriticalException(ex))
					{
						throw;
					}
				}
				this.mouseDragStart = ComponentTray.InvalidPoint;
			}
			base.OnMouseUp(e);
		}

		/// <summary>Called when the view for the component tray should be refreshed.</summary>
		/// <param name="pe">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> that provides data for the event.</param>
		// Token: 0x06001A6E RID: 6766 RVA: 0x0009ABC4 File Offset: 0x00098DC4
		protected override void OnPaint(PaintEventArgs pe)
		{
			if (this.fResetAmbient)
			{
				this.fResetAmbient = false;
				IUIService iuiservice = (IUIService)this.GetService(typeof(IUIService));
				if (iuiservice != null)
				{
					Color color;
					if (iuiservice.Styles["ArtboardBackground"] is Color)
					{
						color = (Color)iuiservice.Styles["ArtboardBackground"];
					}
					else if (iuiservice.Styles["VsColorDesignerTray"] is Color)
					{
						color = (Color)iuiservice.Styles["VsColorDesignerTray"];
					}
					else if (iuiservice.Styles["HighlightColor"] is Color)
					{
						color = (Color)iuiservice.Styles["HighlightColor"];
					}
					else
					{
						color = SystemColors.Info;
					}
					this.BackColor = color;
					this.Font = (Font)iuiservice.Styles["DialogFont"];
				}
			}
			base.OnPaint(pe);
			Graphics graphics = pe.Graphics;
			if (this.selectedObjects != null)
			{
				bool flag = true;
				foreach (object obj in this.selectedObjects)
				{
					Control controlForComponent = ((IOleDragClient)this).GetControlForComponent(obj);
					if (controlForComponent != null && controlForComponent.Visible)
					{
						Rectangle bounds = controlForComponent.Bounds;
						NoResizeHandleGlyph noResizeHandleGlyph = new NoResizeHandleGlyph(bounds, SelectionRules.None, flag, null);
						DesignerUtils.DrawSelectionBorder(graphics, DesignerUtils.GetBoundsForNoResizeSelectionType(bounds, SelectionBorderGlyphType.Top));
						DesignerUtils.DrawSelectionBorder(graphics, DesignerUtils.GetBoundsForNoResizeSelectionType(bounds, SelectionBorderGlyphType.Bottom));
						DesignerUtils.DrawSelectionBorder(graphics, DesignerUtils.GetBoundsForNoResizeSelectionType(bounds, SelectionBorderGlyphType.Left));
						DesignerUtils.DrawSelectionBorder(graphics, DesignerUtils.GetBoundsForNoResizeSelectionType(bounds, SelectionBorderGlyphType.Right));
						DesignerUtils.DrawNoResizeHandle(graphics, noResizeHandleGlyph.Bounds, flag, noResizeHandleGlyph);
					}
					flag = false;
				}
			}
			if (this.glyphManager != null)
			{
				this.glyphManager.OnPaintGlyphs(pe);
			}
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x0009ADA4 File Offset: 0x00098FA4
		private void OnSelectionChanged(object sender, EventArgs e)
		{
			this.selectedObjects = ((ISelectionService)sender).GetSelectedComponents();
			object primarySelection = ((ISelectionService)sender).PrimarySelection;
			base.Invalidate();
			foreach (object obj in this.selectedObjects)
			{
				IComponent component = obj as IComponent;
				if (component != null)
				{
					Control control = ComponentTray.TrayControl.FromComponent(component);
					if (control != null)
					{
						UnsafeNativeMethods.NotifyWinEvent(32775, new HandleRef(control, control.Handle), -4, 0);
					}
				}
			}
			IComponent component2 = primarySelection as IComponent;
			if (component2 != null)
			{
				Control control2 = ComponentTray.TrayControl.FromComponent(component2);
				if (control2 != null && base.IsHandleCreated)
				{
					base.ScrollControlIntoView(control2);
					UnsafeNativeMethods.NotifyWinEvent(32773, new HandleRef(control2, control2.Handle), -4, 0);
				}
				if (this.glyphManager != null)
				{
					this.glyphManager.SelectionGlyphs.Clear();
					IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
					foreach (object obj2 in this.selectedObjects)
					{
						IComponent component3 = obj2 as IComponent;
						if (component3 != null && !(designerHost.GetDesigner(component3) is ControlDesigner))
						{
							GlyphCollection glyphsForComponent = this.glyphManager.GetGlyphsForComponent(component3);
							if (glyphsForComponent != null && glyphsForComponent.Count > 0)
							{
								this.SelectionGlyphs.AddRange(glyphsForComponent);
							}
						}
					}
				}
			}
		}

		/// <summary>Called to set the mouse cursor.</summary>
		// Token: 0x06001A70 RID: 6768 RVA: 0x0009AF4C File Offset: 0x0009914C
		protected virtual void OnSetCursor()
		{
			if (this.toolboxService == null)
			{
				this.toolboxService = (IToolboxService)this.GetService(typeof(IToolboxService));
			}
			if (this.toolboxService == null || !this.toolboxService.SetCursor())
			{
				Cursor.Current = Cursors.Default;
			}
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x0009AF9B File Offset: 0x0009919B
		private void OnSystemSettingChanged(object sender, EventArgs e)
		{
			if (base.IsHandleCreated)
			{
				this.fResetAmbient = true;
				this.ResetTrayControls();
				base.BeginInvoke(new ComponentTray.AsyncInvokeHandler(base.Invalidate), new object[] { true });
			}
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x0009AF9B File Offset: 0x0009919B
		private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
		{
			if (base.IsHandleCreated)
			{
				this.fResetAmbient = true;
				this.ResetTrayControls();
				base.BeginInvoke(new ComponentTray.AsyncInvokeHandler(base.Invalidate), new object[] { true });
			}
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x0009AFD4 File Offset: 0x000991D4
		private void PositionControl(ComponentTray.TrayControl c)
		{
			if (!this.autoArrange)
			{
				if (!(this.mouseDropLocation != ComponentTray.InvalidPoint))
				{
					Control control = null;
					if (this.controls.Count > 1)
					{
						int num = this.controls.IndexOf(c);
						if (num >= 1)
						{
							control = (Control)this.controls[num - 1];
						}
					}
					this.PositionInNextAutoSlot(c, control, true);
					return;
				}
				if (!c.Location.Equals(this.mouseDropLocation))
				{
					c.Location = this.mouseDropLocation;
					return;
				}
			}
			else
			{
				if (this.mouseDropLocation != ComponentTray.InvalidPoint)
				{
					this.RearrangeInAutoSlots(c, this.mouseDropLocation);
					return;
				}
				Control control2 = null;
				if (this.controls.Count > 1)
				{
					int num2 = this.controls.IndexOf(c);
					if (num2 >= 1)
					{
						control2 = (Control)this.controls[num2 - 1];
					}
				}
				this.PositionInNextAutoSlot(c, control2, true);
			}
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x0009B0D4 File Offset: 0x000992D4
		private bool PositionInNextAutoSlot(ComponentTray.TrayControl c, Control prevCtl, bool dirtyDesigner)
		{
			if (this.whiteSpace.IsEmpty)
			{
				this.whiteSpace = new Point(this.selectionUISvc.GetAdornmentDimensions(AdornmentType.GrabHandle));
				this.whiteSpace.X = this.whiteSpace.X * 2 + 3;
				this.whiteSpace.Y = this.whiteSpace.Y * 2 + 3;
			}
			if (prevCtl == null)
			{
				Rectangle displayRectangle = this.DisplayRectangle;
				Point point = new Point(displayRectangle.X + this.whiteSpace.X, displayRectangle.Y + this.whiteSpace.Y);
				if (!c.Location.Equals(point))
				{
					c.Location = point;
					if (dirtyDesigner)
					{
						IComponent component = c.Component;
						PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(component)["TrayLocation"];
						if (propertyDescriptor != null)
						{
							Point autoScrollPosition = base.AutoScrollPosition;
							point = new Point(point.X - autoScrollPosition.X, point.Y - autoScrollPosition.Y);
							propertyDescriptor.SetValue(component, point);
						}
					}
					else
					{
						c.Location = point;
					}
					return true;
				}
			}
			else
			{
				Rectangle bounds = prevCtl.Bounds;
				Point point2 = new Point(bounds.X + bounds.Width + this.whiteSpace.X, bounds.Y);
				if (point2.X + c.Size.Width > base.Size.Width)
				{
					point2.X = this.whiteSpace.X;
					point2.Y += bounds.Height + this.whiteSpace.Y;
				}
				if (!c.Location.Equals(point2))
				{
					if (dirtyDesigner)
					{
						IComponent component2 = c.Component;
						PropertyDescriptor propertyDescriptor2 = TypeDescriptor.GetProperties(component2)["TrayLocation"];
						if (propertyDescriptor2 != null)
						{
							Point autoScrollPosition2 = base.AutoScrollPosition;
							point2 = new Point(point2.X - autoScrollPosition2.X, point2.Y - autoScrollPosition2.Y);
							propertyDescriptor2.SetValue(component2, point2);
						}
					}
					else
					{
						c.Location = point2;
					}
					return true;
				}
			}
			return false;
		}

		/// <summary>Removes the specified component from the tray.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> to remove from the tray.</param>
		// Token: 0x06001A75 RID: 6773 RVA: 0x0009B314 File Offset: 0x00099514
		public virtual void RemoveComponent(IComponent component)
		{
			ComponentTray.TrayControl trayControl = ComponentTray.TrayControl.FromComponent(component);
			if (trayControl != null)
			{
				try
				{
					InheritanceAttribute inheritanceAttribute = trayControl.InheritanceAttribute;
					if (inheritanceAttribute.InheritanceLevel != InheritanceLevel.NotInherited && this.inheritanceUI != null)
					{
						this.inheritanceUI.RemoveInheritedControl(trayControl);
					}
					if (this.controls != null)
					{
						int num = this.controls.IndexOf(trayControl);
						if (num != -1)
						{
							this.controls.RemoveAt(num);
						}
					}
				}
				finally
				{
					trayControl.Dispose();
				}
			}
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x0009B390 File Offset: 0x00099590
		private void ResetTrayControls()
		{
			Control.ControlCollection controlCollection = base.Controls;
			if (controlCollection == null)
			{
				return;
			}
			for (int i = 0; i < controlCollection.Count; i++)
			{
				ComponentTray.TrayControl trayControl = controlCollection[i] as ComponentTray.TrayControl;
				if (trayControl != null)
				{
					trayControl.fRecompute = true;
				}
			}
		}

		/// <summary>Sets the location of the specified component to the specified location.</summary>
		/// <param name="receiver">The <see cref="T:System.ComponentModel.IComponent" /> to set the location of.</param>
		/// <param name="location">A <see cref="T:System.Drawing.Point" /> indicating the new location for the specified component.</param>
		// Token: 0x06001A77 RID: 6775 RVA: 0x0009B3D0 File Offset: 0x000995D0
		public void SetLocation(IComponent receiver, Point location)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (designerHost != null && designerHost.Loading)
			{
				this.SetTrayLocation(receiver, location);
				return;
			}
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(receiver.GetType())["Location"];
			if (propertyDescriptor != null)
			{
				propertyDescriptor.SetValue(receiver, location);
				return;
			}
			this.SetTrayLocation(receiver, location);
		}

		/// <summary>Sets the value of the <see langword="Location" /> extender property.</summary>
		/// <param name="receiver">The <see cref="T:System.ComponentModel.IComponent" /> that receives the location extender property.</param>
		/// <param name="location">A <see cref="T:System.Drawing.Point" /> representing the location of <paramref name="receiver" />.</param>
		// Token: 0x06001A78 RID: 6776 RVA: 0x0009B438 File Offset: 0x00099638
		public void SetTrayLocation(IComponent receiver, Point location)
		{
			ComponentTray.TrayControl trayControl = ComponentTray.TrayControl.FromComponent(receiver);
			if (trayControl == null)
			{
				return;
			}
			if (trayControl.Parent == this)
			{
				Point autoScrollPosition = base.AutoScrollPosition;
				location = new Point(location.X + autoScrollPosition.X, location.Y + autoScrollPosition.Y);
				if (trayControl.Visible)
				{
					this.RearrangeInAutoSlots(trayControl, location);
					return;
				}
			}
			else if (!trayControl.Location.Equals(location))
			{
				trayControl.Location = location;
				trayControl.Positioned = true;
			}
		}

		/// <summary>Processes Windows messages.</summary>
		/// <param name="m">The <see cref="T:System.Windows.Forms.Message" /> to process.</param>
		// Token: 0x06001A79 RID: 6777 RVA: 0x0009B4C0 File Offset: 0x000996C0
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 123)
			{
				if (msg == 31)
				{
					this.OnLostCapture();
					return;
				}
				if (msg == 32)
				{
					this.OnSetCursor();
					return;
				}
				if (msg == 123)
				{
					int num = NativeMethods.Util.SignedLOWORD((int)(long)m.LParam);
					int num2 = NativeMethods.Util.SignedHIWORD((int)(long)m.LParam);
					if (num == -1 && num2 == -1)
					{
						Point mousePosition = Control.MousePosition;
						num = mousePosition.X;
						num2 = mousePosition.Y;
					}
					this.OnContextMenu(num, num2, true);
					return;
				}
			}
			else
			{
				if (msg == 125)
				{
					base.Invalidate();
					return;
				}
				if (msg == 132)
				{
					if (this.glyphManager != null)
					{
						Point point = new Point((int)((short)NativeMethods.Util.LOWORD((int)(long)m.LParam)), (int)((short)NativeMethods.Util.HIWORD((int)(long)m.LParam)));
						NativeMethods.POINT point2 = new NativeMethods.POINT();
						point2.x = 0;
						point2.y = 0;
						NativeMethods.MapWindowPoints(IntPtr.Zero, base.Handle, point2, 1);
						point.Offset(point2.x, point2.y);
						this.glyphManager.GetHitTest(point);
					}
					base.WndProc(ref m);
					return;
				}
				if (msg - 276 <= 1)
				{
					base.WndProc(ref m);
					if (this.selectionUISvc != null)
					{
						this.selectionUISvc.SyncSelection();
					}
					return;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001A7A RID: 6778 RVA: 0x00003B0F File Offset: 0x00001D0F
		bool IOleDragClient.CanModifyComponents
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001A7B RID: 6779 RVA: 0x0009B618 File Offset: 0x00099818
		IComponent IOleDragClient.Component
		{
			get
			{
				return this.mainDesigner.Component;
			}
		}

		// Token: 0x06001A7C RID: 6780 RVA: 0x0009B628 File Offset: 0x00099828
		bool IOleDragClient.AddComponent(IComponent component, string name, bool firstAdd)
		{
			IOleDragClient oleDragClient = this.mainDesigner as IOleDragClient;
			if (oleDragClient != null)
			{
				try
				{
					oleDragClient.AddComponent(component, name, firstAdd);
					this.PositionControl(ComponentTray.TrayControl.FromComponent(component));
					this.mouseDropLocation = ComponentTray.InvalidPoint;
					return true;
				}
				catch
				{
					return false;
				}
			}
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			try
			{
				if (designerHost != null && designerHost.Container != null)
				{
					if (designerHost.Container.Components[name] != null)
					{
						name = null;
					}
					designerHost.Container.Add(component, name);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x0009B6D8 File Offset: 0x000998D8
		Control IOleDragClient.GetControlForComponent(object component)
		{
			IComponent component2 = component as IComponent;
			if (component2 != null)
			{
				return ComponentTray.TrayControl.FromComponent(component2);
			}
			return null;
		}

		// Token: 0x06001A7E RID: 6782 RVA: 0x0000CA50 File Offset: 0x0000AC50
		Control IOleDragClient.GetDesignerControl()
		{
			return this;
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x00003B0F File Offset: 0x00001D0F
		bool IOleDragClient.IsDropOk(IComponent component)
		{
			return true;
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x0009B6F8 File Offset: 0x000998F8
		bool ISelectionUIHandler.BeginDrag(object[] components, SelectionRules rules, int initialX, int initialY)
		{
			if (this.TabOrderActive)
			{
				return false;
			}
			bool flag = this.DragHandler.BeginDrag(components, rules, initialX, initialY);
			return (!flag || this.GetOleDragHandler().DoBeginDrag(components, rules, initialX, initialY)) && flag;
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x0009B738 File Offset: 0x00099938
		void ISelectionUIHandler.DragMoved(object[] components, Rectangle offset)
		{
			this.DragHandler.DragMoved(components, offset);
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x0009B748 File Offset: 0x00099948
		void ISelectionUIHandler.EndDrag(object[] components, bool cancel)
		{
			this.DragHandler.EndDrag(components, cancel);
			this.GetOleDragHandler().DoEndDrag(components, cancel);
			if (!this.autoScrollPosBeforeDragging.IsEmpty)
			{
				foreach (IComponent component in components)
				{
					ComponentTray.TrayControl trayControl = ComponentTray.TrayControl.FromComponent(component);
					if (trayControl != null)
					{
						this.SetTrayLocation(component, new Point(trayControl.Location.X - this.autoScrollPosBeforeDragging.X, trayControl.Location.Y - this.autoScrollPosBeforeDragging.Y));
					}
				}
				base.AutoScrollPosition = new Point(-this.autoScrollPosBeforeDragging.X, -this.autoScrollPosBeforeDragging.Y);
			}
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x0009B807 File Offset: 0x00099A07
		Rectangle ISelectionUIHandler.GetComponentBounds(object component)
		{
			return Rectangle.Empty;
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x0009B80E File Offset: 0x00099A0E
		SelectionRules ISelectionUIHandler.GetComponentRules(object component)
		{
			return SelectionRules.Moveable | SelectionRules.Visible;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x0009B815 File Offset: 0x00099A15
		Rectangle ISelectionUIHandler.GetSelectionClipRect(object component)
		{
			if (base.IsHandleCreated)
			{
				return base.RectangleToScreen(base.ClientRectangle);
			}
			return Rectangle.Empty;
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x0009B831 File Offset: 0x00099A31
		void ISelectionUIHandler.OleDragEnter(DragEventArgs de)
		{
			this.GetOleDragHandler().DoOleDragEnter(de);
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x0009B83F File Offset: 0x00099A3F
		void ISelectionUIHandler.OleDragDrop(DragEventArgs de)
		{
			this.GetOleDragHandler().DoOleDragDrop(de);
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x0009B84D File Offset: 0x00099A4D
		void ISelectionUIHandler.OleDragOver(DragEventArgs de)
		{
			this.GetOleDragHandler().DoOleDragOver(de);
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x0009B85B File Offset: 0x00099A5B
		void ISelectionUIHandler.OleDragLeave()
		{
			this.GetOleDragHandler().DoOleDragLeave();
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x0009B868 File Offset: 0x00099A68
		void ISelectionUIHandler.OnSelectionDoubleClick(IComponent component)
		{
			if (!this.TabOrderActive)
			{
				ComponentTray.TrayControl trayControl = ((IOleDragClient)this).GetControlForComponent(component) as ComponentTray.TrayControl;
				if (trayControl != null)
				{
					trayControl.ViewDefaultEvent(component);
				}
			}
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x0009B894 File Offset: 0x00099A94
		bool ISelectionUIHandler.QueryBeginDrag(object[] components, SelectionRules rules, int initialX, int initialY)
		{
			return this.DragHandler.QueryBeginDrag(components, rules, initialX, initialY);
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x0009B8A8 File Offset: 0x00099AA8
		internal void RearrangeInAutoSlots(Control c, Point pos)
		{
			ComponentTray.TrayControl trayControl = (ComponentTray.TrayControl)c;
			trayControl.Positioned = true;
			trayControl.Location = pos;
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x0009B8CC File Offset: 0x00099ACC
		void ISelectionUIHandler.ShowContextMenu(IComponent component)
		{
			Point mousePosition = Control.MousePosition;
			this.OnContextMenu(mousePosition.X, mousePosition.Y, true);
		}

		// Token: 0x040015DB RID: 5595
		private static readonly Point InvalidPoint = new Point(int.MinValue, int.MinValue);

		// Token: 0x040015DC RID: 5596
		private IServiceProvider serviceProvider;

		// Token: 0x040015DD RID: 5597
		private Point whiteSpace = Point.Empty;

		// Token: 0x040015DE RID: 5598
		private Size grabHandle = Size.Empty;

		// Token: 0x040015DF RID: 5599
		private ArrayList controls;

		// Token: 0x040015E0 RID: 5600
		private SelectionUIHandler dragHandler;

		// Token: 0x040015E1 RID: 5601
		private ISelectionUIService selectionUISvc;

		// Token: 0x040015E2 RID: 5602
		private IToolboxService toolboxService;

		// Token: 0x040015E3 RID: 5603
		internal OleDragDropHandler oleDragDropHandler;

		// Token: 0x040015E4 RID: 5604
		private IDesigner mainDesigner;

		// Token: 0x040015E5 RID: 5605
		private IEventHandlerService eventHandlerService;

		// Token: 0x040015E6 RID: 5606
		private bool queriedTabOrder;

		// Token: 0x040015E7 RID: 5607
		private MenuCommand tabOrderCommand;

		// Token: 0x040015E8 RID: 5608
		private ICollection selectedObjects;

		// Token: 0x040015E9 RID: 5609
		private IMenuCommandService menuCommandService;

		// Token: 0x040015EA RID: 5610
		private CommandSet privateCommandSet;

		// Token: 0x040015EB RID: 5611
		private InheritanceUI inheritanceUI;

		// Token: 0x040015EC RID: 5612
		private Point mouseDragStart = ComponentTray.InvalidPoint;

		// Token: 0x040015ED RID: 5613
		private Point mouseDragEnd = ComponentTray.InvalidPoint;

		// Token: 0x040015EE RID: 5614
		private Rectangle mouseDragWorkspace = Rectangle.Empty;

		// Token: 0x040015EF RID: 5615
		private ToolboxItem mouseDragTool;

		// Token: 0x040015F0 RID: 5616
		private Point mouseDropLocation = ComponentTray.InvalidPoint;

		// Token: 0x040015F1 RID: 5617
		private bool showLargeIcons;

		// Token: 0x040015F2 RID: 5618
		private bool autoArrange;

		// Token: 0x040015F3 RID: 5619
		private Point autoScrollPosBeforeDragging = Point.Empty;

		// Token: 0x040015F4 RID: 5620
		private MenuCommand menucmdArrangeIcons;

		// Token: 0x040015F5 RID: 5621
		private MenuCommand menucmdLineupIcons;

		// Token: 0x040015F6 RID: 5622
		private MenuCommand menucmdLargeIcons;

		// Token: 0x040015F7 RID: 5623
		private bool fResetAmbient;

		// Token: 0x040015F8 RID: 5624
		private ComponentTray.ComponentTrayGlyphManager glyphManager;

		// Token: 0x02000537 RID: 1335
		// (Invoke) Token: 0x06003088 RID: 12424
		private delegate void AsyncInvokeHandler(bool children);

		// Token: 0x02000538 RID: 1336
		private class ComponentTrayGlyphManager
		{
			// Token: 0x0600308B RID: 12427 RVA: 0x0010A800 File Offset: 0x00108A00
			public ComponentTrayGlyphManager(ISelectionService selSvc, BehaviorService behaviorSvc)
			{
				this.selSvc = selSvc;
				this.behaviorSvc = behaviorSvc;
				this.traySelectionAdorner = new Adorner();
			}

			// Token: 0x17000967 RID: 2407
			// (get) Token: 0x0600308C RID: 12428 RVA: 0x0010A821 File Offset: 0x00108A21
			public GlyphCollection SelectionGlyphs
			{
				get
				{
					return this.traySelectionAdorner.Glyphs;
				}
			}

			// Token: 0x0600308D RID: 12429 RVA: 0x0010A82E File Offset: 0x00108A2E
			public void Dispose()
			{
				if (this.traySelectionAdorner != null)
				{
					this.traySelectionAdorner.Glyphs.Clear();
					this.traySelectionAdorner = null;
				}
			}

			// Token: 0x0600308E RID: 12430 RVA: 0x0010A850 File Offset: 0x00108A50
			public GlyphCollection GetGlyphsForComponent(IComponent comp)
			{
				GlyphCollection glyphCollection = new GlyphCollection();
				if (this.behaviorSvc != null && comp != null && this.behaviorSvc.DesignerActionUI != null)
				{
					Glyph designerActionGlyph = this.behaviorSvc.DesignerActionUI.GetDesignerActionGlyph(comp);
					if (designerActionGlyph != null)
					{
						glyphCollection.Add(designerActionGlyph);
					}
				}
				return glyphCollection;
			}

			// Token: 0x0600308F RID: 12431 RVA: 0x0010A89C File Offset: 0x00108A9C
			public Cursor GetHitTest(Point p)
			{
				for (int i = 0; i < this.traySelectionAdorner.Glyphs.Count; i++)
				{
					Cursor hitTest = this.traySelectionAdorner.Glyphs[i].GetHitTest(p);
					if (hitTest != null)
					{
						this.hitTestedGlyph = this.traySelectionAdorner.Glyphs[i];
						return hitTest;
					}
				}
				this.hitTestedGlyph = null;
				return null;
			}

			// Token: 0x06003090 RID: 12432 RVA: 0x0010A908 File Offset: 0x00108B08
			public bool OnMouseDoubleClick(MouseEventArgs e)
			{
				return this.hitTestedGlyph != null && this.hitTestedGlyph.Behavior != null && this.hitTestedGlyph.Behavior.OnMouseDoubleClick(this.hitTestedGlyph, e.Button, new Point(e.X, e.Y));
			}

			// Token: 0x06003091 RID: 12433 RVA: 0x0010A95C File Offset: 0x00108B5C
			public bool OnMouseDown(MouseEventArgs e)
			{
				return this.hitTestedGlyph != null && this.hitTestedGlyph.Behavior != null && this.hitTestedGlyph.Behavior.OnMouseDown(this.hitTestedGlyph, e.Button, new Point(e.X, e.Y));
			}

			// Token: 0x06003092 RID: 12434 RVA: 0x0010A9B0 File Offset: 0x00108BB0
			public bool OnMouseMove(MouseEventArgs e)
			{
				return this.hitTestedGlyph != null && this.hitTestedGlyph.Behavior != null && this.hitTestedGlyph.Behavior.OnMouseMove(this.hitTestedGlyph, e.Button, new Point(e.X, e.Y));
			}

			// Token: 0x06003093 RID: 12435 RVA: 0x0010AA01 File Offset: 0x00108C01
			public bool OnMouseUp(MouseEventArgs e)
			{
				return this.hitTestedGlyph != null && this.hitTestedGlyph.Behavior != null && this.hitTestedGlyph.Behavior.OnMouseUp(this.hitTestedGlyph, e.Button);
			}

			// Token: 0x06003094 RID: 12436 RVA: 0x0010AA38 File Offset: 0x00108C38
			public void OnPaintGlyphs(PaintEventArgs pe)
			{
				foreach (object obj in this.traySelectionAdorner.Glyphs)
				{
					Glyph glyph = (Glyph)obj;
					glyph.Paint(pe);
				}
			}

			// Token: 0x06003095 RID: 12437 RVA: 0x0010AA98 File Offset: 0x00108C98
			public void UpdateLocation(ComponentTray.TrayControl trayControl)
			{
				foreach (object obj in this.traySelectionAdorner.Glyphs)
				{
					Glyph glyph = (Glyph)obj;
					DesignerActionGlyph designerActionGlyph = glyph as DesignerActionGlyph;
					if (designerActionGlyph != null && ((DesignerActionBehavior)designerActionGlyph.Behavior).RelatedComponent.Equals(trayControl.Component))
					{
						designerActionGlyph.UpdateAlternativeBounds(trayControl.Bounds);
					}
				}
			}

			// Token: 0x040020F1 RID: 8433
			private Adorner traySelectionAdorner;

			// Token: 0x040020F2 RID: 8434
			private Glyph hitTestedGlyph;

			// Token: 0x040020F3 RID: 8435
			private ISelectionService selSvc;

			// Token: 0x040020F4 RID: 8436
			private BehaviorService behaviorSvc;
		}

		// Token: 0x02000539 RID: 1337
		private class TrayOleDragDropHandler : OleDragDropHandler
		{
			// Token: 0x06003096 RID: 12438 RVA: 0x0010AB24 File Offset: 0x00108D24
			public TrayOleDragDropHandler(SelectionUIHandler selectionHandler, IServiceProvider serviceProvider, IOleDragClient client)
				: base(selectionHandler, serviceProvider, client)
			{
			}

			// Token: 0x06003097 RID: 12439 RVA: 0x0010AB30 File Offset: 0x00108D30
			protected override bool CanDropDataObject(IDataObject dataObj)
			{
				ICollection collection = null;
				if (dataObj != null)
				{
					OleDragDropHandler.ComponentDataObjectWrapper componentDataObjectWrapper = dataObj as OleDragDropHandler.ComponentDataObjectWrapper;
					if (componentDataObjectWrapper != null)
					{
						OleDragDropHandler.ComponentDataObject innerData = componentDataObjectWrapper.InnerData;
						collection = innerData.Components;
					}
					else
					{
						try
						{
							object data = dataObj.GetData(OleDragDropHandler.DataFormat, true);
							if (data == null)
							{
								return false;
							}
							IDesignerSerializationService designerSerializationService = (IDesignerSerializationService)base.GetService(typeof(IDesignerSerializationService));
							if (designerSerializationService == null)
							{
								return false;
							}
							collection = designerSerializationService.Deserialize(data);
						}
						catch (Exception ex)
						{
							if (ClientUtils.IsCriticalException(ex))
							{
								throw;
							}
						}
					}
				}
				if (collection != null && collection.Count > 0)
				{
					foreach (object obj in collection)
					{
						if (!(obj is Point) && (obj is Control || !(obj is IComponent)))
						{
							return false;
						}
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x0200053A RID: 1338
		internal class AutoArrangeComparer : IComparer
		{
			// Token: 0x06003098 RID: 12440 RVA: 0x0010AC30 File Offset: 0x00108E30
			int IComparer.Compare(object o1, object o2)
			{
				Point location = ((Control)o1).Location;
				Point location2 = ((Control)o2).Location;
				int num = ((Control)o1).Height / 2;
				if (location.X == location2.X && location.Y == location2.Y)
				{
					return 0;
				}
				if (location.Y + num <= location2.Y)
				{
					return -1;
				}
				if (location2.Y + num <= location.Y)
				{
					return 1;
				}
				if (location.X > location2.X)
				{
					return 1;
				}
				return -1;
			}
		}

		// Token: 0x0200053B RID: 1339
		internal class TrayControl : Control
		{
			// Token: 0x0600309A RID: 12442 RVA: 0x0010ACC0 File Offset: 0x00108EC0
			public TrayControl(ComponentTray tray, IComponent component)
			{
				this.tray = tray;
				this.component = component;
				base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
				base.SetStyle(ControlStyles.Selectable, false);
				this.borderWidth = SystemInformation.BorderSize.Width;
				this.UpdateIconInfo();
				IComponentChangeService componentChangeService = (IComponentChangeService)tray.GetService(typeof(IComponentChangeService));
				bool enabled = CompModSwitches.CommonDesignerServices.Enabled;
				if (componentChangeService != null)
				{
					componentChangeService.ComponentRename += this.OnComponentRename;
				}
				ISite site = component.Site;
				string text = null;
				if (site != null)
				{
					text = site.Name;
					IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
					if (dictionaryService != null)
					{
						dictionaryService.SetValue(base.GetType(), this);
					}
				}
				if (text == null)
				{
					text = component.GetType().Name;
				}
				this.Text = text;
				this.inheritanceAttribute = (InheritanceAttribute)TypeDescriptor.GetAttributes(component)[typeof(InheritanceAttribute)];
				base.TabStop = false;
			}

			// Token: 0x17000968 RID: 2408
			// (get) Token: 0x0600309B RID: 12443 RVA: 0x0010ADCC File Offset: 0x00108FCC
			public IComponent Component
			{
				get
				{
					return this.component;
				}
			}

			// Token: 0x17000969 RID: 2409
			// (get) Token: 0x0600309C RID: 12444 RVA: 0x0010ADD4 File Offset: 0x00108FD4
			public override Font Font
			{
				get
				{
					return this.tray.Font;
				}
			}

			// Token: 0x1700096A RID: 2410
			// (get) Token: 0x0600309D RID: 12445 RVA: 0x0010ADE1 File Offset: 0x00108FE1
			public InheritanceAttribute InheritanceAttribute
			{
				get
				{
					return this.inheritanceAttribute;
				}
			}

			// Token: 0x1700096B RID: 2411
			// (get) Token: 0x0600309E RID: 12446 RVA: 0x0010ADE9 File Offset: 0x00108FE9
			// (set) Token: 0x0600309F RID: 12447 RVA: 0x0010ADF1 File Offset: 0x00108FF1
			public bool Positioned
			{
				get
				{
					return this.positioned;
				}
				set
				{
					this.positioned = value;
				}
			}

			// Token: 0x060030A0 RID: 12448 RVA: 0x0010ADFC File Offset: 0x00108FFC
			private void AdjustSize(bool autoArrange)
			{
				using (Graphics graphics = base.CreateGraphics())
				{
					Size size = Size.Ceiling(graphics.MeasureString(this.Text, this.Font));
					Rectangle bounds = base.Bounds;
					if (this.tray.ShowLargeIcons)
					{
						bounds.Width = Math.Max(this.cxIcon, size.Width) + 4 * this.borderWidth + 10;
						bounds.Height = this.cyIcon + 10 + size.Height + 4 * this.borderWidth;
					}
					else
					{
						bounds.Width = this.cxIcon + size.Width + 4 * this.borderWidth + 10;
						bounds.Height = Math.Max(this.cyIcon, size.Height) + 4 * this.borderWidth;
					}
					base.Bounds = bounds;
					base.Invalidate();
				}
				if (this.tray.glyphManager != null)
				{
					this.tray.glyphManager.UpdateLocation(this);
				}
			}

			// Token: 0x060030A1 RID: 12449 RVA: 0x0010AF10 File Offset: 0x00109110
			protected override AccessibleObject CreateAccessibilityInstance()
			{
				return new ComponentTray.TrayControl.TrayControlAccessibleObject(this, this.tray);
			}

			// Token: 0x060030A2 RID: 12450 RVA: 0x0010AF20 File Offset: 0x00109120
			protected override void Dispose(bool disposing)
			{
				if (disposing)
				{
					ISite site = this.component.Site;
					if (site != null)
					{
						IComponentChangeService componentChangeService = (IComponentChangeService)site.GetService(typeof(IComponentChangeService));
						bool enabled = CompModSwitches.CommonDesignerServices.Enabled;
						if (componentChangeService != null)
						{
							componentChangeService.ComponentRename -= this.OnComponentRename;
						}
						IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
						bool enabled2 = CompModSwitches.CommonDesignerServices.Enabled;
						if (dictionaryService != null)
						{
							dictionaryService.SetValue(typeof(ComponentTray.TrayControl), null);
						}
					}
				}
				base.Dispose(disposing);
			}

			// Token: 0x060030A3 RID: 12451 RVA: 0x0010AFB4 File Offset: 0x001091B4
			public static ComponentTray.TrayControl FromComponent(IComponent component)
			{
				ComponentTray.TrayControl trayControl = null;
				if (component == null)
				{
					return null;
				}
				ISite site = component.Site;
				if (site != null)
				{
					IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
					bool enabled = CompModSwitches.CommonDesignerServices.Enabled;
					if (dictionaryService != null)
					{
						trayControl = (ComponentTray.TrayControl)dictionaryService.GetValue(typeof(ComponentTray.TrayControl));
					}
				}
				return trayControl;
			}

			// Token: 0x060030A4 RID: 12452 RVA: 0x0010B00D File Offset: 0x0010920D
			private void OnComponentRename(object sender, ComponentRenameEventArgs e)
			{
				if (e.Component == this.component)
				{
					this.Text = e.NewName;
					this.AdjustSize(true);
				}
			}

			// Token: 0x060030A5 RID: 12453 RVA: 0x0010B030 File Offset: 0x00109230
			protected override void OnHandleCreated(EventArgs e)
			{
				base.OnHandleCreated(e);
				this.AdjustSize(false);
			}

			// Token: 0x060030A6 RID: 12454 RVA: 0x0010B040 File Offset: 0x00109240
			protected override void OnDoubleClick(EventArgs e)
			{
				base.OnDoubleClick(e);
				if (!this.tray.TabOrderActive)
				{
					IDesignerHost designerHost = (IDesignerHost)this.tray.GetService(typeof(IDesignerHost));
					if (designerHost != null)
					{
						this.mouseDragLast = ComponentTray.InvalidPoint;
						base.Capture = false;
						IDesigner designer = designerHost.GetDesigner(this.component);
						if (designer == null)
						{
							this.ViewDefaultEvent(this.component);
							return;
						}
						designer.DoDefaultAction();
					}
				}
			}

			// Token: 0x060030A7 RID: 12455 RVA: 0x0010B0B4 File Offset: 0x001092B4
			private void OnEndDrag(bool cancel)
			{
				this.mouseDragLast = ComponentTray.InvalidPoint;
				if (!this.mouseDragMoved)
				{
					if (this.ctrlSelect)
					{
						ISelectionService selectionService = (ISelectionService)this.tray.GetService(typeof(ISelectionService));
						if (selectionService != null)
						{
							selectionService.SetSelectedComponents(new object[] { this.Component }, SelectionTypes.Click);
						}
						this.ctrlSelect = false;
					}
					return;
				}
				this.mouseDragMoved = false;
				this.ctrlSelect = false;
				base.Capture = false;
				this.OnSetCursor();
				if (this.tray.selectionUISvc != null && this.tray.selectionUISvc.Dragging)
				{
					this.tray.selectionUISvc.EndDrag(cancel);
				}
			}

			// Token: 0x060030A8 RID: 12456 RVA: 0x0010B164 File Offset: 0x00109364
			protected override void OnMouseDown(MouseEventArgs me)
			{
				base.OnMouseDown(me);
				if (!this.tray.TabOrderActive)
				{
					this.tray.FocusDesigner();
					if (me.Button == MouseButtons.Left)
					{
						base.Capture = true;
						this.mouseDragLast = base.PointToScreen(new Point(me.X, me.Y));
						this.ctrlSelect = NativeMethods.GetKeyState(17) != 0;
						if (!this.ctrlSelect)
						{
							ISelectionService selectionService = (ISelectionService)this.tray.GetService(typeof(ISelectionService));
							bool enabled = CompModSwitches.CommonDesignerServices.Enabled;
							if (selectionService != null)
							{
								selectionService.SetSelectedComponents(new object[] { this.Component }, SelectionTypes.Click);
							}
						}
					}
				}
			}

			// Token: 0x060030A9 RID: 12457 RVA: 0x0010B21C File Offset: 0x0010941C
			protected override void OnMouseMove(MouseEventArgs me)
			{
				base.OnMouseMove(me);
				if (this.mouseDragLast == ComponentTray.InvalidPoint)
				{
					return;
				}
				if (!this.mouseDragMoved)
				{
					Size dragSize = SystemInformation.DragSize;
					Size doubleClickSize = SystemInformation.DoubleClickSize;
					dragSize.Width = Math.Max(dragSize.Width, doubleClickSize.Width);
					dragSize.Height = Math.Max(dragSize.Height, doubleClickSize.Height);
					Point point = base.PointToScreen(new Point(me.X, me.Y));
					if (this.mouseDragLast == ComponentTray.InvalidPoint || (Math.Abs(this.mouseDragLast.X - point.X) < dragSize.Width && Math.Abs(this.mouseDragLast.Y - point.Y) < dragSize.Height))
					{
						return;
					}
					this.mouseDragMoved = true;
					this.ctrlSelect = false;
				}
				try
				{
					ISelectionService selectionService = (ISelectionService)this.tray.GetService(typeof(ISelectionService));
					if (selectionService != null)
					{
						selectionService.SetSelectedComponents(new object[] { this.Component }, SelectionTypes.Click);
					}
					if (this.tray.selectionUISvc != null && this.tray.selectionUISvc.BeginDrag(SelectionRules.Moveable | SelectionRules.Visible, this.mouseDragLast.X, this.mouseDragLast.Y))
					{
						this.OnSetCursor();
					}
				}
				finally
				{
					this.mouseDragMoved = false;
					this.mouseDragLast = ComponentTray.InvalidPoint;
				}
			}

			// Token: 0x060030AA RID: 12458 RVA: 0x0010B3A4 File Offset: 0x001095A4
			protected override void OnMouseUp(MouseEventArgs me)
			{
				base.OnMouseUp(me);
				this.OnEndDrag(false);
			}

			// Token: 0x060030AB RID: 12459 RVA: 0x0010B3B4 File Offset: 0x001095B4
			private void OnContextMenu(int x, int y)
			{
				if (!this.tray.TabOrderActive)
				{
					base.Capture = false;
					ISelectionService selectionService = (ISelectionService)this.tray.GetService(typeof(ISelectionService));
					if (selectionService != null && !selectionService.GetComponentSelected(this.component))
					{
						selectionService.SetSelectedComponents(new object[] { this.component }, SelectionTypes.Replace);
					}
					IMenuCommandService menuService = this.tray.MenuService;
					if (menuService != null)
					{
						base.Capture = false;
						Cursor.Clip = Rectangle.Empty;
						menuService.ShowContextMenu(MenuCommands.TraySelectionMenu, x, y);
					}
				}
			}

			// Token: 0x060030AC RID: 12460 RVA: 0x0010B444 File Offset: 0x00109644
			protected override void OnPaint(PaintEventArgs e)
			{
				if (this.fRecompute)
				{
					this.fRecompute = false;
					this.UpdateIconInfo();
				}
				base.OnPaint(e);
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.X += 5 + this.borderWidth;
				clientRectangle.Y += this.borderWidth;
				clientRectangle.Width -= 2 * this.borderWidth + 5;
				clientRectangle.Height -= 2 * this.borderWidth;
				StringFormat stringFormat = new StringFormat();
				Brush brush = new SolidBrush(this.ForeColor);
				try
				{
					stringFormat.Alignment = StringAlignment.Center;
					if (this.tray.ShowLargeIcons)
					{
						if (this.toolboxBitmap != null)
						{
							int num = clientRectangle.X + (clientRectangle.Width - this.cxIcon) / 2;
							int num2 = clientRectangle.Y + 5;
							e.Graphics.DrawImage(this.toolboxBitmap, new Rectangle(num, num2, this.cxIcon, this.cyIcon));
						}
						clientRectangle.Y += this.cyIcon + 5;
						clientRectangle.Height -= this.cyIcon;
						e.Graphics.DrawString(this.Text, this.Font, brush, clientRectangle, stringFormat);
					}
					else
					{
						if (this.toolboxBitmap != null)
						{
							int num3 = clientRectangle.Y + (clientRectangle.Height - this.cyIcon) / 2;
							e.Graphics.DrawImage(this.toolboxBitmap, new Rectangle(clientRectangle.X, num3, this.cxIcon, this.cyIcon));
						}
						clientRectangle.X += this.cxIcon + this.borderWidth;
						clientRectangle.Width -= this.cxIcon;
						clientRectangle.Y += 3;
						e.Graphics.DrawString(this.Text, this.Font, brush, clientRectangle);
					}
				}
				finally
				{
					if (stringFormat != null)
					{
						stringFormat.Dispose();
					}
					if (brush != null)
					{
						brush.Dispose();
					}
				}
				if (!InheritanceAttribute.NotInherited.Equals(this.inheritanceAttribute))
				{
					InheritanceUI inheritanceUI = this.tray.InheritanceUI;
					if (inheritanceUI != null)
					{
						e.Graphics.DrawImage(inheritanceUI.InheritanceGlyph, 0, 0);
					}
				}
			}

			// Token: 0x060030AD RID: 12461 RVA: 0x0010B6A8 File Offset: 0x001098A8
			protected override void OnFontChanged(EventArgs e)
			{
				this.AdjustSize(true);
				base.OnFontChanged(e);
			}

			// Token: 0x060030AE RID: 12462 RVA: 0x0010B6B8 File Offset: 0x001098B8
			protected override void OnLocationChanged(EventArgs e)
			{
				if (this.tray.glyphManager != null)
				{
					this.tray.glyphManager.UpdateLocation(this);
				}
			}

			// Token: 0x060030AF RID: 12463 RVA: 0x0010B6D8 File Offset: 0x001098D8
			protected override void OnTextChanged(EventArgs e)
			{
				this.AdjustSize(true);
				base.OnTextChanged(e);
			}

			// Token: 0x060030B0 RID: 12464 RVA: 0x0010B6E8 File Offset: 0x001098E8
			private void OnSetCursor()
			{
				PropertyDescriptor propertyDescriptor;
				try
				{
					propertyDescriptor = TypeDescriptor.GetProperties(this.component)["Locked"];
				}
				catch (FileNotFoundException ex)
				{
					Cursor.Current = Cursors.Default;
					return;
				}
				if (propertyDescriptor != null && (bool)propertyDescriptor.GetValue(this.component))
				{
					Cursor.Current = Cursors.Default;
					return;
				}
				if (this.tray.TabOrderActive)
				{
					Cursor.Current = Cursors.Default;
					return;
				}
				if (this.mouseDragMoved)
				{
					Cursor.Current = Cursors.Default;
					return;
				}
				if (this.mouseDragLast != ComponentTray.InvalidPoint)
				{
					Cursor.Current = Cursors.Cross;
					return;
				}
				Cursor.Current = Cursors.SizeAll;
			}

			// Token: 0x060030B1 RID: 12465 RVA: 0x0010B7A0 File Offset: 0x001099A0
			protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
			{
				if (!this.tray.AutoArrange || (specified & BoundsSpecified.Width) == BoundsSpecified.Width || (specified & BoundsSpecified.Height) == BoundsSpecified.Height)
				{
					base.SetBoundsCore(x, y, width, height, specified);
				}
				Rectangle bounds = base.Bounds;
				Size parentGridSize = this.tray.ParentGridSize;
				if (Math.Abs(bounds.X - x) > parentGridSize.Width || Math.Abs(bounds.Y - y) > parentGridSize.Height)
				{
					base.SetBoundsCore(x, y, width, height, specified);
				}
			}

			// Token: 0x060030B2 RID: 12466 RVA: 0x0010B823 File Offset: 0x00109A23
			protected override void SetVisibleCore(bool value)
			{
				if (value && !this.tray.CanDisplayComponent(this.component))
				{
					return;
				}
				base.SetVisibleCore(value);
			}

			// Token: 0x060030B3 RID: 12467 RVA: 0x0010B843 File Offset: 0x00109A43
			public override string ToString()
			{
				return "ComponentTray: " + this.component.ToString();
			}

			// Token: 0x060030B4 RID: 12468 RVA: 0x0010B85C File Offset: 0x00109A5C
			internal void UpdateIconInfo()
			{
				ToolboxBitmapAttribute toolboxBitmapAttribute = (ToolboxBitmapAttribute)TypeDescriptor.GetAttributes(this.component)[typeof(ToolboxBitmapAttribute)];
				if (toolboxBitmapAttribute != null)
				{
					this.toolboxBitmap = toolboxBitmapAttribute.GetImage(this.component, this.tray.ShowLargeIcons);
				}
				if (this.toolboxBitmap == null)
				{
					this.cxIcon = 0;
					this.cyIcon = SystemInformation.IconSize.Height;
				}
				else
				{
					Size size = this.toolboxBitmap.Size;
					this.cxIcon = size.Width;
					this.cyIcon = size.Height;
				}
				this.AdjustSize(true);
			}

			// Token: 0x060030B5 RID: 12469 RVA: 0x0010B8FC File Offset: 0x00109AFC
			public virtual void ViewDefaultEvent(IComponent component)
			{
				EventDescriptor defaultEvent = TypeDescriptor.GetDefaultEvent(component);
				PropertyDescriptor propertyDescriptor = null;
				bool flag = false;
				IEventBindingService eventBindingService = (IEventBindingService)this.GetService(typeof(IEventBindingService));
				bool enabled = CompModSwitches.CommonDesignerServices.Enabled;
				if (eventBindingService != null)
				{
					propertyDescriptor = eventBindingService.GetEventProperty(defaultEvent);
				}
				if (propertyDescriptor == null || propertyDescriptor.IsReadOnly)
				{
					if (eventBindingService != null)
					{
						eventBindingService.ShowCode();
					}
					return;
				}
				string text = (string)propertyDescriptor.GetValue(component);
				if (text == null)
				{
					flag = true;
					text = eventBindingService.CreateUniqueMethodName(component, defaultEvent);
				}
				IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
				DesignerTransaction designerTransaction = null;
				try
				{
					if (designerHost != null)
					{
						designerTransaction = designerHost.CreateTransaction(SR.GetString("WindowsFormsAddEvent", new object[] { defaultEvent.Name }));
					}
					if (flag && propertyDescriptor != null)
					{
						propertyDescriptor.SetValue(component, text);
					}
					eventBindingService.ShowCode(component, defaultEvent);
				}
				finally
				{
					if (designerTransaction != null)
					{
						designerTransaction.Commit();
					}
				}
			}

			// Token: 0x060030B6 RID: 12470 RVA: 0x0010B9F0 File Offset: 0x00109BF0
			protected override void WndProc(ref Message m)
			{
				int msg = m.Msg;
				if (msg == 32)
				{
					this.OnSetCursor();
					return;
				}
				if (msg == 123)
				{
					int num = NativeMethods.Util.SignedLOWORD((int)(long)m.LParam);
					int num2 = NativeMethods.Util.SignedHIWORD((int)(long)m.LParam);
					if (num == -1 && num2 == -1)
					{
						Point mousePosition = Control.MousePosition;
						num = mousePosition.X;
						num2 = mousePosition.Y;
					}
					this.OnContextMenu(num, num2);
					return;
				}
				if (msg != 132)
				{
					base.WndProc(ref m);
					return;
				}
				if (this.tray.glyphManager != null)
				{
					Point point = new Point((int)((short)NativeMethods.Util.LOWORD((int)(long)m.LParam)), (int)((short)NativeMethods.Util.HIWORD((int)(long)m.LParam)));
					NativeMethods.POINT point2 = new NativeMethods.POINT();
					point2.x = 0;
					point2.y = 0;
					NativeMethods.MapWindowPoints(IntPtr.Zero, base.Handle, point2, 1);
					point.Offset(point2.x, point2.y);
					point.Offset(base.Location.X, base.Location.Y);
					this.tray.glyphManager.GetHitTest(point);
				}
				base.WndProc(ref m);
			}

			// Token: 0x040020F5 RID: 8437
			private IComponent component;

			// Token: 0x040020F6 RID: 8438
			private Image toolboxBitmap;

			// Token: 0x040020F7 RID: 8439
			private int cxIcon;

			// Token: 0x040020F8 RID: 8440
			private int cyIcon;

			// Token: 0x040020F9 RID: 8441
			private InheritanceAttribute inheritanceAttribute;

			// Token: 0x040020FA RID: 8442
			private ComponentTray tray;

			// Token: 0x040020FB RID: 8443
			private Point mouseDragLast = ComponentTray.InvalidPoint;

			// Token: 0x040020FC RID: 8444
			private bool mouseDragMoved;

			// Token: 0x040020FD RID: 8445
			private bool ctrlSelect;

			// Token: 0x040020FE RID: 8446
			private bool positioned;

			// Token: 0x040020FF RID: 8447
			private const int whiteSpace = 5;

			// Token: 0x04002100 RID: 8448
			private int borderWidth;

			// Token: 0x04002101 RID: 8449
			internal bool fRecompute;

			// Token: 0x020005EA RID: 1514
			private class TrayControlAccessibleObject : Control.ControlAccessibleObject
			{
				// Token: 0x060034CF RID: 13519 RVA: 0x0011EDE7 File Offset: 0x0011CFE7
				public TrayControlAccessibleObject(ComponentTray.TrayControl owner, ComponentTray tray)
					: base(owner)
				{
					this.tray = tray;
				}

				// Token: 0x17000A32 RID: 2610
				// (get) Token: 0x060034D0 RID: 13520 RVA: 0x0011EDF7 File Offset: 0x0011CFF7
				private IComponent Component
				{
					get
					{
						return ((ComponentTray.TrayControl)base.Owner).Component;
					}
				}

				// Token: 0x17000A33 RID: 2611
				// (get) Token: 0x060034D1 RID: 13521 RVA: 0x0011EE0C File Offset: 0x0011D00C
				public override AccessibleStates State
				{
					get
					{
						AccessibleStates accessibleStates = base.State;
						ISelectionService selectionService = (ISelectionService)this.tray.GetService(typeof(ISelectionService));
						if (selectionService != null)
						{
							if (selectionService.GetComponentSelected(this.Component))
							{
								accessibleStates |= AccessibleStates.Selected;
							}
							if (selectionService.PrimarySelection == this.Component)
							{
								accessibleStates |= AccessibleStates.Focused;
							}
						}
						return accessibleStates;
					}
				}

				// Token: 0x0400233A RID: 9018
				private ComponentTray tray;
			}
		}

		// Token: 0x0200053C RID: 1340
		private class TraySelectionUIHandler : SelectionUIHandler
		{
			// Token: 0x060030B7 RID: 12471 RVA: 0x0010BB2F File Offset: 0x00109D2F
			public TraySelectionUIHandler(ComponentTray tray)
			{
				this.tray = tray;
				this.snapSize = default(Size);
			}

			// Token: 0x060030B8 RID: 12472 RVA: 0x0010BB58 File Offset: 0x00109D58
			public override bool BeginDrag(object[] components, SelectionRules rules, int initialX, int initialY)
			{
				bool flag = base.BeginDrag(components, rules, initialX, initialY);
				this.tray.SuspendLayout();
				return flag;
			}

			// Token: 0x060030B9 RID: 12473 RVA: 0x0010BB7D File Offset: 0x00109D7D
			public override void EndDrag(object[] components, bool cancel)
			{
				base.EndDrag(components, cancel);
				this.tray.ResumeLayout();
			}

			// Token: 0x060030BA RID: 12474 RVA: 0x0010BB92 File Offset: 0x00109D92
			protected override IComponent GetComponent()
			{
				return this.tray;
			}

			// Token: 0x060030BB RID: 12475 RVA: 0x0010BB92 File Offset: 0x00109D92
			protected override Control GetControl()
			{
				return this.tray;
			}

			// Token: 0x060030BC RID: 12476 RVA: 0x0009A16D File Offset: 0x0009836D
			protected override Control GetControl(IComponent component)
			{
				return ComponentTray.TrayControl.FromComponent(component);
			}

			// Token: 0x060030BD RID: 12477 RVA: 0x0010BB9A File Offset: 0x00109D9A
			protected override Size GetCurrentSnapSize()
			{
				return this.snapSize;
			}

			// Token: 0x060030BE RID: 12478 RVA: 0x0010BBA2 File Offset: 0x00109DA2
			protected override object GetService(Type serviceType)
			{
				return this.tray.GetService(serviceType);
			}

			// Token: 0x060030BF RID: 12479 RVA: 0x0000445B File Offset: 0x0000265B
			protected override bool GetShouldSnapToGrid()
			{
				return false;
			}

			// Token: 0x060030C0 RID: 12480 RVA: 0x0010BBB0 File Offset: 0x00109DB0
			public override Rectangle GetUpdatedRect(Rectangle originalRect, Rectangle dragRect, bool updateSize)
			{
				return dragRect;
			}

			// Token: 0x060030C1 RID: 12481 RVA: 0x0010BBB3 File Offset: 0x00109DB3
			public override void SetCursor()
			{
				this.tray.OnSetCursor();
			}

			// Token: 0x04002102 RID: 8450
			private ComponentTray tray;

			// Token: 0x04002103 RID: 8451
			private Size snapSize = Size.Empty;
		}
	}
}
