using System;

namespace Ionic.Zlib
{
	/// <summary>
	/// Computes an Adler-32 checksum.
	/// </summary>
	/// <remarks>
	/// The Adler checksum is similar to a CRC checksum, but faster to compute, though less
	/// reliable.  It is used in producing RFC1950 compressed streams.  The Adler checksum
	/// is a required part of the "ZLIB" standard.  Applications will almost never need to
	/// use this class directly.
	/// </remarks>
	///
	/// <exclude />
	// Token: 0x02000019 RID: 25
	public sealed class Adler
	{
		/// <summary>
		///   Calculates the Adler32 checksum.
		/// </summary>
		/// <remarks>
		///   <para>
		///     This is used within ZLIB.  You probably don't need to use this directly.
		///   </para>
		/// </remarks>
		/// <example>
		///    To compute an Adler32 checksum on a byte array:
		///  <code>
		///    var adler = Adler.Adler32(0, null, 0, 0);
		///    adler = Adler.Adler32(adler, buffer, index, length);
		///  </code>
		/// </example>
		// Token: 0x060000C9 RID: 201 RVA: 0x000098D8 File Offset: 0x00007AD8
		public static uint Adler32(uint adler, byte[] buf, int index, int len)
		{
			if (buf == null)
			{
				return 1U;
			}
			uint num = adler & 65535U;
			uint num2 = (adler >> 16) & 65535U;
			while (len > 0)
			{
				int i = ((len < Adler.NMAX) ? len : Adler.NMAX);
				len -= i;
				while (i >= 16)
				{
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					num += (uint)buf[index++];
					num2 += num;
					i -= 16;
				}
				if (i != 0)
				{
					do
					{
						num += (uint)buf[index++];
						num2 += num;
					}
					while (--i != 0);
				}
				num %= Adler.BASE;
				num2 %= Adler.BASE;
			}
			return (num2 << 16) | num;
		}

		// Token: 0x04000125 RID: 293
		private static readonly uint BASE = 65521U;

		// Token: 0x04000126 RID: 294
		private static readonly int NMAX = 5552;
	}
}
