using System;

namespace System.Web.ModelBinding
{
	/// <summary>Defines the method that is required for a value provider source.</summary>
	// Token: 0x02000654 RID: 1620
	public interface IValueProviderSource
	{
		/// <summary>Returns a value provider.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <returns>The value provider.</returns>
		// Token: 0x06004F9E RID: 20382
		IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext);
	}
}
