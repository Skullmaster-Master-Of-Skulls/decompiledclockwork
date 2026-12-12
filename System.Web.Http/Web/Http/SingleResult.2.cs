using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace System.Web.Http
{
	/// <summary>Represents an <see cref="T:System.Linq.IQueryable`1" /> containing zero or one entities. Use together with an [EnableQuery] from the System.Web.Http.OData or System.Web.OData namespace.</summary>
	/// <typeparam name="T">The type of the data in the data source.</typeparam>
	// Token: 0x020000A2 RID: 162
	[TypeForwardedFrom("System.Web.Http.OData, Version=5.1.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class SingleResult<T> : SingleResult
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.SingleResult`1" /> class.</summary>
		/// <param name="queryable">The <see cref="T:System.Linq.IQueryable`1" /> containing zero or one entities.</param>
		// Token: 0x060003D7 RID: 983 RVA: 0x0000C034 File Offset: 0x0000A234
		public SingleResult(IQueryable<T> queryable)
			: base(queryable)
		{
		}

		/// <summary>The <see cref="T:System.Linq.IQueryable`1" /> containing zero or one entities.</summary>
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000C03D File Offset: 0x0000A23D
		public new IQueryable<T> Queryable
		{
			get
			{
				return base.Queryable as IQueryable<T>;
			}
		}
	}
}
