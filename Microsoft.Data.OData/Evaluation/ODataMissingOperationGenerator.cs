using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.JsonLight;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Generates operations which were omitted by the service because they fully match conventions/templates and are always available.
	/// </summary>
	// Token: 0x0200010A RID: 266
	internal sealed class ODataMissingOperationGenerator
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.OData.Evaluation.ODataMissingOperationGenerator" /> class.
		/// </summary>
		/// <param name="entryMetadataContext">The metadata context of the entry to generate the missing operations for.</param>
		/// <param name="metadataContext">The current entry metadata context.</param>
		// Token: 0x06000735 RID: 1845 RVA: 0x00018AD4 File Offset: 0x00016CD4
		internal ODataMissingOperationGenerator(IODataEntryMetadataContext entryMetadataContext, IODataMetadataContext metadataContext)
		{
			this.entryMetadataContext = entryMetadataContext;
			this.metadataContext = metadataContext;
		}

		/// <summary>
		/// Gets the computed missing Actions from the generator.
		/// </summary>
		/// <returns>The computed missing Actions.</returns>
		// Token: 0x06000736 RID: 1846 RVA: 0x00018AEA File Offset: 0x00016CEA
		internal IEnumerable<ODataAction> GetComputedActions()
		{
			this.ComputeMissingOperationsToEntry();
			return this.computedActions;
		}

		/// <summary>
		/// Gets the computed missing Functions from the generator.
		/// </summary>
		/// <returns>The computed missing Functions.</returns>
		// Token: 0x06000737 RID: 1847 RVA: 0x00018AF8 File Offset: 0x00016CF8
		internal IEnumerable<ODataFunction> GetComputedFunctions()
		{
			this.ComputeMissingOperationsToEntry();
			return this.computedFunctions;
		}

		/// <summary>
		/// Returns a hash set of function imports (actions and functions) in the given entry.
		/// </summary>
		/// <param name="entry">The entry in question.</param>
		/// <param name="model">The edm model to resolve function imports.</param>
		/// <param name="metadataDocumentUri">The metadata document uri.</param>
		/// <returns>The hash set of function imports (actions and functions) in the given entry.</returns>
		// Token: 0x06000738 RID: 1848 RVA: 0x00018B08 File Offset: 0x00016D08
		private static HashSet<IEdmFunctionImport> GetFunctionImportsInEntry(ODataEntry entry, IEdmModel model, Uri metadataDocumentUri)
		{
			HashSet<IEdmFunctionImport> hashSet = new HashSet<IEdmFunctionImport>(EqualityComparer<IEdmFunctionImport>.Default);
			IEnumerable<ODataOperation> enumerable = ODataUtilsInternal.ConcatEnumerables<ODataOperation>(entry.NonComputedActions, entry.NonComputedFunctions);
			if (enumerable != null)
			{
				foreach (ODataOperation odataOperation in enumerable)
				{
					string text = UriUtilsCommon.UriToString(odataOperation.Metadata);
					string uriFragmentFromMetadataReferencePropertyName = ODataJsonLightUtils.GetUriFragmentFromMetadataReferencePropertyName(metadataDocumentUri, text);
					IEnumerable<IEdmFunctionImport> enumerable2 = model.ResolveFunctionImports(uriFragmentFromMetadataReferencePropertyName);
					if (enumerable2 != null)
					{
						foreach (IEdmFunctionImport edmFunctionImport in enumerable2)
						{
							hashSet.Add(edmFunctionImport);
						}
					}
				}
			}
			return hashSet;
		}

		/// <summary>
		/// Computes the operations that are missing from the payload but should be added by conventions onto the entry.
		/// </summary>
		// Token: 0x06000739 RID: 1849 RVA: 0x00018BD8 File Offset: 0x00016DD8
		private void ComputeMissingOperationsToEntry()
		{
			if (this.computedActions == null)
			{
				this.computedActions = new List<ODataAction>();
				this.computedFunctions = new List<ODataFunction>();
				HashSet<IEdmFunctionImport> functionImportsInEntry = ODataMissingOperationGenerator.GetFunctionImportsInEntry(this.entryMetadataContext.Entry, this.metadataContext.Model, this.metadataContext.MetadataDocumentUri);
				foreach (IEdmFunctionImport edmFunctionImport in this.entryMetadataContext.SelectedAlwaysBindableOperations)
				{
					if (!functionImportsInEntry.Contains(edmFunctionImport))
					{
						string text = '#' + ODataJsonLightUtils.GetMetadataReferenceName(edmFunctionImport);
						bool flag;
						ODataOperation odataOperation = ODataJsonLightUtils.CreateODataOperation(this.metadataContext.MetadataDocumentUri, text, edmFunctionImport, out flag);
						odataOperation.SetMetadataBuilder(this.entryMetadataContext.Entry.MetadataBuilder, this.metadataContext.MetadataDocumentUri);
						if (flag)
						{
							this.computedActions.Add((ODataAction)odataOperation);
						}
						else
						{
							this.computedFunctions.Add((ODataFunction)odataOperation);
						}
					}
				}
			}
		}

		/// <summary>The current entry metadata context.</summary>
		// Token: 0x040002BE RID: 702
		private readonly IODataMetadataContext metadataContext;

		/// <summary>The metadata context of the entry to generate the missing operations for.</summary>
		// Token: 0x040002BF RID: 703
		private readonly IODataEntryMetadataContext entryMetadataContext;

		/// <summary>The list of computed actions.</summary>
		// Token: 0x040002C0 RID: 704
		private List<ODataAction> computedActions;

		/// <summary>The list of computed functions.</summary>
		// Token: 0x040002C1 RID: 705
		private List<ODataFunction> computedFunctions;
	}
}
