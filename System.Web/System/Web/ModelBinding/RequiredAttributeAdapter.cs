using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an adapter for the <see cref="T:System.ComponentModel.DataAnnotations.RequiredAttribute" /> attribute.</summary>
	// Token: 0x02000668 RID: 1640
	public sealed class RequiredAttributeAdapter : DataAnnotationsModelValidator<RequiredAttribute>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.RequiredAttributeAdapter" /> class.</summary>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The execution context.</param>
		/// <param name="attribute">The attribute.</param>
		// Token: 0x06005044 RID: 20548 RVA: 0x00115128 File Offset: 0x00113328
		public RequiredAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, RequiredAttribute attribute)
			: base(metadata, context, attribute)
		{
		}
	}
}
