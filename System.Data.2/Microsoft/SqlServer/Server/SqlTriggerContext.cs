using System;
using System.Data.Common;
using System.Data.SqlTypes;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Provides contextual information about the trigger that was fired.</summary>
	// Token: 0x02000051 RID: 81
	public sealed class SqlTriggerContext
	{
		// Token: 0x06000389 RID: 905 RVA: 0x0003E868 File Offset: 0x0003DC68
		internal SqlTriggerContext(TriggerAction triggerAction, bool[] columnsUpdated, SqlXml eventInstanceData)
		{
			this._triggerAction = triggerAction;
			this._columnsUpdated = columnsUpdated;
			this._eventInstanceData = eventInstanceData;
		}

		/// <summary>Gets the number of columns contained by the data table bound to the trigger. This property is read-only.</summary>
		/// <returns>The number of columns contained by the data table bound to the trigger, as an integer.</returns>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0003E890 File Offset: 0x0003DC90
		public int ColumnCount
		{
			get
			{
				int num = 0;
				if (this._columnsUpdated != null)
				{
					num = this._columnsUpdated.Length;
				}
				return num;
			}
		}

		/// <summary>Gets the event data specific to the action that fired the trigger.</summary>
		/// <returns>The event data specific to the action that fired the trigger as a <see cref="T:System.Data.SqlTypes.SqlXml" /> if more information is available; <see langword="null" /> otherwise.</returns>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0003E8B4 File Offset: 0x0003DCB4
		public SqlXml EventData
		{
			get
			{
				return this._eventInstanceData;
			}
		}

		/// <summary>Indicates what action fired the trigger.</summary>
		/// <returns>The action that fired the trigger as a <see cref="T:Microsoft.SqlServer.Server.TriggerAction" />.</returns>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0003E8C8 File Offset: 0x0003DCC8
		public TriggerAction TriggerAction
		{
			get
			{
				return this._triggerAction;
			}
		}

		/// <summary>Returns <see langword="true" /> if a column was affected by an INSERT or UPDATE statement.</summary>
		/// <param name="columnOrdinal">The zero-based ordinal of the column.</param>
		/// <returns>
		///   <see langword="true" /> if the column was affected by an INSERT or UPDATE operation.</returns>
		/// <exception cref="T:System.InvalidOperationException">Called in the context of a trigger where the value of the <see cref="P:Microsoft.SqlServer.Server.SqlTriggerContext.TriggerAction" /> property is not <see langword="Insert" /> or <see langword="Update" />.</exception>
		// Token: 0x0600038D RID: 909 RVA: 0x0003E8DC File Offset: 0x0003DCDC
		public bool IsUpdatedColumn(int columnOrdinal)
		{
			if (this._columnsUpdated != null)
			{
				return this._columnsUpdated[columnOrdinal];
			}
			throw ADP.IndexOutOfRange(columnOrdinal);
		}

		// Token: 0x0400018D RID: 397
		private TriggerAction _triggerAction;

		// Token: 0x0400018E RID: 398
		private bool[] _columnsUpdated;

		// Token: 0x0400018F RID: 399
		private SqlXml _eventInstanceData;
	}
}
