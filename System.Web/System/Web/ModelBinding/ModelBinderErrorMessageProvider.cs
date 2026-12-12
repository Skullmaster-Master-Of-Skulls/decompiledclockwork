using System;

namespace System.Web.ModelBinding
{
	/// <summary>Represents a method that provides a model-binding error message.</summary>
	// Token: 0x02000676 RID: 1654
	// (Invoke) Token: 0x06005083 RID: 20611
	public delegate string ModelBinderErrorMessageProvider(ModelBindingExecutionContext modelBindingExecutionContext, ModelMetadata modelMetadata, object incomingValue);
}
