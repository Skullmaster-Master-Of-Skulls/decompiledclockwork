using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a model validator for a specified validation type.</summary>
	/// <typeparam name="TAttribute">The type of the validation attribute.</typeparam>
	// Token: 0x02000649 RID: 1609
	public class DataAnnotationsModelValidator<TAttribute> : DataAnnotationsModelValidator where TAttribute : ValidationAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.DataAnnotationsModelValidator`1" /> class.</summary>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The execution context.</param>
		/// <param name="attribute">The validation attribute.</param>
		// Token: 0x06004F83 RID: 20355 RVA: 0x00114059 File Offset: 0x00112259
		public DataAnnotationsModelValidator(ModelMetadata metadata, ModelBindingExecutionContext context, TAttribute attribute)
			: base(metadata, context, attribute)
		{
		}

		/// <summary>Gets the validation attribute.</summary>
		/// <returns>The validation attribute.</returns>
		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x06004F84 RID: 20356 RVA: 0x00114069 File Offset: 0x00112269
		protected new TAttribute Attribute
		{
			get
			{
				return (TAttribute)((object)base.Attribute);
			}
		}
	}
}
