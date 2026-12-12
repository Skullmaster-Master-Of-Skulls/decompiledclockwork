using System;

namespace System.Web.Mvc
{
	/// <summary>Allows a request to include HTML markup during model binding by skipping request validation for the property. (It is strongly recommended that your application explicitly check all models where you disable request validation in order to prevent script exploits.)</summary>
	// Token: 0x020000A1 RID: 161
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class AllowHtmlAttribute : Attribute, IMetadataAware
	{
		/// <summary>This method supports the ASP.NET MVC validation infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="metadata">The model metadata.</param>
		// Token: 0x06000474 RID: 1140 RVA: 0x0000D09A File Offset: 0x0000B29A
		public void OnMetadataCreated(ModelMetadata metadata)
		{
			if (metadata == null)
			{
				throw new ArgumentNullException("metadata");
			}
			metadata.RequestValidationEnabled = false;
		}
	}
}
