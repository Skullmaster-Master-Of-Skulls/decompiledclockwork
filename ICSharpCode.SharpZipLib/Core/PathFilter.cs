using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// PathFilter filters directories and files using a form of <see cref="T:System.Text.RegularExpressions.Regex">regular expressions</see>
	/// by full path name.
	/// See <see cref="T:ICSharpCode.SharpZipLib.Core.NameFilter">NameFilter</see> for more detail on filtering.
	/// </summary>
	// Token: 0x02000067 RID: 103
	public class PathFilter : IScanFilter
	{
		/// <summary>
		/// Initialise a new instance of <see cref="T:ICSharpCode.SharpZipLib.Core.PathFilter"></see>.
		/// </summary>
		/// <param name="filter">The <see cref="T:ICSharpCode.SharpZipLib.Core.NameFilter">filter</see> expression to apply.</param>
		// Token: 0x0600041B RID: 1051 RVA: 0x000165CC File Offset: 0x000155CC
		public PathFilter(string filter)
		{
			this.nameFilter_ = new NameFilter(filter);
		}

		/// <summary>
		/// Test a name to see if it matches the filter.
		/// </summary>
		/// <param name="name">The name to test.</param>
		/// <returns>True if the name matches, false otherwise.</returns>
		/// <remarks><see cref="M:System.IO.Path.GetFullPath(System.String)" /> is used to get the full path before matching.</remarks>
		// Token: 0x0600041C RID: 1052 RVA: 0x000165E0 File Offset: 0x000155E0
		public virtual bool IsMatch(string name)
		{
			bool flag = false;
			if (name != null)
			{
				string text = ((name.Length > 0) ? Path.GetFullPath(name) : "");
				flag = this.nameFilter_.IsMatch(text);
			}
			return flag;
		}

		// Token: 0x040002D8 RID: 728
		private NameFilter nameFilter_;
	}
}
