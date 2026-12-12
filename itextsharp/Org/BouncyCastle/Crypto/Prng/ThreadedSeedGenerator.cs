using System;
using System.Threading;

namespace Org.BouncyCastle.Crypto.Prng
{
	/// A thread based seed generator - one source of randomness.
	/// <p>
	/// Based on an idea from Marcus Lippert.
	/// </p>
	// Token: 0x02000612 RID: 1554
	public class ThreadedSeedGenerator
	{
		/// Generate seed bytes. Set fast to false for best quality.
		/// <p>
		/// If fast is set to true, the code should be round about 8 times faster when
		/// generating a long sequence of random bytes. 20 bytes of random values using
		/// the fast mode take less than half a second on a Nokia e70. If fast is set to false,
		/// it takes round about 2500 ms.
		/// </p>
		/// @param numBytes the number of bytes to generate
		/// @param fast true if fast mode should be used
		// Token: 0x060034F7 RID: 13559 RVA: 0x00148AED File Offset: 0x00147AED
		public byte[] GenerateSeed(int numBytes, bool fast)
		{
			return new ThreadedSeedGenerator.SeedGenerator().GenerateSeed(numBytes, fast);
		}

		// Token: 0x02000613 RID: 1555
		private class SeedGenerator
		{
			// Token: 0x060034F9 RID: 13561 RVA: 0x00148B03 File Offset: 0x00147B03
			private void Run(object ignored)
			{
				while (!this.stop)
				{
					this.counter++;
				}
			}

			// Token: 0x060034FA RID: 13562 RVA: 0x00148B24 File Offset: 0x00147B24
			public byte[] GenerateSeed(int numBytes, bool fast)
			{
				this.counter = 0;
				this.stop = false;
				byte[] array = new byte[numBytes];
				int num = 0;
				int num2 = (fast ? numBytes : (numBytes * 8));
				ThreadPool.QueueUserWorkItem(new WaitCallback(this.Run));
				for (int i = 0; i < num2; i++)
				{
					while (this.counter == num)
					{
						try
						{
							Thread.Sleep(1);
						}
						catch (Exception)
						{
						}
					}
					num = this.counter;
					if (fast)
					{
						array[i] = (byte)num;
					}
					else
					{
						int num3 = i / 8;
						array[num3] = (byte)(((int)array[num3] << 1) | (num & 1));
					}
				}
				this.stop = true;
				return array;
			}

			// Token: 0x04002375 RID: 9077
			private volatile int counter;

			// Token: 0x04002376 RID: 9078
			private volatile bool stop;
		}
	}
}
