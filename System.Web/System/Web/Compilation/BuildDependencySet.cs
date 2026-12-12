using System;
using System.Collections;

namespace System.Web.Compilation
{
	/// <summary>Represents dependencies returned by the build manager.</summary>
	// Token: 0x02000801 RID: 2049
	public sealed class BuildDependencySet
	{
		// Token: 0x060061C6 RID: 25030 RVA: 0x00155E1E File Offset: 0x0015401E
		internal BuildDependencySet(BuildResult result)
		{
			this._result = result;
		}

		/// <summary>Gets a string representing the hash code of the dependent virtual paths.</summary>
		/// <returns>A <see cref="T:System.String" /> representing the hash code of the dependent virtual paths.</returns>
		// Token: 0x17001BC1 RID: 7105
		// (get) Token: 0x060061C7 RID: 25031 RVA: 0x00155E2D File Offset: 0x0015402D
		public string HashCode
		{
			get
			{
				return this._result.VirtualPathDependenciesHash;
			}
		}

		/// <summary>Gets a list of virtual path dependencies.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> containing the virtual path dependencies.</returns>
		// Token: 0x17001BC2 RID: 7106
		// (get) Token: 0x060061C8 RID: 25032 RVA: 0x00155E3A File Offset: 0x0015403A
		public IEnumerable VirtualPaths
		{
			get
			{
				return this._result.VirtualPathDependencies;
			}
		}

		// Token: 0x040032D5 RID: 13013
		private BuildResult _result;
	}
}
