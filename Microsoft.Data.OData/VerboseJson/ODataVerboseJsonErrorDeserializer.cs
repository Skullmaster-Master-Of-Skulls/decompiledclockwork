using System;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData Verbose JSON deserializer for errors.
	/// </summary>
	// Token: 0x02000237 RID: 567
	internal sealed class ODataVerboseJsonErrorDeserializer : ODataVerboseJsonDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonInputContext">The Verbose JSON input context to read from.</param>
		// Token: 0x0600121B RID: 4635 RVA: 0x0004456D File Offset: 0x0004276D
		internal ODataVerboseJsonErrorDeserializer(ODataVerboseJsonInputContext verboseJsonInputContext)
			: base(verboseJsonInputContext)
		{
		}

		/// <summary>
		/// Read a top-level error.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		// Token: 0x0600121C RID: 4636 RVA: 0x00044578 File Offset: 0x00042778
		internal ODataError ReadTopLevelError()
		{
			base.JsonReader.DisableInStreamErrorDetection = true;
			ODataError odataError = new ODataError();
			try
			{
				base.ReadPayloadStart(false, false);
				base.JsonReader.ReadStartObject();
				ODataVerboseJsonReaderUtils.ErrorPropertyBitMask errorPropertyBitMask = ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.None;
				while (base.JsonReader.NodeType == JsonNodeType.Property)
				{
					string text = base.JsonReader.ReadPropertyName();
					if (string.CompareOrdinal("error", text) != 0)
					{
						throw new ODataException(Strings.ODataJsonErrorDeserializer_TopLevelErrorWithInvalidProperty(text));
					}
					ODataVerboseJsonReaderUtils.VerifyErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.Error, "error");
					base.JsonReader.ReadStartObject();
					while (base.JsonReader.NodeType == JsonNodeType.Property)
					{
						text = base.JsonReader.ReadPropertyName();
						string text2;
						if ((text2 = text) != null)
						{
							if (text2 == "code")
							{
								ODataVerboseJsonReaderUtils.VerifyErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.Code, "code");
								odataError.ErrorCode = base.JsonReader.ReadStringValue("code");
								continue;
							}
							if (text2 == "message")
							{
								ODataVerboseJsonReaderUtils.VerifyErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.Message, "message");
								base.JsonReader.ReadStartObject();
								while (base.JsonReader.NodeType == JsonNodeType.Property)
								{
									text = base.JsonReader.ReadPropertyName();
									string text3;
									if ((text3 = text) != null)
									{
										if (text3 == "lang")
										{
											ODataVerboseJsonReaderUtils.VerifyErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.MessageLanguage, "lang");
											odataError.MessageLanguage = base.JsonReader.ReadStringValue("lang");
											continue;
										}
										if (text3 == "value")
										{
											ODataVerboseJsonReaderUtils.VerifyErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.MessageValue, "value");
											odataError.Message = base.JsonReader.ReadStringValue("value");
											continue;
										}
									}
									throw new ODataException(Strings.ODataJsonErrorDeserializer_TopLevelErrorMessageValueWithInvalidProperty(text));
								}
								base.JsonReader.ReadEndObject();
								continue;
							}
							if (text2 == "innererror")
							{
								ODataVerboseJsonReaderUtils.VerifyErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.InnerError, "innererror");
								odataError.InnerError = this.ReadInnerError(0);
								continue;
							}
						}
						throw new ODataException(Strings.ODataVerboseJsonErrorDeserializer_TopLevelErrorValueWithInvalidProperty(text));
					}
					base.JsonReader.ReadEndObject();
				}
				base.JsonReader.ReadEndObject();
				base.ReadPayloadEnd(false, false);
			}
			finally
			{
				base.JsonReader.DisableInStreamErrorDetection = false;
			}
			return odataError;
		}

		/// <summary>
		/// Reads an inner error payload.
		/// </summary>
		/// <param name="recursionDepth">The number of times this method has been called recursively.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataInnerError" /> representing the read inner error.</returns>
		/// <remarks>
		/// Pre-Condition:  any                         - will throw if not StartObject
		/// Post-Condition: JsonNodeType.Property       - The next property in the error value
		///                 JsonNodeType.EndObject      - The end of the error value
		/// </remarks>
		// Token: 0x0600121D RID: 4637 RVA: 0x000447B8 File Offset: 0x000429B8
		private ODataInnerError ReadInnerError(int recursionDepth)
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, base.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
			base.JsonReader.ReadStartObject();
			ODataInnerError odataInnerError = new ODataInnerError();
			ODataVerboseJsonReaderUtils.ErrorPropertyBitMask errorPropertyBitMask = ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.None;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				string text2;
				if ((text2 = text) != null)
				{
					if (text2 == "message")
					{
						ODataVerboseJsonReaderUtils.VerifyErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.MessageValue, "message");
						odataInnerError.Message = base.JsonReader.ReadStringValue("message");
						continue;
					}
					if (text2 == "type")
					{
						ODataVerboseJsonReaderUtils.VerifyErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.TypeName, "type");
						odataInnerError.TypeName = base.JsonReader.ReadStringValue("type");
						continue;
					}
					if (text2 == "stacktrace")
					{
						ODataVerboseJsonReaderUtils.VerifyErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.StackTrace, "stacktrace");
						odataInnerError.StackTrace = base.JsonReader.ReadStringValue("stacktrace");
						continue;
					}
					if (text2 == "internalexception")
					{
						ODataVerboseJsonReaderUtils.VerifyErrorPropertyNotFound(ref errorPropertyBitMask, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask.InnerError, "internalexception");
						odataInnerError.InnerError = this.ReadInnerError(recursionDepth);
						continue;
					}
				}
				base.JsonReader.SkipValue();
			}
			base.JsonReader.ReadEndObject();
			return odataInnerError;
		}
	}
}
