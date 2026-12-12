using System;

namespace System.Data
{
	/// <summary>Provides data for the state change event of a .NET Framework data provider.</summary>
	// Token: 0x0200012F RID: 303
	public sealed class StateChangeEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.StateChangeEventArgs" /> class, when given the original state and the current state of the object.</summary>
		/// <param name="originalState">One of the <see cref="T:System.Data.ConnectionState" /> values.</param>
		/// <param name="currentState">One of the <see cref="T:System.Data.ConnectionState" /> values.</param>
		// Token: 0x060011FA RID: 4602 RVA: 0x00089E44 File Offset: 0x00089244
		public StateChangeEventArgs(ConnectionState originalState, ConnectionState currentState)
		{
			this.originalState = originalState;
			this.currentState = currentState;
		}

		/// <summary>Gets the new state of the connection. The connection object will be in the new state already when the event is fired.</summary>
		/// <returns>One of the <see cref="T:System.Data.ConnectionState" /> values.</returns>
		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x00089E68 File Offset: 0x00089268
		public ConnectionState CurrentState
		{
			get
			{
				return this.currentState;
			}
		}

		/// <summary>Gets the original state of the connection.</summary>
		/// <returns>One of the <see cref="T:System.Data.ConnectionState" /> values.</returns>
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x00089E7C File Offset: 0x0008927C
		public ConnectionState OriginalState
		{
			get
			{
				return this.originalState;
			}
		}

		// Token: 0x0400063D RID: 1597
		private ConnectionState originalState;

		// Token: 0x0400063E RID: 1598
		private ConnectionState currentState;
	}
}
