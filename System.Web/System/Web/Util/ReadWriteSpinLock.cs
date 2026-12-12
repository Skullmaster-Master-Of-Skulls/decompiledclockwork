using System;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x02000217 RID: 535
	internal struct ReadWriteSpinLock
	{
		// Token: 0x060019D7 RID: 6615 RVA: 0x00050B24 File Offset: 0x0004ED24
		private static bool WriterWaiting(int bits)
		{
			return (bits & 1073741824) != 0;
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x00050B30 File Offset: 0x0004ED30
		private static int WriteLockCount(int bits)
		{
			return (bits & 1073676288) >> 16;
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x00050B3C File Offset: 0x0004ED3C
		private static int ReadLockCount(int bits)
		{
			return bits & 65535;
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x00050B45 File Offset: 0x0004ED45
		private static bool NoWriters(int bits)
		{
			return (bits & 1073676288) == 0;
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x00050B51 File Offset: 0x0004ED51
		private static bool NoWritersOrWaitingWriters(int bits)
		{
			return (bits & 2147418112) == 0;
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x00050B5D File Offset: 0x0004ED5D
		private static bool NoLocks(int bits)
		{
			return (bits & -1073741825) == 0;
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x00050B69 File Offset: 0x0004ED69
		private bool WriterWaiting()
		{
			return ReadWriteSpinLock.WriterWaiting(this._bits);
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x00050B76 File Offset: 0x0004ED76
		private int WriteLockCount()
		{
			return ReadWriteSpinLock.WriteLockCount(this._bits);
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x00050B83 File Offset: 0x0004ED83
		private int ReadLockCount()
		{
			return ReadWriteSpinLock.ReadLockCount(this._bits);
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x00050B90 File Offset: 0x0004ED90
		private bool NoWriters()
		{
			return ReadWriteSpinLock.NoWriters(this._bits);
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x00050B9D File Offset: 0x0004ED9D
		private bool NoWritersOrWaitingWriters()
		{
			return ReadWriteSpinLock.NoWritersOrWaitingWriters(this._bits);
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x00050BAA File Offset: 0x0004EDAA
		private bool NoLocks()
		{
			return ReadWriteSpinLock.NoLocks(this._bits);
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x00050BB8 File Offset: 0x0004EDB8
		private int CreateNewBits(bool writerWaiting, int writeCount, int readCount)
		{
			int num = (writeCount << 16) | readCount;
			if (writerWaiting)
			{
				num |= 1073741824;
			}
			return num;
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x00050BD8 File Offset: 0x0004EDD8
		internal void AcquireReaderLock()
		{
			int hashCode = Thread.CurrentThread.GetHashCode();
			if (this._TryAcquireReaderLock(hashCode))
			{
				return;
			}
			this._Spin(true, hashCode);
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x00050C04 File Offset: 0x0004EE04
		internal void AcquireWriterLock()
		{
			int hashCode = Thread.CurrentThread.GetHashCode();
			if (this._TryAcquireWriterLock(hashCode))
			{
				return;
			}
			this._Spin(false, hashCode);
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x00050C30 File Offset: 0x0004EE30
		internal void ReleaseReaderLock()
		{
			int num = Interlocked.Decrement(ref this._bits);
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x00050C4C File Offset: 0x0004EE4C
		private void AlterWriteCountHoldingWriterLock(int oldBits, int delta)
		{
			int num = ReadWriteSpinLock.ReadLockCount(oldBits);
			int num2 = ReadWriteSpinLock.WriteLockCount(oldBits);
			int num3 = num2 + delta;
			for (;;)
			{
				int num4 = this.CreateNewBits(ReadWriteSpinLock.WriterWaiting(oldBits), num3, num);
				int num5 = Interlocked.CompareExchange(ref this._bits, num4, oldBits);
				if (num5 == oldBits)
				{
					break;
				}
				oldBits = num5;
			}
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x00050C94 File Offset: 0x0004EE94
		internal void ReleaseWriterLock()
		{
			int bits = this._bits;
			int num = ReadWriteSpinLock.WriteLockCount(bits);
			if (num == 1)
			{
				this._id = 0;
			}
			this.AlterWriteCountHoldingWriterLock(bits, -1);
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x00050CC4 File Offset: 0x0004EEC4
		private bool _TryAcquireWriterLock(int threadId)
		{
			int num = this._id;
			int num2 = this._bits;
			if (num == threadId)
			{
				this.AlterWriteCountHoldingWriterLock(num2, 1);
				return true;
			}
			if (num == 0 && ReadWriteSpinLock.NoLocks(num2))
			{
				int num3 = this.CreateNewBits(false, 1, 0);
				int num4 = Interlocked.CompareExchange(ref this._bits, num3, num2);
				if (num4 == num2)
				{
					num = this._id;
					this._id = threadId;
					return true;
				}
				num2 = num4;
			}
			if (!ReadWriteSpinLock.WriterWaiting(num2))
			{
				for (;;)
				{
					int num3 = num2 | 1073741824;
					int num4 = Interlocked.CompareExchange(ref this._bits, num3, num2);
					if (num4 == num2)
					{
						break;
					}
					num2 = num4;
				}
			}
			return false;
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x00050D50 File Offset: 0x0004EF50
		private bool _TryAcquireReaderLock(int threadId)
		{
			int bits = this._bits;
			int id = this._id;
			if (id == 0)
			{
				if (!ReadWriteSpinLock.NoWriters(bits))
				{
					return false;
				}
			}
			else if (id != threadId)
			{
				return false;
			}
			return Interlocked.CompareExchange(ref this._bits, bits + 1, bits) == bits;
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x00050D94 File Offset: 0x0004EF94
		private void _Spin(bool isReaderLock, int threadId)
		{
			int num = 0;
			double num2 = ReadWriteSpinLock.s_backOffFactors[Math.Abs(threadId) % 13];
			int num3 = (int)(4000.0 * num2);
			num3 = Math.Min(10000, num3);
			num3 = Math.Max(num3, 100);
			DateTime utcNow = DateTime.UtcNow;
			bool flag = ReadWriteSpinLock.s_disableBusyWaiting;
			for (;;)
			{
				if (isReaderLock)
				{
					if (this._TryAcquireReaderLock(threadId))
					{
						break;
					}
				}
				else if (this._TryAcquireWriterLock(threadId))
				{
					return;
				}
				if (flag)
				{
					Thread.Sleep(num);
					num ^= 1;
				}
				else
				{
					int num4 = num3;
					for (;;)
					{
						if (isReaderLock)
						{
							if (this.NoWritersOrWaitingWriters())
							{
								break;
							}
						}
						else if (this.NoLocks())
						{
							break;
						}
						if (--num4 < 0)
						{
							Thread.Sleep(num);
							num3 /= 2;
							num3 = Math.Max(num3, 100);
							num4 = num3;
							num ^= 1;
						}
						else
						{
							Thread.SpinWait(10);
						}
					}
				}
			}
		}

		// Token: 0x040017EC RID: 6124
		private int _bits;

		// Token: 0x040017ED RID: 6125
		private int _id;

		// Token: 0x040017EE RID: 6126
		private static bool s_disableBusyWaiting = SystemInfo.GetNumProcessCPUs() == 1;

		// Token: 0x040017EF RID: 6127
		private const int BACK_OFF_FACTORS_LENGTH = 13;

		// Token: 0x040017F0 RID: 6128
		private static readonly double[] s_backOffFactors = new double[]
		{
			1.02, 0.965, 0.89, 1.065, 1.025, 1.115, 0.94, 0.995, 1.05, 1.08,
			0.915, 0.98, 1.01
		};

		// Token: 0x040017F1 RID: 6129
		private const int WRITER_WAITING_MASK = 1073741824;

		// Token: 0x040017F2 RID: 6130
		private const int WRITE_COUNT_MASK = 1073676288;

		// Token: 0x040017F3 RID: 6131
		private const int READ_COUNT_MASK = 65535;

		// Token: 0x040017F4 RID: 6132
		private const int WRITER_WAITING_SHIFT = 30;

		// Token: 0x040017F5 RID: 6133
		private const int WRITE_COUNT_SHIFT = 16;
	}
}
