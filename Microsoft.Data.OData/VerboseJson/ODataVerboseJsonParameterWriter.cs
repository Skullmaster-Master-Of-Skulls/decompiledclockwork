using System;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// ODataParameterWriter for the Verbose JSON format.
	/// </summary>
	// Token: 0x020001DD RID: 477
	internal sealed class ODataVerboseJsonParameterWriter : ODataParameterWriterCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonOutputContext">The output context to write to.</param>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		// Token: 0x06000ECA RID: 3786 RVA: 0x00034946 File Offset: 0x00032B46
		internal ODataVerboseJsonParameterWriter(ODataVerboseJsonOutputContext verboseJsonOutputContext, IEdmFunctionImport functionImport)
			: base(verboseJsonOutputContext, functionImport)
		{
			this.verboseJsonOutputContext = verboseJsonOutputContext;
			this.verboseJsonPropertyAndValueSerializer = new ODataVerboseJsonPropertyAndValueSerializer(this.verboseJsonOutputContext);
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x06000ECB RID: 3787 RVA: 0x00034968 File Offset: 0x00032B68
		protected override void VerifyNotDisposed()
		{
			this.verboseJsonOutputContext.VerifyNotDisposed();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		// Token: 0x06000ECC RID: 3788 RVA: 0x00034975 File Offset: 0x00032B75
		protected override void FlushSynchronously()
		{
			this.verboseJsonOutputContext.Flush();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		/// <returns>Task representing the pending flush operation.</returns>
		// Token: 0x06000ECD RID: 3789 RVA: 0x00034982 File Offset: 0x00032B82
		protected override Task FlushAsynchronously()
		{
			return this.verboseJsonOutputContext.FlushAsync();
		}

		/// <summary>
		/// Start writing an OData payload.
		/// </summary>
		// Token: 0x06000ECE RID: 3790 RVA: 0x0003498F File Offset: 0x00032B8F
		protected override void StartPayload()
		{
			this.verboseJsonPropertyAndValueSerializer.WritePayloadStart();
			this.verboseJsonOutputContext.JsonWriter.StartObjectScope();
		}

		/// <summary>
		/// Finish writing an OData payload.
		/// </summary>
		// Token: 0x06000ECF RID: 3791 RVA: 0x000349AC File Offset: 0x00032BAC
		protected override void EndPayload()
		{
			this.verboseJsonOutputContext.JsonWriter.EndObjectScope();
			this.verboseJsonPropertyAndValueSerializer.WritePayloadEnd();
		}

		/// <summary>
		/// Writes a value parameter (either primitive or complex)
		/// </summary>
		/// <param name="parameterName">The name of the parameter to write.</param>
		/// <param name="parameterValue">The value of the parameter to write.</param>
		/// <param name="expectedTypeReference">The expected type reference of the parameter value.</param>
		// Token: 0x06000ED0 RID: 3792 RVA: 0x000349CC File Offset: 0x00032BCC
		protected override void WriteValueParameter(string parameterName, object parameterValue, IEdmTypeReference expectedTypeReference)
		{
			this.verboseJsonOutputContext.JsonWriter.WriteName(parameterName);
			if (parameterValue == null)
			{
				this.verboseJsonOutputContext.JsonWriter.WriteValue(null);
				return;
			}
			ODataComplexValue odataComplexValue = parameterValue as ODataComplexValue;
			if (odataComplexValue != null)
			{
				this.verboseJsonPropertyAndValueSerializer.WriteComplexValue(odataComplexValue, expectedTypeReference, false, base.DuplicatePropertyNamesChecker, null);
				base.DuplicatePropertyNamesChecker.Clear();
				return;
			}
			this.verboseJsonPropertyAndValueSerializer.WritePrimitiveValue(parameterValue, null, expectedTypeReference);
		}

		/// <summary>
		/// Creates a format specific <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write the value of a collection parameter.
		/// </summary>
		/// <param name="parameterName">The name of the collection parameter to write.</param>
		/// <param name="expectedItemType">The type reference of the expected item type or null if no expected item type exists.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" />.</returns>
		// Token: 0x06000ED1 RID: 3793 RVA: 0x00034A38 File Offset: 0x00032C38
		protected override ODataCollectionWriter CreateFormatCollectionWriter(string parameterName, IEdmTypeReference expectedItemType)
		{
			this.verboseJsonOutputContext.JsonWriter.WriteName(parameterName);
			return new ODataVerboseJsonCollectionWriter(this.verboseJsonOutputContext, expectedItemType, this);
		}

		/// <summary>
		/// The output context to write to.
		/// </summary>
		// Token: 0x0400051E RID: 1310
		private readonly ODataVerboseJsonOutputContext verboseJsonOutputContext;

		/// <summary>
		/// The JSON property and value serializer to use.
		/// </summary>
		// Token: 0x0400051F RID: 1311
		private readonly ODataVerboseJsonPropertyAndValueSerializer verboseJsonPropertyAndValueSerializer;
	}
}
