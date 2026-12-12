using System;
using System.Collections.Generic;

namespace Owin.Loader
{
	/// <summary>
	/// A default fallback loader that does nothing.
	/// </summary>
	// Token: 0x02000005 RID: 5
	internal class NullLoader
	{
		/// <summary>
		/// A singleton instance of the NullLoader type.
		/// </summary>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000031E0 File Offset: 0x000013E0
		public static Func<string, IList<string>, Action<IAppBuilder>> Instance
		{
			get
			{
				return new Func<string, IList<string>, Action<IAppBuilder>>(NullLoader.Singleton.Load);
			}
		}

		/// <summary>
		/// A placeholder method that always returns null.
		/// </summary>
		/// <param name="startup"></param>
		/// <param name="errors"></param>
		/// <returns>null.</returns>
		// Token: 0x0600001A RID: 26 RVA: 0x000031F2 File Offset: 0x000013F2
		public Action<IAppBuilder> Load(string startup, IList<string> errors)
		{
			return null;
		}

		// Token: 0x0400000F RID: 15
		private static readonly NullLoader Singleton = new NullLoader();
	}
}
