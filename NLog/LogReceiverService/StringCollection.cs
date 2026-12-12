using System;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// List of strings annotated for more terse serialization.
	/// </summary>
	// Token: 0x02000135 RID: 309
	[CollectionDataContract(ItemName = "l", Namespace = "http://nlog-project.org/ws/")]
	public class StringCollection : Collection<string>
	{
	}
}
