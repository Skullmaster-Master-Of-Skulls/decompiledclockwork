using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace System.Web.Http.Dispatcher
{
	/// <summary> Provides an implementation of <see cref="T:System.Web.Http.Dispatcher.IAssembliesResolver" /> with no external dependencies. </summary>
	// Token: 0x020000B3 RID: 179
	public class DefaultAssembliesResolver : IAssembliesResolver
	{
		/// <summary> Returns a list of assemblies available for the application. </summary>
		/// <returns>A &lt;see cref="T:System.Collections.ObjectModel.Collection`1" /&gt; of assemblies.</returns>
		// Token: 0x0600040D RID: 1037 RVA: 0x0000CAD5 File Offset: 0x0000ACD5
		public virtual ICollection<Assembly> GetAssemblies()
		{
			return AppDomain.CurrentDomain.GetAssemblies().ToList<Assembly>();
		}
	}
}
