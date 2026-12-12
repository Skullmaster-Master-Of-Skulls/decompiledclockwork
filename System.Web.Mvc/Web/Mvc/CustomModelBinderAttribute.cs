using System;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that invokes a custom model binder.</summary>
	// Token: 0x02000198 RID: 408
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	public abstract class CustomModelBinderAttribute : Attribute
	{
		/// <summary>Retrieves the associated model binder.</summary>
		/// <returns>A reference to an object that implements the <see cref="T:System.Web.Mvc.IModelBinder" /> interface.</returns>
		// Token: 0x06000B8E RID: 2958
		public abstract IModelBinder GetBinder();

		// Token: 0x04000310 RID: 784
		internal const AttributeTargets ValidTargets = AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Parameter;
	}
}
