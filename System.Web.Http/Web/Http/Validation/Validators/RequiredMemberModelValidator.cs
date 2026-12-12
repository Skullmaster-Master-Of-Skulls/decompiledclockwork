using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation.Validators
{
	/// <summary>Represents the <see cref="T:System.Web.Http.Validation.ModelValidator" /> for required members. </summary>
	// Token: 0x02000194 RID: 404
	public class RequiredMemberModelValidator : ModelValidator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Validation.Validators.RequiredMemberModelValidator" /> class.</summary>
		/// <param name="validatorProviders">The validator providers.</param>
		// Token: 0x06000A5D RID: 2653 RVA: 0x00022A86 File Offset: 0x00020C86
		public RequiredMemberModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders)
			: base(validatorProviders)
		{
		}

		/// <summary>Gets or sets a value that instructs the serialization engine that the member must be presents when validating.</summary>
		/// <returns>true if the member is required; otherwise, false.</returns>
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00022A8F File Offset: 0x00020C8F
		public override bool IsRequired
		{
			get
			{
				return true;
			}
		}

		/// <summary>Validates the object.</summary>
		/// <returns>A list of validation results.</returns>
		/// <param name="metadata">The metadata.</param>
		/// <param name="container">The container.</param>
		// Token: 0x06000A5F RID: 2655 RVA: 0x00022A92 File Offset: 0x00020C92
		public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
		{
			return Enumerable.Empty<ModelValidationResult>();
		}
	}
}
