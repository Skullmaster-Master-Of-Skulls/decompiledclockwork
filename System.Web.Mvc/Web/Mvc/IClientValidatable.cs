using System;
using System.Collections.Generic;

namespace System.Web.Mvc
{
	/// <summary>Provides a way for the ASP.NET MVC validation framework to discover at run time whether a validator has support for client validation.</summary>
	// Token: 0x02000081 RID: 129
	public interface IClientValidatable
	{
		/// <summary>When implemented in a class, returns client validation rules for that class.</summary>
		/// <returns>The client validation rules for this validator.</returns>
		/// <param name="metadata">The model metadata.</param>
		/// <param name="context">The controller context.</param>
		// Token: 0x060003DA RID: 986
		IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context);
	}
}
