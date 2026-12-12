using System;
using System.Web.Http.ModelBinding;

namespace System.Web.Http
{
	/// <summary>Represents the required attribute for http binding.</summary>
	// Token: 0x02000124 RID: 292
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class HttpBindRequiredAttribute : HttpBindingBehaviorAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.HttpBindRequiredAttribute" /> class.</summary>
		// Token: 0x0600070E RID: 1806 RVA: 0x00017467 File Offset: 0x00015667
		public HttpBindRequiredAttribute()
			: base(HttpBindingBehavior.Required)
		{
		}
	}
}
