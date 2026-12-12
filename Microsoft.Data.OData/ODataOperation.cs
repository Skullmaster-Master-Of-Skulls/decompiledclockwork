using System;
using Microsoft.Data.OData.Evaluation;
using Microsoft.Data.OData.JsonLight;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents a function or an action.
	/// </summary>
	// Token: 0x020001FE RID: 510
	public abstract class ODataOperation : ODataAnnotatable
	{
		/// <summary>Gets or sets the URI to get metadata for the <see cref="T:Microsoft.Data.OData.ODataAction" />.</summary>
		/// <returns>The URI to get metadata for the <see cref="T:Microsoft.Data.OData.ODataAction" />.</returns>
		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x00037E64 File Offset: 0x00036064
		// (set) Token: 0x06000F86 RID: 3974 RVA: 0x00037E6C File Offset: 0x0003606C
		public Uri Metadata { get; set; }

		/// <summary>Gets or sets a human-readable description of the <see cref="T:Microsoft.Data.OData.ODataAction" />.</summary>
		/// <returns>A human-readable description of the <see cref="T:Microsoft.Data.OData.ODataAction" />.</returns>
		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x00037E78 File Offset: 0x00036078
		// (set) Token: 0x06000F88 RID: 3976 RVA: 0x00037EC2 File Offset: 0x000360C2
		public string Title
		{
			get
			{
				string text;
				if (!this.hasNonComputedTitle)
				{
					if ((text = this.computedTitle) == null)
					{
						if (this.metadataBuilder != null)
						{
							return this.computedTitle = this.metadataBuilder.GetOperationTitle(this.operationFullName);
						}
						return null;
					}
				}
				else
				{
					text = this.title;
				}
				return text;
			}
			set
			{
				this.title = value;
				this.hasNonComputedTitle = true;
			}
		}

		/// <summary>Gets or sets the URI to invoke the <see cref="T:Microsoft.Data.OData.ODataAction" />.</summary>
		/// <returns> The URI to invoke the <see cref="T:Microsoft.Data.OData.ODataAction" />.</returns>
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x00037ED4 File Offset: 0x000360D4
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x00037F24 File Offset: 0x00036124
		public Uri Target
		{
			get
			{
				Uri uri;
				if (!this.hasNonComputedTarget)
				{
					if ((uri = this.computedTarget) == null)
					{
						if (this.metadataBuilder != null)
						{
							return this.computedTarget = this.metadataBuilder.GetOperationTargetUri(this.operationFullName, this.bindingParameterTypeName);
						}
						return null;
					}
				}
				else
				{
					uri = this.target;
				}
				return uri;
			}
			set
			{
				this.target = value;
				this.hasNonComputedTarget = true;
			}
		}

		/// <summary>
		/// Sets the metadata builder for this operation.
		/// </summary>
		/// <param name="builder">The metadata builder used to compute values from model annotations.</param>
		/// <param name="metadataDocumentUri">The metadata document Uri.</param>
		// Token: 0x06000F8B RID: 3979 RVA: 0x00037F34 File Offset: 0x00036134
		internal void SetMetadataBuilder(ODataEntityMetadataBuilder builder, Uri metadataDocumentUri)
		{
			ODataJsonLightValidationUtils.ValidateOperation(metadataDocumentUri, this);
			this.metadataBuilder = builder;
			this.operationFullName = ODataJsonLightUtils.GetFullyQualifiedFunctionImportName(metadataDocumentUri, UriUtilsCommon.UriToString(this.Metadata), out this.bindingParameterTypeName);
			this.computedTitle = null;
			this.computedTarget = null;
		}

		/// <summary>
		/// Gets the metadata builder for this operation.
		/// </summary>
		/// <returns>The metadata builder used to compute values.</returns>
		// Token: 0x06000F8C RID: 3980 RVA: 0x00037F6F File Offset: 0x0003616F
		internal ODataEntityMetadataBuilder GetMetadataBuilder()
		{
			return this.metadataBuilder;
		}

		/// <summary>the metadata builder for this operation.</summary>
		// Token: 0x0400057D RID: 1405
		private ODataEntityMetadataBuilder metadataBuilder;

		/// <summary>A human-readable description of the <see cref="T:Microsoft.Data.OData.ODataAction" /> or the <see cref="T:Microsoft.Data.OData.ODataFunction" />.</summary>
		// Token: 0x0400057E RID: 1406
		private string title;

		/// <summary>true if a title was provided by the user or seen on the wire, false otherwise.</summary>
		// Token: 0x0400057F RID: 1407
		private bool hasNonComputedTitle;

		/// <summary>A human-readable description of the <see cref="T:Microsoft.Data.OData.ODataAction" /> or the <see cref="T:Microsoft.Data.OData.ODataFunction" />, computed by the metadata builder.</summary>
		// Token: 0x04000580 RID: 1408
		private string computedTitle;

		/// <summary>The URI to invoke the <see cref="T:Microsoft.Data.OData.ODataAction" /> or the <see cref="T:Microsoft.Data.OData.ODataFunction" />.</summary>
		// Token: 0x04000581 RID: 1409
		private Uri target;

		/// <summary>true if a target was provided by the user or seen on the wire, false otherwise.</summary>
		// Token: 0x04000582 RID: 1410
		private bool hasNonComputedTarget;

		/// <summary>The URI to invoke the <see cref="T:Microsoft.Data.OData.ODataAction" /> or the <see cref="T:Microsoft.Data.OData.ODataFunction" />, computed by the metadata builder.</summary>
		// Token: 0x04000583 RID: 1411
		private Uri computedTarget;

		/// <summary>The cached full name of the operation to use.</summary>
		// Token: 0x04000584 RID: 1412
		private string operationFullName;

		/// <summary>The binding parameter type name for this operation.</summary>
		// Token: 0x04000585 RID: 1413
		private string bindingParameterTypeName;
	}
}
