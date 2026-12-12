using System;

namespace System.Web.ModelBinding
{
	/// <summary>Represents an attribute that specifies options for a model-binder provider.</summary>
	// Token: 0x02000679 RID: 1657
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	public sealed class ModelBinderProviderOptionsAttribute : Attribute
	{
		/// <summary>Gets or sets a value that specifies whether a model binder provider should appear at the beginning of the list of model-binder providers.</summary>
		/// <returns>
		///     <see langword="true" /> if the model binder provider should go at the beginning of the list; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700172F RID: 5935
		// (get) Token: 0x06005097 RID: 20631 RVA: 0x00115E10 File Offset: 0x00114010
		// (set) Token: 0x06005098 RID: 20632 RVA: 0x00115E18 File Offset: 0x00114018
		public bool FrontOfList { get; set; }
	}
}
