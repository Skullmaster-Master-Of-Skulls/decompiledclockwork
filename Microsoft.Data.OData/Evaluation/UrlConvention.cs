using System;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Annotations;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Component for representing the url convention in use by the server, client, or codegen.
	/// </summary>
	// Token: 0x02000009 RID: 9
	internal sealed class UrlConvention
	{
		/// <summary>
		/// Prevents a default instance of the <see cref="T:Microsoft.Data.OData.Evaluation.UrlConvention" /> class from being created.
		/// </summary>
		/// <param name="generateKeyAsSegment">Whether keys should be generated as segments.</param>
		// Token: 0x06000023 RID: 35 RVA: 0x00002705 File Offset: 0x00000905
		private UrlConvention(bool generateKeyAsSegment)
		{
			this.generateKeyAsSegment = generateKeyAsSegment;
		}

		/// <summary>
		/// Whether to generate entity keys as '/'-delimited segments instead of using parenthesis.
		/// </summary>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002714 File Offset: 0x00000914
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
		// Token: 0x06000025 RID: 37 RVA: 0x0000271C File Offset: 0x0000091C
		internal static UrlConvention CreateWithExplicitValue(bool generateKeyAsSegment)
		{
			return new UrlConvention(generateKeyAsSegment);
		}

		/// <summary>
		/// Gets the url convention for the given entity container based on its vocabulary annotations.
		/// </summary>
		/// <param name="model">The model the entity container belongs to.</param>
		/// <param name="container">The container to get the url convention for.</param>
		/// <returns>The url convention of the container.</returns>
		// Token: 0x06000026 RID: 38 RVA: 0x00002724 File Offset: 0x00000924
		internal static UrlConvention ForEntityContainer(IEdmModel model, IEdmEntityContainer container)
		{
			return UrlConvention.CreateWithExplicitValue(model.FindVocabularyAnnotations(container).OfType<IEdmValueAnnotation>().Any<IEdmValueAnnotation>(new Func<IEdmValueAnnotation, bool>(UrlConvention.IsKeyAsSegmentUrlConventionAnnotation)));
		}

		/// <summary>
		/// Gets the url convention for the given user setting and type context.
		/// </summary>
		/// <param name="keyAsSegment">true if keys should go in seperate segments in auto-generated URIs, false if they should go in parentheses.
		/// A null value means the user hasn't specified a preference and we should look for an annotation in the entity container, if available.</param>
		/// <param name="typeContext">The type context for the entry or feed being written.</param>
		/// <returns>The convention to use when generating URLs.</returns>
		// Token: 0x06000027 RID: 39 RVA: 0x00002748 File Offset: 0x00000948
		internal static UrlConvention ForUserSettingAndTypeContext(bool? keyAsSegment, IODataFeedAndEntryTypeContext typeContext)
		{
			if (keyAsSegment != null)
			{
				return UrlConvention.CreateWithExplicitValue(keyAsSegment.Value);
			}
			return typeContext.UrlConvention;
		}

		/// <summary>
		/// Determines whether or not the annotation indicates the 'KeyAsSegment' url-convention.
		/// </summary>
		/// <param name="annotation">The annotation to check.</param>
		/// <returns>True if the annotation indicates the 'KeyAsSegment' url convention; false otherwise.</returns>
		// Token: 0x06000028 RID: 40 RVA: 0x00002766 File Offset: 0x00000966
		private static bool IsKeyAsSegmentUrlConventionAnnotation(IEdmValueAnnotation annotation)
		{
			return annotation != null && UrlConvention.IsUrlConventionTerm(annotation.Term) && UrlConvention.IsKeyAsSegment(annotation.Value);
		}

		/// <summary>
		/// Determines whether or not the value is 'KeyAsSegment'.
		/// </summary>
		/// <param name="value">The value to check.</param>
		/// <returns>True if the value is 'KeyAsSegment'.; false otherwise.</returns>
		// Token: 0x06000029 RID: 41 RVA: 0x00002785 File Offset: 0x00000985
		private static bool IsKeyAsSegment(IEdmExpression value)
		{
			return value != null && value.ExpressionKind == EdmExpressionKind.StringConstant && ((IEdmStringConstantExpression)value).Value == "KeyAsSegment";
		}

		/// <summary>
		/// Determines whether or not the term is the url-convention term.
		/// </summary>
		/// <param name="term">The term to check.</param>
		/// <returns>True if the term is the url-convention term.; false otherwise.</returns>
		// Token: 0x0600002A RID: 42 RVA: 0x000027AB File Offset: 0x000009AB
		private static bool IsUrlConventionTerm(IEdmTerm term)
		{
			return term != null && term.Name == "UrlConventions" && term.Namespace == "Com.Microsoft.Data.Services.Conventions.V1";
		}

		/// <summary>
		/// The namespace of the term to use when building value annotations for indicating the conventions used.
		/// </summary>
		// Token: 0x04000008 RID: 8
		private const string ConventionTermNamespace = "Com.Microsoft.Data.Services.Conventions.V1";

		/// <summary>
		/// The name of the term to use when building value annotations for indicating the conventions used.
		/// </summary>
		// Token: 0x04000009 RID: 9
		private const string ConventionTermName = "UrlConventions";

		/// <summary>
		/// The string value for indicating that the key-as-segment convention is being used in annotations and headers.
		/// </summary>
		// Token: 0x0400000A RID: 10
		private const string KeyAsSegmentConventionName = "KeyAsSegment";

		/// <summary>
		/// The name of the request header for indicating what conventions are being used.
		/// </summary>
		// Token: 0x0400000B RID: 11
		private const string UrlConventionHeaderName = "DataServiceUrlConventions";

		/// <summary>
		/// Whether to generate entity keys as '/'-delimited segments instead of using parenthesis.
		/// </summary>
		// Token: 0x0400000C RID: 12
		private readonly bool generateKeyAsSegment;
	}
}
