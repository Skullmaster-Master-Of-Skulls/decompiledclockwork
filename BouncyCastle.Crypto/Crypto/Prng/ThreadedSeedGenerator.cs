using System;
using System.Threading;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003EC RID: 1004
	public class ThreadedSeedGenerator
	{
		// Token: 0x06001AC2 RID: 6850 RVA: 0x00091DCC File Offset: 0x00090DCC
		public byte[] GenerateSeed(int numBytes, bool fast)
		{
			return new ThreadedSeedGenerator.SeedGenerator().GenerateSeed(numBytes, fast);
		}

		// Token: 0x020003ED RID: 1005
		private class SeedGenerator
		{
			// Token: 0x06001AC4 RID: 6852 RVA: 0x00091DFC File Offset: 0x00090DFC
			private void Run(object ignored)
			{
				while (!this.stop)
				{
					this.counter++;
				}
			}

			// Token: 0x06001AC5 RID: 6853 RVA: 0x00091E28 File Offset: 0x00090E28
			public byte[] GenerateSeed(int numBytes, bool fast)
			{
				ThreadPriority priority = Thread.CurrentThread.Priority;
				byte[] array;
				try
				{
					Thread.CurrentThread.Priority = ThreadPriority.Normal;
					array = this.DoGenerateSeed(numBytes, fast);
				}
				finally
				{
					Thread.CurrentThread.Priority = priority;
				}
				return array;
			}

			// Token: 0x06001AC6 RID: 6854 RVA: 0x00091E80 File Offset: 0x00090E80
			private byte[] DoGenerateSeed(int numBytes, bool fast)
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

			// Token: 0x0400103D RID: 4157
			private volatile int counter = 0;

			// Token: 0x0400103E RID: 4158
			private volatile bool stop = false;
		}
	}
}
