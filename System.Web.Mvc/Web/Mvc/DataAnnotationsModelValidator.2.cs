using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.Mvc
{
	/// <summary>Provides a model validator for a specified validation type.</summary>
	/// <typeparam name="TAttribute"></typeparam>
	// Token: 0x02000044 RID: 68
	public class DataAnnotationsModelValidator<TAttribute> : DataAnnotationsModelValidator where TAttribute : ValidationAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.DataAnnotationsModelValidator" /> class.</summary>
		/// <param name="metadata">The metadata for the model.</param>
		/// <param name="context">The controller context for the model.</param>
		/// <param name="attribute">The validation attribute for the model.</param>
		// Token: 0x06000155 RID: 341 RVA: 0x000065C7 File Offset: 0x000047C7
		public DataAnnotationsModelValidator(ModelMetadata metadata, ControllerContext context, TAttribute attribute)
			: base(metadata, context, attribute)
		{
		}

		/// <summary>Gets the validation attribute from the model validator.</summary>
		/// <returns>The validation attribute from the model validator.</returns>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000156 RID: 342 RVA: 0x000065D7 File Offset: 0x000047D7
		protected new TAttribute Attribute
		{
			get
			{
				return (TAttribute)((object)base.Attribute);
			}
		}
	}
}
