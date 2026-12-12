using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Telerik.Web.Data
{
	/// <summary>
	/// Represents a collection of <see cref="T:Telerik.Web.Data.AggregateResult" /> items.
	/// </summary>
	// Token: 0x02001BA0 RID: 7072
	public class AggregateResultCollection : Collection<AggregateResult>
	{
		/// <summary>
		/// Gets the first <see cref="T:Telerik.Web.Data.AggregateResult" /> which
		/// <see cref="P:Telerik.Web.Data.AggregateResult.FunctionName" /> is equal to <paramref name="functionName" />.
		/// </summary>
		/// <value>
		/// The <see cref="T:Telerik.Web.Data.AggregateResult" /> for the specified function if any, otherwise null.
		/// </value>
		// Token: 0x1700538F RID: 21391
		public AggregateResult this[string functionName]
		{
			get
			{
				return this.FirstOrDefault<AggregateResult>((AggregateResult r) => r.FunctionName == functionName);
			}
		}
	}
}
