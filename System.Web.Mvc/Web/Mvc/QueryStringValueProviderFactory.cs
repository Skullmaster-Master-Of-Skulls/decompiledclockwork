using System;

namespace System.Web.Mvc
{
	/// <summary>Represents a class that is responsible for creating a new instance of a query-string value-provider object.</summary>
	// Token: 0x02000113 RID: 275
	public sealed class QueryStringValueProviderFactory : ValueProviderFactory
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.QueryStringValueProviderFactory" /> class.</summary>
		// Token: 0x06000754 RID: 1876 RVA: 0x00013BF8 File Offset: 0x00011DF8
		public QueryStringValueProviderFactory()
			: this(null)
		{
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00013C18 File Offset: 0x00011E18
		internal QueryStringValueProviderFactory(UnvalidatedRequestValuesAccessor unvalidatedValuesAccessor)
		{
			UnvalidatedRequestValuesAccessor unvalidatedRequestValuesAccessor = unvalidatedValuesAccessor;
			if (unvalidatedValuesAccessor == null)
			{
				unvalidatedRequestValuesAccessor = (ControllerContext cc) => new UnvalidatedRequestValuesWrapper(cc.HttpContext.Request.Unvalidated);
			}
			this._unvalidatedValuesAccessor = unvalidatedRequestValuesAccessor;
		}

		/// <summary>Returns a value-provider object for the specified controller context.</summary>
		/// <returns>A query-string value-provider object.</returns>
		/// <param name="controllerContext">An object that encapsulates information about the current HTTP request.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="controllerContext" /> parameter is null.</exception>
		// Token: 0x06000756 RID: 1878 RVA: 0x00013C48 File Offset: 0x00011E48
		public override IValueProvider GetValueProvider(ControllerContext controllerContext)
		{
			if (controllerContext == null)
			{
				throw new ArgumentNullException("controllerContext");
			}
			return new QueryStringValueProvider(controllerContext, this._unvalidatedValuesAccessor(controllerContext));
		}

		// Token: 0x0400020D RID: 525
		private readonly UnvalidatedRequestValuesAccessor _unvalidatedValuesAccessor;
	}
}
