using System;
using System.Data.Entity.Core.Objects;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Interface implemented by objects that can provide an <see cref="P:System.Data.Entity.Infrastructure.IObjectContextAdapter.ObjectContext" /> instance.
	/// The <see cref="T:System.Data.Entity.DbContext" /> class implements this interface to provide access to the underlying
	/// ObjectContext.
	/// </summary>
	// Token: 0x02000197 RID: 407
	public interface IObjectContextAdapter
	{
		/// <summary>
		/// Gets the object context.
		/// </summary>
		/// <value> The object context. </value>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000DCA RID: 3530
		ObjectContext ObjectContext { get; }
	}
}
