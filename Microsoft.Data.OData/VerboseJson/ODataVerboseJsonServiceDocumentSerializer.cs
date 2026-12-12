using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData Verbose JSON serializer for service documents.
	/// </summary>
	// Token: 0x020001C9 RID: 457
	internal sealed class ODataVerboseJsonServiceDocumentSerializer : ODataVerboseJsonSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonOutputContext">The output context to write to.</param>
		// Token: 0x06000E35 RID: 3637 RVA: 0x00032417 File Offset: 0x00030617
		internal ODataVerboseJsonServiceDocumentSerializer(ODataVerboseJsonOutputContext verboseJsonOutputContext)
			: base(verboseJsonOutputContext)
		{
		}

		/// <summary>
		/// Writes a service document in JSON format.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		// Token: 0x06000E36 RID: 3638 RVA: 0x000324EC File Offset: 0x000306EC
		internal void WriteServiceDocument(ODataWorkspace defaultWorkspace)
		{
			IEnumerable<ODataResourceCollectionInfo> collections = defaultWorkspace.Collections;
			base.WriteTopLevelPayload(delegate
			{
				this.JsonWriter.StartObjectScope();
				this.JsonWriter.WriteName("EntitySets");
				this.JsonWriter.StartArrayScope();
				if (collections != null)
				{
					foreach (ODataResourceCollectionInfo odataResourceCollectionInfo in collections)
					{
						ValidationUtils.ValidateResourceCollectionInfo(odataResourceCollectionInfo);
						this.JsonWriter.WriteValue(UriUtilsCommon.UriToString(odataResourceCollectionInfo.Url));
					}
				}
				this.JsonWriter.EndArrayScope();
				this.JsonWriter.EndObjectScope();
			});
		}
	}
}
