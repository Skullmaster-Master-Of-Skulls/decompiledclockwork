using System;
using System.Collections;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Provides data for the <see cref="E:System.Windows.Forms.Design.Behavior.BehaviorService.BeginDrag" /> and <see cref="E:System.Windows.Forms.Design.Behavior.BehaviorService.EndDrag" /> events.</summary>
	// Token: 0x02000373 RID: 883
	public class BehaviorDragDropEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorDragDropEventArgs" /> class.</summary>
		/// <param name="dragComponents">The <see cref="T:System.Collections.ICollection" /> of <see cref="T:System.ComponentModel.IComponent" /> objects currently being dragged.</param>
		// Token: 0x0600242A RID: 9258 RVA: 0x000E0A70 File Offset: 0x000DEC70
		public BehaviorDragDropEventArgs(ICollection dragComponents)
		{
			this.dragComponents = dragComponents;
		}

		/// <summary>Gets the list of <see cref="T:System.ComponentModel.IComponent" /> objects currently being dragged.</summary>
		/// <returns>The <see cref="T:System.Collections.ICollection" /> of <see cref="T:System.ComponentModel.IComponent" /> objects currently being dragged.</returns>
		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x000E0A7F File Offset: 0x000DEC7F
		public ICollection DragComponents
		{
			get
			{
				return this.dragComponents;
			}
		}

		// Token: 0x04001A4E RID: 6734
		private ICollection dragComponents;
	}
}
