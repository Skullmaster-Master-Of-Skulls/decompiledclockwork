using System;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation
{
	/// <summary>Represents an interface for the validation of the models</summary>
	// Token: 0x02000174 RID: 372
	public interface IBodyModelValidator
	{
		/// <summary> Determines whether the model is valid and adds any validation errors to the actionContext's <see cref="T:System.Web.Http.ModelBinding.ModelStateDictionary" /></summary>
		/// <returns>trueif model is valid, false otherwise.</returns>
		/// <param name="model">The model to be validated.</param>
		/// <param name="type">The <see cref="T:System.Type" /> to use for validation.</param>
		/// <param name="metadataProvider">The <see cref="T:System.Web.Http.Metadata.ModelMetadataProvider" /> used to provide the model metadata.</param>
		/// <param name="actionContext">The <see cref="T:System.Web.Http.Controllers.HttpActionContext" /> within which the model is being validated.</param>
		/// <param name="keyPrefix">The <see cref="T:System.String" /> to append to the key for any validation errors.</param>
		// Token: 0x060009A7 RID: 2471
		bool Validate(object model, Type type, ModelMetadataProvider metadataProvider, HttpActionContext actionContext, string keyPrefix);
	}
}
