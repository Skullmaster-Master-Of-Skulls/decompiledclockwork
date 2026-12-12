using System;

namespace System.IO.Ports
{
	/// <summary>Prepares data for the <see cref="E:System.IO.Ports.SerialPort.ErrorReceived" /> event.</summary>
	// Token: 0x0200040B RID: 1035
	public class SerialErrorReceivedEventArgs : EventArgs
	{
		// Token: 0x060026A9 RID: 9897 RVA: 0x000B1DF5 File Offset: 0x000AFFF5
		internal SerialErrorReceivedEventArgs(SerialError eventCode)
		{
			this.errorType = eventCode;
		}

		/// <summary>Gets or sets the event type.</summary>
		/// <returns>One of the <see cref="T:System.IO.Ports.SerialError" /> values.</returns>
		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x060026AA RID: 9898 RVA: 0x000B1E04 File Offset: 0x000B0004
		public SerialError EventType
		{
			get
			{
				return this.errorType;
			}
		}

		// Token: 0x040020EA RID: 8426
		private SerialError errorType;
	}
}
