using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	/// <summary>Represents a value provider for form values.</summary>
	// Token: 0x0200064E RID: 1614
	public sealed class FormValueProvider : NameValueCollectionValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.FormValueProvider" /> class using the execution context.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		// Token: 0x06004F8F RID: 20367 RVA: 0x001143ED File Offset: 0x001125ED
		public FormValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
			: this(modelBindingExecutionContext, modelBindingExecutionContext.HttpContext.Request.Unvalidated)
		{
		}

		// Token: 0x06004F90 RID: 20368 RVA: 0x00114406 File Offset: 0x00112606
		internal FormValueProvider(ModelBindingExecutionContext modelBindingExecutionContext, UnvalidatedRequestValuesBase unvalidatedValues)
			: base(modelBindingExecutionContext.HttpContext.Request.Form, unvalidatedValues.Form, CultureInfo.CurrentCulture)
		{
		}
	}
}
