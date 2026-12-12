using System;

namespace System.Web.Optimization
{
	/// <summary>Defines a method that transforms the files in a <see cref="T:System.Web.Optimization.BundleResponse" /> object.</summary>
	// Token: 0x02000030 RID: 48
	public interface IBundleTransform
	{
		/// <summary>Transforms the content in the <see cref="T:System.Web.Optimization.BundleResponse" /> object.</summary>
		/// <param name="context">The bundle context.</param>
		/// <param name="response">The bundle response.</param>
		// Token: 0x06000166 RID: 358
		void Process(BundleContext context, BundleResponse response);
	}
}
