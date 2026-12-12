using System;
using System.Design;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	/// <summary>Base designer class for extending the design mode behavior of a <see cref="T:System.Windows.Forms.Control" /> which should receive scroll messages.</summary>
	// Token: 0x02000329 RID: 809
	public class ScrollableControlDesigner : ParentControlDesigner
	{
		/// <summary>Indicates whether a mouse click at the specified point should be handled by the control.</summary>
		/// <param name="pt">A <see cref="T:System.Drawing.Point" /> indicating the position at which the mouse was clicked, in screen coordinates.</param>
		/// <returns>
		///   <see langword="true" /> if a click at the specified point is to be handled by the control; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001FE4 RID: 8164 RVA: 0x000C129C File Offset: 0x000BF49C
		protected override bool GetHitTest(Point pt)
		{
			if (base.GetHitTest(pt))
			{
				return true;
			}
			ScrollableControl scrollableControl = (ScrollableControl)this.Control;
			if (scrollableControl.IsHandleCreated && scrollableControl.AutoScroll)
			{
				int num = (int)NativeMethods.SendMessage(scrollableControl.Handle, 132, (IntPtr)0, (IntPtr)NativeMethods.Util.MAKELPARAM(pt.X, pt.Y));
				if (num == 7 || num == 6)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Processes Windows messages and passes WM_HSCROLL and WM_VSCROLL messages to the control at design time.</summary>
		/// <param name="m">The <see cref="T:System.Windows.Forms.Message" /> to process.</param>
		// Token: 0x06001FE5 RID: 8165 RVA: 0x000C1310 File Offset: 0x000BF510
		protected override void WndProc(ref Message m)
		{
			base.WndProc(ref m);
			int msg = m.Msg;
			if (msg - 276 <= 1)
			{
				if (this.selManager == null)
				{
					this.selManager = this.GetService(typeof(SelectionManager)) as SelectionManager;
				}
				if (this.selManager != null)
				{
					this.selManager.Refresh();
				}
				this.Control.Invalidate();
				this.Control.Update();
			}
		}

		// Token: 0x04001899 RID: 6297
		private SelectionManager selManager;
	}
}
