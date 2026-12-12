using System;

namespace System.IO.Ports
{
	/// <summary>Specifies the parity bit for a <see cref="T:System.IO.Ports.SerialPort" /> object.</summary>
	// Token: 0x02000409 RID: 1033
	public enum Parity
	{
		/// <summary>No parity check occurs.</summary>
		// Token: 0x040020DF RID: 8415
		None,
		/// <summary>Sets the parity bit so that the count of bits set is an odd number.</summary>
		// Token: 0x040020E0 RID: 8416
		Odd,
		/// <summary>Sets the parity bit so that the count of bits set is an even number.</summary>
		// Token: 0x040020E1 RID: 8417
		Even,
		/// <summary>Leaves the parity bit set to 1.</summary>
		// Token: 0x040020E2 RID: 8418
		Mark,
		/// <summary>Leaves the parity bit set to 0.</summary>
		// Token: 0x040020E3 RID: 8419
		Space
	}
}
