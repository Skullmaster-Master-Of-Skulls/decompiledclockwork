using System;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Security.Principal;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Represents an abstraction of the caller's context, which provides access to the <see cref="T:Microsoft.SqlServer.Server.SqlPipe" />, <see cref="T:Microsoft.SqlServer.Server.SqlTriggerContext" />, and <see cref="T:System.Security.Principal.WindowsIdentity" /> objects. This class cannot be inherited.</summary>
	// Token: 0x0200004E RID: 78
	public sealed class SqlContext
	{
		// Token: 0x06000314 RID: 788 RVA: 0x0003CB30 File Offset: 0x0003BF30
		private SqlContext(SmiContext smiContext)
		{
			this._smiContext = smiContext;
			this._smiContext.OutOfScope += this.OnOutOfScope;
		}

		/// <summary>Specifies whether the calling code is running within SQL Server, and if the context connection can be accessed.</summary>
		/// <returns>
		///   <see langword="True" /> if the context connection is available and the other <see cref="T:Microsoft.SqlServer.Server.SqlContext" /> members can be accessed.</returns>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0003CB64 File Offset: 0x0003BF64
		public static bool IsAvailable
		{
			get
			{
				return InOutOfProcHelper.InProc;
			}
		}

		/// <summary>Gets the pipe object that allows the caller to send result sets, messages, and the results of executing commands back to the client.</summary>
		/// <returns>An instance of <see cref="T:Microsoft.SqlServer.Server.SqlPipe" /> if a pipe is available, or <see langword="null" /> if called in a context where pipe is not available (for example, in a user-defined function).</returns>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0003CB78 File Offset: 0x0003BF78
		public static SqlPipe Pipe
		{
			get
			{
				return SqlContext.CurrentContext.InstancePipe;
			}
		}

		/// <summary>Gets the trigger context used to provide the caller with information about what caused the trigger to fire, and a map of the columns that were updated.</summary>
		/// <returns>An instance of <see cref="T:Microsoft.SqlServer.Server.SqlTriggerContext" /> if a trigger context is available, or <see langword="null" /> if called outside of a trigger invocation.</returns>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0003CB90 File Offset: 0x0003BF90
		public static SqlTriggerContext TriggerContext
		{
			get
			{
				return SqlContext.CurrentContext.InstanceTriggerContext;
			}
		}

		/// <summary>The Microsoft Windows identity of the caller.</summary>
		/// <returns>A <see cref="T:System.Security.Principal.WindowsIdentity" /> instance representing the Windows identity of the caller, or <see langword="null" /> if the client was authenticated using SQL Server Authentication.</returns>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0003CBA8 File Offset: 0x0003BFA8
		public static WindowsIdentity WindowsIdentity
		{
			get
			{
				return SqlContext.CurrentContext.InstanceWindowsIdentity;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0003CBC0 File Offset: 0x0003BFC0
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
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0003CBF8 File Offset: 0x0003BFF8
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
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0003CC34 File Offset: 0x0003C034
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
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0003CC80 File Offset: 0x0003C080
		private WindowsIdentity InstanceWindowsIdentity
		{
			get
			{
				return this._smiContext.WindowsIdentity;
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0003CC98 File Offset: 0x0003C098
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

		// Token: 0x0400017C RID: 380
		private SmiContext _smiContext;

		// Token: 0x0400017D RID: 381
		private SqlPipe _pipe;

		// Token: 0x0400017E RID: 382
		private SqlTriggerContext _triggerContext;
	}
}
