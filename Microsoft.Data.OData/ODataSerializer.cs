using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for all OData serializers.
	/// </summary>
	// Token: 0x020000EE RID: 238
	internal abstract class ODataSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="outputContext">The output context to write to.</param>
		// Token: 0x060005F5 RID: 1525 RVA: 0x00015045 File Offset: 0x00013245
		protected ODataSerializer(ODataOutputContext outputContext)
		{
			this.outputContext = outputContext;
		}

		/// <summary>
		/// true if the WCF DS client compatibility format behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00015054 File Offset: 0x00013254
		internal bool UseClientFormatBehavior
		{
			get
			{
				return this.outputContext.UseClientFormatBehavior;
			}
		}

		/// <summary>
		/// true if the WCF DS server compatibility format behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00015061 File Offset: 0x00013261
		internal bool UseServerFormatBehavior
		{
			get
			{
				return this.outputContext.UseServerFormatBehavior;
			}
		}

		/// <summary>
		/// true if the default format behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0001506E File Offset: 0x0001326E
		internal bool UseDefaultFormatBehavior
		{
			get
			{
				return this.outputContext.UseDefaultFormatBehavior;
			}
		}

		/// <summary>
		/// The message writer settings.
		/// </summary>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0001507B File Offset: 0x0001327B
		internal ODataMessageWriterSettings MessageWriterSettings
		{
			get
			{
				return this.outputContext.MessageWriterSettings;
			}
		}

		/// <summary>
		/// The URL resolver.
		/// </summary>
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00015088 File Offset: 0x00013288
		internal IODataUrlResolver UrlResolver
		{
			get
			{
				return this.outputContext.UrlResolver;
			}
		}

		/// <summary>
		/// The OData version of the output.
		/// </summary>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00015095 File Offset: 0x00013295
		internal ODataVersion Version
		{
			get
			{
				return this.outputContext.Version;
			}
		}

		/// <summary>
		/// true if the output is a response payload; false if it's a request payload.
		/// </summary>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x000150A2 File Offset: 0x000132A2
		internal bool WritingResponse
		{
			get
			{
				return this.outputContext.WritingResponse;
			}
		}

		/// <summary>
		/// The model to use.
		/// </summary>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x000150AF File Offset: 0x000132AF
		internal IEdmModel Model
		{
			get
			{
				return this.outputContext.Model;
			}
		}

		/// <summary>
		/// Creates a new instance of a duplicate property names checker.
		/// </summary>
		/// <returns>The newly created instance of duplicate property names checker.</returns>
		// Token: 0x060005FE RID: 1534 RVA: 0x000150BC File Offset: 0x000132BC
		internal DuplicatePropertyNamesChecker CreateDuplicatePropertyNamesChecker()
		{
			return new DuplicatePropertyNamesChecker(this.MessageWriterSettings.WriterBehavior.AllowDuplicatePropertyNames, this.WritingResponse);
		}

		/// <summary>
		/// Validates association link before writing.
		/// </summary>
		/// <param name="associationLink">The association link to validate.</param>
		/// <param name="entryEntityType">The entity type of the entry the association link belongs to.</param>
		// Token: 0x060005FF RID: 1535 RVA: 0x000150D9 File Offset: 0x000132D9
		protected void ValidateAssociationLink(ODataAssociationLink associationLink, IEdmEntityType entryEntityType)
		{
			WriterValidationUtils.ValidateAssociationLink(associationLink, this.Version, this.WritingResponse);
			WriterValidationUtils.ValidateNavigationPropertyDefined(associationLink.Name, entryEntityType, this.outputContext.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
		}

		/// <summary>
		/// The output context to write to.
		/// </summary>
		// Token: 0x04000271 RID: 625
		private readonly ODataOutputContext outputContext;
	}
}
