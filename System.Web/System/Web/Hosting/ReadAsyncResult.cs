using System;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007E6 RID: 2022
	internal class ReadAsyncResult : AsyncResultBase
	{
		// Token: 0x0600607E RID: 24702 RVA: 0x0014D634 File Offset: 0x0014B834
		internal ReadAsyncResult(AsyncCallback cb, object state, byte[] buffer, int offset, int count, bool updatePerfCounter)
			: base(cb, state)
		{
			this._buffer = buffer;
			this._offset = offset;
			this._count = count;
			this._updatePerfCounter = updatePerfCounter;
		}

		// Token: 0x0600607F RID: 24703 RVA: 0x0014D65D File Offset: 0x0014B85D
		internal override void Complete(int bytesRead, int hresult, IntPtr pbAsyncReceiveBuffer, bool synchronous)
		{
			if (this._updatePerfCounter && bytesRead > 0)
			{
				PerfCounters.IncrementCounterEx(AppPerfCounter.REQUEST_BYTES_IN, bytesRead);
			}
			if (bytesRead != 0)
			{
				this.CopyBytes(pbAsyncReceiveBuffer, bytesRead);
			}
			this._bytesRead = bytesRead;
			base.Complete(hresult, synchronous);
		}

		// Token: 0x06006080 RID: 24704 RVA: 0x0014D690 File Offset: 0x0014B890
		private unsafe void CopyBytes(IntPtr pbAsyncReceiveBuffer, int bytesRead)
		{
			byte* ptr = (byte*)(void*)pbAsyncReceiveBuffer;
			byte[] array;
			byte* ptr2;
			if ((array = this._buffer) == null || array.Length == 0)
			{
				ptr2 = null;
			}
			else
			{
				ptr2 = &array[0];
			}
			StringUtil.memcpyimpl(ptr, ptr2 + this._offset, bytesRead);
			array = null;
		}

		// Token: 0x17001B83 RID: 7043
		// (get) Token: 0x06006081 RID: 24705 RVA: 0x0014D6D2 File Offset: 0x0014B8D2
		// (set) Token: 0x06006082 RID: 24706 RVA: 0x0014D6DA File Offset: 0x0014B8DA
		internal int BytesRead
		{
			get
			{
				return this._bytesRead;
			}
			set
			{
				this._bytesRead = value;
			}
		}

		// Token: 0x04003255 RID: 12885
		private int _bytesRead;

		// Token: 0x04003256 RID: 12886
		private byte[] _buffer;

		// Token: 0x04003257 RID: 12887
		private int _offset;

		// Token: 0x04003258 RID: 12888
		private int _count;

		// Token: 0x04003259 RID: 12889
		private bool _updatePerfCounter;
	}
}
