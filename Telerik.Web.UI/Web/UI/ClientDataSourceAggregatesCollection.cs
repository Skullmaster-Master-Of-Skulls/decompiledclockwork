using System;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This class defines a collection containing ClientDataSourceAggregates.
	/// </summary>
	// Token: 0x02000115 RID: 277
	[PersistChildren(true)]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class ClientDataSourceAggregatesCollection : StronglyTypedStateManagedCollection<ClientDataSourceAggregate>
	{
	}
}
