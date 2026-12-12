using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;

namespace System.Diagnostics
{
	/// <summary>Correlates traces that are part of a logical transaction.</summary>
	// Token: 0x02000493 RID: 1171
	public class CorrelationManager
	{
		// Token: 0x06002B4C RID: 11084 RVA: 0x000C4B3E File Offset: 0x000C2D3E
		internal CorrelationManager()
		{
		}

		/// <summary>Gets or sets the identity for a global activity.</summary>
		/// <returns>A <see cref="T:System.Guid" /> structure that identifies the global activity.</returns>
		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06002B4D RID: 11085 RVA: 0x000C4B48 File Offset: 0x000C2D48
		// (set) Token: 0x06002B4E RID: 11086 RVA: 0x000C4B6F File Offset: 0x000C2D6F
		public Guid ActivityId
		{
			get
			{
				object obj = CallContext.LogicalGetData("E2ETrace.ActivityID");
				if (obj != null)
				{
					return (Guid)obj;
				}
				return Guid.Empty;
			}
			set
			{
				CallContext.LogicalSetData("E2ETrace.ActivityID", value);
			}
		}

		/// <summary>Gets the logical operation stack from the call context.</summary>
		/// <returns>A <see cref="T:System.Collections.Stack" /> object that represents the logical operation stack for the call context.</returns>
		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06002B4F RID: 11087 RVA: 0x000C4B81 File Offset: 0x000C2D81
		public Stack LogicalOperationStack
		{
			get
			{
				return this.GetLogicalOperationStack();
			}
		}

		/// <summary>Starts a logical operation with the specified identity on a thread.</summary>
		/// <param name="operationId">An object identifying the operation.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="operationId" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06002B50 RID: 11088 RVA: 0x000C4B8C File Offset: 0x000C2D8C
		public void StartLogicalOperation(object operationId)
		{
			if (operationId == null)
			{
				throw new ArgumentNullException("operationId");
			}
			Stack logicalOperationStack = this.GetLogicalOperationStack();
			logicalOperationStack.Push(operationId);
		}

		/// <summary>Starts a logical operation on a thread.</summary>
		// Token: 0x06002B51 RID: 11089 RVA: 0x000C4BB5 File Offset: 0x000C2DB5
		public void StartLogicalOperation()
		{
			this.StartLogicalOperation(Guid.NewGuid());
		}

		/// <summary>Stops the current logical operation.</summary>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Diagnostics.CorrelationManager.LogicalOperationStack" /> property is an empty stack.</exception>
		// Token: 0x06002B52 RID: 11090 RVA: 0x000C4BC8 File Offset: 0x000C2DC8
		public void StopLogicalOperation()
		{
			Stack logicalOperationStack = this.GetLogicalOperationStack();
			logicalOperationStack.Pop();
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x000C4BE4 File Offset: 0x000C2DE4
		private Stack GetLogicalOperationStack()
		{
			Stack stack = CallContext.LogicalGetData("System.Diagnostics.Trace.CorrelationManagerSlot") as Stack;
			if (stack == null)
			{
				stack = new Stack();
				CallContext.LogicalSetData("System.Diagnostics.Trace.CorrelationManagerSlot", stack);
			}
			return stack;
		}

		// Token: 0x0400266A RID: 9834
		private const string transactionSlotName = "System.Diagnostics.Trace.CorrelationManagerSlot";

		// Token: 0x0400266B RID: 9835
		private const string activityIdSlotName = "E2ETrace.ActivityID";
	}
}
