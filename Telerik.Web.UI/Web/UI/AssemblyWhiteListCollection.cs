using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Collection to hold a list of white-listed assemblies. If
	/// <see cref="!:Telerik.Web.UI.RadScriptManagerConfigurationSection.EnableAssemblyWhiteList" /> is enabled
	/// exception will be thrown whenever RadScriptManager tries to load
	/// assembly that is not listed in the white list collection.
	/// </summary>
	// Token: 0x02000864 RID: 2148
	public class AssemblyWhiteListCollection : Collection<AssemblyReference>
	{
		// Token: 0x06004F13 RID: 20243 RVA: 0x000F7F08 File Offset: 0x000F6108
		public AssemblyWhiteListCollection(IEnumerable<AssemblyReference> scriptReference)
		{
			if (scriptReference != null)
			{
				foreach (AssemblyReference assemblyReference in scriptReference)
				{
					base.Add(assemblyReference);
				}
			}
		}
	}
}
