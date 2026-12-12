using System;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Forwards calls to an OData Writer
	/// </summary>
	// Token: 0x0200008A RID: 138
	internal class ODataWriterWrapper
	{
		/// <summary>
		/// Prevents a default instance of the <see cref="T:System.Data.Services.Client.ODataWriterWrapper" /> class from being created.
		/// </summary>
		/// <param name="odataWriter">The odata writer.</param>
		/// <param name="requestPipeline">The request pipeline configuration.</param>
		// Token: 0x060004ED RID: 1261 RVA: 0x00013F7D File Offset: 0x0001217D
		private ODataWriterWrapper(ODataWriter odataWriter, DataServiceClientRequestPipelineConfiguration requestPipeline)
		{
			this.odataWriter = odataWriter;
			this.requestPipeline = requestPipeline;
		}

		/// <summary>
		/// Creates the odata entry writer.
		/// </summary>
		/// <remarks>We never create a feed writer as the client doesn't support deep insert, if we did this would need to change</remarks>
		/// <param name="messageWriter">The message writer.</param>
		/// <param name="requestPipeline">The request pipeline configuration.</param>
		/// <returns>The odata Writer Wrapper</returns>
		// Token: 0x060004EE RID: 1262 RVA: 0x00013F93 File Offset: 0x00012193
		internal static ODataWriterWrapper CreateForEntry(ODataMessageWriter messageWriter, DataServiceClientRequestPipelineConfiguration requestPipeline)
		{
			return new ODataWriterWrapper(messageWriter.CreateODataEntryWriter(), requestPipeline);
		}

		/// <summary>
		/// Creates the odata entry writer for testing purposes only
		/// </summary>
		/// <param name="writer">The odata writer.</param>
		/// <param name="requestPipeline">The request pipeline configuration.</param>
		/// <returns>The odata Writer Wrapper</returns>
		// Token: 0x060004EF RID: 1263 RVA: 0x00013FA1 File Offset: 0x000121A1
		internal static ODataWriterWrapper CreateForEntryTest(ODataWriter writer, DataServiceClientRequestPipelineConfiguration requestPipeline)
		{
			return new ODataWriterWrapper(writer, requestPipeline);
		}

		/// <summary>
		/// Writes the start.
		/// </summary>
		/// <param name="entry">The entry.</param>
		/// <param name="entity">The entity.</param>
		// Token: 0x060004F0 RID: 1264 RVA: 0x00013FAA File Offset: 0x000121AA
		internal void WriteStart(ODataEntry entry, object entity)
		{
			this.requestPipeline.ExecuteOnEntryStartActions(entry, entity);
			this.odataWriter.WriteStart(entry);
		}

		/// <summary>
		/// Writes the end.
		/// </summary>
		/// <param name="entry">The entry.</param>
		/// <param name="entity">The entity.</param>
		// Token: 0x060004F1 RID: 1265 RVA: 0x00013FC5 File Offset: 0x000121C5
		internal void WriteEnd(ODataEntry entry, object entity)
		{
			this.requestPipeline.ExecuteOnEntryEndActions(entry, entity);
			this.odataWriter.WriteEnd();
		}

		/// <summary>
		/// Writes the end.
		/// </summary>
		/// <param name="navlink">The link.</param>
		/// <param name="source">The source.</param>
		/// <param name="target">The target.</param>
		// Token: 0x060004F2 RID: 1266 RVA: 0x00013FDF File Offset: 0x000121DF
		internal void WriteEnd(ODataNavigationLink navlink, object source, object target)
		{
			this.requestPipeline.ExecuteOnNavigationLinkEndActions(navlink, source, target);
			this.odataWriter.WriteEnd();
		}

		/// <summary>
		/// Writes the end Actions.
		/// </summary>
		/// <param name="navlink">The link.</param>
		/// <param name="source">The source.</param>
		/// <param name="target">The target.</param>
		// Token: 0x060004F3 RID: 1267 RVA: 0x00013FFA File Offset: 0x000121FA
		internal void WriteNavigationLinkEnd(ODataNavigationLink navlink, object source, object target)
		{
			this.requestPipeline.ExecuteOnNavigationLinkEndActions(navlink, source, target);
		}

		/// <summary>
		/// Writes the navigation link end.
		/// </summary>
		// Token: 0x060004F4 RID: 1268 RVA: 0x0001400A File Offset: 0x0001220A
		internal void WriteNavigationLinksEnd()
		{
			this.odataWriter.WriteEnd();
		}

		/// <summary>
		/// Writes the start.
		/// </summary>
		/// <param name="navigationLink">The navigation link.</param>
		/// <param name="source">The source.</param>
		/// <param name="target">The target.</param>
		// Token: 0x060004F5 RID: 1269 RVA: 0x00014017 File Offset: 0x00012217
		internal void WriteStart(ODataNavigationLink navigationLink, object source, object target)
		{
			this.requestPipeline.ExecuteOnNavigationLinkStartActions(navigationLink, source, target);
			this.odataWriter.WriteStart(navigationLink);
		}

		/// <summary>
		/// Writes the start for Navigation link.
		/// </summary>
		/// <param name="navigationLink">The navigation link.</param>
		/// <param name="source">The source.</param>
		/// <param name="target">The target.</param>
		// Token: 0x060004F6 RID: 1270 RVA: 0x00014033 File Offset: 0x00012233
		internal void WriteNavigationLinkStart(ODataNavigationLink navigationLink, object source, object target)
		{
			this.requestPipeline.ExecuteOnNavigationLinkStartActions(navigationLink, source, target);
		}

		/// <summary>
		/// Writes the start for a collection of navigation links.
		/// </summary>
		/// <param name="navigationLink">The navigation link.</param>
		// Token: 0x060004F7 RID: 1271 RVA: 0x00014043 File Offset: 0x00012243
		internal void WriteNavigationLinksStart(ODataNavigationLink navigationLink)
		{
			this.odataWriter.WriteStart(navigationLink);
		}

		/// <summary>
		/// Writes the entity reference link.
		/// </summary>
		/// <param name="referenceLink">The reference link.</param>
		/// <param name="source">The source.</param>
		/// <param name="target">The target.</param>
		// Token: 0x060004F8 RID: 1272 RVA: 0x00014051 File Offset: 0x00012251
		internal void WriteEntityReferenceLink(ODataEntityReferenceLink referenceLink, object source, object target)
		{
			this.requestPipeline.ExecuteEntityReferenceLinkActions(referenceLink, source, target);
			this.odataWriter.WriteEntityReferenceLink(referenceLink);
		}

		/// <summary> The odataWriter. </summary>
		// Token: 0x040002F7 RID: 759
		private readonly ODataWriter odataWriter;

		/// <summary> The payload writing events. </summary>
		// Token: 0x040002F8 RID: 760
		private readonly DataServiceClientRequestPipelineConfiguration requestPipeline;
	}
}
