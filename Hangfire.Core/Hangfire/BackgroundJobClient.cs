using System;
using Hangfire.Annotations;
using Hangfire.Client;
using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire
{
	/// <summary>
	/// Provides methods for creating all the types of background jobs and 
	/// changing their states. Represents a default implementation of the 
	/// <see cref="T:Hangfire.IBackgroundJobClient" /> interface.
	/// </summary>
	///
	/// <remarks>
	/// <para>This class uses the <see cref="T:Hangfire.Client.IBackgroundJobFactory" /> interface 
	/// for creating background jobs and the <see cref="T:Hangfire.States.IBackgroundJobStateChanger" /> 
	/// interface for changing their states. Please see documentation for those 
	/// types and their implementations to learn the details.</para>
	///
	/// <note type="warning">
	/// Despite the fact that instance methods of this class are thread-safe,
	/// most implementations of the <see cref="T:Hangfire.States.IState" /> interface are <b>neither
	/// thread-safe, nor immutable</b>. Please create a new instance of a state 
	/// class for each operation to avoid race conditions and unexpected side 
	/// effects.
	/// </note>
	/// </remarks>
	///
	/// <threadsafety static="true" instance="true" />
	// Token: 0x02000039 RID: 57
	public class BackgroundJobClient : IBackgroundJobClient
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.BackgroundJobClient" />
		/// class with the storage from a global configuration.
		/// </summary>
		///
		/// <remarks>
		/// Please see the <see cref="T:Hangfire.GlobalConfiguration" /> class for the
		/// details regarding the global configuration.
		/// </remarks>
		// Token: 0x060001CB RID: 459 RVA: 0x00006994 File Offset: 0x00004B94
		public BackgroundJobClient()
			: this(JobStorage.Current)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.BackgroundJobClient" />
		/// class with the specified storage.
		/// </summary>
		///
		/// <param name="storage">Job storage to use for background jobs.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="storage" /> is null.</exception>
		// Token: 0x060001CC RID: 460 RVA: 0x000069A4 File Offset: 0x00004BA4
		public BackgroundJobClient([NotNull] JobStorage storage)
			: this(storage, new BackgroundJobFactory(), new BackgroundJobStateChanger())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.BackgroundJobClient" /> class
		/// with the specified storage, background job factory and state changer.
		/// </summary>
		///
		/// <param name="storage">Job storage to use for background jobs.</param>
		/// <param name="factory">Factory to create background jobs.</param>
		/// <param name="stateChanger">State changer to change states of background jobs.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="storage" /> is null.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="factory" /> is null.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="stateChanger" /> is null.</exception>
		// Token: 0x060001CD RID: 461 RVA: 0x000069B8 File Offset: 0x00004BB8
		public BackgroundJobClient([NotNull] JobStorage storage, [NotNull] IBackgroundJobFactory factory, [NotNull] IBackgroundJobStateChanger stateChanger)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
			if (stateChanger == null)
			{
				throw new ArgumentNullException("stateChanger");
			}
			this._storage = storage;
			this._stateChanger = stateChanger;
			this._factory = factory;
		}

		/// <inheritdoc />
		// Token: 0x060001CE RID: 462 RVA: 0x00006A18 File Offset: 0x00004C18
		public string Create(Job job, IState state)
		{
			if (job == null)
			{
				throw new ArgumentNullException("job");
			}
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			string text;
			try
			{
				using (IStorageConnection connection = this._storage.GetConnection())
				{
					CreateContext createContext = new CreateContext(this._storage, connection, job, state);
					BackgroundJob backgroundJob = this._factory.Create(createContext);
					text = ((backgroundJob != null) ? backgroundJob.Id : null);
				}
			}
			catch (Exception ex)
			{
				throw new BackgroundJobClientException("Background job creation failed. See inner exception for details.", ex);
			}
			return text;
		}

		/// <inheritdoc />
		// Token: 0x060001CF RID: 463 RVA: 0x00006AC0 File Offset: 0x00004CC0
		public bool ChangeState(string jobId, IState state, string expectedState)
		{
			if (jobId == null)
			{
				throw new ArgumentNullException("jobId");
			}
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			bool flag;
			try
			{
				using (IStorageConnection connection = this._storage.GetConnection())
				{
					IBackgroundJobStateChanger stateChanger = this._stateChanger;
					JobStorage storage = this._storage;
					IStorageConnection storageConnection = connection;
					object obj;
					if (expectedState == null)
					{
						obj = null;
					}
					else
					{
						(obj = new string[1])[0] = expectedState;
					}
					IState state2 = stateChanger.ChangeState(new StateChangeContext(storage, storageConnection, jobId, state, obj));
					flag = state2 != null && state2.Name.Equals(state.Name, StringComparison.OrdinalIgnoreCase);
				}
			}
			catch (Exception ex)
			{
				throw new BackgroundJobClientException("State change of a background job failed. See inner exception for details", ex);
			}
			return flag;
		}

		// Token: 0x0400007A RID: 122
		private readonly JobStorage _storage;

		// Token: 0x0400007B RID: 123
		private readonly IBackgroundJobFactory _factory;

		// Token: 0x0400007C RID: 124
		private readonly IBackgroundJobStateChanger _stateChanger;
	}
}
