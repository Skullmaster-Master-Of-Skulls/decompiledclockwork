using System;

namespace System.Diagnostics
{
	// Token: 0x020004F3 RID: 1267
	internal class ProcessThreadTimes
	{
		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x0600300C RID: 12300 RVA: 0x000D927E File Offset: 0x000D747E
		public DateTime StartTime
		{
			get
			{
				return DateTime.FromFileTime(this.create);
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x0600300D RID: 12301 RVA: 0x000D928B File Offset: 0x000D748B
		public DateTime ExitTime
		{
			get
			{
				return DateTime.FromFileTime(this.exit);
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600300E RID: 12302 RVA: 0x000D9298 File Offset: 0x000D7498
		public TimeSpan PrivilegedProcessorTime
		{
			get
			{
				return new TimeSpan(this.kernel);
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x0600300F RID: 12303 RVA: 0x000D92A5 File Offset: 0x000D74A5
		public TimeSpan UserProcessorTime
		{
			get
			{
				return new TimeSpan(this.user);
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x000D92B2 File Offset: 0x000D74B2
		public TimeSpan TotalProcessorTime
		{
			get
			{
				return new TimeSpan(this.user + this.kernel);
			}
		}

		// Token: 0x04002866 RID: 10342
		internal long create;

		// Token: 0x04002867 RID: 10343
		internal long exit;

		// Token: 0x04002868 RID: 10344
		internal long kernel;

		// Token: 0x04002869 RID: 10345
		internal long user;
	}
}
