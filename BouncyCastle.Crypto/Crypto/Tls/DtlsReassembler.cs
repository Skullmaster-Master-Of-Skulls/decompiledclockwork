using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000449 RID: 1097
	internal class DtlsReassembler
	{
		// Token: 0x06001D57 RID: 7511 RVA: 0x0009B37C File Offset: 0x0009A37C
		internal DtlsReassembler(byte msg_type, int length)
		{
			this.mMsgType = msg_type;
			this.mBody = new byte[length];
			this.mMissing.Add(new DtlsReassembler.Range(0, length));
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x0009B3C0 File Offset: 0x0009A3C0
		internal byte MsgType
		{
			get
			{
				return this.mMsgType;
			}
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x0009B3D4 File Offset: 0x0009A3D4
		internal byte[] GetBodyIfComplete()
		{
			if (this.mMissing.Count != 0)
			{
				return null;
			}
			return this.mBody;
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x0009B3F8 File Offset: 0x0009A3F8
		internal void ContributeFragment(byte msg_type, int length, byte[] buf, int off, int fragment_offset, int fragment_length)
		{
			int num = fragment_offset + fragment_length;
			if (this.mMsgType != msg_type || this.mBody.Length != length || num > length)
			{
				return;
			}
			if (fragment_length == 0)
			{
				if (fragment_offset == 0 && this.mMissing.Count > 0)
				{
					DtlsReassembler.Range range = (DtlsReassembler.Range)this.mMissing[0];
					if (range.End == 0)
					{
						this.mMissing.RemoveAt(0);
					}
				}
				return;
			}
			for (int i = 0; i < this.mMissing.Count; i++)
			{
				DtlsReassembler.Range range2 = (DtlsReassembler.Range)this.mMissing[i];
				if (range2.Start >= num)
				{
					return;
				}
				if (range2.End > fragment_offset)
				{
					int num2 = Math.Max(range2.Start, fragment_offset);
					int num3 = Math.Min(range2.End, num);
					int num4 = num3 - num2;
					Array.Copy(buf, off + num2 - fragment_offset, this.mBody, num2, num4);
					if (num2 == range2.Start)
					{
						if (num3 == range2.End)
						{
							this.mMissing.RemoveAt(i--);
						}
						else
						{
							range2.Start = num3;
						}
					}
					else
					{
						if (num3 != range2.End)
						{
							this.mMissing.Insert(++i, new DtlsReassembler.Range(num3, range2.End));
						}
						range2.End = num2;
					}
				}
			}
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x0009B544 File Offset: 0x0009A544
		internal void Reset()
		{
			this.mMissing.Clear();
			this.mMissing.Add(new DtlsReassembler.Range(0, this.mBody.Length));
		}

		// Token: 0x0400128B RID: 4747
		private readonly byte mMsgType;

		// Token: 0x0400128C RID: 4748
		private readonly byte[] mBody;

		// Token: 0x0400128D RID: 4749
		private readonly IList mMissing = Platform.CreateArrayList();

		// Token: 0x0200044A RID: 1098
		private class Range
		{
			// Token: 0x06001D5C RID: 7516 RVA: 0x0009B578 File Offset: 0x0009A578
			internal Range(int start, int end)
			{
				this.mStart = start;
				this.mEnd = end;
			}

			// Token: 0x17000524 RID: 1316
			// (get) Token: 0x06001D5D RID: 7517 RVA: 0x0009B59C File Offset: 0x0009A59C
			// (set) Token: 0x06001D5E RID: 7518 RVA: 0x0009B5B0 File Offset: 0x0009A5B0
			public int Start
			{
				get
				{
					return this.mStart;
				}
				set
				{
					this.mStart = value;
				}
			}

			// Token: 0x17000525 RID: 1317
			// (get) Token: 0x06001D5F RID: 7519 RVA: 0x0009B5C4 File Offset: 0x0009A5C4
			// (set) Token: 0x06001D60 RID: 7520 RVA: 0x0009B5D8 File Offset: 0x0009A5D8
			public int End
			{
				get
				{
					return this.mEnd;
				}
				set
				{
					this.mEnd = value;
				}
			}

			// Token: 0x0400128E RID: 4750
			private int mStart;

			// Token: 0x0400128F RID: 4751
			private int mEnd;
		}
	}
}
