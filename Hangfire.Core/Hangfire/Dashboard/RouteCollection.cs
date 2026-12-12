using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000BC RID: 188
	public class RouteCollection
	{
		// Token: 0x060004DD RID: 1245 RVA: 0x0000C378 File Offset: 0x0000A578
		[Obsolete("Use the Add(string, IDashboardDispatcher) overload instead. Will be removed in 2.0.0.")]
		public void Add([NotNull] string pathTemplate, [NotNull] IRequestDispatcher dispatcher)
		{
			if (pathTemplate == null)
			{
				throw new ArgumentNullException("pathTemplate");
			}
			if (dispatcher == null)
			{
				throw new ArgumentNullException("dispatcher");
			}
			this._dispatchers.Add(new Tuple<string, IDashboardDispatcher>(pathTemplate, new RequestDispatcherWrapper(dispatcher)));
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0000C3B4 File Offset: 0x0000A5B4
		public void Add([NotNull] string pathTemplate, [NotNull] IDashboardDispatcher dispatcher)
		{
			if (pathTemplate == null)
			{
				throw new ArgumentNullException("pathTemplate");
			}
			if (dispatcher == null)
			{
				throw new ArgumentNullException("dispatcher");
			}
			this._dispatchers.Add(new Tuple<string, IDashboardDispatcher>(pathTemplate, dispatcher));
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0000C3EC File Offset: 0x0000A5EC
		public Tuple<IDashboardDispatcher, Match> FindDispatcher(string path)
		{
			if (path.Length == 0)
			{
				path = "/";
			}
			foreach (Tuple<string, IDashboardDispatcher> tuple in this._dispatchers)
			{
				string text = tuple.Item1;
				if (!text.StartsWith("^", StringComparison.OrdinalIgnoreCase))
				{
					text = "^" + text;
				}
				if (!text.EndsWith("$", StringComparison.OrdinalIgnoreCase))
				{
					text += "$";
				}
				Match match = Regex.Match(path, text, RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant);
				if (match.Success)
				{
					return new Tuple<IDashboardDispatcher, Match>(tuple.Item2, match);
				}
			}
			return null;
		}

		// Token: 0x040001A3 RID: 419
		private readonly List<Tuple<string, IDashboardDispatcher>> _dispatchers = new List<Tuple<string, IDashboardDispatcher>>();
	}
}
