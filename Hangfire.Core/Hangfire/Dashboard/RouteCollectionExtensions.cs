using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000BD RID: 189
	public static class RouteCollectionExtensions
	{
		// Token: 0x060004E1 RID: 1249 RVA: 0x0000C4D4 File Offset: 0x0000A6D4
		public static void AddRazorPage([NotNull] this RouteCollection routes, [NotNull] string pathTemplate, [NotNull] Func<Match, RazorPage> pageFunc)
		{
			if (routes == null)
			{
				throw new ArgumentNullException("routes");
			}
			if (pathTemplate == null)
			{
				throw new ArgumentNullException("pathTemplate");
			}
			if (pageFunc == null)
			{
				throw new ArgumentNullException("pageFunc");
			}
			routes.Add(pathTemplate, new RazorPageDispatcher(pageFunc));
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0000C528 File Offset: 0x0000A728
		[Obsolete("Use the AddCommand(RouteCollection, string, Func<DashboardContext, bool>) overload instead. Will be removed in 2.0.0.")]
		public static void AddCommand([NotNull] this RouteCollection routes, [NotNull] string pathTemplate, [NotNull] Func<RequestDispatcherContext, bool> command)
		{
			if (routes == null)
			{
				throw new ArgumentNullException("routes");
			}
			if (pathTemplate == null)
			{
				throw new ArgumentNullException("pathTemplate");
			}
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			routes.Add(pathTemplate, new CommandDispatcher(command));
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0000C57C File Offset: 0x0000A77C
		public static void AddCommand([NotNull] this RouteCollection routes, [NotNull] string pathTemplate, [NotNull] Func<DashboardContext, bool> command)
		{
			if (routes == null)
			{
				throw new ArgumentNullException("routes");
			}
			if (pathTemplate == null)
			{
				throw new ArgumentNullException("pathTemplate");
			}
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			routes.Add(pathTemplate, new CommandDispatcher(command));
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0000C5D0 File Offset: 0x0000A7D0
		[Obsolete("Use the AddBatchCommand(RouteCollection, string, Func<DashboardContext, bool>) overload instead. Will be removed in 2.0.0.")]
		public static void AddBatchCommand([NotNull] this RouteCollection routes, [NotNull] string pathTemplate, [NotNull] Action<RequestDispatcherContext, string> command)
		{
			if (routes == null)
			{
				throw new ArgumentNullException("routes");
			}
			if (pathTemplate == null)
			{
				throw new ArgumentNullException("pathTemplate");
			}
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			routes.Add(pathTemplate, new BatchCommandDispatcher(command));
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0000C624 File Offset: 0x0000A824
		public static void AddBatchCommand([NotNull] this RouteCollection routes, [NotNull] string pathTemplate, [NotNull] Action<DashboardContext, string> command)
		{
			if (routes == null)
			{
				throw new ArgumentNullException("routes");
			}
			if (pathTemplate == null)
			{
				throw new ArgumentNullException("pathTemplate");
			}
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			routes.Add(pathTemplate, new BatchCommandDispatcher(command));
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0000C678 File Offset: 0x0000A878
		public static void AddClientBatchCommand(this RouteCollection routes, string pathTemplate, [NotNull] Action<IBackgroundJobClient, string> command)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			routes.AddBatchCommand(pathTemplate, delegate(DashboardContext context, string jobId)
			{
				IBackgroundJobClient backgroundJobClient = context.GetBackgroundJobClient();
				command(backgroundJobClient, jobId);
			});
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0000C6C0 File Offset: 0x0000A8C0
		public static void AddRecurringBatchCommand(this RouteCollection routes, string pathTemplate, [NotNull] Action<IRecurringJobManager, string> command)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			routes.AddBatchCommand(pathTemplate, delegate(DashboardContext context, string jobId)
			{
				IRecurringJobManager recurringJobManager = context.GetRecurringJobManager();
				command(recurringJobManager, jobId);
			});
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0000C708 File Offset: 0x0000A908
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("For binary compatibility only. Use overload with Action<IRecurringJobManager, string> instead.")]
		public static void AddRecurringBatchCommand(this RouteCollection routes, string pathTemplate, [NotNull] Action<RecurringJobManager, string> command)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			routes.AddBatchCommand(pathTemplate, delegate(DashboardContext context, string jobId)
			{
				RecurringJobManager recurringJobManager = new RecurringJobManager(context.Storage);
				command(recurringJobManager, jobId);
			});
		}
	}
}
