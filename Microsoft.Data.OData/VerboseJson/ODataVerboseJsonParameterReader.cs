using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData parameter reader for the Verbose JSON format.
	/// </summary>
	// Token: 0x020001E3 RID: 483
	internal sealed class ODataVerboseJsonParameterReader : ODataParameterReaderCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonInputContext">The input to read the payload from.</param>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		// Token: 0x06000EFA RID: 3834 RVA: 0x0003561C File Offset: 0x0003381C
		internal ODataVerboseJsonParameterReader(ODataVerboseJsonInputContext verboseJsonInputContext, IEdmFunctionImport functionImport)
			: base(verboseJsonInputContext, functionImport)
		{
			this.verboseJsonInputContext = verboseJsonInputContext;
			this.verboseJsonPropertyAndValueDeserializer = new ODataVerboseJsonPropertyAndValueDeserializer(verboseJsonInputContext);
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet.
		/// Post-Condition: When the new state is Value, the reader is positioned at the closing '}' or at the name of the next parameter.
		///                 When the new state is Entry, the reader is positioned at the starting '{' of the entry payload.
		///                 When the new state is Feed or Collection, the reader is positioned at the starting '[' of the feed or collection payload.
		/// </remarks>
		// Token: 0x06000EFB RID: 3835 RVA: 0x0003563C File Offset: 0x0003383C
		protected override bool ReadAtStartImplementation()
		{
			this.verboseJsonPropertyAndValueDeserializer.ReadPayloadStart(false);
			if (this.verboseJsonPropertyAndValueDeserializer.JsonReader.NodeType == JsonNodeType.EndOfInput)
			{
				base.PopScope(ODataParameterReaderState.Start);
				base.EnterScope(ODataParameterReaderState.Completed, null, null);
				return false;
			}
			this.verboseJsonPropertyAndValueDeserializer.JsonReader.ReadStartObject();
			if (this.EndOfParameters())
			{
				this.ReadParametersEnd();
				return false;
			}
			this.ReadNextParameter();
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic on the subsequent reads after the first parameter is read.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property or JsonNodeType.EndObject:     assumes the last read puts the reader at the begining of the next parameter or at the end of the payload.
		/// Post-Condition: When the new state is Value, the reader is positioned at the closing '}' or at the name of the next parameter.
		///                 When the new state is Entry, the reader is positioned at the starting '{' of the entry payload.
		///                 When the new state is Feed or Collection, the reader is positioned at the starting '[' of the feed or collection payload.
		/// </remarks>
		// Token: 0x06000EFC RID: 3836 RVA: 0x000356A1 File Offset: 0x000338A1
		protected override bool ReadNextParameterImplementation()
		{
			base.PopScope(this.State);
			if (this.EndOfParameters())
			{
				this.ReadParametersEnd();
				return false;
			}
			this.ReadNextParameter();
			return true;
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">Expected item type reference of the collection to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.</returns>
		// Token: 0x06000EFD RID: 3837 RVA: 0x000356C6 File Offset: 0x000338C6
		protected override ODataCollectionReader CreateCollectionReader(IEdmTypeReference expectedItemTypeReference)
		{
			return new ODataVerboseJsonCollectionReader(this.verboseJsonInputContext, expectedItemTypeReference, this);
		}

		/// <summary>
		/// Checks to see if we are at the end of the parameters payload.
		/// </summary>
		/// <returns>Returns true if we are at the ending '}' of the parameters payload.</returns>
		// Token: 0x06000EFE RID: 3838 RVA: 0x000356D5 File Offset: 0x000338D5
		private bool EndOfParameters()
		{
			return this.verboseJsonPropertyAndValueDeserializer.JsonReader.NodeType == JsonNodeType.EndObject;
		}

		/// <summary>
		/// Reads the end '}' of the parameters payload.
		/// </summary>
		// Token: 0x06000EFF RID: 3839 RVA: 0x000356EA File Offset: 0x000338EA
		private void ReadParametersEnd()
		{
			this.verboseJsonPropertyAndValueDeserializer.JsonReader.ReadEndObject();
			this.verboseJsonPropertyAndValueDeserializer.ReadPayloadEnd(false);
			base.PopScope(ODataParameterReaderState.Start);
			base.EnterScope(ODataParameterReaderState.Completed, null, null);
		}

		/// <summary>
		/// Reads the next parameter from the parameters payload.
		/// </summary>
		// Token: 0x06000F00 RID: 3840 RVA: 0x00035718 File Offset: 0x00033918
		private void ReadNextParameter()
		{
			string text = this.verboseJsonPropertyAndValueDeserializer.JsonReader.ReadPropertyName();
			IEdmTypeReference parameterTypeReference = base.GetParameterTypeReference(text);
			object obj;
			ODataParameterReaderState odataParameterReaderState;
			switch (parameterTypeReference.TypeKind())
			{
			case EdmTypeKind.Primitive:
			{
				IEdmPrimitiveTypeReference edmPrimitiveTypeReference = parameterTypeReference.AsPrimitive();
				if (edmPrimitiveTypeReference.PrimitiveKind() == EdmPrimitiveTypeKind.Stream)
				{
					throw new ODataException(Strings.ODataJsonParameterReader_UnsupportedPrimitiveParameterType(text, edmPrimitiveTypeReference.PrimitiveKind()));
				}
				obj = this.verboseJsonPropertyAndValueDeserializer.ReadNonEntityValue(edmPrimitiveTypeReference, null, null, true, text);
				odataParameterReaderState = ODataParameterReaderState.Value;
				goto IL_0122;
			}
			case EdmTypeKind.Complex:
				obj = this.verboseJsonPropertyAndValueDeserializer.ReadNonEntityValue(parameterTypeReference, null, null, true, text);
				odataParameterReaderState = ODataParameterReaderState.Value;
				goto IL_0122;
			case EdmTypeKind.Collection:
				obj = null;
				if (this.verboseJsonPropertyAndValueDeserializer.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
				{
					obj = this.verboseJsonPropertyAndValueDeserializer.JsonReader.ReadPrimitiveValue();
					if (obj != null)
					{
						throw new ODataException(Strings.ODataJsonParameterReader_NullCollectionExpected(JsonNodeType.PrimitiveValue, obj));
					}
					odataParameterReaderState = ODataParameterReaderState.Value;
					goto IL_0122;
				}
				else
				{
					if (((IEdmCollectionType)parameterTypeReference.Definition).ElementType.TypeKind() == EdmTypeKind.Entity)
					{
						throw new ODataException(Strings.ODataJsonParameterReader_UnsupportedParameterTypeKind(text, "Entity Collection"));
					}
					odataParameterReaderState = ODataParameterReaderState.Collection;
					goto IL_0122;
				}
				break;
			}
			throw new ODataException(Strings.ODataJsonParameterReader_UnsupportedParameterTypeKind(text, parameterTypeReference.TypeKind()));
			IL_0122:
			base.EnterScope(odataParameterReaderState, text, obj);
		}

		/// <summary>The input to read the payload from.</summary>
		// Token: 0x04000525 RID: 1317
		private readonly ODataVerboseJsonInputContext verboseJsonInputContext;

		/// <summary>The property and value deserializer to read input with.</summary>
		// Token: 0x04000526 RID: 1318
		private readonly ODataVerboseJsonPropertyAndValueDeserializer verboseJsonPropertyAndValueDeserializer;
	}
}
