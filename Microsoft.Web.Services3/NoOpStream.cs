using System;
using System.IO;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000034 RID: 52
	internal class NoOpStream : Stream
	{
		// Token: 0x060001BC RID: 444 RVA: 0x00007715 File Offset: 0x00006715
		internal NoOpStream()
		{
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000771D File Offset: 0x0000671D
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00007720 File Offset: 0x00006720
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00007723 File Offset: 0x00006723
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00007726 File Offset: 0x00006726
		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000772A File Offset: 0x0000672A
		public override void SetLength(long value)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00007731 File Offset: 0x00006731
		public override void Close()
		{
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00007733 File Offset: 0x00006733
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000773A File Offset: 0x0000673A
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x0000773E File Offset: 0x0000673E
		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00007745 File Offset: 0x00006745
		public override void Flush()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000774C File Offset: 0x0000674C
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00007753 File Offset: 0x00006753
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new InvalidOperationException();
		}
	}
}
