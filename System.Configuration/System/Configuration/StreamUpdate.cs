using System;

namespace System.Configuration
{
	// Token: 0x0200008E RID: 142
	internal class StreamUpdate
	{
		// Token: 0x060005D2 RID: 1490 RVA: 0x0001C5D6 File Offset: 0x0001A7D6
		internal StreamUpdate(string newStreamname)
		{
			this._newStreamname = newStreamname;
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001C5E5 File Offset: 0x0001A7E5
		internal string NewStreamname
		{
			get
			{
				return this._newStreamname;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0001C5ED File Offset: 0x0001A7ED
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x0001C5F5 File Offset: 0x0001A7F5
		internal bool WriteCompleted
		{
			get
			{
				return this._writeCompleted;
			}
			set
			{
				this._writeCompleted = value;
			}
		}

		// Token: 0x04000346 RID: 838
		private string _newStreamname;

		// Token: 0x04000347 RID: 839
		private bool _writeCompleted;
	}
}
