using System;

namespace System.IO.Ports
{
	/// <summary>Specifies the type of change that occurred on the <see cref="T:System.IO.Ports.SerialPort" /> object.</summary>
	// Token: 0x0200040D RID: 1037
	public enum SerialPinChange
	{
		/// <summary>The Clear to Send (CTS) signal changed state. This signal is used to indicate whether data can be sent over the serial port.</summary>
		// Token: 0x040020EC RID: 8428
		CtsChanged = 8,
		/// <summary>The Data Set Ready (DSR) signal changed state. This signal is used to indicate whether the device on the serial port is ready to operate.</summary>
		// Token: 0x040020ED RID: 8429
		DsrChanged = 16,
		/// <summary>The Carrier Detect (CD) signal changed state. This signal is used to indicate whether a modem is connected to a working phone line and a data carrier signal is detected.</summary>
		// Token: 0x040020EE RID: 8430
		CDChanged = 32,
		/// <summary>A ring indicator was detected.</summary>
		// Token: 0x040020EF RID: 8431
		Ring = 256,
		/// <summary>A break was detected on input.</summary>
		// Token: 0x040020F0 RID: 8432
		Break = 64
	}
}
