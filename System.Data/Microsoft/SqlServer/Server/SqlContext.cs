using System;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Security.Principal;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x0200004E RID: 78
	public sealed class SqlContext
	{
		// Token: 0x060002E2 RID: 738 RVA: 0x001DFF98 File Offset: 0x001DF398
		private SqlContext(SmiContext smiContext)
		{
			this._smiContext = smiContext;
			this._smiContext.OutOfScope += this.OnOutOfScope;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x001DFFD8 File Offset: 0x001DF3D8
		public static bool IsAvailable
		{
			get
			{
				return InOutOfProcHelper.InProc;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x001DFFF8 File Offset: 0x001DF3F8
		public static SqlPipe Pipe
		{
			get
			{
				return SqlContext.CurrentContext.InstancePipe;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x001E0018 File Offset: 0x001DF418
		public static SqlTriggerContext TriggerContext
		{
			get
			{
				return SqlContext.CurrentContext.InstanceTriggerContext;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x001E0038 File Offset: 0x001DF438
		public static WindowsIdentity WindowsIdentity
		{
			get
			{
				return SqlContext.CurrentContext.InstanceWindowsIdentity;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x001E0058 File Offset: 0x001DF458
		private static SqlContext CurrentContext
		{
			get
			{
				SmiContext currentContext = SmiContextFactory.Instance.GetCurrentContext();
				SqlContext sqlContext = (SqlContext)currentContext.GetContextValue(1);
				if (sqlContext == null)
				{
					sqlContext = new SqlContext(currentContext);
					currentContext.SetContextValue(1, sqlContext);
				}
				return sqlContext;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x001E0098 File Offset: 0x001DF498
		private SqlPipe InstancePipe
		{
			get
			{
				if (this._pipe == null && this._smiContext.HasContextPipe)
				{
					this._pipe = new SqlPipe(this._smiContext);
				}
				return this._pipe;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x001E00D8 File Offset: 0x001DF4D8
		private SqlTriggerContext InstanceTriggerContext
		{
			get
			{
				if (this._triggerContext == null)
				{
					SmiEventSink_Default smiEventSink_Default = new SmiEventSink_Default();
					bool[] array;
					TriggerAction triggerAction;
					SqlXml sqlXml;
					this._smiContext.GetTriggerInfo(smiEventSink_Default, out array, out triggerAction, out sqlXml);
					smiEventSink_Default.ProcessMessagesAndThrow();
					if (triggerAction != TriggerAction.Invalid)
					{
						this._triggerContext = new SqlTriggerContext(triggerAction, array, sqlXml);
					}
				}
				return this._triggerContext;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002EA RID: 746 RVA: 0x001E0128 File Offset: 0x001DF528
		private WindowsIdentity InstanceWindowsIdentity
		{
			get
			{
				return this._smiContext.WindowsIdentity;
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x001E0148 File Offset: 0x001DF548
		private void OnOutOfScope(object s, EventArgs e)
		{
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<sc.SqlContext.OutOfScope|ADV> SqlContext is out of scope\n");
			}
			if (this._pipe != null)
			{
				this._pipe.OnOutOfScope();
			}
			this._triggerContext = null;
		}

		// Token: 0x0400061A RID: 1562
		private SmiContext _smiContext;

		// Token: 0x0400061B RID: 1563
		private SqlPipe _pipe;

		// Token: 0x0400061C RID: 1564
		private SqlTriggerContext _triggerContext;
	}
}
