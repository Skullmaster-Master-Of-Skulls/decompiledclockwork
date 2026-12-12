using System;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002A8 RID: 680
	internal class ContainerSelectorActiveEventArgs : EventArgs
	{
		// Token: 0x06001AAD RID: 6829 RVA: 0x0009C200 File Offset: 0x0009A400
		public ContainerSelectorActiveEventArgs(object component)
			: this(component, ContainerSelectorActiveEventArgsType.Mouse)
		{
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x0009C20A File Offset: 0x0009A40A
		public ContainerSelectorActiveEventArgs(object component, ContainerSelectorActiveEventArgsType eventType)
		{
			this.component = component;
			this.eventType = eventType;
		}

		// Token: 0x04001605 RID: 5637
		private readonly object component;

		// Token: 0x04001606 RID: 5638
		private readonly ContainerSelectorActiveEventArgsType eventType;
	}
}
