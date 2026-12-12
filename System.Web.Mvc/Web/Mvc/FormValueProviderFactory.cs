using System;

namespace System.Web.Mvc
{
	/// <summary>Represents a class that is responsible for creating a new instance of a form-value provider object.</summary>
	// Token: 0x0200010F RID: 271
	public sealed class FormValueProviderFactory : ValueProviderFactory
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.FormValueProviderFactory" /> class.</summary>
		// Token: 0x06000745 RID: 1861 RVA: 0x000139E6 File Offset: 0x00011BE6
		public FormValueProviderFactory()
			: this(null)
		{
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00013A06 File Offset: 0x00011C06
		internal FormValueProviderFactory(UnvalidatedRequestValuesAccessor unvalidatedValuesAccessor)
		{
			UnvalidatedRequestValuesAccessor unvalidatedRequestValuesAccessor = unvalidatedValuesAccessor;
			if (unvalidatedValuesAccessor == null)
			{
				unvalidatedRequestValuesAccessor = (ControllerContext cc) => new UnvalidatedRequestValuesWrapper(cc.HttpContext.Request.Unvalidated);
			}
			this._unvalidatedValuesAccessor = unvalidatedRequestValuesAccessor;
		}

		/// <summary>Returns a form-value provider object for the specified controller context.</summary>
		/// <returns>A form-value provider object.</returns>
		/// <param name="controllerContext">An object that encapsulates information about the current HTTP request.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="controllerContext" /> parameter is null.</exception>
		// Token: 0x06000747 RID: 1863 RVA: 0x00013A36 File Offset: 0x00011C36
		public override IValueProvider GetValueProvider(ControllerContext controllerContext)
		{
			if (controllerContext == null)
			{
				throw new ArgumentNullException("controllerContext");
			}
			return new FormValueProvider(controllerContext, this._unvalidatedValuesAccessor(controllerContext));
		}

		// Token: 0x04000206 RID: 518
		private readonly UnvalidatedRequestValuesAccessor _unvalidatedValuesAccessor;
	}
}
