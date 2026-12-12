using System;

namespace System.Web.Mvc
{
	/// <summary>Represents a factory for creating value provider objects for child actions.</summary>
	// Token: 0x02000085 RID: 133
	public sealed class ChildActionValueProviderFactory : ValueProviderFactory
	{
		/// <summary>Returns a <see cref="T:System.Web.Mvc.ChildActionValueProvider" /> object for the specified controller context.</summary>
		/// <returns>A <see cref="T:System.Web.Mvc.ChildActionValueProvider" /> object.</returns>
		/// <param name="controllerContext">The controller context.</param>
		// Token: 0x060003ED RID: 1005 RVA: 0x0000BBD5 File Offset: 0x00009DD5
		public override IValueProvider GetValueProvider(ControllerContext controllerContext)
		{
			if (controllerContext == null)
			{
				throw new ArgumentNullException("controllerContext");
			}
			return new ChildActionValueProvider(controllerContext);
		}
	}
}
