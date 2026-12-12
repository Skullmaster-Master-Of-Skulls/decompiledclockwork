using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000394 RID: 916
	internal sealed class ToolboxSnapDragDropEventArgs : DragEventArgs
	{
		// Token: 0x0600255A RID: 9562 RVA: 0x000EA244 File Offset: 0x000E8444
		public ToolboxSnapDragDropEventArgs(ToolboxSnapDragDropEventArgs.SnapDirection snapDirections, Point offset, DragEventArgs origArgs)
			: base(origArgs.Data, origArgs.KeyState, origArgs.X, origArgs.Y, origArgs.AllowedEffect, origArgs.Effect)
		{
			this.snapDirections = snapDirections;
			this.offset = offset;
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x0600255B RID: 9563 RVA: 0x000EA27E File Offset: 0x000E847E
		public ToolboxSnapDragDropEventArgs.SnapDirection SnapDirections
		{
			get
			{
				return this.snapDirections;
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x0600255C RID: 9564 RVA: 0x000EA286 File Offset: 0x000E8486
		public Point Offset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x04001B41 RID: 6977
		private ToolboxSnapDragDropEventArgs.SnapDirection snapDirections;

		// Token: 0x04001B42 RID: 6978
		private Point offset;

		// Token: 0x020005AC RID: 1452
		[Flags]
		public enum SnapDirection
		{
			// Token: 0x040022AF RID: 8879
			None = 0,
			// Token: 0x040022B0 RID: 8880
			Top = 1,
			// Token: 0x040022B1 RID: 8881
			Bottom = 2,
			// Token: 0x040022B2 RID: 8882
			Right = 4,
			// Token: 0x040022B3 RID: 8883
			Left = 8
		}
	}
}
