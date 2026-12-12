using System;

namespace System.Web.Globalization
{
	/// <summary>Manages string localizer providers for globalization.</summary>
	// Token: 0x02000693 RID: 1683
	public static class StringLocalizerProviders
	{
		/// <summary>Gets or sets the the string localizer provider for globalization.</summary>
		/// <returns>An interface for the string localizer provider.</returns>
		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x06005124 RID: 20772 RVA: 0x001174A5 File Offset: 0x001156A5
		// (set) Token: 0x06005125 RID: 20773 RVA: 0x001174C4 File Offset: 0x001156C4
		public static IStringLocalizerProvider DataAnnotationStringLocalizerProvider
		{
			get
			{
				if (StringLocalizerProviders._dataAnnotationStringLocalizerProvider == null && !StringLocalizerProviders._setStringLocalizerProvider)
				{
					StringLocalizerProviders._dataAnnotationStringLocalizerProvider = new ResourceFileStringLocalizerProvider();
				}
				return StringLocalizerProviders._dataAnnotationStringLocalizerProvider;
			}
			set
			{
				StringLocalizerProviders._dataAnnotationStringLocalizerProvider = value;
				StringLocalizerProviders._setStringLocalizerProvider = true;
			}
		}

		// Token: 0x04002AE0 RID: 10976
		private static IStringLocalizerProvider _dataAnnotationStringLocalizerProvider;

		// Token: 0x04002AE1 RID: 10977
		private static bool _setStringLocalizerProvider;
	}
}
