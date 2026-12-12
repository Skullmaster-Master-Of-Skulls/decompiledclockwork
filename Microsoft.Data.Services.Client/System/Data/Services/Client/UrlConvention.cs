using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Component for representing the url convention in use by the server, client, or codegen.
	/// </summary>
	// Token: 0x02000015 RID: 21
	internal sealed class UrlConvention
	{
		/// <summary>
		/// Prevents a default instance of the <see cref="T:System.Data.Services.Client.UrlConvention" /> class from being created.
		/// </summary>
		/// <param name="generateKeyAsSegment">Whether keys should be generated as segments.</param>
		// Token: 0x06000072 RID: 114 RVA: 0x00003945 File Offset: 0x00001B45
		private UrlConvention(bool generateKeyAsSegment)
		{
			this.generateKeyAsSegment = generateKeyAsSegment;
		}

		/// <summary>
		/// Whether to generate entity keys as '/'-delimited segments instead of using parenthesis.
		/// </summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003954 File Offset: 0x00001B54
		internal bool GenerateKeyAsSegment
		{
			get
			{
				return this.generateKeyAsSegment;
			}
		}

		/// <summary>
		/// Helper for creating an instance with explicit value. Should only be called from unit tests.
		/// </summary>
		/// <param name="generateKeyAsSegment">Whether keys should be generated as segments.</param>
		/// <returns>A new UrlConvention instance with the given value.</returns>
		// Token: 0x06000074 RID: 116 RVA: 0x0000395C File Offset: 0x00001B5C
		internal static UrlConvention CreateWithExplicitValue(bool generateKeyAsSegment)
		{
			return new UrlConvention(generateKeyAsSegment);
		}

		/// <summary>
		/// Adds the required headers for the url convention.
		/// </summary>
		/// <param name="requestHeaders">The request headers to add to.</param>
		// Token: 0x06000075 RID: 117 RVA: 0x00003964 File Offset: 0x00001B64
		internal void AddRequiredHeaders(HeaderCollection requestHeaders)
		{
			if (this.GenerateKeyAsSegment)
			{
				requestHeaders.SetHeader("DataServiceUrlConventions", "KeyAsSegment");
			}
		}

		/// <summary>
		/// The namespace of the term to use when building value annotations for indicating the conventions used.
		/// </summary>
		// Token: 0x04000018 RID: 24
		private const string ConventionTermNamespace = "Com.Microsoft.Data.Services.Conventions.V1";

		/// <summary>
		/// The name of the term to use when building value annotations for indicating the conventions used.
		/// </summary>
		// Token: 0x04000019 RID: 25
		private const string ConventionTermName = "UrlConventions";

		/// <summary>
		/// The string value for indicating that the key-as-segment convention is being used in annotations and headers.
		/// </summary>
		// Token: 0x0400001A RID: 26
		private const string KeyAsSegmentConventionName = "KeyAsSegment";

		/// <summary>
		/// The name of the request header for indicating what conventions are being used.
		/// </summary>
		// Token: 0x0400001B RID: 27
		private const string UrlConventionHeaderName = "DataServiceUrlConventions";

		/// <summary>
		/// Whether to generate entity keys as '/'-delimited segments instead of using parenthesis.
		/// </summary>
		// Token: 0x0400001C RID: 28
		private readonly bool generateKeyAsSegment;
	}
}
