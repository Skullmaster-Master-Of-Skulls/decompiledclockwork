using System;
using System.Collections.Generic;
using Hangfire.Common;

namespace Hangfire.States
{
	/// <summary>
	/// Defines the <i>intermediate</i> state of a background job when a 
	/// <see cref="T:Hangfire.Server.Worker" /> has started to process it.
	/// </summary>
	///
	/// <threadsafety static="true" instance="false" />
	// Token: 0x02000066 RID: 102
	public class ProcessingState : IState
	{
		// Token: 0x06000357 RID: 855 RVA: 0x0000849C File Offset: 0x0000669C
		internal ProcessingState(string serverId, string workerId)
		{
			if (string.IsNullOrWhiteSpace(serverId))
			{
				throw new ArgumentNullException("serverId");
			}
			this.ServerId = serverId;
			this.StartedAt = DateTime.UtcNow;
			this.WorkerId = workerId;
		}

		/// <summary>
		/// Gets a date/time when the current state instance was created.
		/// </summary>
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000358 RID: 856 RVA: 0x000084D4 File Offset: 0x000066D4
		public DateTime StartedAt { get; }

		/// <summary>
		/// Gets the <i>instance id</i> of an instance of the <see cref="T:Hangfire.Server.BackgroundProcessingServer" />
		/// class, whose <see cref="T:Hangfire.Server.Worker" /> background process started to process an 
		/// <i>enqueued</i> background job.
		/// </summary>
		/// <value>Usually the string representation of a GUID value, may vary in future versions.</value>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000359 RID: 857 RVA: 0x000084DC File Offset: 0x000066DC
		public string ServerId { get; }

		/// <summary>
		/// Gets the identifier of a <see cref="T:Hangfire.Server.Worker" /> that started to
		/// process an <i>enqueued</i> background job.
		/// </summary>
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600035A RID: 858 RVA: 0x000084E4 File Offset: 0x000066E4
		public string WorkerId { get; }

		/// <inheritdoc />
		/// <remarks>
		/// Always equals to <see cref="F:Hangfire.States.ProcessingState.StateName" /> for the <see cref="T:Hangfire.States.ProcessingState" />.
		/// Please see the remarks section of the <see cref="P:Hangfire.States.IState.Name">IState.Name</see>
		/// article for the details.
		/// </remarks>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600035B RID: 859 RVA: 0x000084EC File Offset: 0x000066EC
		public string Name
		{
			get
			{
				return ProcessingState.StateName;
			}
		}

		/// <inheritdoc />
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600035C RID: 860 RVA: 0x000084F4 File Offset: 0x000066F4
		// (set) Token: 0x0600035D RID: 861 RVA: 0x000084FC File Offset: 0x000066FC
		public string Reason { get; set; }

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="true" /> for the <see cref="T:Hangfire.States.ProcessingState" />.
		/// Please refer to the <see cref="P:Hangfire.States.IState.IsFinal">IState.IsFinal</see> documentation
		/// for the details.
		/// </remarks>
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00008508 File Offset: 0x00006708
		public bool IsFinal
		{
			get
			{
				return false;
			}
		}

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="false" /> for the <see cref="T:Hangfire.States.ProcessingState" />.
		/// Please see the description of this property in the
		/// <see cref="P:Hangfire.States.IState.IgnoreJobLoadException">IState.IgnoreJobLoadException</see>
		/// article.
		/// </remarks>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0000850C File Offset: 0x0000670C
		public bool IgnoreJobLoadException
		{
			get
			{
				return false;
			}
		}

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
		///         <term><c>StartedAt</c></term>
		///         <term><see cref="T:System.DateTime" /></term>
		///         <term><see cref="M:Hangfire.Common.JobHelper.DeserializeDateTime(System.String)" /></term>
		///         <description>Please see the <see cref="P:Hangfire.States.ProcessingState.StartedAt" /> property.</description>
		///     </item>
		///     <item>
		///         <term><c>ServerId</c></term>
		///         <term><see cref="T:System.String" /></term>
		///         <term><i>Not required</i></term>
		///         <description>Please see the <see cref="P:Hangfire.States.ProcessingState.ServerId" /> property.</description>
		///     </item>
		///     <item>
		///         <term><c>WorkerId</c></term>
		///         <term><see cref="T:System.String" /></term>
		///         <term><i>Not required</i></term>
		///         <description>Please see the <see cref="P:Hangfire.States.ProcessingState.WorkerId" /> property.</description>
		///     </item>
		/// </list>
		/// </remarks>
		// Token: 0x06000360 RID: 864 RVA: 0x00008510 File Offset: 0x00006710
		public Dictionary<string, string> SerializeData()
		{
			return new Dictionary<string, string>
			{
				{
					"StartedAt",
					JobHelper.SerializeDateTime(this.StartedAt)
				},
				{ "ServerId", this.ServerId },
				{ "WorkerId", this.WorkerId }
			};
		}

		/// <summary>
		/// Represents the name of the <i>Processing</i> state. This field is read-only.
		/// </summary>
		/// <remarks>
		/// The value of this field is <c>"Processing"</c>.
		/// </remarks>
		// Token: 0x040000EB RID: 235
		public static readonly string StateName = "Processing";
	}
}
