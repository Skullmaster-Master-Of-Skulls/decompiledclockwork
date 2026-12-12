using System;

namespace System.IO.Ports
{
	/// <summary>Provides data for the <see cref="E:System.IO.Ports.SerialPort.DataReceived" /> event.</summary>
	// Token: 0x02000412 RID: 1042
	public class SerialDataReceivedEventArgs : EventArgs
	{
		// Token: 0x06002708 RID: 9992 RVA: 0x000B392C File Offset: 0x000B1B2C
		internal SerialDataReceivedEventArgs(SerialData eventCode)
		{
			this.receiveType = eventCode;
		}

		/// <summary>Gets or sets the event type.</summary>
		/// <returns>One of the <see cref="T:System.IO.Ports.SerialData" /> values.</returns>
		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06002709 RID: 9993 RVA: 0x000B393B File Offset: 0x000B1B3B
		public SerialData EventType
		{
			get
			{
				return this.receiveType;
			}
		}

		// Token: 0x04002126 RID: 8486
		internal SerialData receiveType;
	}
}
