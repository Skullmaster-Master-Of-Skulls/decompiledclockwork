using System;

namespace System.Web.Mvc
{
	/// <summary>Provides a factory for validators that are based on <see cref="T:System.ComponentModel.DataAnnotations.IValidatableObject" />.</summary>
	// Token: 0x02000143 RID: 323
	// (Invoke) Token: 0x06000844 RID: 2116
	public delegate ModelValidator DataAnnotationsValidatableObjectAdapterFactory(ModelMetadata metadata, ControllerContext context);
}
