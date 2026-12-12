using System;
using System.Collections.Generic;
using System.Globalization;
using Hangfire.Common;
using Hangfire.Storage;

namespace Hangfire.States
{
	/// <summary>
	/// Defines the <i>final</i> state of a background job when a <see cref="T:Hangfire.Server.Worker" />
	/// performed an <i>enqueued</i> job without any exception thrown during the performance.
	/// </summary>
	/// <remarks>
	/// <para>All the transitions to the <i>Succeeded</i> state are internal for the <see cref="T:Hangfire.Server.Worker" />
	/// background process. You can't create background jobs using this state, and can't change state
	/// to <i>Succeeded</i>.</para>
	/// <para>This state is used in a user code primarily in state change filters (TODO: add a link)
	/// to add custom logic during state transitions.</para> 
	/// </remarks> 
	///
	/// <seealso cref="T:Hangfire.States.EnqueuedState" />
	/// <seealso cref="T:Hangfire.Server.Worker" />
	/// <seealso cref="T:Hangfire.States.IState" />
	///
	/// <threadsafety static="true" instance="false" />
	// Token: 0x0200006C RID: 108
	public class SucceededState : IState
	{
		// Token: 0x0600038F RID: 911 RVA: 0x00008C04 File Offset: 0x00006E04
		internal SucceededState(object result, long latency, long performanceDuration)
		{
			this.SucceededAt = DateTime.UtcNow;
			this.Result = result;
			this.Latency = latency;
			this.PerformanceDuration = performanceDuration;
		}

		/// <summary>
		/// Gets a date/time when the current state instance was created.
		/// </summary>
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00008C2C File Offset: 0x00006E2C
		public DateTime SucceededAt { get; }

		/// <summary>
		/// Gets the value returned by a job method.
		/// </summary>
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00008C34 File Offset: 0x00006E34
		public object Result { get; }

		/// <summary>
		/// Gets the total number of milliseconds passed from a job
		/// creation time till the start of the performance.
		/// </summary>
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00008C3C File Offset: 0x00006E3C
		public long Latency { get; }

		/// <summary>
		/// Gets the total milliseconds elapsed from a processing start.
		/// </summary>
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00008C44 File Offset: 0x00006E44
		public long PerformanceDuration { get; }

		/// <inheritdoc />
		/// <remarks>
		/// Always equals to <see cref="F:Hangfire.States.SucceededState.StateName" /> for the <see cref="T:Hangfire.States.SucceededState" />.
		/// Please see the remarks section of the <see cref="P:Hangfire.States.IState.Name">IState.Name</see>
		/// article for the details.
		/// </remarks>
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00008C4C File Offset: 0x00006E4C
		public string Name
		{
			get
			{
				return SucceededState.StateName;
			}
		}

		/// <inheritdoc />
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00008C54 File Offset: 0x00006E54
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00008C5C File Offset: 0x00006E5C
		public string Reason { get; set; }

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="true" /> for the <see cref="T:Hangfire.States.SucceededState" />.
		/// Please refer to the <see cref="P:Hangfire.States.IState.IsFinal">IState.IsFinal</see> documentation
		/// for the details.
		/// </remarks>
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00008C68 File Offset: 0x00006E68
		public bool IsFinal
		{
			get
			{
				return true;
			}
		}

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="false" /> for the <see cref="T:Hangfire.States.SucceededState" />.
		/// Please see the description of this property in the
		/// <see cref="P:Hangfire.States.IState.IgnoreJobLoadException">IState.IgnoreJobLoadException</see>
		/// article.
		/// </remarks>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00008C6C File Offset: 0x00006E6C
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
		///         <term><c>SucceededAt</c></term>
		///         <term><see cref="T:System.DateTime" /></term>
		///         <term><see cref="M:Hangfire.Common.JobHelper.DeserializeDateTime(System.String)" /></term>
		///         <description>Please see the <see cref="P:Hangfire.States.SucceededState.SucceededAt" /> property.</description>
		///     </item>
		///     <item>
		///         <term><c>PerformanceDuration</c></term>
		///         <term><see cref="T:System.Int64" /></term>
		///         <term>
		///             <see cref="M:System.Int64.Parse(System.String,System.IFormatProvider)" /> with 
		///             <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		///         </term>
		///         <description>Please see the <see cref="P:Hangfire.States.SucceededState.PerformanceDuration" /> property.</description>
		///     </item>
		///     <item>
		///         <term><c>Latency</c></term>
		///         <term><see cref="T:System.Int64" /></term>
		///         <term>
		///             <see cref="M:System.Int64.Parse(System.String,System.IFormatProvider)" /> with 
		///             <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		///         </term>
		///         <description>Please see the <see cref="P:Hangfire.States.SucceededState.Latency" /> property.</description>
		///     </item>
		///     <item>
		///         <term><c>Result</c></term>
		///         <term><see cref="T:System.Object" /></term>
		///         <term><see cref="M:Hangfire.Common.JobHelper.FromJson(System.String,System.Type)" /></term>
		///         <description>
		///             <para>Please see the <see cref="P:Hangfire.States.SucceededState.Result" /> property.</para>
		///             <para>This key may be missing from the dictionary, when the return 
		///             value was <see langword="null" />. Always check for its existence 
		///             before using it.</para>
		///         </description>
		///     </item>
		/// </list>
		/// </remarks>
		// Token: 0x06000399 RID: 921 RVA: 0x00008C70 File Offset: 0x00006E70
		public Dictionary<string, string> SerializeData()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"SucceededAt",
					JobHelper.SerializeDateTime(this.SucceededAt)
				},
				{
					"PerformanceDuration",
					this.PerformanceDuration.ToString(CultureInfo.InvariantCulture)
				},
				{
					"Latency",
					this.Latency.ToString(CultureInfo.InvariantCulture)
				}
			};
			if (this.Result != null)
			{
				string text;
				try
				{
					text = JobHelper.ToJson(this.Result);
				}
				catch (Exception)
				{
					text = "Can not serialize the return value";
				}
				if (text != null)
				{
					dictionary.Add("Result", text);
				}
			}
			return dictionary;
		}

		/// <summary>
		/// Represents the name of the <i>Succeeded</i> state. This field is read-only.
		/// </summary>
		/// <remarks>
		/// The value of this field is <c>"Succeeded"</c>.
		/// </remarks>
		// Token: 0x04000106 RID: 262
		public static readonly string StateName = "Succeeded";

		// Token: 0x020001A0 RID: 416
		internal class Handler : IStateHandler
		{
			// Token: 0x06000B81 RID: 2945 RVA: 0x00023518 File Offset: 0x00021718
			public void Apply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
				transaction.IncrementCounter("stats:succeeded");
			}

			// Token: 0x06000B82 RID: 2946 RVA: 0x00023528 File Offset: 0x00021728
			public void Unapply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
				transaction.DecrementCounter("stats:succeeded");
			}

			// Token: 0x1700033E RID: 830
			// (get) Token: 0x06000B83 RID: 2947 RVA: 0x00023538 File Offset: 0x00021738
			public string StateName
			{
				get
				{
					return SucceededState.StateName;
				}
			}
		}
	}
}
