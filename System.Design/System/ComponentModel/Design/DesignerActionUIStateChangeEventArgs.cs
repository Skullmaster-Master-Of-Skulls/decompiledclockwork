using System;

namespace System.ComponentModel.Design
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.Design.DesignerActionUIService.DesignerActionUIStateChange" /> event.</summary>
	// Token: 0x020001A9 RID: 425
	public class DesignerActionUIStateChangeEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionUIStateChangeEventArgs" /> class.</summary>
		/// <param name="relatedObject">The object that is associated with the panel.</param>
		/// <param name="changeType">A value that specifies whether the panel is being displayed or hidden.</param>
		// Token: 0x06000FB4 RID: 4020 RVA: 0x00059C82 File Offset: 0x00057E82
		public DesignerActionUIStateChangeEventArgs(object relatedObject, DesignerActionUIStateChangeType changeType)
		{
			this.relatedObject = relatedObject;
			this.changeType = changeType;
		}

		/// <summary>Gets a flag indicating whether the smart tag panel is being displayed or hidden.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.DesignerActionUIStateChangeType" /> that indicates the state of the panel.</returns>
		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x00059C98 File Offset: 0x00057E98
		public DesignerActionUIStateChangeType ChangeType
		{
			get
			{
				return this.changeType;
			}
		}

		/// <summary>Gets the object that is associated with the smart tag panel.</summary>
		/// <returns>The <see cref="T:System.Object" /> associated with the smart tag panel.</returns>
		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x00059CA0 File Offset: 0x00057EA0
		public object RelatedObject
		{
			get
			{
				return this.relatedObject;
			}
		}

		// Token: 0x0400092D RID: 2349
		private object relatedObject;

		// Token: 0x0400092E RID: 2350
		private DesignerActionUIStateChangeType changeType;
	}
}
