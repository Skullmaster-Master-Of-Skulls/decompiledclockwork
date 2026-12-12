using System;

namespace System.Web.Mvc
{
	/// <summary>Provides the necessary ValueProvider to handle JQuery Form data.</summary>
	// Token: 0x0200003C RID: 60
	public sealed class JQueryFormValueProviderFactory : ValueProviderFactory
	{
		/// <summary>Constructs a new instance of the factory which provides JQuery form ValueProviders.</summary>
		// Token: 0x06000123 RID: 291 RVA: 0x0000563B File Offset: 0x0000383B
		public JQueryFormValueProviderFactory()
			: this(null)
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000565B File Offset: 0x0000385B
		internal JQueryFormValueProviderFactory(UnvalidatedRequestValuesAccessor unvalidatedValuesAccessor)
		{
			UnvalidatedRequestValuesAccessor unvalidatedRequestValuesAccessor = unvalidatedValuesAccessor;
			if (unvalidatedValuesAccessor == null)
			{
				unvalidatedRequestValuesAccessor = (ControllerContext cc) => new UnvalidatedRequestValuesWrapper(cc.HttpContext.Request.Unvalidated);
			}
			this._unvalidatedValuesAccessor = unvalidatedRequestValuesAccessor;
		}

		/// <summary>Returns the suitable ValueProvider.</summary>
		/// <param name="controllerContext">The context on which the ValueProvider should operate.</param>
		// Token: 0x06000125 RID: 293 RVA: 0x0000568B File Offset: 0x0000388B
		public override IValueProvider GetValueProvider(ControllerContext controllerContext)
		{
			if (controllerContext == null)
			{
				throw new ArgumentNullException("controllerContext");
			}
			return new JQueryFormValueProvider(controllerContext, this._unvalidatedValuesAccessor(controllerContext));
		}

		// Token: 0x0400004E RID: 78
		private readonly UnvalidatedRequestValuesAccessor _unvalidatedValuesAccessor;
	}
}
