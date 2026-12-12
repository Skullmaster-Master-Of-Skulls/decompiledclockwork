using System;
using System.ComponentModel.Design;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Represents the <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> objects that are managed by a <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
	// Token: 0x02000372 RID: 882
	public abstract class Behavior
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> class.</summary>
		// Token: 0x06002415 RID: 9237 RVA: 0x0000362F File Offset: 0x0000182F
		protected Behavior()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> class with the given <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		/// <param name="callParentBehavior">
		///   <see langword="true" /> if the parent behavior should be called if it exists; otherwise, <see langword="false" />.</param>
		/// <param name="behaviorService">The <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" /> to use.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="callParentBehavior" /> is <see langword="true" />, and <paramref name="behaviorService" /> is <see langword="null" />.</exception>
		// Token: 0x06002416 RID: 9238 RVA: 0x000E0675 File Offset: 0x000DE875
		protected Behavior(bool callParentBehavior, BehaviorService behaviorService)
		{
			if (callParentBehavior && behaviorService == null)
			{
				throw new ArgumentException("behaviorService");
			}
			this.callParentBehavior = callParentBehavior;
			this.bhvSvc = behaviorService;
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06002417 RID: 9239 RVA: 0x000E069C File Offset: 0x000DE89C
		private Behavior GetNextBehavior
		{
			get
			{
				if (this.bhvSvc != null)
				{
					return this.bhvSvc.GetNextBehavior(this);
				}
				return null;
			}
		}

		/// <summary>Gets the cursor that should be displayed for this behavior.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.Cursor" /> that represents the cursor that should be displayed for this behavior.</returns>
		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06002418 RID: 9240 RVA: 0x000E06B4 File Offset: 0x000DE8B4
		public virtual Cursor Cursor
		{
			get
			{
				return Cursors.Default;
			}
		}

		/// <summary>Gets a value indicating whether <see cref="T:System.ComponentModel.Design.MenuCommand" /> objects should be disabled.</summary>
		/// <returns>
		///   <see langword="true" /> if all <see cref="T:System.ComponentModel.Design.MenuCommand" /> objects the designer receives should have states set to <c>Enabled = false</c> when this <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> is active; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x000E06BB File Offset: 0x000DE8BB
		public virtual bool DisableAllCommands
		{
			get
			{
				return this.callParentBehavior && this.GetNextBehavior != null && this.GetNextBehavior.DisableAllCommands;
			}
		}

		/// <summary>Intercepts commands.</summary>
		/// <param name="commandId">A <see cref="T:System.ComponentModel.Design.CommandID" /> object.</param>
		/// <returns>A <see cref="T:System.ComponentModel.Design.MenuCommand" />. By default, <see cref="M:System.Windows.Forms.Design.Behavior.Behavior.FindCommand(System.ComponentModel.Design.CommandID)" /> returns <see langword="null" />.</returns>
		// Token: 0x0600241A RID: 9242 RVA: 0x000E06DC File Offset: 0x000DE8DC
		public virtual MenuCommand FindCommand(CommandID commandId)
		{
			MenuCommand menuCommand;
			try
			{
				if (this.callParentBehavior && this.GetNextBehavior != null)
				{
					menuCommand = this.GetNextBehavior.FindCommand(commandId);
				}
				else
				{
					menuCommand = null;
				}
			}
			catch
			{
				menuCommand = null;
			}
			return menuCommand;
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x000E0724 File Offset: 0x000DE924
		private bool GlyphIsValid(Glyph g)
		{
			return g != null && g.Behavior != null && g.Behavior != this;
		}

		/// <summary>Called by the adorner window when it loses mouse capture.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> on which to invoke drag-and-drop behavior.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x0600241C RID: 9244 RVA: 0x000E073F File Offset: 0x000DE93F
		public virtual void OnLoseCapture(Glyph g, EventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnLoseCapture(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnLoseCapture(g, e);
			}
		}

		/// <summary>Called when any double-click message enters the adorner window of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <param name="button">A <see cref="T:System.Windows.Forms.MouseButtons" /> value indicating which button was clicked.</param>
		/// <param name="mouseLoc">The location at which the click occurred.</param>
		/// <returns>
		///   <see langword="true" /> if the message was handled; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600241D RID: 9245 RVA: 0x000E0775 File Offset: 0x000DE975
		public virtual bool OnMouseDoubleClick(Glyph g, MouseButtons button, Point mouseLoc)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseDoubleClick(g, button, mouseLoc);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseDoubleClick(g, button, mouseLoc);
		}

		/// <summary>Called when any mouse-down message enters the adorner window of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <param name="button">A <see cref="T:System.Windows.Forms.MouseButtons" /> value indicating which button was clicked.</param>
		/// <param name="mouseLoc">The location at which the click occurred.</param>
		/// <returns>
		///   <see langword="true" /> if the message was handled; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600241E RID: 9246 RVA: 0x000E07AF File Offset: 0x000DE9AF
		public virtual bool OnMouseDown(Glyph g, MouseButtons button, Point mouseLoc)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseDown(g, button, mouseLoc);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseDown(g, button, mouseLoc);
		}

		/// <summary>Called when any mouse-enter message enters the adorner window of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <returns>
		///   <see langword="true" /> if the message was handled; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600241F RID: 9247 RVA: 0x000E07E9 File Offset: 0x000DE9E9
		public virtual bool OnMouseEnter(Glyph g)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseEnter(g);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseEnter(g);
		}

		/// <summary>Called when any mouse-hover message enters the adorner window of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <param name="mouseLoc">The location at which the hover occurred.</param>
		/// <returns>
		///   <see langword="true" /> if the message was handled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002420 RID: 9248 RVA: 0x000E081F File Offset: 0x000DEA1F
		public virtual bool OnMouseHover(Glyph g, Point mouseLoc)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseHover(g, mouseLoc);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseHover(g, mouseLoc);
		}

		/// <summary>Called when any mouse-leave message enters the adorner window of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <returns>
		///   <see langword="true" /> if the message was handled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002421 RID: 9249 RVA: 0x000E0857 File Offset: 0x000DEA57
		public virtual bool OnMouseLeave(Glyph g)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseLeave(g);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseLeave(g);
		}

		/// <summary>Called when any mouse-move message enters the adorner window of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <param name="button">A <see cref="T:System.Windows.Forms.MouseButtons" /> value indicating which button was clicked.</param>
		/// <param name="mouseLoc">The location at which the move occurred.</param>
		/// <returns>
		///   <see langword="true" /> if the message was handled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002422 RID: 9250 RVA: 0x000E088D File Offset: 0x000DEA8D
		public virtual bool OnMouseMove(Glyph g, MouseButtons button, Point mouseLoc)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseMove(g, button, mouseLoc);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseMove(g, button, mouseLoc);
		}

		/// <summary>Called when any mouse-up message enters the adorner window of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <param name="button">A <see cref="T:System.Windows.Forms.MouseButtons" /> value indicating which button was clicked.</param>
		/// <returns>
		///   <see langword="true" /> if the message was handled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002423 RID: 9251 RVA: 0x000E08C7 File Offset: 0x000DEAC7
		public virtual bool OnMouseUp(Glyph g, MouseButtons button)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				return this.GetNextBehavior.OnMouseUp(g, button);
			}
			return this.GlyphIsValid(g) && g.Behavior.OnMouseUp(g, button);
		}

		/// <summary>Permits custom drag-and-drop behavior.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> object on which to invoke drag-and-drop behavior.</param>
		/// <param name="e">A <see cref="T:System.Windows.Forms.DragEventArgs" /> that contains the event data.</param>
		// Token: 0x06002424 RID: 9252 RVA: 0x000E08FF File Offset: 0x000DEAFF
		public virtual void OnDragDrop(Glyph g, DragEventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnDragDrop(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnDragDrop(g, e);
			}
		}

		/// <summary>Permits custom drag-enter behavior.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> on which to invoke drag-enter behavior.</param>
		/// <param name="e">A <see cref="T:System.Windows.Forms.DragEventArgs" /> that contains the event data.</param>
		// Token: 0x06002425 RID: 9253 RVA: 0x000E0935 File Offset: 0x000DEB35
		public virtual void OnDragEnter(Glyph g, DragEventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnDragEnter(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnDragEnter(g, e);
			}
		}

		/// <summary>Permits custom drag-leave behavior.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> on which to invoke drag-leave behavior.</param>
		/// <param name="e">A <see cref="T:System.Windows.Forms.DragEventArgs" /> that contains the event data.</param>
		// Token: 0x06002426 RID: 9254 RVA: 0x000E096B File Offset: 0x000DEB6B
		public virtual void OnDragLeave(Glyph g, EventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnDragLeave(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnDragLeave(g, e);
			}
		}

		/// <summary>Permits custom drag-over behavior.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> on which to invoke drag-over behavior.</param>
		/// <param name="e">A <see cref="T:System.Windows.Forms.DragEventArgs" /> that contains the event data.</param>
		// Token: 0x06002427 RID: 9255 RVA: 0x000E09A4 File Offset: 0x000DEBA4
		public virtual void OnDragOver(Glyph g, DragEventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnDragOver(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnDragOver(g, e);
				return;
			}
			if (e.Effect != DragDropEffects.None)
			{
				e.Effect = ((Control.ModifierKeys == Keys.Control) ? DragDropEffects.Copy : DragDropEffects.Move);
			}
		}

		/// <summary>Permits custom drag-and-drop feedback behavior.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> on which to invoke drag-and-drop behavior.</param>
		/// <param name="e">A <see cref="T:System.Windows.Forms.GiveFeedbackEventArgs" /> that contains the event data.</param>
		// Token: 0x06002428 RID: 9256 RVA: 0x000E0A04 File Offset: 0x000DEC04
		public virtual void OnGiveFeedback(Glyph g, GiveFeedbackEventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnGiveFeedback(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnGiveFeedback(g, e);
			}
		}

		/// <summary>Sends this drag-and-drop event from the adorner window to the appropriate <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> or hit-tested <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</summary>
		/// <param name="g">A <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <param name="e">A <see cref="T:System.Windows.Forms.QueryContinueDragEventArgs" /> that contains the event data.</param>
		// Token: 0x06002429 RID: 9257 RVA: 0x000E0A3A File Offset: 0x000DEC3A
		public virtual void OnQueryContinueDrag(Glyph g, QueryContinueDragEventArgs e)
		{
			if (this.callParentBehavior && this.GetNextBehavior != null)
			{
				this.GetNextBehavior.OnQueryContinueDrag(g, e);
				return;
			}
			if (this.GlyphIsValid(g))
			{
				g.Behavior.OnQueryContinueDrag(g, e);
			}
		}

		// Token: 0x04001A4C RID: 6732
		private bool callParentBehavior;

		// Token: 0x04001A4D RID: 6733
		private BehaviorService bhvSvc;
	}
}
