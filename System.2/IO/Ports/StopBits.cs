using System;

namespace System.IO.Ports
{
	/// <summary>Specifies the number of stop bits used on the <see cref="T:System.IO.Ports.SerialPort" /> object.</summary>
	// Token: 0x02000415 RID: 1045
	public enum StopBits
	{
		/// <summary>No stop bits are used. This value is not supported by the <see cref="P:System.IO.Ports.SerialPort.StopBits" /> property.</summary>
		// Token: 0x0400213F RID: 8511
		None,
		/// <summary>One stop bit is used.</summary>
		// Token: 0x04002140 RID: 8512
		One,
		/// <summary>Two stop bits are used.</summary>
		// Token: 0x04002141 RID: 8513
		Two,
		/// <summary>1.5 stop bits are used.</summary>
		// Token: 0x04002142 RID: 8514
		OnePointFive
	}
}
