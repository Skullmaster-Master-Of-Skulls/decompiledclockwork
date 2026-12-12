using System;
using System.Threading;

namespace Hangfire
{
	// Token: 0x0200001A RID: 26
	public abstract class JobActivatorScope : IDisposable
	{
		// Token: 0x060000CF RID: 207 RVA: 0x0000457C File Offset: 0x0000277C
		protected JobActivatorScope()
		{
			JobActivatorScope._current.Value = this;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00004590 File Offset: 0x00002790
		public static JobActivatorScope Current
		{
			get
			{
				return JobActivatorScope._current.Value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000459C File Offset: 0x0000279C
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x000045A4 File Offset: 0x000027A4
		public object InnerScope { get; set; }

		// Token: 0x060000D3 RID: 211
		public abstract object Resolve(Type type);

		// Token: 0x060000D4 RID: 212 RVA: 0x000045B0 File Offset: 0x000027B0
		public virtual void DisposeScope()
		{
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000045B4 File Offset: 0x000027B4
		public void Dispose()
		{
			try
			{
				this.DisposeScope();
			}
			finally
			{
				JobActivatorScope._current.Value = null;
			}
		}

		// Token: 0x0400004A RID: 74
		private static readonly ThreadLocal<JobActivatorScope> _current = new ThreadLocal<JobActivatorScope>(false);
	}
}
