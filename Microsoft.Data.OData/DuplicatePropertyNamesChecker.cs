using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.JsonLight;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Helper class to verify that no duplicate properties are specified for entries and complex values.
	/// </summary>
	// Token: 0x0200022E RID: 558
	internal sealed class DuplicatePropertyNamesChecker
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="allowDuplicateProperties">true if duplicate properties are allowed; otherwise false.</param>
		/// <param name="isResponse">true if we're processing a response; false if it's a request.</param>
		// Token: 0x060011BE RID: 4542 RVA: 0x000422F6 File Offset: 0x000404F6
		public DuplicatePropertyNamesChecker(bool allowDuplicateProperties, bool isResponse)
		{
			this.allowDuplicateProperties = allowDuplicateProperties;
			this.isResponse = isResponse;
		}

		/// <summary>
		/// The raw annotation collector.
		/// </summary>
		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x00042317 File Offset: 0x00040517
		public DuplicatePropertyNamesChecker.PropertyAnnotationCollector AnnotationCollector
		{
			get
			{
				return this.annotationCollector;
			}
		}

		/// <summary>
		/// Check the <paramref name="property" /> for duplicate property names in an entry or complex value.
		/// If not explicitly allowed throw when duplicate properties are detected.
		/// If duplicate properties are allowed see the comment on ODataWriterBehavior.AllowDuplicatePropertyNames 
		/// or ODataReaderBehavior.AllowDuplicatePropertyNames for further details.
		/// </summary>
		/// <param name="property">The property to be checked.</param>
		// Token: 0x060011C0 RID: 4544 RVA: 0x00042320 File Offset: 0x00040520
		internal void CheckForDuplicatePropertyNames(ODataProperty property)
		{
			string name = property.Name;
			DuplicatePropertyNamesChecker.DuplicationKind duplicationKind = DuplicatePropertyNamesChecker.GetDuplicationKind(property);
			DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecord;
			if (!this.TryGetDuplicationRecord(name, out duplicationRecord))
			{
				this.propertyNameCache.Add(name, new DuplicatePropertyNamesChecker.DuplicationRecord(duplicationKind));
				return;
			}
			if (duplicationRecord.DuplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.PropertyAnnotationSeen)
			{
				duplicationRecord.DuplicationKind = duplicationKind;
				return;
			}
			if (duplicationRecord.DuplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.Prohibited || duplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.Prohibited || (duplicationRecord.DuplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.NavigationProperty && duplicationRecord.AssociationLink != null) || !this.allowDuplicateProperties)
			{
				throw new ODataException(Strings.DuplicatePropertyNamesChecker_DuplicatePropertyNamesNotAllowed(name));
			}
		}

		/// <summary>
		/// Checks the <paramref name="navigationLink" /> for duplicate property names in an entry when the navigation link
		/// has started but we don't know yet if it's expanded or not.
		/// </summary>
		/// <param name="navigationLink">The navigation link to be checked.</param>
		// Token: 0x060011C1 RID: 4545 RVA: 0x0004239C File Offset: 0x0004059C
		internal void CheckForDuplicatePropertyNamesOnNavigationLinkStart(ODataNavigationLink navigationLink)
		{
			string name = navigationLink.Name;
			DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecord;
			if (this.propertyNameCache != null && this.propertyNameCache.TryGetValue(name, out duplicationRecord))
			{
				this.CheckNavigationLinkDuplicateNameForExistingDuplicationRecord(name, duplicationRecord);
			}
		}

		/// <summary>
		/// Check the <paramref name="navigationLink" /> for duplicate property names in an entry or complex value.
		/// If not explicitly allowed throw when duplicate properties are detected.
		/// If duplicate properties are allowed see the comment on ODataWriterBehavior.AllowDuplicatePropertyNames 
		/// or ODataReaderBehavior.AllowDuplicatePropertyNames for further details.
		/// </summary>
		/// <param name="navigationLink">The navigation link to be checked.</param>
		/// <param name="isExpanded">true if the link is expanded, false otherwise.</param>
		/// <param name="isCollection">true if the navigation link is a collection, false if it's a singleton or null if we don't know.</param>
		/// <returns>The association link with the same name if there already was one.</returns>
		// Token: 0x060011C2 RID: 4546 RVA: 0x000423D0 File Offset: 0x000405D0
		internal ODataAssociationLink CheckForDuplicatePropertyNames(ODataNavigationLink navigationLink, bool isExpanded, bool? isCollection)
		{
			string name = navigationLink.Name;
			DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecord;
			if (!this.TryGetDuplicationRecord(name, out duplicationRecord))
			{
				DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecord2 = new DuplicatePropertyNamesChecker.DuplicationRecord(DuplicatePropertyNamesChecker.DuplicationKind.NavigationProperty);
				DuplicatePropertyNamesChecker.ApplyNavigationLinkToDuplicationRecord(duplicationRecord2, navigationLink, isExpanded, isCollection);
				this.propertyNameCache.Add(name, duplicationRecord2);
				return null;
			}
			this.CheckNavigationLinkDuplicateNameForExistingDuplicationRecord(name, duplicationRecord);
			if (duplicationRecord.DuplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.PropertyAnnotationSeen || (duplicationRecord.DuplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.NavigationProperty && duplicationRecord.AssociationLink != null && duplicationRecord.NavigationLink == null))
			{
				DuplicatePropertyNamesChecker.ApplyNavigationLinkToDuplicationRecord(duplicationRecord, navigationLink, isExpanded, isCollection);
			}
			else if (this.allowDuplicateProperties)
			{
				duplicationRecord.DuplicationKind = DuplicatePropertyNamesChecker.DuplicationKind.NavigationProperty;
				DuplicatePropertyNamesChecker.ApplyNavigationLinkToDuplicationRecord(duplicationRecord, navigationLink, isExpanded, isCollection);
			}
			else
			{
				bool? isCollectionEffectiveValue = DuplicatePropertyNamesChecker.GetIsCollectionEffectiveValue(isExpanded, isCollection);
				if (isCollectionEffectiveValue == false || duplicationRecord.NavigationPropertyIsCollection == false)
				{
					throw new ODataException(Strings.DuplicatePropertyNamesChecker_MultipleLinksForSingleton(name));
				}
				if (isCollectionEffectiveValue != null)
				{
					duplicationRecord.NavigationPropertyIsCollection = isCollectionEffectiveValue;
				}
			}
			return duplicationRecord.AssociationLink;
		}

		/// <summary>
		/// Check the <paramref name="associationLink" /> for duplicate property names in an entry or complex value.
		/// If not explicitly allowed throw when duplicate properties are detected.
		/// If duplicate properties are allowed see the comment on ODataWriterBehavior.AllowDuplicatePropertyNames  
		/// or ODataReaderBehavior.AllowDuplicatePropertyNames for further details.
		/// </summary>
		/// <param name="associationLink">The association link to be checked.</param>
		/// <returns>The navigation link with the same name as the association link if there's one.</returns>
		// Token: 0x060011C3 RID: 4547 RVA: 0x000424BC File Offset: 0x000406BC
		internal ODataNavigationLink CheckForDuplicateAssociationLinkNames(ODataAssociationLink associationLink)
		{
			string name = associationLink.Name;
			DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecord;
			if (!this.TryGetDuplicationRecord(name, out duplicationRecord))
			{
				this.propertyNameCache.Add(name, new DuplicatePropertyNamesChecker.DuplicationRecord(DuplicatePropertyNamesChecker.DuplicationKind.NavigationProperty)
				{
					AssociationLink = associationLink
				});
				return null;
			}
			if (duplicationRecord.DuplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.PropertyAnnotationSeen || (duplicationRecord.DuplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.NavigationProperty && duplicationRecord.AssociationLink == null))
			{
				duplicationRecord.DuplicationKind = DuplicatePropertyNamesChecker.DuplicationKind.NavigationProperty;
				duplicationRecord.AssociationLink = associationLink;
				return duplicationRecord.NavigationLink;
			}
			throw new ODataException(Strings.DuplicatePropertyNamesChecker_DuplicatePropertyNamesNotAllowed(name));
		}

		/// <summary>
		/// Clear the internal data structures of the checker so it can be reused.
		/// </summary>
		// Token: 0x060011C4 RID: 4548 RVA: 0x00042533 File Offset: 0x00040733
		internal void Clear()
		{
			if (this.propertyNameCache != null)
			{
				this.propertyNameCache.Clear();
			}
		}

		/// <summary>
		/// Adds an OData annotation to a property.
		/// </summary>
		/// <param name="propertyName">The name of the property to add annotation to. string.empty means the annotation is for the current scope.</param>
		/// <param name="annotationName">The name of the annotation to add.</param>
		/// <param name="annotationValue">The valud of the annotation to add.</param>
		// Token: 0x060011C5 RID: 4549 RVA: 0x00042548 File Offset: 0x00040748
		internal void AddODataPropertyAnnotation(string propertyName, string annotationName, object annotationValue)
		{
			DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecordToAddPropertyAnnotation = this.GetDuplicationRecordToAddPropertyAnnotation(propertyName, annotationName);
			Dictionary<string, object> dictionary = duplicationRecordToAddPropertyAnnotation.PropertyODataAnnotations;
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
				duplicationRecordToAddPropertyAnnotation.PropertyODataAnnotations = dictionary;
			}
			else if (dictionary.ContainsKey(annotationName))
			{
				if (ODataJsonLightReaderUtils.IsAnnotationProperty(propertyName))
				{
					throw new ODataException(Strings.DuplicatePropertyNamesChecker_DuplicateAnnotationForInstanceAnnotationNotAllowed(annotationName, propertyName));
				}
				throw new ODataException(Strings.DuplicatePropertyNamesChecker_DuplicateAnnotationForPropertyNotAllowed(annotationName, propertyName));
			}
			dictionary.Add(annotationName, annotationValue);
		}

		/// <summary>
		/// Adds a custom annotation to a property.
		/// </summary>
		/// <param name="propertyName">The name of the property to add annotation to. string.empty means the annotation is for the current scope.</param>
		/// <param name="annotationName">The name of the annotation to add.</param>
		// Token: 0x060011C6 RID: 4550 RVA: 0x000425B0 File Offset: 0x000407B0
		internal void AddCustomPropertyAnnotation(string propertyName, string annotationName)
		{
			DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecordToAddPropertyAnnotation = this.GetDuplicationRecordToAddPropertyAnnotation(propertyName, annotationName);
			HashSet<string> hashSet = duplicationRecordToAddPropertyAnnotation.PropertyCustomAnnotations;
			if (hashSet == null)
			{
				hashSet = new HashSet<string>(StringComparer.Ordinal);
				duplicationRecordToAddPropertyAnnotation.PropertyCustomAnnotations = hashSet;
			}
			else if (hashSet.Contains(annotationName))
			{
				throw new ODataException(Strings.DuplicatePropertyNamesChecker_DuplicateAnnotationForPropertyNotAllowed(annotationName, propertyName));
			}
			hashSet.Add(annotationName);
		}

		/// <summary>
		/// Returns OData annotations for the specified property with name <paramref name="propertyName" />.
		/// </summary>
		/// <param name="propertyName">The name of the property to return the annotations for.</param>
		/// <returns>Enumeration of pairs of OData annotation name and and the annotation value, or null if there are no OData annotations for the property.</returns>
		// Token: 0x060011C7 RID: 4551 RVA: 0x00042604 File Offset: 0x00040804
		internal Dictionary<string, object> GetODataPropertyAnnotations(string propertyName)
		{
			DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecord;
			if (!this.TryGetDuplicationRecord(propertyName, out duplicationRecord))
			{
				return null;
			}
			DuplicatePropertyNamesChecker.ThrowIfPropertyIsProcessed(propertyName, duplicationRecord);
			return duplicationRecord.PropertyODataAnnotations;
		}

		/// <summary>
		/// Marks the <paramref name="propertyName" /> property to note that all its annotations were already processed.
		/// </summary>
		/// <param name="propertyName">The property name to mark.</param>
		/// <remarks>
		/// Properties marked like this will fail if there are more annotations found for them in the payload.
		/// </remarks>
		// Token: 0x060011C8 RID: 4552 RVA: 0x0004262C File Offset: 0x0004082C
		internal void MarkPropertyAsProcessed(string propertyName)
		{
			DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecord;
			if (!this.TryGetDuplicationRecord(propertyName, out duplicationRecord))
			{
				duplicationRecord = new DuplicatePropertyNamesChecker.DuplicationRecord(DuplicatePropertyNamesChecker.DuplicationKind.PropertyAnnotationSeen);
				this.propertyNameCache.Add(propertyName, duplicationRecord);
			}
			DuplicatePropertyNamesChecker.ThrowIfPropertyIsProcessed(propertyName, duplicationRecord);
			duplicationRecord.PropertyODataAnnotations = DuplicatePropertyNamesChecker.propertyAnnotationsProcessedToken;
		}

		/// <summary>
		/// Returns the names of all properties which have not been marked as processed through <see cref="M:Microsoft.Data.OData.DuplicatePropertyNamesChecker.MarkPropertyAsProcessed(System.String)" />.
		/// </summary>
		/// <returns>A set of property names.</returns>
		// Token: 0x060011C9 RID: 4553 RVA: 0x00042674 File Offset: 0x00040874
		internal IEnumerable<string> GetAllUnprocessedProperties()
		{
			if (this.propertyNameCache == null)
			{
				return Enumerable.Empty<string>();
			}
			return from property in this.propertyNameCache.Where<KeyValuePair<string, DuplicatePropertyNamesChecker.DuplicationRecord>>(new Func<KeyValuePair<string, DuplicatePropertyNamesChecker.DuplicationRecord>, bool>(DuplicatePropertyNamesChecker.IsPropertyUnprocessed))
				select property.Key;
		}

		/// <summary>
		/// Throw if property is processed already.
		/// </summary>
		/// <param name="propertyName">Name of the property.</param>
		/// <param name="duplicationRecord">DuplicationRecord of the property.</param>
		// Token: 0x060011CA RID: 4554 RVA: 0x000426C8 File Offset: 0x000408C8
		private static void ThrowIfPropertyIsProcessed(string propertyName, DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecord)
		{
			if (!object.ReferenceEquals(duplicationRecord.PropertyODataAnnotations, DuplicatePropertyNamesChecker.propertyAnnotationsProcessedToken))
			{
				return;
			}
			if (ODataJsonLightReaderUtils.IsAnnotationProperty(propertyName) && !ODataJsonLightUtils.IsMetadataReferenceProperty(propertyName))
			{
				throw new ODataException(Strings.DuplicatePropertyNamesChecker_DuplicateAnnotationNotAllowed(propertyName));
			}
			throw new ODataException(Strings.DuplicatePropertyNamesChecker_DuplicatePropertyNamesNotAllowed(propertyName));
		}

		/// <summary>
		/// Indicates whether a property's annotations have not yet been processed.
		/// </summary>
		/// <param name="property">The name of the property to check.</param>
		/// <returns>true if the property associated with the given name has unprocessed annotations.</returns>
		// Token: 0x060011CB RID: 4555 RVA: 0x00042704 File Offset: 0x00040904
		private static bool IsPropertyUnprocessed(KeyValuePair<string, DuplicatePropertyNamesChecker.DuplicationRecord> property)
		{
			return !string.IsNullOrEmpty(property.Key) && !object.ReferenceEquals(property.Value.PropertyODataAnnotations, DuplicatePropertyNamesChecker.propertyAnnotationsProcessedToken);
		}

		/// <summary>
		/// Decides whether a the given <paramref name="property" /> supports duplicates (if allowed by the settings).
		/// </summary>
		/// <param name="property">The property to check.</param>
		/// <returns>true if the <paramref name="property" /> supports duplicates (if allowed by the settings); otherwise false.</returns>
		// Token: 0x060011CC RID: 4556 RVA: 0x00042730 File Offset: 0x00040930
		private static DuplicatePropertyNamesChecker.DuplicationKind GetDuplicationKind(ODataProperty property)
		{
			object value = property.Value;
			if (value == null || (!(value is ODataStreamReferenceValue) && !(value is ODataCollectionValue)))
			{
				return DuplicatePropertyNamesChecker.DuplicationKind.PotentiallyAllowed;
			}
			return DuplicatePropertyNamesChecker.DuplicationKind.Prohibited;
		}

		/// <summary>
		/// Determines the effective value for the isCollection flag.
		/// </summary>
		/// <param name="isExpanded">true if the navigation link is expanded, false otherwise.</param>
		/// <param name="isCollection">true if the navigation link is marked as collection, false if it's marked as singletong or null if we don't know.</param>
		/// <returns>The effective value of the isCollection flag. Note that we can't rely on singleton links which are not expanded since
		/// those can appear even in cases where the actual navigation property is a collection.
		/// We allow singleton deferred links for collection properties in requests, as that is one way of expressing a bind operation.</returns>
		// Token: 0x060011CD RID: 4557 RVA: 0x0004275C File Offset: 0x0004095C
		private static bool? GetIsCollectionEffectiveValue(bool isExpanded, bool? isCollection)
		{
			if (isExpanded)
			{
				return isCollection;
			}
			if (!(isCollection == true))
			{
				return null;
			}
			return new bool?(true);
		}

		/// <summary>
		/// Sets the properties on a duplication record for a navigation link.
		/// </summary>
		/// <param name="duplicationRecord">The duplication record to modify.</param>
		/// <param name="navigationLink">The navigation link found for this property.</param>
		/// <param name="isExpanded">true if the navigation link is expanded, false otherwise.</param>
		/// <param name="isCollection">true if the navigation link is marked as collection, false if it's marked as singletong or null if we don't know.</param>
		// Token: 0x060011CE RID: 4558 RVA: 0x00042795 File Offset: 0x00040995
		private static void ApplyNavigationLinkToDuplicationRecord(DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecord, ODataNavigationLink navigationLink, bool isExpanded, bool? isCollection)
		{
			duplicationRecord.DuplicationKind = DuplicatePropertyNamesChecker.DuplicationKind.NavigationProperty;
			duplicationRecord.NavigationLink = navigationLink;
			duplicationRecord.NavigationPropertyIsCollection = DuplicatePropertyNamesChecker.GetIsCollectionEffectiveValue(isExpanded, isCollection);
		}

		/// <summary>
		/// Tries to get an existing duplication record for the specified <paramref name="propertyName" />.
		/// </summary>
		/// <param name="propertyName">The property name to look for.</param>
		/// <param name="duplicationRecord">The existing duplication if one was already found.</param>
		/// <returns>true if a duplication record already exists, false otherwise.</returns>
		/// <remarks>This method also initializes the cache if it was not initialized yet.</remarks>
		// Token: 0x060011CF RID: 4559 RVA: 0x000427B2 File Offset: 0x000409B2
		private bool TryGetDuplicationRecord(string propertyName, out DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecord)
		{
			if (this.propertyNameCache == null)
			{
				this.propertyNameCache = new Dictionary<string, DuplicatePropertyNamesChecker.DuplicationRecord>(StringComparer.Ordinal);
				duplicationRecord = null;
				return false;
			}
			return this.propertyNameCache.TryGetValue(propertyName, out duplicationRecord);
		}

		/// <summary>
		/// Checks for duplication of a navigation link against an existing duplication record.
		/// </summary>
		/// <param name="propertyName">The name of the navigation link.</param>
		/// <param name="existingDuplicationRecord">The existing duplication record.</param>
		/// <remarks>This only performs checks possible without the knowledge of whether the link was expanded or not.</remarks>
		// Token: 0x060011D0 RID: 4560 RVA: 0x000427E0 File Offset: 0x000409E0
		private void CheckNavigationLinkDuplicateNameForExistingDuplicationRecord(string propertyName, DuplicatePropertyNamesChecker.DuplicationRecord existingDuplicationRecord)
		{
			if (existingDuplicationRecord.DuplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.NavigationProperty && existingDuplicationRecord.AssociationLink != null && existingDuplicationRecord.NavigationLink == null)
			{
				return;
			}
			if (existingDuplicationRecord.DuplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.Prohibited || (existingDuplicationRecord.DuplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.PotentiallyAllowed && !this.allowDuplicateProperties) || (existingDuplicationRecord.DuplicationKind == DuplicatePropertyNamesChecker.DuplicationKind.NavigationProperty && this.isResponse && !this.allowDuplicateProperties))
			{
				throw new ODataException(Strings.DuplicatePropertyNamesChecker_DuplicatePropertyNamesNotAllowed(propertyName));
			}
		}

		/// <summary>
		/// Gets a duplication record to use for adding property annotation.
		/// </summary>
		/// <param name="propertyName">The name of the property to get the duplication record for.</param>
		/// <param name="annotationName">The name of the annotation being added (only for error reporting).</param>
		/// <returns>The duplication record to use. This will never be null.</returns>
		// Token: 0x060011D1 RID: 4561 RVA: 0x00042848 File Offset: 0x00040A48
		private DuplicatePropertyNamesChecker.DuplicationRecord GetDuplicationRecordToAddPropertyAnnotation(string propertyName, string annotationName)
		{
			DuplicatePropertyNamesChecker.DuplicationRecord duplicationRecord;
			if (!this.TryGetDuplicationRecord(propertyName, out duplicationRecord))
			{
				duplicationRecord = new DuplicatePropertyNamesChecker.DuplicationRecord(DuplicatePropertyNamesChecker.DuplicationKind.PropertyAnnotationSeen);
				this.propertyNameCache.Add(propertyName, duplicationRecord);
			}
			if (object.ReferenceEquals(duplicationRecord.PropertyODataAnnotations, DuplicatePropertyNamesChecker.propertyAnnotationsProcessedToken))
			{
				throw new ODataException(Strings.DuplicatePropertyNamesChecker_PropertyAnnotationAfterTheProperty(annotationName, propertyName));
			}
			return duplicationRecord;
		}

		/// <summary>Special value for the property annotations which is used to mark the annotations as processed.</summary>
		// Token: 0x0400067B RID: 1659
		private static readonly Dictionary<string, object> propertyAnnotationsProcessedToken = new Dictionary<string, object>(0, StringComparer.Ordinal);

		/// <summary>true if duplicate properties are allowed; otherwise false.</summary>
		/// <remarks>
		/// See the comment on ODataWriterBehavior.AllowDuplicatePropertyNames or
		/// ODataReaderBehavior.AllowDuplicatePropertyNames for further details.
		/// </remarks>
		// Token: 0x0400067C RID: 1660
		private readonly bool allowDuplicateProperties;

		/// <summary>true if we're processing a response; false if it's a request.</summary>
		// Token: 0x0400067D RID: 1661
		private readonly bool isResponse;

		/// <summary>
		/// A cache of property names to detect duplicate property names. The <see cref="T:Microsoft.Data.OData.DuplicatePropertyNamesChecker.DuplicationKind" /> value stored
		/// for a given property name indicates what should happen if another property with the same name is found.
		/// See the comments on <see cref="T:Microsoft.Data.OData.DuplicatePropertyNamesChecker.DuplicationKind" /> for more details.
		/// </summary>
		// Token: 0x0400067E RID: 1662
		private Dictionary<string, DuplicatePropertyNamesChecker.DuplicationRecord> propertyNameCache;

		/// <summary>
		/// The annotation collector.
		/// </summary>
		// Token: 0x0400067F RID: 1663
		private DuplicatePropertyNamesChecker.PropertyAnnotationCollector annotationCollector = new DuplicatePropertyNamesChecker.PropertyAnnotationCollector();

		/// <summary>
		/// An enumeration to represent the duplication kind of a given property name.
		/// </summary>
		/// <remarks>
		/// This enumeration is used to determine what should happen if two properties with the same name are detected on an entry or complex value.
		/// When the first property is found, the initial value is set based on the kind of property found and the general setting to allow or disallow duplicate properties.
		/// When a second property with the same name is found, the duplication kind can be 'upgraded' (e.g., from association link to navigation property), 'ignored' (e.g.
		/// when finding the association link for an existing navigation property or when duplicate properties are allowed by the settings) or 'fail' 
		/// (e.g., when duplicate properties are not allowed).
		/// </remarks>
		// Token: 0x0200022F RID: 559
		private enum DuplicationKind
		{
			/// <summary>We don't know enough about the property to determine its duplication kind yet, we've just seen a property annotation for it.</summary>
			// Token: 0x04000682 RID: 1666
			PropertyAnnotationSeen,
			/// <summary>Duplicates for this property name are not allowed.</summary>
			// Token: 0x04000683 RID: 1667
			Prohibited,
			/// <summary>This kind indicates that duplicates are allowed (if the settings allow duplicates).</summary>
			// Token: 0x04000684 RID: 1668
			PotentiallyAllowed,
			/// <summary>A navigation link or association link was reported.</summary>
			// Token: 0x04000685 RID: 1669
			NavigationProperty
		}

		/// <summary>
		/// An independent annotation collector to collect the raw json annotations.
		/// </summary>
		// Token: 0x02000230 RID: 560
		internal sealed class PropertyAnnotationCollector
		{
			/// <summary>
			/// Gets or sets if should collect annotation;
			/// </summary>
			// Token: 0x170003D7 RID: 983
			// (get) Token: 0x060011D4 RID: 4564 RVA: 0x000428A6 File Offset: 0x00040AA6
			// (set) Token: 0x060011D5 RID: 4565 RVA: 0x000428AE File Offset: 0x00040AAE
			public bool ShouldCollectAnnotation
			{
				get
				{
					return this.shouldCollectAnnotation;
				}
				set
				{
					this.shouldCollectAnnotation = value;
				}
			}

			/// <summary>
			/// Tries to peek and collect a raw annotation value from BufferingJsonReader.
			/// </summary>
			/// <param name="jsonReader">The BufferingJsonReader.</param>
			/// <param name="propertyName">The property name.</param>
			/// <param name="annotationName">The annotation name.</param>
			// Token: 0x060011D6 RID: 4566 RVA: 0x000428B7 File Offset: 0x00040AB7
			public void TryPeekAndCollectAnnotationRawJson(BufferingJsonReader jsonReader, string propertyName, string annotationName)
			{
				if (this.shouldCollectAnnotation)
				{
					this.PeekAndCollectAnnotationRawJson(jsonReader, propertyName, annotationName);
				}
			}

			/// <summary>
			/// Tries to add property annotation raw json.
			/// </summary>
			/// <param name="propertyName">The property name.</param>
			/// <param name="annotationName">The annotation name.</param>
			/// <param name="rawJson">The raw json string.</param>
			// Token: 0x060011D7 RID: 4567 RVA: 0x000428CA File Offset: 0x00040ACA
			public void TryAddPropertyAnnotationRawJson(string propertyName, string annotationName, string rawJson)
			{
				if (this.shouldCollectAnnotation)
				{
					this.AddPropertyAnnotationRawJson(propertyName, annotationName, rawJson);
				}
			}

			/// <summary>
			/// Gets an ODataJsonLightRawAnnotationSet that can be attached to ODataValue or ODataUntypedValue.
			/// </summary>
			/// <param name="propertyName">The property name.</param>
			/// <returns>An ODataJsonLightRawAnnotationSet instance.</returns>
			// Token: 0x060011D8 RID: 4568 RVA: 0x000428E0 File Offset: 0x00040AE0
			public ODataJsonLightRawAnnotationSet GetPropertyRawAnnotationSet(string propertyName)
			{
				Dictionary<string, string> dictionary = null;
				if (!this.propertyAnnotations.TryGetValue(propertyName, out dictionary))
				{
					return null;
				}
				return new ODataJsonLightRawAnnotationSet
				{
					Annotations = dictionary
				};
			}

			/// <summary>
			/// Peeks and collects a raw annotation value from BufferingJsonReader.
			/// </summary>
			/// <param name="jsonReader">The BufferingJsonReader.</param>
			/// <param name="propertyName">The property name.</param>
			/// <param name="annotationName">The annotation name.</param>
			// Token: 0x060011D9 RID: 4569 RVA: 0x00042910 File Offset: 0x00040B10
			private void PeekAndCollectAnnotationRawJson(BufferingJsonReader jsonReader, string propertyName, string annotationName)
			{
				if (jsonReader.IsBuffering)
				{
					return;
				}
				try
				{
					jsonReader.StartBuffering();
					if (jsonReader.NodeType == JsonNodeType.Property)
					{
						jsonReader.Read();
					}
					StringBuilder stringBuilder = new StringBuilder();
					jsonReader.SkipValue(stringBuilder);
					string text = stringBuilder.ToString();
					this.AddPropertyAnnotationRawJson(propertyName, annotationName, text);
				}
				finally
				{
					jsonReader.StopBuffering();
				}
			}

			/// <summary>
			/// Add property annotation raw json.
			/// </summary>
			/// <param name="propertyName">The property name.</param>
			/// <param name="annotationName">The annotation name.</param>
			/// <param name="rawJson">The raw json string.</param>
			// Token: 0x060011DA RID: 4570 RVA: 0x00042974 File Offset: 0x00040B74
			private void AddPropertyAnnotationRawJson(string propertyName, string annotationName, string rawJson)
			{
				Dictionary<string, string> dictionary = null;
				if (!this.propertyAnnotations.TryGetValue(propertyName, out dictionary))
				{
					dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
					this.propertyAnnotations[propertyName] = dictionary;
				}
				dictionary[annotationName] = rawJson;
			}

			/// <summary>
			/// The raw annotations.
			/// </summary>
			// Token: 0x04000686 RID: 1670
			private Dictionary<string, Dictionary<string, string>> propertyAnnotations = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);

			/// <summary>
			/// If should collect annotation.
			/// </summary>
			// Token: 0x04000687 RID: 1671
			private bool shouldCollectAnnotation;
		}

		/// <summary>
		/// A record of a single property for duplicate property names checking.
		/// </summary>
		// Token: 0x02000231 RID: 561
		private sealed class DuplicationRecord
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="duplicationKind">The duplication kind of the record to create.</param>
			// Token: 0x060011DC RID: 4572 RVA: 0x000429CB File Offset: 0x00040BCB
			public DuplicationRecord(DuplicatePropertyNamesChecker.DuplicationKind duplicationKind)
			{
				this.DuplicationKind = duplicationKind;
			}

			/// <summary>
			/// The duplication kind of the record to create.
			/// </summary>
			// Token: 0x170003D8 RID: 984
			// (get) Token: 0x060011DD RID: 4573 RVA: 0x000429DA File Offset: 0x00040BDA
			// (set) Token: 0x060011DE RID: 4574 RVA: 0x000429E2 File Offset: 0x00040BE2
			public DuplicatePropertyNamesChecker.DuplicationKind DuplicationKind { get; set; }

			/// <summary>
			/// The navigation link if it was already found for this property.
			/// </summary>
			// Token: 0x170003D9 RID: 985
			// (get) Token: 0x060011DF RID: 4575 RVA: 0x000429EB File Offset: 0x00040BEB
			// (set) Token: 0x060011E0 RID: 4576 RVA: 0x000429F3 File Offset: 0x00040BF3
			public ODataNavigationLink NavigationLink { get; set; }

			/// <summary>
			/// The association link if it was already found for this property.
			/// </summary>
			// Token: 0x170003DA RID: 986
			// (get) Token: 0x060011E1 RID: 4577 RVA: 0x000429FC File Offset: 0x00040BFC
			// (set) Token: 0x060011E2 RID: 4578 RVA: 0x00042A04 File Offset: 0x00040C04
			public ODataAssociationLink AssociationLink { get; set; }

			/// <summary>
			/// true if we know for sure that the navigation property with the property name is a collection,
			/// false if we know for sure that the navigation property with the property name is a singleton,
			/// null if we don't know the cardinality of the navigation property for sure (yet).
			/// </summary>
			// Token: 0x170003DB RID: 987
			// (get) Token: 0x060011E3 RID: 4579 RVA: 0x00042A0D File Offset: 0x00040C0D
			// (set) Token: 0x060011E4 RID: 4580 RVA: 0x00042A15 File Offset: 0x00040C15
			public bool? NavigationPropertyIsCollection { get; set; }

			/// <summary>
			/// Dictionary of OData annotations for the property for which the duplication record is stored.
			/// </summary>
			/// <remarks>
			/// The key of the dictionary is the fully qualified annotation name (i.e. odata.type),
			/// the value is the parsed value of the annotation (this is annotation specific).
			/// </remarks>
			// Token: 0x170003DC RID: 988
			// (get) Token: 0x060011E5 RID: 4581 RVA: 0x00042A1E File Offset: 0x00040C1E
			// (set) Token: 0x060011E6 RID: 4582 RVA: 0x00042A26 File Offset: 0x00040C26
			public Dictionary<string, object> PropertyODataAnnotations { get; set; }

			/// <summary>
			/// Hashset of custom annotations for the property for which the duplication record is stored.
			/// </summary>
			/// <remarks>
			/// This is just a hashset for now since we don't read custom annotations, we just need to check for duplicates.
			/// </remarks>
			// Token: 0x170003DD RID: 989
			// (get) Token: 0x060011E7 RID: 4583 RVA: 0x00042A2F File Offset: 0x00040C2F
			// (set) Token: 0x060011E8 RID: 4584 RVA: 0x00042A37 File Offset: 0x00040C37
			public HashSet<string> PropertyCustomAnnotations { get; set; }
		}
	}
}
