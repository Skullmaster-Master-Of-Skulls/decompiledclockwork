using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Diagnostics.Design
{
	/// <summary>Base designer class for extending the design-mode behavior of a process module.</summary>
	// Token: 0x02000213 RID: 531
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class ProcessModuleDesigner : ComponentDesigner
	{
		/// <summary>Adjusts the set of properties the process module exposes through a <see cref="T:System.ComponentModel.TypeDescriptor" />.</summary>
		/// <param name="properties">An <see cref="T:System.Collections.IDictionary" /> containing the properties for the class of the component.</param>
		// Token: 0x06001392 RID: 5010 RVA: 0x0006FD24 File Offset: 0x0006DF24
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			RuntimeComponentFilter.FilterProperties(properties, null, new string[] { "FileVersionInfo" });
		}
	}
}
