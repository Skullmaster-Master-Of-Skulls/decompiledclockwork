using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.Win32;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Manages user interface in the designer. This class cannot be inherited.</summary>
	// Token: 0x02000375 RID: 885
	public sealed class BehaviorService : IDisposable
	{
		// Token: 0x06002430 RID: 9264 RVA: 0x000E0A88 File Offset: 0x000DEC88
		internal BehaviorService(IServiceProvider serviceProvider, Control windowFrame)
		{
			this.serviceProvider = serviceProvider;
			this.adornerWindow = new BehaviorService.AdornerWindow(this, windowFrame);
			IOverlayService overlayService = (IOverlayService)serviceProvider.GetService(typeof(IOverlayService));
			if (overlayService != null)
			{
				this.adornerWindowIndex = overlayService.PushOverlay(this.adornerWindow);
			}
			this.dragEnterReplies = new Hashtable();
			this.adorners = new BehaviorServiceAdornerCollection(this);
			this.behaviorStack = new ArrayList();
			this.hitTestedGlyph = null;
			this.validDragArgs = null;
			this.actionPointer = null;
			this.trackMouseEvent = null;
			this.trackingMouseEvent = false;
			IMenuCommandService menuCommandService = serviceProvider.GetService(typeof(IMenuCommandService)) as IMenuCommandService;
			IDesignerHost designerHost = serviceProvider.GetService(typeof(IDesignerHost)) as IDesignerHost;
			if (menuCommandService != null && designerHost != null)
			{
				this.menuCommandHandler = new BehaviorService.MenuCommandHandler(this, menuCommandService);
				designerHost.RemoveService(typeof(IMenuCommandService));
				designerHost.AddService(typeof(IMenuCommandService), this.menuCommandHandler);
			}
			this.useSnapLines = false;
			this.queriedSnapLines = false;
			BehaviorService.WM_GETALLSNAPLINES = SafeNativeMethods.RegisterWindowMessage("WM_GETALLSNAPLINES");
			BehaviorService.WM_GETRECENTSNAPLINES = SafeNativeMethods.RegisterWindowMessage("WM_GETRECENTSNAPLINES");
			SystemEvents.DisplaySettingsChanged += this.OnSystemSettingChanged;
			SystemEvents.InstalledFontsChanged += this.OnSystemSettingChanged;
			SystemEvents.UserPreferenceChanged += this.OnUserPreferenceChanged;
		}

		/// <summary>Gets the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</summary>
		/// <returns>A collection of adorner.</returns>
		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06002431 RID: 9265 RVA: 0x000E0BEA File Offset: 0x000DEDEA
		public BehaviorServiceAdornerCollection Adorners
		{
			get
			{
				return this.adorners;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06002432 RID: 9266 RVA: 0x000E0BF2 File Offset: 0x000DEDF2
		internal int AdornerWindowIndex
		{
			get
			{
				return this.adornerWindowIndex;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002433 RID: 9267 RVA: 0x000E0BFA File Offset: 0x000DEDFA
		internal Control AdornerWindowControl
		{
			get
			{
				return this.adornerWindow;
			}
		}

		/// <summary>Gets the <see cref="T:System.Drawing.Graphics" /> for the adorner window.</summary>
		/// <returns>The <see cref="T:System.Drawing.Graphics" /> for the adorner window.</returns>
		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002434 RID: 9268 RVA: 0x000E0C04 File Offset: 0x000DEE04
		public Graphics AdornerWindowGraphics
		{
			get
			{
				Graphics graphics = this.adornerWindow.CreateGraphics();
				graphics.Clip = new Region(this.adornerWindow.DesignerFrameDisplayRectangle);
				return graphics;
			}
		}

		/// <summary>Gets the <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> at the top of the behavior stack without removing it.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> at the top of the behavior stack.</returns>
		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002435 RID: 9269 RVA: 0x000E0C34 File Offset: 0x000DEE34
		public Behavior CurrentBehavior
		{
			get
			{
				if (this.behaviorStack != null && this.behaviorStack.Count > 0)
				{
					return this.behaviorStack[0] as Behavior;
				}
				return null;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002436 RID: 9270 RVA: 0x000E0C5F File Offset: 0x000DEE5F
		// (set) Token: 0x06002437 RID: 9271 RVA: 0x000E0C67 File Offset: 0x000DEE67
		internal bool CancelDrag
		{
			get
			{
				return this.cancelDrag;
			}
			set
			{
				this.cancelDrag = value;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002438 RID: 9272 RVA: 0x000E0C70 File Offset: 0x000DEE70
		// (set) Token: 0x06002439 RID: 9273 RVA: 0x000E0C78 File Offset: 0x000DEE78
		internal DesignerActionUI DesignerActionUI
		{
			get
			{
				return this.actionPointer;
			}
			set
			{
				this.actionPointer = value;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x0600243A RID: 9274 RVA: 0x000E0C81 File Offset: 0x000DEE81
		internal bool Dragging
		{
			get
			{
				return this.dragging;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x0600243B RID: 9275 RVA: 0x000E0C89 File Offset: 0x000DEE89
		internal bool HasCapture
		{
			get
			{
				return this.captureBehavior != null;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x0600243C RID: 9276 RVA: 0x000E0C94 File Offset: 0x000DEE94
		internal bool UseSnapLines
		{
			get
			{
				if (!this.queriedSnapLines)
				{
					this.queriedSnapLines = true;
					this.useSnapLines = DesignerUtils.UseSnapLines(this.serviceProvider);
				}
				return this.useSnapLines;
			}
		}

		/// <summary>Translates a <see cref="T:System.Drawing.Point" /> in the adorner window to screen coordinates.</summary>
		/// <param name="p">The <see cref="T:System.Drawing.Point" /> value to transform.</param>
		/// <returns>The transformed <see cref="T:System.Drawing.Point" /> value, in screen coordinates.</returns>
		// Token: 0x0600243D RID: 9277 RVA: 0x000E0CBC File Offset: 0x000DEEBC
		public Point AdornerWindowPointToScreen(Point p)
		{
			NativeMethods.POINT point = new NativeMethods.POINT(p.X, p.Y);
			NativeMethods.MapWindowPoints(this.adornerWindow.Handle, IntPtr.Zero, point, 1);
			return new Point(point.x, point.y);
		}

		/// <summary>Gets the location of the adorner window in screen coordinates.</summary>
		/// <returns>The location, from the upper-left corner of the adorner window, in screen coordinates.</returns>
		// Token: 0x0600243E RID: 9278 RVA: 0x000E0D08 File Offset: 0x000DEF08
		public Point AdornerWindowToScreen()
		{
			Point point = new Point(0, 0);
			return this.AdornerWindowPointToScreen(point);
		}

		/// <summary>Returns the location of a <see cref="T:System.Windows.Forms.Control" /> translated to adorner window coordinates.</summary>
		/// <param name="c">The <see cref="T:System.Windows.Forms.Control" /> to translate.</param>
		/// <returns>A <see cref="T:System.Drawing.Point" /> value indicating the location of <paramref name="c" /> in adorner window coordinates.</returns>
		// Token: 0x0600243F RID: 9279 RVA: 0x000E0D28 File Offset: 0x000DEF28
		public Point ControlToAdornerWindow(Control c)
		{
			if (c.Parent == null)
			{
				return Point.Empty;
			}
			NativeMethods.POINT point = new NativeMethods.POINT();
			point.x = c.Left;
			point.y = c.Top;
			NativeMethods.MapWindowPoints(c.Parent.Handle, this.adornerWindow.Handle, point, 1);
			if (c.Parent.IsMirrored)
			{
				point.x -= c.Width;
			}
			return new Point(point.x, point.y);
		}

		/// <summary>Converts a point in a handle's coordinate system to the adorner window coordinates.</summary>
		/// <param name="handle">An adorner window's handle.</param>
		/// <param name="pt">A <see cref="T:System.Drawing.Point" /> in a handle's coordinate system.</param>
		/// <returns>A <see cref="T:System.Drawing.Point" /> in the adorner window coordinates.</returns>
		// Token: 0x06002440 RID: 9280 RVA: 0x000E0DB0 File Offset: 0x000DEFB0
		public Point MapAdornerWindowPoint(IntPtr handle, Point pt)
		{
			NativeMethods.POINT point = new NativeMethods.POINT();
			point.x = pt.X;
			point.y = pt.Y;
			NativeMethods.MapWindowPoints(handle, this.adornerWindow.Handle, point, 1);
			return new Point(point.x, point.y);
		}

		/// <summary>Returns the bounding <see cref="T:System.Drawing.Rectangle" /> of a <see cref="T:System.Windows.Forms.Control" />.</summary>
		/// <param name="c">The <see cref="T:System.Windows.Forms.Control" /> to translate.</param>
		/// <returns>The bounding <see cref="T:System.Drawing.Rectangle" /> of a <see cref="T:System.Windows.Forms.Control" /> translated to the adorner window coordinates.</returns>
		// Token: 0x06002441 RID: 9281 RVA: 0x000E0E04 File Offset: 0x000DF004
		public Rectangle ControlRectInAdornerWindow(Control c)
		{
			if (c.Parent == null)
			{
				return Rectangle.Empty;
			}
			Point point = this.ControlToAdornerWindow(c);
			return new Rectangle(point, c.Size);
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06002442 RID: 9282 RVA: 0x000E0E33 File Offset: 0x000DF033
		internal bool IsDisposed
		{
			get
			{
				return this.adornerWindow == null || this.adornerWindow.IsDisposed;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06002443 RID: 9283 RVA: 0x000E0E4A File Offset: 0x000DF04A
		private Control DropSource
		{
			get
			{
				if (this.dropSource == null)
				{
					this.dropSource = new Control();
				}
				return this.dropSource;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (set) Token: 0x06002444 RID: 9284 RVA: 0x000E0E65 File Offset: 0x000DF065
		internal string[] RecentSnapLines
		{
			set
			{
				this.testHook_RecentSnapLines = value;
			}
		}

		/// <summary>Occurs when the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" /> starts a drag-and-drop operation.</summary>
		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06002445 RID: 9285 RVA: 0x000E0E6E File Offset: 0x000DF06E
		// (remove) Token: 0x06002446 RID: 9286 RVA: 0x000E0E87 File Offset: 0x000DF087
		public event BehaviorDragDropEventHandler BeginDrag
		{
			add
			{
				this.beginDragHandler = (BehaviorDragDropEventHandler)Delegate.Combine(this.beginDragHandler, value);
			}
			remove
			{
				this.beginDragHandler = (BehaviorDragDropEventHandler)Delegate.Remove(this.beginDragHandler, value);
			}
		}

		/// <summary>Occurs when the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" /> completes a drag operation.</summary>
		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06002447 RID: 9287 RVA: 0x000E0EA0 File Offset: 0x000DF0A0
		// (remove) Token: 0x06002448 RID: 9288 RVA: 0x000E0EB9 File Offset: 0x000DF0B9
		public event BehaviorDragDropEventHandler EndDrag
		{
			add
			{
				this.endDragHandler = (BehaviorDragDropEventHandler)Delegate.Combine(this.endDragHandler, value);
			}
			remove
			{
				this.endDragHandler = (BehaviorDragDropEventHandler)Delegate.Remove(this.endDragHandler, value);
			}
		}

		/// <summary>Occurs when the current selection should be refreshed.</summary>
		// Token: 0x14000056 RID: 86
		// (add) Token: 0x06002449 RID: 9289 RVA: 0x000E0ED2 File Offset: 0x000DF0D2
		// (remove) Token: 0x0600244A RID: 9290 RVA: 0x000E0EEB File Offset: 0x000DF0EB
		public event EventHandler Synchronize
		{
			add
			{
				this.synchronizeEventHandler = (EventHandler)Delegate.Combine(this.synchronizeEventHandler, value);
			}
			remove
			{
				this.synchronizeEventHandler = (EventHandler)Delegate.Remove(this.synchronizeEventHandler, value);
			}
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		// Token: 0x0600244B RID: 9291 RVA: 0x000E0F04 File Offset: 0x000DF104
		public void Dispose()
		{
			IOverlayService overlayService = (IOverlayService)this.serviceProvider.GetService(typeof(IOverlayService));
			if (overlayService != null)
			{
				overlayService.RemoveOverlay(this.adornerWindow);
			}
			if (this.dropSource != null)
			{
				this.dropSource.Dispose();
			}
			IMenuCommandService menuCommandService = this.serviceProvider.GetService(typeof(IMenuCommandService)) as IMenuCommandService;
			IDesignerHost designerHost = this.serviceProvider.GetService(typeof(IDesignerHost)) as IDesignerHost;
			BehaviorService.MenuCommandHandler menuCommandHandler = null;
			if (menuCommandService != null)
			{
				menuCommandHandler = menuCommandService as BehaviorService.MenuCommandHandler;
			}
			if (menuCommandHandler != null && designerHost != null)
			{
				IMenuCommandService menuService = menuCommandHandler.MenuService;
				designerHost.RemoveService(typeof(IMenuCommandService));
				designerHost.AddService(typeof(IMenuCommandService), menuService);
			}
			this.adornerWindow.Dispose();
			SystemEvents.DisplaySettingsChanged -= this.OnSystemSettingChanged;
			SystemEvents.InstalledFontsChanged -= this.OnSystemSettingChanged;
			SystemEvents.UserPreferenceChanged -= this.OnUserPreferenceChanged;
		}

		// Token: 0x0600244C RID: 9292 RVA: 0x000E1000 File Offset: 0x000DF200
		internal DragDropEffects DoDragDrop(DropSourceBehavior dropSourceBehavior)
		{
			this.DropSource.QueryContinueDrag += dropSourceBehavior.QueryContinueDrag;
			this.DropSource.GiveFeedback += dropSourceBehavior.GiveFeedback;
			DragDropEffects dragDropEffects = DragDropEffects.None;
			ICollection dragComponents = ((DropSourceBehavior.BehaviorDataObject)dropSourceBehavior.DataObject).DragComponents;
			BehaviorDragDropEventArgs e = new BehaviorDragDropEventArgs(dragComponents);
			try
			{
				try
				{
					this.OnBeginDrag(e);
					this.dragging = true;
					this.cancelDrag = false;
					this.dragEnterReplies.Clear();
					dragDropEffects = this.DropSource.DoDragDrop(dropSourceBehavior.DataObject, dropSourceBehavior.AllowedEffects);
				}
				finally
				{
					this.DropSource.QueryContinueDrag -= dropSourceBehavior.QueryContinueDrag;
					this.DropSource.GiveFeedback -= dropSourceBehavior.GiveFeedback;
					this.EndDragNotification();
					this.validDragArgs = null;
					this.dragging = false;
					this.cancelDrag = false;
					this.OnEndDrag(e);
				}
			}
			catch (CheckoutException ex)
			{
				if (ex != CheckoutException.Canceled)
				{
					throw;
				}
				dragDropEffects = DragDropEffects.None;
			}
			finally
			{
				if (dropSourceBehavior != null)
				{
					dropSourceBehavior.CleanupDrag();
				}
			}
			return dragDropEffects;
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x000E1128 File Offset: 0x000DF328
		private void TestHook_GetAllSnapLines(ref Message m)
		{
			string text = "";
			IDesignerHost designerHost = this.serviceProvider.GetService(typeof(IDesignerHost)) as IDesignerHost;
			if (designerHost == null)
			{
				return;
			}
			foreach (object obj in designerHost.Container.Components)
			{
				Component component = (Component)obj;
				if (component is Control)
				{
					ControlDesigner controlDesigner = designerHost.GetDesigner(component) as ControlDesigner;
					if (controlDesigner != null)
					{
						foreach (object obj2 in controlDesigner.SnapLines)
						{
							SnapLine snapLine = (SnapLine)obj2;
							text = string.Concat(new string[]
							{
								text,
								snapLine.ToString(),
								"\tAssociated Control = ",
								controlDesigner.Control.Name,
								":::"
							});
						}
					}
				}
			}
			this.TestHook_SetText(ref m, text);
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x000E1258 File Offset: 0x000DF458
		internal void EndDragNotification()
		{
			this.adornerWindow.EndDragNotification();
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x000E1268 File Offset: 0x000DF468
		private MenuCommand FindCommand(CommandID commandID, IMenuCommandService menuService)
		{
			Behavior appropriateBehavior = this.GetAppropriateBehavior(this.hitTestedGlyph);
			if (appropriateBehavior != null)
			{
				if (appropriateBehavior.DisableAllCommands)
				{
					MenuCommand menuCommand = menuService.FindCommand(commandID);
					if (menuCommand != null)
					{
						menuCommand.Enabled = false;
					}
					return menuCommand;
				}
				MenuCommand menuCommand2 = appropriateBehavior.FindCommand(commandID);
				if (menuCommand2 != null)
				{
					return menuCommand2;
				}
			}
			return menuService.FindCommand(commandID);
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x000E12B8 File Offset: 0x000DF4B8
		private void TestHook_GetRecentSnapLines(ref Message m)
		{
			string text = "";
			if (this.testHook_RecentSnapLines != null)
			{
				foreach (string text2 in this.testHook_RecentSnapLines)
				{
					text = text + text2 + "\n";
				}
			}
			this.TestHook_SetText(ref m, text);
		}

		// Token: 0x06002451 RID: 9297 RVA: 0x000E1304 File Offset: 0x000DF504
		private void TestHook_SetText(ref Message m, string text)
		{
			if (m.LParam == IntPtr.Zero)
			{
				m.Result = (IntPtr)((text.Length + 1) * Marshal.SystemDefaultCharSize);
				return;
			}
			if ((int)(long)m.WParam < text.Length + 1)
			{
				m.Result = (IntPtr)(-1);
				return;
			}
			char[] array = new char[1];
			byte[] array2;
			byte[] array3;
			if (Marshal.SystemDefaultCharSize == 1)
			{
				array2 = Encoding.Default.GetBytes(text);
				array3 = Encoding.Default.GetBytes(array);
			}
			else
			{
				array2 = Encoding.Unicode.GetBytes(text);
				array3 = Encoding.Unicode.GetBytes(array);
			}
			Marshal.Copy(array2, 0, m.LParam, array2.Length);
			Marshal.Copy(array3, 0, (IntPtr)((long)m.LParam + (long)array2.Length), array3.Length);
			m.Result = (IntPtr)((array2.Length + array3.Length) / Marshal.SystemDefaultCharSize);
		}

		// Token: 0x06002452 RID: 9298 RVA: 0x000E13E8 File Offset: 0x000DF5E8
		private Behavior GetAppropriateBehavior(Glyph g)
		{
			if (this.behaviorStack != null && this.behaviorStack.Count > 0)
			{
				return this.behaviorStack[0] as Behavior;
			}
			if (g != null && g.Behavior != null)
			{
				return g.Behavior;
			}
			return null;
		}

		/// <summary>Returns the <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> immediately after the given <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> in the behavior stack.</summary>
		/// <param name="behavior">The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> preceding the <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> to be returned.</param>
		/// <returns>The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> immediately after <paramref name="behavior" /> in the behavior stack, or <see langword="null" /> if there is no following behavior.</returns>
		// Token: 0x06002453 RID: 9299 RVA: 0x000E1428 File Offset: 0x000DF628
		public Behavior GetNextBehavior(Behavior behavior)
		{
			if (this.behaviorStack != null && this.behaviorStack.Count > 0)
			{
				int num = this.behaviorStack.IndexOf(behavior);
				if (num != -1 && num < this.behaviorStack.Count - 1)
				{
					return this.behaviorStack[num + 1] as Behavior;
				}
			}
			return null;
		}

		// Token: 0x06002454 RID: 9300 RVA: 0x000E1484 File Offset: 0x000DF684
		internal Glyph[] GetIntersectingGlyphs(Glyph primaryGlyph)
		{
			if (primaryGlyph == null)
			{
				return new Glyph[0];
			}
			Rectangle bounds = primaryGlyph.Bounds;
			ArrayList arrayList = new ArrayList();
			for (int i = this.adorners.Count - 1; i >= 0; i--)
			{
				if (this.adorners[i].Enabled)
				{
					for (int j = 0; j < this.adorners[i].Glyphs.Count; j++)
					{
						Glyph glyph = this.adorners[i].Glyphs[j];
						if (bounds.IntersectsWith(glyph.Bounds))
						{
							arrayList.Add(glyph);
						}
					}
				}
			}
			if (arrayList.Count == 0)
			{
				return new Glyph[0];
			}
			return (Glyph[])arrayList.ToArray(typeof(Glyph));
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x000E154C File Offset: 0x000DF74C
		private void HookMouseEvent()
		{
			if (!this.trackingMouseEvent)
			{
				this.trackingMouseEvent = true;
				if (this.trackMouseEvent == null)
				{
					this.trackMouseEvent = new NativeMethods.TRACKMOUSEEVENT();
					this.trackMouseEvent.dwFlags = NativeMethods.TME_HOVER;
					this.trackMouseEvent.hwndTrack = this.adornerWindow.Handle;
				}
				SafeNativeMethods.TrackMouseEvent(this.trackMouseEvent);
			}
		}

		// Token: 0x06002456 RID: 9302 RVA: 0x000E15B0 File Offset: 0x000DF7B0
		internal void EnableAllAdorners(bool enabled)
		{
			foreach (Adorner adorner in this.Adorners)
			{
				adorner.EnabledInternal = enabled;
			}
			this.Invalidate();
		}

		/// <summary>Invalidates the adorner window of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		// Token: 0x06002457 RID: 9303 RVA: 0x000E160C File Offset: 0x000DF80C
		public void Invalidate()
		{
			this.adornerWindow.InvalidateAdornerWindow();
		}

		/// <summary>Invalidates, within the adorner window, the specified area of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		/// <param name="rect">The rectangular area to invalidate.</param>
		// Token: 0x06002458 RID: 9304 RVA: 0x000E1619 File Offset: 0x000DF819
		public void Invalidate(Rectangle rect)
		{
			this.adornerWindow.InvalidateAdornerWindow(rect);
		}

		/// <summary>Invalidates, within the adorner window, the specified area of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		/// <param name="r">The region to invalidate.</param>
		// Token: 0x06002459 RID: 9305 RVA: 0x000E1627 File Offset: 0x000DF827
		public void Invalidate(Region r)
		{
			this.adornerWindow.InvalidateAdornerWindow(r);
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x000E1638 File Offset: 0x000DF838
		private void InvokeMouseEnterLeave(Glyph leaveGlyph, Glyph enterGlyph)
		{
			if (leaveGlyph != null)
			{
				if (enterGlyph != null && leaveGlyph.Equals(enterGlyph))
				{
					return;
				}
				if (this.validDragArgs != null)
				{
					this.OnDragLeave(leaveGlyph, EventArgs.Empty);
				}
				else
				{
					this.OnMouseLeave(leaveGlyph);
				}
			}
			if (enterGlyph != null)
			{
				if (this.validDragArgs != null)
				{
					this.OnDragEnter(enterGlyph, this.validDragArgs);
					return;
				}
				this.OnMouseEnter(enterGlyph);
			}
		}

		/// <summary>Synchronizes all selection glyphs.</summary>
		// Token: 0x0600245B RID: 9307 RVA: 0x000E1694 File Offset: 0x000DF894
		public void SyncSelection()
		{
			if (this.synchronizeEventHandler != null)
			{
				this.synchronizeEventHandler(this, EventArgs.Empty);
			}
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x000E16AF File Offset: 0x000DF8AF
		private void OnSystemSettingChanged(object sender, EventArgs e)
		{
			this.SyncSelection();
			DesignerUtils.SyncBrushes();
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x000E16AF File Offset: 0x000DF8AF
		private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
		{
			this.SyncSelection();
			DesignerUtils.SyncBrushes();
		}

		/// <summary>Removes and returns the <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> at the top of the stack.</summary>
		/// <param name="behavior">The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> to remove from the stack.</param>
		/// <returns>The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> that was removed from the stack.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> stack is empty.</exception>
		// Token: 0x0600245E RID: 9310 RVA: 0x000E16BC File Offset: 0x000DF8BC
		public Behavior PopBehavior(Behavior behavior)
		{
			if (this.behaviorStack.Count == 0)
			{
				throw new InvalidOperationException();
			}
			int num = this.behaviorStack.IndexOf(behavior);
			if (num == -1)
			{
				return null;
			}
			this.behaviorStack.RemoveAt(num);
			if (behavior == this.captureBehavior)
			{
				this.adornerWindow.Capture = false;
				if (this.captureBehavior != null)
				{
					this.OnLoseCapture();
				}
			}
			return behavior;
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x000E171F File Offset: 0x000DF91F
		internal void ProcessPaintMessage(Rectangle paintRect)
		{
			this.adornerWindow.Invalidate(paintRect);
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x000E1730 File Offset: 0x000DF930
		private bool PropagateHitTest(Point pt)
		{
			for (int i = this.adorners.Count - 1; i >= 0; i--)
			{
				if (this.adorners[i].Enabled)
				{
					for (int j = 0; j < this.adorners[i].Glyphs.Count; j++)
					{
						Cursor hitTest = this.adorners[i].Glyphs[j].GetHitTest(pt);
						if (hitTest != null)
						{
							Glyph glyph = this.adorners[i].Glyphs[j];
							this.InvokeMouseEnterLeave(this.hitTestedGlyph, glyph);
							if (this.validDragArgs == null)
							{
								this.SetAppropriateCursor(hitTest);
							}
							this.hitTestedGlyph = glyph;
							return this.hitTestedGlyph.Behavior is ControlDesigner.TransparentBehavior;
						}
					}
				}
			}
			this.InvokeMouseEnterLeave(this.hitTestedGlyph, null);
			if (this.validDragArgs == null)
			{
				Cursor cursor = Cursors.Default;
				if (this.behaviorStack != null && this.behaviorStack.Count > 0)
				{
					Behavior behavior = this.behaviorStack[0] as Behavior;
					if (behavior != null)
					{
						cursor = behavior.Cursor;
					}
				}
				this.SetAppropriateCursor(cursor);
			}
			this.hitTestedGlyph = null;
			return true;
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x000E1870 File Offset: 0x000DFA70
		private void PropagatePaint(PaintEventArgs pe)
		{
			for (int i = 0; i < this.adorners.Count; i++)
			{
				if (this.adorners[i].Enabled)
				{
					for (int j = this.adorners[i].Glyphs.Count - 1; j >= 0; j--)
					{
						this.adorners[i].Glyphs[j].Paint(pe);
					}
				}
			}
		}

		/// <summary>Pushes a <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> onto the behavior stack.</summary>
		/// <param name="behavior">The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> to push.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="behavior" /> is <see langword="null" />.</exception>
		// Token: 0x06002462 RID: 9314 RVA: 0x000E18E6 File Offset: 0x000DFAE6
		public void PushBehavior(Behavior behavior)
		{
			if (behavior == null)
			{
				throw new ArgumentNullException("behavior");
			}
			this.behaviorStack.Insert(0, behavior);
			if (this.captureBehavior != null && this.captureBehavior != behavior)
			{
				this.OnLoseCapture();
			}
		}

		/// <summary>Pushes a <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> onto the behavior stack and assigns mouse capture to the behavior.</summary>
		/// <param name="behavior">The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> to push.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="behavior" /> is <see langword="null" />.</exception>
		// Token: 0x06002463 RID: 9315 RVA: 0x000E191C File Offset: 0x000DFB1C
		public void PushCaptureBehavior(Behavior behavior)
		{
			this.PushBehavior(behavior);
			this.captureBehavior = behavior;
			this.adornerWindow.Capture = true;
			IUIService iuiservice = (IUIService)this.serviceProvider.GetService(typeof(IUIService));
			if (iuiservice != null)
			{
				IWin32Window dialogOwnerWindow = iuiservice.GetDialogOwnerWindow();
				if (dialogOwnerWindow != null && dialogOwnerWindow.Handle != IntPtr.Zero && dialogOwnerWindow.Handle != UnsafeNativeMethods.GetActiveWindow())
				{
					UnsafeNativeMethods.SetActiveWindow(new HandleRef(this, dialogOwnerWindow.Handle));
				}
			}
		}

		/// <summary>Translates a point in screen coordinates into the adorner window coordinates of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		/// <param name="p">The <see cref="T:System.Drawing.Point" /> value to transform.</param>
		/// <returns>The transformed <see cref="T:System.Drawing.Point" /> value, in adorner window coordinates.</returns>
		// Token: 0x06002464 RID: 9316 RVA: 0x000E19A4 File Offset: 0x000DFBA4
		public Point ScreenToAdornerWindow(Point p)
		{
			NativeMethods.POINT point = new NativeMethods.POINT();
			point.x = p.X;
			point.y = p.Y;
			NativeMethods.MapWindowPoints(IntPtr.Zero, this.adornerWindow.Handle, point, 1);
			return new Point(point.x, point.y);
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x000E19FC File Offset: 0x000DFBFC
		private void SetAppropriateCursor(Cursor cursor)
		{
			if (cursor == Cursors.Default)
			{
				if (this.toolboxSvc == null)
				{
					this.toolboxSvc = (IToolboxService)this.serviceProvider.GetService(typeof(IToolboxService));
				}
				if (this.toolboxSvc != null && this.toolboxSvc.SetCursor())
				{
					cursor = new Cursor(NativeMethods.GetCursor());
				}
			}
			this.adornerWindow.Cursor = cursor;
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x000E1A6C File Offset: 0x000DFC6C
		private void ShowError(Exception ex)
		{
			IUIService iuiservice = this.serviceProvider.GetService(typeof(IUIService)) as IUIService;
			if (iuiservice != null)
			{
				iuiservice.ShowError(ex);
			}
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x000E1A9E File Offset: 0x000DFC9E
		internal void StartDragNotification()
		{
			this.adornerWindow.StartDragNotification();
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x000E1AAB File Offset: 0x000DFCAB
		private void UnHookMouseEvent()
		{
			this.trackingMouseEvent = false;
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x000E1AB4 File Offset: 0x000DFCB4
		private void OnBeginDrag(BehaviorDragDropEventArgs e)
		{
			if (this.beginDragHandler != null)
			{
				this.beginDragHandler(this, e);
			}
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x000E1ACB File Offset: 0x000DFCCB
		private void OnEndDrag(BehaviorDragDropEventArgs e)
		{
			if (this.endDragHandler != null)
			{
				this.endDragHandler(this, e);
			}
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x000E1AE4 File Offset: 0x000DFCE4
		internal void OnLoseCapture()
		{
			if (this.captureBehavior != null)
			{
				Behavior behavior = this.captureBehavior;
				this.captureBehavior = null;
				try
				{
					behavior.OnLoseCapture(this.hitTestedGlyph, EventArgs.Empty);
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x000E1B30 File Offset: 0x000DFD30
		private bool OnMouseDoubleClick(MouseButtons button, Point mouseLoc)
		{
			Behavior appropriateBehavior = this.GetAppropriateBehavior(this.hitTestedGlyph);
			return appropriateBehavior != null && appropriateBehavior.OnMouseDoubleClick(this.hitTestedGlyph, button, mouseLoc);
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x000E1B60 File Offset: 0x000DFD60
		private bool OnMouseDown(MouseButtons button, Point mouseLoc)
		{
			Behavior appropriateBehavior = this.GetAppropriateBehavior(this.hitTestedGlyph);
			return appropriateBehavior != null && appropriateBehavior.OnMouseDown(this.hitTestedGlyph, button, mouseLoc);
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x000E1B90 File Offset: 0x000DFD90
		private bool OnMouseEnter(Glyph g)
		{
			Behavior appropriateBehavior = this.GetAppropriateBehavior(g);
			return appropriateBehavior != null && appropriateBehavior.OnMouseEnter(g);
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x000E1BB4 File Offset: 0x000DFDB4
		private bool OnMouseHover(Point mouseLoc)
		{
			Behavior appropriateBehavior = this.GetAppropriateBehavior(this.hitTestedGlyph);
			return appropriateBehavior != null && appropriateBehavior.OnMouseHover(this.hitTestedGlyph, mouseLoc);
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x000E1BE0 File Offset: 0x000DFDE0
		private bool OnMouseLeave(Glyph g)
		{
			this.UnHookMouseEvent();
			Behavior appropriateBehavior = this.GetAppropriateBehavior(g);
			return appropriateBehavior != null && appropriateBehavior.OnMouseLeave(g);
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x000E1C08 File Offset: 0x000DFE08
		private bool OnMouseMove(MouseButtons button, Point mouseLoc)
		{
			this.HookMouseEvent();
			Behavior appropriateBehavior = this.GetAppropriateBehavior(this.hitTestedGlyph);
			return appropriateBehavior != null && appropriateBehavior.OnMouseMove(this.hitTestedGlyph, button, mouseLoc);
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x000E1C3C File Offset: 0x000DFE3C
		private bool OnMouseUp(MouseButtons button)
		{
			this.dragEnterReplies.Clear();
			this.validDragArgs = null;
			Behavior appropriateBehavior = this.GetAppropriateBehavior(this.hitTestedGlyph);
			return appropriateBehavior != null && appropriateBehavior.OnMouseUp(this.hitTestedGlyph, button);
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x000E1C7C File Offset: 0x000DFE7C
		private void OnDragDrop(DragEventArgs e)
		{
			this.validDragArgs = null;
			Behavior appropriateBehavior = this.GetAppropriateBehavior(this.hitTestedGlyph);
			if (appropriateBehavior == null)
			{
				return;
			}
			appropriateBehavior.OnDragDrop(this.hitTestedGlyph, e);
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x000E1CB0 File Offset: 0x000DFEB0
		private void OnDragEnter(Glyph g, DragEventArgs e)
		{
			if (g == null)
			{
				g = this.hitTestedGlyph;
			}
			Behavior appropriateBehavior = this.GetAppropriateBehavior(g);
			if (appropriateBehavior == null)
			{
				return;
			}
			appropriateBehavior.OnDragEnter(g, e);
			if (g != null && g is ControlBodyGlyph && e.Effect == DragDropEffects.None)
			{
				this.dragEnterReplies[g] = this;
			}
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x000E1CFC File Offset: 0x000DFEFC
		private void OnDragLeave(Glyph g, EventArgs e)
		{
			this.dragEnterReplies.Clear();
			if (g == null)
			{
				g = this.hitTestedGlyph;
			}
			Behavior appropriateBehavior = this.GetAppropriateBehavior(g);
			if (appropriateBehavior == null)
			{
				return;
			}
			appropriateBehavior.OnDragLeave(g, e);
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x000E1D34 File Offset: 0x000DFF34
		private void OnDragOver(DragEventArgs e)
		{
			this.validDragArgs = e;
			Behavior appropriateBehavior = this.GetAppropriateBehavior(this.hitTestedGlyph);
			if (appropriateBehavior == null)
			{
				e.Effect = DragDropEffects.None;
				return;
			}
			if (this.hitTestedGlyph == null || (this.hitTestedGlyph != null && !this.dragEnterReplies.ContainsKey(this.hitTestedGlyph)))
			{
				appropriateBehavior.OnDragOver(this.hitTestedGlyph, e);
				return;
			}
			e.Effect = DragDropEffects.None;
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x000E1D98 File Offset: 0x000DFF98
		private void OnGiveFeedback(GiveFeedbackEventArgs e)
		{
			Behavior appropriateBehavior = this.GetAppropriateBehavior(this.hitTestedGlyph);
			if (appropriateBehavior == null)
			{
				return;
			}
			appropriateBehavior.OnGiveFeedback(this.hitTestedGlyph, e);
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x000E1DC4 File Offset: 0x000DFFC4
		private void OnQueryContinueDrag(QueryContinueDragEventArgs e)
		{
			Behavior appropriateBehavior = this.GetAppropriateBehavior(this.hitTestedGlyph);
			if (appropriateBehavior == null)
			{
				return;
			}
			appropriateBehavior.OnQueryContinueDrag(this.hitTestedGlyph, e);
		}

		// Token: 0x04001A4F RID: 6735
		private IServiceProvider serviceProvider;

		// Token: 0x04001A50 RID: 6736
		private BehaviorService.AdornerWindow adornerWindow;

		// Token: 0x04001A51 RID: 6737
		private BehaviorServiceAdornerCollection adorners;

		// Token: 0x04001A52 RID: 6738
		private ArrayList behaviorStack;

		// Token: 0x04001A53 RID: 6739
		private Behavior captureBehavior;

		// Token: 0x04001A54 RID: 6740
		private Glyph hitTestedGlyph;

		// Token: 0x04001A55 RID: 6741
		private IToolboxService toolboxSvc;

		// Token: 0x04001A56 RID: 6742
		private Control dropSource;

		// Token: 0x04001A57 RID: 6743
		private DragEventArgs validDragArgs;

		// Token: 0x04001A58 RID: 6744
		private BehaviorDragDropEventHandler beginDragHandler;

		// Token: 0x04001A59 RID: 6745
		private BehaviorDragDropEventHandler endDragHandler;

		// Token: 0x04001A5A RID: 6746
		private EventHandler synchronizeEventHandler;

		// Token: 0x04001A5B RID: 6747
		private NativeMethods.TRACKMOUSEEVENT trackMouseEvent;

		// Token: 0x04001A5C RID: 6748
		private bool trackingMouseEvent;

		// Token: 0x04001A5D RID: 6749
		private string[] testHook_RecentSnapLines;

		// Token: 0x04001A5E RID: 6750
		private BehaviorService.MenuCommandHandler menuCommandHandler;

		// Token: 0x04001A5F RID: 6751
		private bool useSnapLines;

		// Token: 0x04001A60 RID: 6752
		private bool queriedSnapLines;

		// Token: 0x04001A61 RID: 6753
		private Hashtable dragEnterReplies;

		// Token: 0x04001A62 RID: 6754
		private static TraceSwitch dragDropSwitch = new TraceSwitch("BSDRAGDROP", "Behavior service drag & drop messages");

		// Token: 0x04001A63 RID: 6755
		private bool dragging;

		// Token: 0x04001A64 RID: 6756
		private bool cancelDrag;

		// Token: 0x04001A65 RID: 6757
		private int adornerWindowIndex = -1;

		// Token: 0x04001A66 RID: 6758
		private static int WM_GETALLSNAPLINES;

		// Token: 0x04001A67 RID: 6759
		private static int WM_GETRECENTSNAPLINES;

		// Token: 0x04001A68 RID: 6760
		private DesignerActionUI actionPointer;

		// Token: 0x04001A69 RID: 6761
		private const string ToolboxFormat = ".NET Toolbox Item";

		// Token: 0x020005A1 RID: 1441
		private class AdornerWindow : Control
		{
			// Token: 0x06003389 RID: 13193 RVA: 0x0011A66C File Offset: 0x0011886C
			internal AdornerWindow(BehaviorService behaviorService, Control designerFrame)
			{
				this.behaviorService = behaviorService;
				this.designerFrame = designerFrame;
				this.Dock = DockStyle.Fill;
				this.AllowDrop = true;
				this.Text = "AdornerWindow";
				base.SetStyle(ControlStyles.Opaque, true);
			}

			// Token: 0x17000A0B RID: 2571
			// (get) Token: 0x0600338A RID: 13194 RVA: 0x0011A6A4 File Offset: 0x001188A4
			protected override CreateParams CreateParams
			{
				get
				{
					CreateParams createParams = base.CreateParams;
					createParams.Style &= -100663297;
					createParams.ExStyle |= 32;
					return createParams;
				}
			}

			// Token: 0x17000A0C RID: 2572
			// (get) Token: 0x0600338B RID: 13195 RVA: 0x0011A6DA File Offset: 0x001188DA
			// (set) Token: 0x0600338C RID: 13196 RVA: 0x0011A6E2 File Offset: 0x001188E2
			internal bool ProcessingDrag
			{
				get
				{
					return this.processingDrag;
				}
				set
				{
					this.processingDrag = value;
				}
			}

			// Token: 0x0600338D RID: 13197 RVA: 0x0011A6EB File Offset: 0x001188EB
			protected override void OnHandleCreated(EventArgs e)
			{
				base.OnHandleCreated(e);
				BehaviorService.AdornerWindow.AdornerWindowList.Add(this);
				if (BehaviorService.AdornerWindow.mouseHook == null)
				{
					BehaviorService.AdornerWindow.mouseHook = new BehaviorService.AdornerWindow.MouseHook();
				}
			}

			// Token: 0x0600338E RID: 13198 RVA: 0x0011A710 File Offset: 0x00118910
			protected override void OnHandleDestroyed(EventArgs e)
			{
				BehaviorService.AdornerWindow.AdornerWindowList.Remove(this);
				if (BehaviorService.AdornerWindow.AdornerWindowList.Count == 0 && BehaviorService.AdornerWindow.mouseHook != null)
				{
					BehaviorService.AdornerWindow.mouseHook.Dispose();
					BehaviorService.AdornerWindow.mouseHook = null;
				}
				base.OnHandleDestroyed(e);
			}

			// Token: 0x0600338F RID: 13199 RVA: 0x0011A748 File Offset: 0x00118948
			protected override void Dispose(bool disposing)
			{
				if (disposing && this.designerFrame != null)
				{
					this.designerFrame = null;
				}
				base.Dispose(disposing);
			}

			// Token: 0x17000A0D RID: 2573
			// (get) Token: 0x06003390 RID: 13200 RVA: 0x0011A763 File Offset: 0x00118963
			internal Control DesignerFrame
			{
				get
				{
					return this.designerFrame;
				}
			}

			// Token: 0x17000A0E RID: 2574
			// (get) Token: 0x06003391 RID: 13201 RVA: 0x0011A76B File Offset: 0x0011896B
			internal Rectangle DesignerFrameDisplayRectangle
			{
				get
				{
					if (this.DesignerFrameValid)
					{
						return ((DesignerFrame)this.designerFrame).DisplayRectangle;
					}
					return Rectangle.Empty;
				}
			}

			// Token: 0x17000A0F RID: 2575
			// (get) Token: 0x06003392 RID: 13202 RVA: 0x0011A78B File Offset: 0x0011898B
			internal bool DesignerFrameValid
			{
				get
				{
					return this.designerFrame != null && !this.designerFrame.IsDisposed && this.designerFrame.IsHandleCreated;
				}
			}

			// Token: 0x06003393 RID: 13203 RVA: 0x0011A7B2 File Offset: 0x001189B2
			internal void EndDragNotification()
			{
				this.ProcessingDrag = false;
			}

			// Token: 0x06003394 RID: 13204 RVA: 0x0011A7BB File Offset: 0x001189BB
			internal void InvalidateAdornerWindow()
			{
				if (this.DesignerFrameValid)
				{
					this.designerFrame.Invalidate(true);
					this.designerFrame.Update();
				}
			}

			// Token: 0x06003395 RID: 13205 RVA: 0x0011A7DC File Offset: 0x001189DC
			internal void InvalidateAdornerWindow(Region region)
			{
				if (this.DesignerFrameValid)
				{
					Point autoScrollPosition = ((DesignerFrame)this.designerFrame).AutoScrollPosition;
					region.Translate(autoScrollPosition.X, autoScrollPosition.Y);
					this.designerFrame.Invalidate(region, true);
					this.designerFrame.Update();
				}
			}

			// Token: 0x06003396 RID: 13206 RVA: 0x0011A830 File Offset: 0x00118A30
			internal void InvalidateAdornerWindow(Rectangle rectangle)
			{
				if (this.DesignerFrameValid)
				{
					Point autoScrollPosition = ((DesignerFrame)this.designerFrame).AutoScrollPosition;
					rectangle.Offset(autoScrollPosition.X, autoScrollPosition.Y);
					this.designerFrame.Invalidate(rectangle, true);
					this.designerFrame.Update();
				}
			}

			// Token: 0x06003397 RID: 13207 RVA: 0x0011A884 File Offset: 0x00118A84
			protected override void OnDragDrop(DragEventArgs e)
			{
				try
				{
					this.behaviorService.OnDragDrop(e);
				}
				finally
				{
					this.ProcessingDrag = false;
				}
			}

			// Token: 0x06003398 RID: 13208 RVA: 0x0011A8B8 File Offset: 0x00118AB8
			private static bool IsLocalDrag(DragEventArgs e)
			{
				if (e.Data is DropSourceBehavior.BehaviorDataObject)
				{
					return true;
				}
				string[] formats = e.Data.GetFormats();
				for (int i = 0; i < formats.Length; i++)
				{
					if (formats[i].Length == ".NET Toolbox Item".Length && string.Equals(".NET Toolbox Item", formats[i]))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06003399 RID: 13209 RVA: 0x0011A914 File Offset: 0x00118B14
			protected override void OnDragEnter(DragEventArgs e)
			{
				this.ProcessingDrag = true;
				if (!BehaviorService.AdornerWindow.IsLocalDrag(e))
				{
					this.behaviorService.validDragArgs = e;
					NativeMethods.POINT point = new NativeMethods.POINT();
					NativeMethods.GetCursorPos(point);
					NativeMethods.MapWindowPoints(IntPtr.Zero, base.Handle, point, 1);
					Point point2 = new Point(point.x, point.y);
					this.behaviorService.PropagateHitTest(point2);
				}
				this.behaviorService.OnDragEnter(null, e);
			}

			// Token: 0x0600339A RID: 13210 RVA: 0x0011A98C File Offset: 0x00118B8C
			protected override void OnDragLeave(EventArgs e)
			{
				this.behaviorService.validDragArgs = null;
				try
				{
					this.behaviorService.OnDragLeave(null, e);
				}
				finally
				{
					this.ProcessingDrag = false;
				}
			}

			// Token: 0x0600339B RID: 13211 RVA: 0x0011A9CC File Offset: 0x00118BCC
			protected override void OnDragOver(DragEventArgs e)
			{
				this.ProcessingDrag = true;
				if (!BehaviorService.AdornerWindow.IsLocalDrag(e))
				{
					this.behaviorService.validDragArgs = e;
					NativeMethods.POINT point = new NativeMethods.POINT();
					NativeMethods.GetCursorPos(point);
					NativeMethods.MapWindowPoints(IntPtr.Zero, base.Handle, point, 1);
					Point point2 = new Point(point.x, point.y);
					this.behaviorService.PropagateHitTest(point2);
				}
				this.behaviorService.OnDragOver(e);
			}

			// Token: 0x0600339C RID: 13212 RVA: 0x0011AA40 File Offset: 0x00118C40
			protected override void OnGiveFeedback(GiveFeedbackEventArgs e)
			{
				this.behaviorService.OnGiveFeedback(e);
			}

			// Token: 0x0600339D RID: 13213 RVA: 0x0011AA4E File Offset: 0x00118C4E
			protected override void OnQueryContinueDrag(QueryContinueDragEventArgs e)
			{
				this.behaviorService.OnQueryContinueDrag(e);
			}

			// Token: 0x0600339E RID: 13214 RVA: 0x0011AA5C File Offset: 0x00118C5C
			internal void StartDragNotification()
			{
				this.ProcessingDrag = true;
			}

			// Token: 0x0600339F RID: 13215 RVA: 0x0011AA68 File Offset: 0x00118C68
			protected override void WndProc(ref Message m)
			{
				if (m.Msg == BehaviorService.WM_GETALLSNAPLINES)
				{
					this.behaviorService.TestHook_GetAllSnapLines(ref m);
				}
				else if (m.Msg == BehaviorService.WM_GETRECENTSNAPLINES)
				{
					this.behaviorService.TestHook_GetRecentSnapLines(ref m);
				}
				int msg = m.Msg;
				if (msg != 15)
				{
					if (msg != 132)
					{
						if (msg != 533)
						{
							base.WndProc(ref m);
							return;
						}
						base.WndProc(ref m);
						this.behaviorService.OnLoseCapture();
						return;
					}
				}
				else
				{
					IntPtr intPtr = NativeMethods.CreateRectRgn(0, 0, 0, 0);
					NativeMethods.GetUpdateRgn(m.HWnd, intPtr, true);
					NativeMethods.RECT rect = default(NativeMethods.RECT);
					NativeMethods.GetUpdateRect(m.HWnd, ref rect, true);
					Rectangle rectangle = new Rectangle(rect.left, rect.top, rect.right - rect.left, rect.bottom - rect.top);
					try
					{
						using (Region region = Region.FromHrgn(intPtr))
						{
							this.DefWndProc(ref m);
							using (Graphics graphics = Graphics.FromHwnd(m.HWnd))
							{
								using (PaintEventArgs e = new PaintEventArgs(graphics, rectangle))
								{
									graphics.Clip = region;
									this.behaviorService.PropagatePaint(e);
									return;
								}
							}
						}
					}
					finally
					{
						NativeMethods.DeleteObject(intPtr);
					}
				}
				Point point = new Point((int)((short)NativeMethods.Util.LOWORD((int)(long)m.LParam)), (int)((short)NativeMethods.Util.HIWORD((int)(long)m.LParam)));
				NativeMethods.POINT point2 = new NativeMethods.POINT();
				point2.x = 0;
				point2.y = 0;
				NativeMethods.MapWindowPoints(IntPtr.Zero, base.Handle, point2, 1);
				point.Offset(point2.x, point2.y);
				if (this.behaviorService.PropagateHitTest(point) && !this.ProcessingDrag)
				{
					m.Result = (IntPtr)(-1);
					return;
				}
				m.Result = (IntPtr)1;
			}

			// Token: 0x060033A0 RID: 13216 RVA: 0x0011AC88 File Offset: 0x00118E88
			private bool WndProcProxy(ref Message m, int x, int y)
			{
				Point point = new Point(x, y);
				this.behaviorService.PropagateHitTest(point);
				int msg = m.Msg;
				switch (msg)
				{
				case 512:
					if (this.behaviorService.OnMouseMove(Control.MouseButtons, point))
					{
						return false;
					}
					break;
				case 513:
					if (this.behaviorService.OnMouseDown(MouseButtons.Left, point))
					{
						return false;
					}
					break;
				case 514:
					if (this.behaviorService.OnMouseUp(MouseButtons.Left))
					{
						return false;
					}
					break;
				case 515:
					if (this.behaviorService.OnMouseDoubleClick(MouseButtons.Left, point))
					{
						return false;
					}
					break;
				case 516:
					if (this.behaviorService.OnMouseDown(MouseButtons.Right, point))
					{
						return false;
					}
					break;
				case 517:
					if (this.behaviorService.OnMouseUp(MouseButtons.Right))
					{
						return false;
					}
					break;
				case 518:
					if (this.behaviorService.OnMouseDoubleClick(MouseButtons.Right, point))
					{
						return false;
					}
					break;
				default:
					if (msg == 673)
					{
						if (this.behaviorService.OnMouseHover(point))
						{
							return false;
						}
					}
					break;
				}
				return true;
			}

			// Token: 0x0400227F RID: 8831
			private BehaviorService behaviorService;

			// Token: 0x04002280 RID: 8832
			private Control designerFrame;

			// Token: 0x04002281 RID: 8833
			private static BehaviorService.AdornerWindow.MouseHook mouseHook;

			// Token: 0x04002282 RID: 8834
			private static List<BehaviorService.AdornerWindow> AdornerWindowList = new List<BehaviorService.AdornerWindow>();

			// Token: 0x04002283 RID: 8835
			private bool processingDrag;

			// Token: 0x020005F4 RID: 1524
			private class MouseHook
			{
				// Token: 0x060034F5 RID: 13557 RVA: 0x0011F4A5 File Offset: 0x0011D6A5
				public MouseHook()
				{
					this.HookMouse();
				}

				// Token: 0x060034F6 RID: 13558 RVA: 0x0011F4BE File Offset: 0x0011D6BE
				public void Dispose()
				{
					this.UnhookMouse();
				}

				// Token: 0x060034F7 RID: 13559 RVA: 0x0011F4C8 File Offset: 0x0011D6C8
				private void HookMouse()
				{
					lock (this)
					{
						if (!(this.mouseHookHandle != IntPtr.Zero) && BehaviorService.AdornerWindow.AdornerWindowList.Count != 0)
						{
							if (this.thisProcessID == 0)
							{
								BehaviorService.AdornerWindow adornerWindow = BehaviorService.AdornerWindow.AdornerWindowList[0];
								UnsafeNativeMethods.GetWindowThreadProcessId(new HandleRef(adornerWindow, adornerWindow.Handle), out this.thisProcessID);
							}
							UnsafeNativeMethods.HookProc hookProc = new UnsafeNativeMethods.HookProc(this.MouseHookProc);
							this.mouseHookRoot = GCHandle.Alloc(hookProc);
							this.mouseHookHandle = UnsafeNativeMethods.SetWindowsHookEx(7, hookProc, new HandleRef(null, IntPtr.Zero), AppDomain.GetCurrentThreadId());
							if (this.mouseHookHandle != IntPtr.Zero)
							{
								this.isHooked = true;
							}
						}
					}
				}

				// Token: 0x060034F8 RID: 13560 RVA: 0x0011F59C File Offset: 0x0011D79C
				private unsafe IntPtr MouseHookProc(int nCode, IntPtr wparam, IntPtr lparam)
				{
					if (this.isHooked && nCode == 0)
					{
						NativeMethods.MOUSEHOOKSTRUCT* ptr = (NativeMethods.MOUSEHOOKSTRUCT*)(void*)lparam;
						if (ptr != null)
						{
							try
							{
								if (this.ProcessMouseMessage(ptr->hWnd, (int)(long)wparam, ptr->pt_x, ptr->pt_y))
								{
									return (IntPtr)1;
								}
							}
							catch (Exception ex)
							{
								this.currentAdornerWindow.Capture = false;
								if (ex != CheckoutException.Canceled)
								{
									this.currentAdornerWindow.behaviorService.ShowError(ex);
								}
								if (ClientUtils.IsCriticalException(ex))
								{
									throw;
								}
							}
							finally
							{
								this.currentAdornerWindow = null;
							}
						}
					}
					return UnsafeNativeMethods.CallNextHookEx(new HandleRef(this, this.mouseHookHandle), nCode, wparam, lparam);
				}

				// Token: 0x060034F9 RID: 13561 RVA: 0x0011F658 File Offset: 0x0011D858
				private void UnhookMouse()
				{
					lock (this)
					{
						if (this.mouseHookHandle != IntPtr.Zero)
						{
							UnsafeNativeMethods.UnhookWindowsHookEx(new HandleRef(this, this.mouseHookHandle));
							this.mouseHookRoot.Free();
							this.mouseHookHandle = IntPtr.Zero;
							this.isHooked = false;
						}
					}
				}

				// Token: 0x060034FA RID: 13562 RVA: 0x0011F6D0 File Offset: 0x0011D8D0
				private bool ProcessMouseMessage(IntPtr hWnd, int msg, int x, int y)
				{
					if (this.processingMessage)
					{
						return false;
					}
					new NamedPermissionSet("FullTrust").Assert();
					foreach (BehaviorService.AdornerWindow adornerWindow in BehaviorService.AdornerWindow.AdornerWindowList)
					{
						if (adornerWindow.DesignerFrameValid)
						{
							this.currentAdornerWindow = adornerWindow;
							IntPtr handle = adornerWindow.DesignerFrame.Handle;
							if (adornerWindow.ProcessingDrag || (hWnd != handle && SafeNativeMethods.IsChild(new HandleRef(this, handle), new HandleRef(this, hWnd))))
							{
								int num;
								UnsafeNativeMethods.GetWindowThreadProcessId(new HandleRef(null, hWnd), out num);
								if (num != this.thisProcessID)
								{
									return false;
								}
								try
								{
									this.processingMessage = true;
									NativeMethods.POINT point = new NativeMethods.POINT();
									point.x = x;
									point.y = y;
									NativeMethods.MapWindowPoints(IntPtr.Zero, adornerWindow.Handle, point, 1);
									Message message = Message.Create(hWnd, msg, (IntPtr)0, (IntPtr)BehaviorService.AdornerWindow.MouseHook.MAKELONG(point.y, point.x));
									if (message.Msg == 513)
									{
										this.lastLButtonDownTimeStamp = UnsafeNativeMethods.GetMessageTime();
									}
									else if (message.Msg == 515)
									{
										int messageTime = UnsafeNativeMethods.GetMessageTime();
										if (messageTime == this.lastLButtonDownTimeStamp)
										{
											return true;
										}
									}
									if (!adornerWindow.WndProcProxy(ref message, point.x, point.y))
									{
										return true;
									}
									break;
								}
								finally
								{
									this.processingMessage = false;
								}
							}
						}
					}
					return false;
				}

				// Token: 0x060034FB RID: 13563 RVA: 0x00107526 File Offset: 0x00105726
				public static int MAKELONG(int low, int high)
				{
					return (high << 16) | (low & 65535);
				}

				// Token: 0x0400234A RID: 9034
				private BehaviorService.AdornerWindow currentAdornerWindow;

				// Token: 0x0400234B RID: 9035
				private int thisProcessID;

				// Token: 0x0400234C RID: 9036
				private GCHandle mouseHookRoot;

				// Token: 0x0400234D RID: 9037
				private IntPtr mouseHookHandle = IntPtr.Zero;

				// Token: 0x0400234E RID: 9038
				private bool processingMessage;

				// Token: 0x0400234F RID: 9039
				private bool isHooked;

				// Token: 0x04002350 RID: 9040
				private int lastLButtonDownTimeStamp;
			}
		}

		// Token: 0x020005A2 RID: 1442
		private class MenuCommandHandler : IMenuCommandService
		{
			// Token: 0x060033A2 RID: 13218 RVA: 0x0011AD98 File Offset: 0x00118F98
			public MenuCommandHandler(BehaviorService owner, IMenuCommandService menuService)
			{
				this.owner = owner;
				this.menuService = menuService;
			}

			// Token: 0x17000A10 RID: 2576
			// (get) Token: 0x060033A3 RID: 13219 RVA: 0x0011ADB9 File Offset: 0x00118FB9
			public IMenuCommandService MenuService
			{
				get
				{
					return this.menuService;
				}
			}

			// Token: 0x060033A4 RID: 13220 RVA: 0x0011ADC1 File Offset: 0x00118FC1
			void IMenuCommandService.AddCommand(MenuCommand command)
			{
				this.menuService.AddCommand(command);
			}

			// Token: 0x060033A5 RID: 13221 RVA: 0x0011ADCF File Offset: 0x00118FCF
			void IMenuCommandService.RemoveVerb(DesignerVerb verb)
			{
				this.menuService.RemoveVerb(verb);
			}

			// Token: 0x060033A6 RID: 13222 RVA: 0x0011ADDD File Offset: 0x00118FDD
			void IMenuCommandService.RemoveCommand(MenuCommand command)
			{
				this.menuService.RemoveCommand(command);
			}

			// Token: 0x060033A7 RID: 13223 RVA: 0x0011ADEC File Offset: 0x00118FEC
			MenuCommand IMenuCommandService.FindCommand(CommandID commandID)
			{
				MenuCommand menuCommand;
				try
				{
					if (this.currentCommands.Contains(commandID))
					{
						menuCommand = null;
					}
					else
					{
						this.currentCommands.Push(commandID);
						menuCommand = this.owner.FindCommand(commandID, this.menuService);
					}
				}
				finally
				{
					this.currentCommands.Pop();
				}
				return menuCommand;
			}

			// Token: 0x060033A8 RID: 13224 RVA: 0x0011AE4C File Offset: 0x0011904C
			bool IMenuCommandService.GlobalInvoke(CommandID commandID)
			{
				return this.menuService.GlobalInvoke(commandID);
			}

			// Token: 0x060033A9 RID: 13225 RVA: 0x0011AE5A File Offset: 0x0011905A
			void IMenuCommandService.ShowContextMenu(CommandID menuID, int x, int y)
			{
				this.menuService.ShowContextMenu(menuID, x, y);
			}

			// Token: 0x060033AA RID: 13226 RVA: 0x0011AE6A File Offset: 0x0011906A
			void IMenuCommandService.AddVerb(DesignerVerb verb)
			{
				this.menuService.AddVerb(verb);
			}

			// Token: 0x17000A11 RID: 2577
			// (get) Token: 0x060033AB RID: 13227 RVA: 0x0011AE78 File Offset: 0x00119078
			DesignerVerbCollection IMenuCommandService.Verbs
			{
				get
				{
					return this.menuService.Verbs;
				}
			}

			// Token: 0x04002284 RID: 8836
			private BehaviorService owner;

			// Token: 0x04002285 RID: 8837
			private IMenuCommandService menuService;

			// Token: 0x04002286 RID: 8838
			private Stack<CommandID> currentCommands = new Stack<CommandID>();
		}
	}
}
