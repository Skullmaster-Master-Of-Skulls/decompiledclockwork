using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Reflection;
using System.Web.Http.Metadata;
using System.Web.Http.Validation.Validators;

namespace System.Web.Http.Validation.Providers
{
	/// <summary>Represents the provider for the required member model validator.</summary>
	// Token: 0x02000191 RID: 401
	public class RequiredMemberModelValidatorProvider : ModelValidatorProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Validation.Providers.RequiredMemberModelValidatorProvider" /> class.</summary>
		/// <param name="requiredMemberSelector">The required member selector.</param>
		// Token: 0x06000A54 RID: 2644 RVA: 0x000229CE File Offset: 0x00020BCE
		public RequiredMemberModelValidatorProvider(IRequiredMemberSelector requiredMemberSelector)
		{
			this._requiredMemberSelector = requiredMemberSelector;
		}

		/// <summary>Gets the validator for the member model.</summary>
		/// <returns>The validator for the member model.</returns>
		/// <param name="metadata">The metadata.</param>
		/// <param name="validatorProviders">The validator providers</param>
		// Token: 0x06000A55 RID: 2645 RVA: 0x000229E0 File Offset: 0x00020BE0
		public override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders)
		{
			string propertyName = metadata.PropertyName;
			if (propertyName != null)
			{
				PropertyInfo property = metadata.ContainerType.GetProperty(propertyName);
				if (this._requiredMemberSelector.IsRequiredMember(property))
				{
					return new ModelValidator[]
					{
						new RequiredMemberModelValidator(validatorProviders)
					};
				}
			}
			return Enumerable.Empty<ModelValidator>();
		}

		// Token: 0x0400030C RID: 780
		private IRequiredMemberSelector _requiredMemberSelector;
	}
}
