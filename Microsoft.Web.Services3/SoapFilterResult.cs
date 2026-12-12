using System;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000049 RID: 73
	public sealed class SoapFilterResult
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000AE93 File Offset: 0x00009E93
		public static SoapFilterResult Terminate
		{
			get
			{
				if (SoapFilterResult.terminateProcessing == null)
				{
					SoapFilterResult.terminateProcessing = new SoapFilterResult(true);
				}
				return SoapFilterResult.terminateProcessing;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000AEAC File Offset: 0x00009EAC
		public static SoapFilterResult Continue
		{
			get
			{
				if (SoapFilterResult.continueProcessing == null)
				{
					SoapFilterResult.continueProcessing = new SoapFilterResult(false);
				}
				return SoapFilterResult.continueProcessing;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000AEC5 File Offset: 0x00009EC5
		public bool Stop
		{
			get
			{
				return this.stop;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000AECD File Offset: 0x00009ECD
		public SoapServerMethod TargetMethod
		{
			get
			{
				return this.targetMethod;
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000AED5 File Offset: 0x00009ED5
		private SoapFilterResult(bool stop)
		{
			this.stop = stop;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000AEE4 File Offset: 0x00009EE4
		public SoapFilterResult(SoapServerMethod targetMethod)
		{
			if (targetMethod == null)
			{
				throw new ArgumentNullException("targetMethod");
			}
			this.stop = true;
			this.targetMethod = targetMethod;
		}

		// Token: 0x040003C6 RID: 966
		private bool stop;

		// Token: 0x040003C7 RID: 967
		private SoapServerMethod targetMethod;

		// Token: 0x040003C8 RID: 968
		private static SoapFilterResult terminateProcessing;

		// Token: 0x040003C9 RID: 969
		private static SoapFilterResult continueProcessing;
	}
}
