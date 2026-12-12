using System;
using System.Collections.Generic;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Reader for the EPM custom-only. Read the EPM properties from cached values.
	/// </summary>
	// Token: 0x020001F7 RID: 503
	internal sealed class EpmCustomReader : EpmReader
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry to which the EPM is applied.</param>
		/// <param name="inputContext">The input context currently in use.</param>
		// Token: 0x06000F64 RID: 3940 RVA: 0x00037427 File Offset: 0x00035627
		private EpmCustomReader(IODataAtomReaderEntryState entryState, ODataAtomInputContext inputContext)
			: base(entryState, inputContext)
		{
		}

		/// <summary>
		/// Reads the custom EPM for an entry.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry to which the EPM is applied.</param>
		/// <param name="inputContext">The input context currently in use.</param>
		// Token: 0x06000F65 RID: 3941 RVA: 0x00037434 File Offset: 0x00035634
		internal static void ReadEntryEpm(IODataAtomReaderEntryState entryState, ODataAtomInputContext inputContext)
		{
			EpmCustomReader epmCustomReader = new EpmCustomReader(entryState, inputContext);
			epmCustomReader.ReadEntryEpm();
		}

		/// <summary>
		/// Reads an EPM for the entire entry.
		/// </summary>
		// Token: 0x06000F66 RID: 3942 RVA: 0x00037450 File Offset: 0x00035650
		private void ReadEntryEpm()
		{
			EpmCustomReaderValueCache epmCustomReaderValueCache = base.EntryState.EpmCustomReaderValueCache;
			foreach (KeyValuePair<EntityPropertyMappingInfo, string> keyValuePair in epmCustomReaderValueCache.CustomEpmValues)
			{
				base.SetEntryEpmValue(keyValuePair.Key, keyValuePair.Value);
			}
		}
	}
}
