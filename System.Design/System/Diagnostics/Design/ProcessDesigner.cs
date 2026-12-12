using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Diagnostics.Design
{
	/// <summary>Base designer class for extending the design-mode behavior of a process.</summary>
	// Token: 0x02000212 RID: 530
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class ProcessDesigner : ComponentDesigner
	{
		/// <summary>Adjusts the set of properties the process exposes through a <see cref="T:System.ComponentModel.TypeDescriptor" />.</summary>
		/// <param name="properties">An <see cref="T:System.Collections.IDictionary" /> containing the properties for the class of the component.</param>
		// Token: 0x06001390 RID: 5008 RVA: 0x0006FC00 File Offset: 0x0006DE00
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			ICollection collection = null;
			ICollection collection2 = new string[]
			{
				"SynchronizingObject", "EnableRaisingEvents", "StartInfo", "BasePriority", "HandleCount", "Id", "MainWindowHandle", "MainWindowTitle", "MaxWorkingSet", "MinWorkingSet",
				"NonpagedSystemMemorySize", "PagedMemorySize", "PagedSystemMemorySize", "PeakPagedMemorySize", "PeakWorkingSet", "PeakVirtualMemorySize", "PriorityBoostEnabled", "PriorityClass", "PrivateMemorySize", "PrivilegedProcessorTime",
				"ProcessName", "ProcessorAffinity", "Responding", "StartTime", "TotalProcessorTime", "UserProcessorTime", "VirtualMemorySize", "WorkingSet"
			};
			bool[] array = new bool[28];
			array[1] = true;
			array[2] = true;
			RuntimeComponentFilter.FilterProperties(properties, collection, collection2, array);
		}
	}
}
