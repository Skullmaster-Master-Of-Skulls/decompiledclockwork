using System;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Represents an attribute that invokes a custom model binder.</summary>
	// Token: 0x02000146 RID: 326
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	public abstract class CustomModelBinderAttribute : Attribute
	{
		/// <summary>Retrieves the associated model binder.</summary>
		/// <returns>A reference to an object that implements the <see cref="T:System.Web.Http.ModelBinding.IModelBinder" /> interface.</returns>
		// Token: 0x0600080A RID: 2058
		public abstract IModelBinder GetBinder();

		// Token: 0x04000257 RID: 599
		internal const AttributeTargets ValidTargets = AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Parameter;
	}
}
