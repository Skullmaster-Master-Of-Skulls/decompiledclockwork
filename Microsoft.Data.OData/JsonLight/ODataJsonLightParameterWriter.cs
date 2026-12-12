using System;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// ODataParameterWriter for the JsonLight format.
	/// </summary>
	// Token: 0x0200019A RID: 410
	internal sealed class ODataJsonLightParameterWriter : ODataParameterWriterCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightOutputContext">The output context to write to.</param>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		// Token: 0x06000C66 RID: 3174 RVA: 0x0002AE0C File Offset: 0x0002900C
		internal ODataJsonLightParameterWriter(ODataJsonLightOutputContext jsonLightOutputContext, IEdmFunctionImport functionImport)
			: base(jsonLightOutputContext, functionImport)
		{
			this.jsonLightOutputContext = jsonLightOutputContext;
			this.jsonLightValueSerializer = new ODataJsonLightValueSerializer(this.jsonLightOutputContext);
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x06000C67 RID: 3175 RVA: 0x0002AE2E File Offset: 0x0002902E
		protected override void VerifyNotDisposed()
		{
			this.jsonLightOutputContext.VerifyNotDisposed();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		// Token: 0x06000C68 RID: 3176 RVA: 0x0002AE3B File Offset: 0x0002903B
		protected override void FlushSynchronously()
		{
			this.jsonLightOutputContext.Flush();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		/// <returns>Task representing the pending flush operation.</returns>
		// Token: 0x06000C69 RID: 3177 RVA: 0x0002AE48 File Offset: 0x00029048
		protected override Task FlushAsynchronously()
		{
			return this.jsonLightOutputContext.FlushAsync();
		}

		/// <summary>
		/// Start writing an OData payload.
		/// </summary>
		// Token: 0x06000C6A RID: 3178 RVA: 0x0002AE55 File Offset: 0x00029055
		protected override void StartPayload()
		{
			this.jsonLightValueSerializer.WritePayloadStart();
			this.jsonLightOutputContext.JsonWriter.StartObjectScope();
		}

		/// <summary>
		/// Finish writing an OData payload.
		/// </summary>
		// Token: 0x06000C6B RID: 3179 RVA: 0x0002AE72 File Offset: 0x00029072
		protected override void EndPayload()
		{
			this.jsonLightOutputContext.JsonWriter.EndObjectScope();
			this.jsonLightValueSerializer.WritePayloadEnd();
		}

		/// <summary>
		/// Writes a value parameter (either primitive or complex)
		/// </summary>
		/// <param name="parameterName">The name of the parameter to write.</param>
		/// <param name="parameterValue">The value of the parameter to write.</param>
		/// <param name="expectedTypeReference">The expected type reference of the parameter value.</param>
		// Token: 0x06000C6C RID: 3180 RVA: 0x0002AE90 File Offset: 0x00029090
		protected override void WriteValueParameter(string parameterName, object parameterValue, IEdmTypeReference expectedTypeReference)
		{
			this.jsonLightOutputContext.JsonWriter.WriteName(parameterName);
			if (parameterValue == null)
			{
				this.jsonLightOutputContext.JsonWriter.WriteValue(null);
				return;
			}
			ODataComplexValue odataComplexValue = parameterValue as ODataComplexValue;
			if (odataComplexValue != null)
			{
				this.jsonLightValueSerializer.WriteComplexValue(odataComplexValue, expectedTypeReference, false, false, base.DuplicatePropertyNamesChecker);
				base.DuplicatePropertyNamesChecker.Clear();
				return;
			}
			this.jsonLightValueSerializer.WritePrimitiveValue(parameterValue, expectedTypeReference);
		}

		/// <summary>
		/// Creates a format specific <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write the value of a collection parameter.
		/// </summary>
		/// <param name="parameterName">The name of the collection parameter to write.</param>
		/// <param name="expectedItemType">The type reference of the expected item type or null if no expected item type exists.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" />.</returns>
		// Token: 0x06000C6D RID: 3181 RVA: 0x0002AEFB File Offset: 0x000290FB
		protected override ODataCollectionWriter CreateFormatCollectionWriter(string parameterName, IEdmTypeReference expectedItemType)
		{
			this.jsonLightOutputContext.JsonWriter.WriteName(parameterName);
			return new ODataJsonLightCollectionWriter(this.jsonLightOutputContext, expectedItemType, this);
		}

		/// <summary>
		/// The output context to write to.
		/// </summary>
		// Token: 0x0400043E RID: 1086
		private readonly ODataJsonLightOutputContext jsonLightOutputContext;

		/// <summary>
		/// The JsonLight property and value serializer to use.
		/// </summary>
		// Token: 0x0400043F RID: 1087
		private readonly ODataJsonLightValueSerializer jsonLightValueSerializer;
	}
}
