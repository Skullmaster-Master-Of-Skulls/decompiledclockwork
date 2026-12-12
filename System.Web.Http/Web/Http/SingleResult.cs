using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace System.Web.Http
{
	/// <summary>Represents an <see cref="T:System.Linq.IQueryable" /> containing zero or one entities. Use together with an [EnableQuery] from the System.Web.Http.OData or System.Web.OData namespace.</summary>
	// Token: 0x020000A1 RID: 161
	[TypeForwardedFrom("System.Web.Http.OData, Version=5.1.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public abstract class SingleResult
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.SingleResult" /> class.</summary>
		/// <param name="queryable">The <see cref="T:System.Linq.IQueryable" /> containing zero or one entities.</param>
		// Token: 0x060003D3 RID: 979 RVA: 0x0000BFFE File Offset: 0x0000A1FE
		protected SingleResult(IQueryable queryable)
		{
			if (queryable == null)
			{
				throw Error.ArgumentNull("queryable");
			}
			this.Queryable = queryable;
		}

		/// <summary>The <see cref="T:System.Linq.IQueryable" /> containing zero or one entities.</summary>
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0000C01B File Offset: 0x0000A21B
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x0000C023 File Offset: 0x0000A223
		public IQueryable Queryable { get; private set; }

		/// <summary>Creates a <see cref="T:System.Web.Http.SingleResult`1" /> from an <see cref="T:System.Linq.IQueryable`1" />. A helper method to instantiate a <see cref="T:System.Web.Http.SingleResult`1" /> object without having to explicitly specify the type <paramref name="T" />.</summary>
		/// <returns>The created <see cref="T:System.Web.Http.SingleResult`1" />.</returns>
		/// <param name="queryable">The <see cref="T:System.Linq.IQueryable`1" /> containing zero or one entities.</param>
		/// <typeparam name="T">The type of the data in the data source.</typeparam>
		// Token: 0x060003D6 RID: 982 RVA: 0x0000C02C File Offset: 0x0000A22C
		public static SingleResult<T> Create<T>(IQueryable<T> queryable)
		{
			return new SingleResult<T>(queryable);
		}
	}
}
