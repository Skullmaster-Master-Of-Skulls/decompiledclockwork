using System;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000343 RID: 835
	internal class TabPageDesigner : PanelDesigner
	{
		// Token: 0x06002128 RID: 8488 RVA: 0x000CAE08 File Offset: 0x000C9008
		public override bool CanBeParentedTo(IDesigner parentDesigner)
		{
			return parentDesigner != null && parentDesigner.Component is TabControl;
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06002129 RID: 8489 RVA: 0x000CAE20 File Offset: 0x000C9020
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules selectionRules = base.SelectionRules;
				Control control = this.Control;
				if (control != null && control.Parent is TabControl)
				{
					selectionRules &= ~(SelectionRules.TopSizeable | SelectionRules.BottomSizeable | SelectionRules.LeftSizeable | SelectionRules.RightSizeable);
				}
				return selectionRules;
			}
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x000CAE51 File Offset: 0x000C9051
		internal void OnDragDropInternal(DragEventArgs de)
		{
			this.OnDragDrop(de);
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x000CAE5A File Offset: 0x000C905A
		internal void OnDragEnterInternal(DragEventArgs de)
		{
			this.OnDragEnter(de);
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x000CAE63 File Offset: 0x000C9063
		internal void OnDragLeaveInternal(EventArgs e)
		{
			this.OnDragLeave(e);
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x000CAE6C File Offset: 0x000C906C
		internal void OnDragOverInternal(DragEventArgs e)
		{
			this.OnDragOver(e);
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x000CAE75 File Offset: 0x000C9075
		internal void OnGiveFeedbackInternal(GiveFeedbackEventArgs e)
		{
			this.OnGiveFeedback(e);
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x000CAE80 File Offset: 0x000C9080
		protected override ControlBodyGlyph GetControlGlyph(GlyphSelectionType selectionType)
		{
			this.OnSetCursor();
			Rectangle empty = Rectangle.Empty;
			return new ControlBodyGlyph(empty, Cursor.Current, this.Control, this);
		}
	}
}
