using System;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData Verbose JSON serializer for collections.
	/// </summary>
	// Token: 0x020001C5 RID: 453
	internal sealed class ODataVerboseJsonCollectionSerializer : ODataVerboseJsonPropertyAndValueSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonOutputContext">The output context to write to.</param>
		// Token: 0x06000E06 RID: 3590 RVA: 0x00031769 File Offset: 0x0002F969
		internal ODataVerboseJsonCollectionSerializer(ODataVerboseJsonOutputContext verboseJsonOutputContext)
			: base(verboseJsonOutputContext)
		{
		}

		/// <summary>
		/// Writes the start of a collection.
		/// </summary>
		// Token: 0x06000E07 RID: 3591 RVA: 0x00031772 File Offset: 0x0002F972
		internal void WriteCollectionStart()
		{
			if (base.WritingResponse && base.Version >= ODataVersion.V2)
			{
				base.JsonWriter.StartObjectScope();
				base.JsonWriter.WriteDataArrayName();
			}
			base.JsonWriter.StartArrayScope();
		}

		/// <summary>
		/// Writes the end of a collection.
		/// </summary>
		// Token: 0x06000E08 RID: 3592 RVA: 0x000317A6 File Offset: 0x0002F9A6
		internal void WriteCollectionEnd()
		{
			base.JsonWriter.EndArrayScope();
			if (base.WritingResponse && base.Version >= ODataVersion.V2)
			{
				base.JsonWriter.EndObjectScope();
			}
		}
	}
}
