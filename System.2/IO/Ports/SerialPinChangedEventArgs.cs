using System;

namespace System.IO.Ports
{
	/// <summary>Provides data for the <see cref="E:System.IO.Ports.SerialPort.PinChanged" /> event.</summary>
	// Token: 0x0200040E RID: 1038
	public class SerialPinChangedEventArgs : EventArgs
	{
		// Token: 0x060026AF RID: 9903 RVA: 0x000B1E0C File Offset: 0x000B000C
		internal SerialPinChangedEventArgs(SerialPinChange eventCode)
		{
			this.pinChanged = eventCode;
		}

		/// <summary>Gets or sets the event type.</summary>
		/// <returns>One of the <see cref="T:System.IO.Ports.SerialPinChange" /> values.</returns>
		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x060026B0 RID: 9904 RVA: 0x000B1E1B File Offset: 0x000B001B
		public SerialPinChange EventType
		{
			get
			{
				return this.pinChanged;
			}
		}

		// Token: 0x040020F1 RID: 8433
		private SerialPinChange pinChanged;
	}
}
