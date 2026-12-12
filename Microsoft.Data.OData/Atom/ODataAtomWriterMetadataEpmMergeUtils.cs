using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Helper methods used to merge Atom metadata from EPM with those specified through annotations.
	/// </summary>
	// Token: 0x02000270 RID: 624
	internal static class ODataAtomWriterMetadataEpmMergeUtils
	{
		/// <summary>
		/// Merges custom and EPM ATOM metadata.
		/// </summary>
		/// <param name="customEntryMetadata">The custom ATOM metadata, or null if there were no custom ATOM metadata.</param>
		/// <param name="epmEntryMetadata">The EPM ATOM metadata, or null if there are no EPM mappings to syndication targets.</param>
		/// <param name="writerBehavior">The <see cref="T:Microsoft.Data.OData.ODataWriterBehavior" /> instance configuring the writer.</param>
		/// <returns>The merged ATOM metadata to write to the output.</returns>
		/// <remarks>The merge means that if one of the sides has null, the other is used, otherwise if both are non-null
		/// we verify that the values are the same, otherwise we throw.</remarks>
		// Token: 0x0600148A RID: 5258 RVA: 0x0004CC54 File Offset: 0x0004AE54
		internal static AtomEntryMetadata MergeCustomAndEpmEntryMetadata(AtomEntryMetadata customEntryMetadata, AtomEntryMetadata epmEntryMetadata, ODataWriterBehavior writerBehavior)
		{
			if (customEntryMetadata != null && writerBehavior.FormatBehaviorKind == ODataBehaviorKind.WcfDataServicesClient)
			{
				if (customEntryMetadata.Updated != null)
				{
					customEntryMetadata.UpdatedString = ODataAtomConvert.ToAtomString(customEntryMetadata.Updated.Value);
				}
				if (customEntryMetadata.Published != null)
				{
					customEntryMetadata.PublishedString = ODataAtomConvert.ToAtomString(customEntryMetadata.Published.Value);
				}
			}
			AtomEntryMetadata atomEntryMetadata;
			if (ODataAtomWriterMetadataEpmMergeUtils.TryMergeIfNull<AtomEntryMetadata>(customEntryMetadata, epmEntryMetadata, out atomEntryMetadata))
			{
				return atomEntryMetadata;
			}
			epmEntryMetadata.Title = ODataAtomWriterMetadataEpmMergeUtils.MergeAtomTextValue(customEntryMetadata.Title, epmEntryMetadata.Title, "Title");
			epmEntryMetadata.Summary = ODataAtomWriterMetadataEpmMergeUtils.MergeAtomTextValue(customEntryMetadata.Summary, epmEntryMetadata.Summary, "Summary");
			epmEntryMetadata.Rights = ODataAtomWriterMetadataEpmMergeUtils.MergeAtomTextValue(customEntryMetadata.Rights, epmEntryMetadata.Rights, "Rights");
			if (writerBehavior.FormatBehaviorKind == ODataBehaviorKind.WcfDataServicesClient)
			{
				epmEntryMetadata.PublishedString = ODataAtomWriterMetadataEpmMergeUtils.MergeTextValue(customEntryMetadata.PublishedString, epmEntryMetadata.PublishedString, "PublishedString");
				epmEntryMetadata.UpdatedString = ODataAtomWriterMetadataEpmMergeUtils.MergeTextValue(customEntryMetadata.UpdatedString, epmEntryMetadata.UpdatedString, "UpdatedString");
			}
			else
			{
				epmEntryMetadata.Published = ODataAtomWriterMetadataEpmMergeUtils.MergeDateTimeValue(customEntryMetadata.Published, epmEntryMetadata.Published, "Published");
				epmEntryMetadata.Updated = ODataAtomWriterMetadataEpmMergeUtils.MergeDateTimeValue(customEntryMetadata.Updated, epmEntryMetadata.Updated, "Updated");
			}
			epmEntryMetadata.Authors = ODataAtomWriterMetadataEpmMergeUtils.MergeSyndicationMapping<AtomPersonMetadata>(customEntryMetadata.Authors, epmEntryMetadata.Authors);
			epmEntryMetadata.Contributors = ODataAtomWriterMetadataEpmMergeUtils.MergeSyndicationMapping<AtomPersonMetadata>(customEntryMetadata.Contributors, epmEntryMetadata.Contributors);
			epmEntryMetadata.Categories = ODataAtomWriterMetadataEpmMergeUtils.MergeSyndicationMapping<AtomCategoryMetadata>(customEntryMetadata.Categories, epmEntryMetadata.Categories);
			epmEntryMetadata.Links = ODataAtomWriterMetadataEpmMergeUtils.MergeSyndicationMapping<AtomLinkMetadata>(customEntryMetadata.Links, epmEntryMetadata.Links);
			epmEntryMetadata.Source = customEntryMetadata.Source;
			return epmEntryMetadata;
		}

		/// <summary>
		/// Merges enumerations of person metadata.
		/// </summary>
		/// <param name="customValues">The enumeration of custom person metadata.</param>
		/// <param name="epmValues">The enumeration of EPM person metadata.</param>
		/// <typeparam name="T">The type of syndication mapping, one of AtomLinkMetadata, AtomCategoryMetadata, AtomPersonMetadata, </typeparam>
		/// <returns>The merged enumeration.</returns>
		// Token: 0x0600148B RID: 5259 RVA: 0x0004CE08 File Offset: 0x0004B008
		private static IEnumerable<T> MergeSyndicationMapping<T>(IEnumerable<T> customValues, IEnumerable<T> epmValues)
		{
			IEnumerable<T> enumerable;
			if (ODataAtomWriterMetadataEpmMergeUtils.TryMergeIfNull<IEnumerable<T>>(customValues, epmValues, out enumerable))
			{
				return enumerable;
			}
			List<T> list = (List<T>)epmValues;
			foreach (T t in customValues)
			{
				list.Add(t);
			}
			return list;
		}

		/// <summary>
		/// Merges ATOM text values.
		/// </summary>
		/// <param name="customValue">The custom value.</param>
		/// <param name="epmValue">The EPM value.</param>
		/// <param name="propertyName">The name of the ATOM property which holds the text value, used for error reporting.</param>
		/// <returns>The merged ATOM text value.</returns>
		// Token: 0x0600148C RID: 5260 RVA: 0x0004CE68 File Offset: 0x0004B068
		private static AtomTextConstruct MergeAtomTextValue(AtomTextConstruct customValue, AtomTextConstruct epmValue, string propertyName)
		{
			AtomTextConstruct atomTextConstruct;
			if (ODataAtomWriterMetadataEpmMergeUtils.TryMergeIfNull<AtomTextConstruct>(customValue, epmValue, out atomTextConstruct))
			{
				return atomTextConstruct;
			}
			if (customValue.Kind != epmValue.Kind)
			{
				throw new ODataException(Strings.ODataAtomMetadataEpmMerge_TextKindConflict(propertyName, customValue.Kind.ToString(), epmValue.Kind.ToString()));
			}
			if (string.CompareOrdinal(customValue.Text, epmValue.Text) != 0)
			{
				throw new ODataException(Strings.ODataAtomMetadataEpmMerge_TextValueConflict(propertyName, customValue.Text, epmValue.Text));
			}
			return epmValue;
		}

		/// <summary>
		/// Merges text values.
		/// </summary>
		/// <param name="customValue">The custom value.</param>
		/// <param name="epmValue">The EPM value.</param>
		/// <param name="propertyName">The name of the ATOM property which holds the text value, used for error reporting.</param>
		/// <returns>The merged text value.</returns>
		// Token: 0x0600148D RID: 5261 RVA: 0x0004CEE8 File Offset: 0x0004B0E8
		private static string MergeTextValue(string customValue, string epmValue, string propertyName)
		{
			string text;
			if (ODataAtomWriterMetadataEpmMergeUtils.TryMergeIfNull<string>(customValue, epmValue, out text))
			{
				return text;
			}
			if (string.CompareOrdinal(customValue, epmValue) != 0)
			{
				throw new ODataException(Strings.ODataAtomMetadataEpmMerge_TextValueConflict(propertyName, customValue, epmValue));
			}
			return epmValue;
		}

		/// <summary>
		/// Merges date time offset values.
		/// </summary>
		/// <param name="customValue">The custom value.</param>
		/// <param name="epmValue">The EPM value.</param>
		/// <param name="propertyName">The name of the ATOM property which holds the value, used for error reporting.</param>
		/// <returns>The merged date time offset value.</returns>
		// Token: 0x0600148E RID: 5262 RVA: 0x0004CF1C File Offset: 0x0004B11C
		private static DateTimeOffset? MergeDateTimeValue(DateTimeOffset? customValue, DateTimeOffset? epmValue, string propertyName)
		{
			DateTimeOffset? dateTimeOffset;
			if (ODataAtomWriterMetadataEpmMergeUtils.TryMergeIfNull<DateTimeOffset>(customValue, epmValue, out dateTimeOffset))
			{
				return dateTimeOffset;
			}
			if (customValue != epmValue)
			{
				throw new ODataException(Strings.ODataAtomMetadataEpmMerge_TextValueConflict(propertyName, customValue.ToString(), epmValue.ToString()));
			}
			return epmValue;
		}

		/// <summary>
		/// Tries to merge custom and EPM values if one of them is null.
		/// </summary>
		/// <typeparam name="T">The type of the value to merge.</typeparam>
		/// <param name="customValue">The custom value.</param>
		/// <param name="epmValue">The EPM value.</param>
		/// <param name="result">The merge value if the merge was possible.</param>
		/// <returns>true if one of the values was null and thus the other was returned in <paramref name="result" />;
		/// false if both were not null and thus full merge will have to be performed.</returns>
		// Token: 0x0600148F RID: 5263 RVA: 0x0004CF95 File Offset: 0x0004B195
		private static bool TryMergeIfNull<T>(T customValue, T epmValue, out T result) where T : class
		{
			if (customValue == null)
			{
				result = epmValue;
				return true;
			}
			if (epmValue == null)
			{
				result = customValue;
				return true;
			}
			result = default(T);
			return false;
		}

		/// <summary>
		/// Tries to merge custom and EPM values if one of them is null.
		/// </summary>
		/// <typeparam name="T">The type of the value to merge.</typeparam>
		/// <param name="customValue">The custom value.</param>
		/// <param name="epmValue">The EPM value.</param>
		/// <param name="result">The merge value if the merge was possible.</param>
		/// <returns>true if one of the values was null and thus the other was returned in <paramref name="result" />;
		/// false if both were not null and thus full merge will have to be performed.</returns>
		// Token: 0x06001490 RID: 5264 RVA: 0x0004CFC1 File Offset: 0x0004B1C1
		private static bool TryMergeIfNull<T>(T? customValue, T? epmValue, out T? result) where T : struct
		{
			if (customValue == null)
			{
				result = epmValue;
				return true;
			}
			if (epmValue == null)
			{
				result = customValue;
				return true;
			}
			result = null;
			return false;
		}
	}
}
