using System;
using System.Collections.Generic;
using Hangfire.Common;

namespace Hangfire.States
{
	/// <summary>
	/// Defines the <i>intermediate</i> state of a background job when its processing 
	/// was interrupted by an exception and it is a developer's responsibility
	/// to decide what to do with it next.
	/// </summary>
	/// <remarks>
	/// <para>Failed state is used in Hangfire when something went wrong and an exception
	/// occurred during the background job processing. The primary reason for this state
	/// is to notify the developers that something went wrong. By default background job 
	/// is moved to the <i>Failed</i> state only after some automatic retries, because the 
	/// <see cref="T:Hangfire.AutomaticRetryAttribute" /> filter is enabled by default.</para>
	/// <note type="important">
	/// Failed jobs are <b>not expiring</b> and will stay in your current job storage 
	/// forever, increasing its size until you retry or delete them manually. If you 
	/// expect some exceptions, please use the following rules.
	/// <list type="bullet">
	///     <item>Ignore, move to <i>Succeeded</i> state – use the <c>catch</c>
	///     statement in your code without re-throwing the exception.</item>
	///     <item>Ignore, move to <i>Deleted</i> state – use the <see cref="T:Hangfire.AutomaticRetryAttribute" />
	///     with <see cref="F:Hangfire.AttemptsExceededAction.Delete" /> option.</item>
	///     <item>Re-queue a job – use the <see cref="T:Hangfire.AutomaticRetryAttribute" /> with
	///     <see cref="F:Hangfire.AttemptsExceededAction.Fail" /> option.</item>
	/// </list>
	/// </note>
	/// <para>It is not supposed to use the <see cref="T:Hangfire.States.FailedState" /> class in a user
	/// code unless you are writing state changing filters or new background processing
	/// rules.</para>
	/// </remarks>
	///
	/// <seealso cref="T:Hangfire.AutomaticRetryAttribute" />
	/// <seealso cref="T:Hangfire.States.IBackgroundJobStateChanger" />
	/// <seealso cref="T:Hangfire.Server.Worker" />
	///
	/// <threadsafety static="true" instance="false" />
	// Token: 0x02000063 RID: 99
	public class FailedState : IState
	{
		/// <summary>
		/// Initializes a new instace of the <see cref="T:Hangfire.States.FailedState" /> class
		/// with the given exception.
		/// </summary>
		/// <param name="exception">Exception that occurred during the background 
		/// job processing.</param>
		///
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="exception" /> 
		/// argument is <see langword="null" /></exception>
		// Token: 0x06000345 RID: 837 RVA: 0x000083BC File Offset: 0x000065BC
		public FailedState(Exception exception)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			this.FailedAt = DateTime.UtcNow;
			this.Exception = exception;
		}

		/// <summary>
		/// Gets a date/time when the current state instance was created.
		/// </summary>
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000346 RID: 838 RVA: 0x000083E8 File Offset: 0x000065E8
		public DateTime FailedAt { get; }

		/// <summary>
		/// Gets the exception that occurred during the background job processing.
		/// </summary>
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000347 RID: 839 RVA: 0x000083F0 File Offset: 0x000065F0
		public Exception Exception { get; }

		/// <inheritdoc />
		/// <remarks>
		/// Always equals to <see cref="F:Hangfire.States.FailedState.StateName" /> for the <see cref="T:Hangfire.States.FailedState" />.
		/// Please see the remarks section of the <see cref="P:Hangfire.States.IState.Name">IState.Name</see>
		/// article for the details.
		/// </remarks>
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000348 RID: 840 RVA: 0x000083F8 File Offset: 0x000065F8
		public string Name
		{
			get
			{
				return FailedState.StateName;
			}
		}

		/// <inheritdoc />
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000349 RID: 841 RVA: 0x00008400 File Offset: 0x00006600
		// (set) Token: 0x0600034A RID: 842 RVA: 0x00008408 File Offset: 0x00006608
		public string Reason { get; set; }

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="false" /> for the <see cref="T:Hangfire.States.FailedState" />.
		/// Please refer to the <see cref="P:Hangfire.States.IState.IsFinal">IState.IsFinal</see> documentation
		/// for the details.
		/// </remarks>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00008414 File Offset: 0x00006614
		public bool IsFinal
		{
			get
			{
				return false;
			}
		}

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="false" /> for the <see cref="T:Hangfire.States.FailedState" />.
		/// Please see the description of this property in the
		/// <see cref="P:Hangfire.States.IState.IgnoreJobLoadException">IState.IgnoreJobLoadException</see>
		/// article.
		/// </remarks>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00008418 File Offset: 0x00006618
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
		///         <term><c>FailedAt</c></term>
		///         <term><see cref="T:System.DateTime" /></term>
		///         <term><see cref="M:Hangfire.Common.JobHelper.DeserializeDateTime(System.String)" /></term>
		///         <description>Please see the <see cref="P:Hangfire.States.FailedState.FailedAt" /> property.</description>
		///     </item>
		///     <item>
		///         <term><c>ExceptionType</c></term>
		///         <term><see cref="T:System.String" /></term>
		///         <term><i>Not required</i></term>
		///         <description>The full name of the current exception type.</description>
		///     </item>
		///     <item>
		///         <term><c>ExceptionMessage</c></term>
		///         <term><see cref="T:System.String" /></term>
		///         <term><i>Not required</i></term>
		///         <description>Message that describes the current exception.</description>
		///     </item>
		///     <item>
		///         <term><c>ExceptionDetails</c></term>
		///         <term><see cref="T:System.String" /></term>
		///         <term><i>Not required</i></term>
		///         <description>String representation of the current exception.</description>
		///     </item>
		/// </list>
		/// </remarks>
		// Token: 0x0600034D RID: 845 RVA: 0x0000841C File Offset: 0x0000661C
		public Dictionary<string, string> SerializeData()
		{
			return new Dictionary<string, string>
			{
				{
					"FailedAt",
					JobHelper.SerializeDateTime(this.FailedAt)
				},
				{
					"ExceptionType",
					this.Exception.GetType().FullName
				},
				{
					"ExceptionMessage",
					this.Exception.Message
				},
				{
					"ExceptionDetails",
					this.Exception.ToString()
				}
			};
		}

		/// <summary>
		/// Represents the name of the <i>Failed</i> state. This field is read-only.
		/// </summary>
		/// <remarks>
		/// The value of this field is <c>"Failed"</c>.
		/// </remarks>
		// Token: 0x040000E7 RID: 231
		public static readonly string StateName = "Failed";
	}
}
