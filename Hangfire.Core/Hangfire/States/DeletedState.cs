using System;
using System.Collections.Generic;
using Hangfire.Common;
using Hangfire.Storage;

namespace Hangfire.States
{
	/// <summary>
	/// Defines the <i>final</i> state of a background job when nobody
	/// is interested whether it was performed or not.
	/// </summary>
	/// <remarks>
	/// <para>Deleted state is used when you are not interested in a processing
	/// of a background job. This state isn't backed by any background process,
	/// so when you change a state of the job to the <i>Deleted</i>, only
	/// expiration time will be set on a job without any additional processing.</para>
	/// </remarks>
	///
	/// <example>
	/// <para>The following example demonstrates how to cancel an <i>enqueued</i> background
	/// job. Please note that this job may be processed before you change its state.</para>
	/// <para>This example shows how to create an instance of the <see cref="T:Hangfire.States.DeletedState" />
	/// class and use the <see cref="M:Hangfire.IBackgroundJobClient.ChangeState(System.String,Hangfire.States.IState,System.String)" /> method. Please see
	/// <see cref="O:Hangfire.BackgroundJob.Delete">BackgroundJob.Delete</see>
	/// and <see cref="O:Hangfire.BackgroundJobClientExtensions.Delete">BackgroundJobClientExtensions.Delete</see>
	/// method overloads for simpler API.</para> 
	///
	/// <code lang="cs" source="..\Samples\States.cs" region="DeletedState" />
	///
	/// </example>
	///
	/// <seealso cref="O:Hangfire.BackgroundJob.Delete">BackgroundJob.Delete Overload</seealso>
	/// <seealso cref="O:Hangfire.BackgroundJobClientExtensions.Delete">BackgroundJobClientExtensions.Delete Overload</seealso>
	/// <seealso cref="M:Hangfire.IBackgroundJobClient.ChangeState(System.String,Hangfire.States.IState,System.String)" />
	///
	/// <threadsafety static="true" instance="false" />
	// Token: 0x0200005A RID: 90
	public class DeletedState : IState
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.States.DeletedState" /> class.
		/// </summary>
		// Token: 0x06000319 RID: 793 RVA: 0x00007E74 File Offset: 0x00006074
		public DeletedState()
		{
			this.DeletedAt = DateTime.UtcNow;
		}

		/// <inheritdoc />
		/// <remarks>
		/// Always equals to <see cref="F:Hangfire.States.DeletedState.StateName" /> for the <see cref="T:Hangfire.States.DeletedState" />.
		/// Please see the remarks section of the <see cref="P:Hangfire.States.IState.Name">IState.Name</see>
		/// article for the details.
		/// </remarks>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00007E88 File Offset: 0x00006088
		public string Name
		{
			get
			{
				return DeletedState.StateName;
			}
		}

		/// <inheritdoc />
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00007E90 File Offset: 0x00006090
		// (set) Token: 0x0600031C RID: 796 RVA: 0x00007E98 File Offset: 0x00006098
		public string Reason { get; set; }

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="true" /> for the <see cref="T:Hangfire.States.DeletedState" />.
		/// Please refer to the <see cref="P:Hangfire.States.IState.IsFinal">IState.IsFinal</see> documentation
		/// for the details.
		/// </remarks>
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00007EA4 File Offset: 0x000060A4
		public bool IsFinal
		{
			get
			{
				return true;
			}
		}

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="true" /> for the <see cref="T:Hangfire.States.DeletedState" />.
		/// Please see the description of this property in the
		/// <see cref="P:Hangfire.States.IState.IgnoreJobLoadException">IState.IgnoreJobLoadException</see>
		/// article.
		/// </remarks>
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00007EA8 File Offset: 0x000060A8
		public bool IgnoreJobLoadException
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets a date/time when the current state instance was created.
		/// </summary>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00007EAC File Offset: 0x000060AC
		public DateTime DeletedAt { get; }

		/// <inheritdoc />
		/// <remarks>
		/// <para>Returning dictionary contains the following keys. You can obtain 
		/// the state data by using the <see cref="M:Hangfire.Storage.IStorageConnection.GetStateData(System.String)" />
		/// method.</para>
		/// <list type="table">
		///     <listheader>
		///         <term>Key</term>
		///         <term>Type</term>
		///         <term>Deserialize Method</term>
		///         <description>Notes</description>
		///     </listheader>
		///     <item>
		///         <term><c>DeletedAt</c></term>
		///         <term><see cref="T:System.DateTime" /></term>
		///         <term><see cref="M:Hangfire.Common.JobHelper.DeserializeDateTime(System.String)" /></term>
		///         <description>Please see the <see cref="P:Hangfire.States.DeletedState.DeletedAt" /> property.</description>
		///     </item>
		/// </list>
		/// </remarks>
		// Token: 0x06000320 RID: 800 RVA: 0x00007EB4 File Offset: 0x000060B4
		public Dictionary<string, string> SerializeData()
		{
			return new Dictionary<string, string> { 
			{
				"DeletedAt",
				JobHelper.SerializeDateTime(this.DeletedAt)
			} };
		}

		/// <summary>
		/// Represents the name of the <i>Deleted</i> state. This field is read-only.
		/// </summary>
		/// <remarks>
		/// The value of this field is <c>"Deleted"</c>.
		/// </remarks>
		// Token: 0x040000D6 RID: 214
		public static readonly string StateName = "Deleted";

		// Token: 0x0200019D RID: 413
		internal class Handler : IStateHandler
		{
			// Token: 0x06000B75 RID: 2933 RVA: 0x000233EC File Offset: 0x000215EC
			public void Apply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
				transaction.IncrementCounter("stats:deleted");
			}

			// Token: 0x06000B76 RID: 2934 RVA: 0x000233FC File Offset: 0x000215FC
			public void Unapply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
				transaction.DecrementCounter("stats:deleted");
			}

			// Token: 0x1700033B RID: 827
			// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0002340C File Offset: 0x0002160C
			public string StateName
			{
				get
				{
					return DeletedState.StateName;
				}
			}
		}
	}
}
