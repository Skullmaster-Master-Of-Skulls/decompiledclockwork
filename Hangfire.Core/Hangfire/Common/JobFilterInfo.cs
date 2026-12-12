using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Client;
using Hangfire.Server;
using Hangfire.States;

namespace Hangfire.Common
{
	/// <summary>
	/// Encapsulates information about the available job filters.
	/// </summary>
	// Token: 0x020000F7 RID: 247
	internal class JobFilterInfo
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Common.JobFilterInfo" /> class using the specified filters collection.
		/// </summary>
		/// <param name="filters">The filters collection.</param>
		// Token: 0x06000683 RID: 1667 RVA: 0x00016480 File Offset: 0x00014680
		public JobFilterInfo(IEnumerable<JobFilter> filters)
		{
			List<object> list = filters.Select<JobFilter, object>((JobFilter f) => f.Instance).ToList<object>();
			this._clientFilters.AddRange(list.OfType<IClientFilter>());
			this._serverFilters.AddRange(list.OfType<IServerFilter>());
			this._electStateFilters.AddRange(list.OfType<IElectStateFilter>());
			this._applyStateFilters.AddRange(list.OfType<IApplyStateFilter>());
			this._clientExceptionFilters.AddRange(list.OfType<IClientExceptionFilter>());
			this._serverExceptionFilters.AddRange(list.OfType<IServerExceptionFilter>());
		}

		/// <summary>
		/// Gets all the client filters in the application.
		/// </summary>
		///
		/// <returns>
		/// The client filters.
		/// </returns>
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x00016570 File Offset: 0x00014770
		public IList<IClientFilter> ClientFilters
		{
			get
			{
				return this._clientFilters;
			}
		}

		/// <summary>
		/// Gets all the server filters in the application.
		/// </summary>
		///
		/// <returns>
		/// The server filters.
		/// </returns>
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00016578 File Offset: 0x00014778
		public IList<IServerFilter> ServerFilters
		{
			get
			{
				return this._serverFilters;
			}
		}

		/// <summary>
		/// Gets all the stat changing filters in the application.
		/// </summary>
		///
		/// <returns>
		/// The state changing filters.
		/// </returns>
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00016580 File Offset: 0x00014780
		public IList<IElectStateFilter> ElectStateFilters
		{
			get
			{
				return this._electStateFilters;
			}
		}

		/// <summary>
		/// Gets all the state changed filters in the application.
		/// </summary>
		///
		/// <returns>
		/// The state changed filters.
		/// </returns>
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00016588 File Offset: 0x00014788
		public IList<IApplyStateFilter> ApplyStateFilters
		{
			get
			{
				return this._applyStateFilters;
			}
		}

		/// <summary>
		/// Gets all the client exception filters in the application.
		/// </summary>
		///
		/// <returns>
		/// The client exception filters.
		/// </returns>
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00016590 File Offset: 0x00014790
		public IList<IClientExceptionFilter> ClientExceptionFilters
		{
			get
			{
				return this._clientExceptionFilters;
			}
		}

		/// <summary>
		/// Gets all the server exception filters in the application.
		/// </summary>
		///
		/// <returns>
		/// The server exception filters.
		/// </returns>
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00016598 File Offset: 0x00014798
		public IList<IServerExceptionFilter> ServerExceptionFilters
		{
			get
			{
				return this._serverExceptionFilters;
			}
		}

		// Token: 0x0400020D RID: 525
		private readonly List<IClientFilter> _clientFilters = new List<IClientFilter>();

		// Token: 0x0400020E RID: 526
		private readonly List<IServerFilter> _serverFilters = new List<IServerFilter>();

		// Token: 0x0400020F RID: 527
		private readonly List<IElectStateFilter> _electStateFilters = new List<IElectStateFilter>();

		// Token: 0x04000210 RID: 528
		private readonly List<IApplyStateFilter> _applyStateFilters = new List<IApplyStateFilter>();

		// Token: 0x04000211 RID: 529
		private readonly List<IClientExceptionFilter> _clientExceptionFilters = new List<IClientExceptionFilter>();

		// Token: 0x04000212 RID: 530
		private readonly List<IServerExceptionFilter> _serverExceptionFilters = new List<IServerExceptionFilter>();
	}
}
