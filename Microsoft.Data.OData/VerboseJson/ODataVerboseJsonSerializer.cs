using System;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// Base class for all OData Verbose JSON serializers.
	/// </summary>
	// Token: 0x020001C3 RID: 451
	internal class ODataVerboseJsonSerializer : ODataSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonOutputContext">The output context to write to.</param>
		// Token: 0x06000DED RID: 3565 RVA: 0x00031015 File Offset: 0x0002F215
		internal ODataVerboseJsonSerializer(ODataVerboseJsonOutputContext verboseJsonOutputContext)
			: base(verboseJsonOutputContext)
		{
			this.verboseJsonOutputContext = verboseJsonOutputContext;
		}

		/// <summary>
		/// Returns the <see cref="T:Microsoft.Data.OData.VerboseJson.ODataVerboseJsonOutputContext" /> which is to be used to write the content of the message.
		/// </summary>
		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00031025 File Offset: 0x0002F225
		internal ODataVerboseJsonOutputContext VerboseJsonOutputContext
		{
			get
			{
				return this.verboseJsonOutputContext;
			}
		}

		/// <summary>
		/// Returns the <see cref="P:Microsoft.Data.OData.VerboseJson.ODataVerboseJsonSerializer.JsonWriter" /> which is to be used to write the content of the message.
		/// </summary>
		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x0003102D File Offset: 0x0002F22D
		internal IJsonWriter JsonWriter
		{
			get
			{
				return this.verboseJsonOutputContext.JsonWriter;
			}
		}

		/// <summary>
		/// Writes the start of the entire JSON payload.
		/// </summary>
		// Token: 0x06000DF0 RID: 3568 RVA: 0x0003103A File Offset: 0x0002F23A
		internal void WritePayloadStart()
		{
			this.WritePayloadStart(false);
		}

		/// <summary>
		/// Writes the start of the entire JSON payload.
		/// </summary>
		/// <param name="disableResponseWrapper">When set to true the "d" response wrapper won't be written even in responses</param>
		// Token: 0x06000DF1 RID: 3569 RVA: 0x00031043 File Offset: 0x0002F243
		internal void WritePayloadStart(bool disableResponseWrapper)
		{
			ODataJsonWriterUtils.StartJsonPaddingIfRequired(this.JsonWriter, base.MessageWriterSettings);
			if (base.WritingResponse && !disableResponseWrapper)
			{
				this.JsonWriter.StartObjectScope();
				this.JsonWriter.WriteDataWrapper();
			}
		}

		/// <summary>
		/// Writes the end of the enitire JSON payload.
		/// </summary>
		// Token: 0x06000DF2 RID: 3570 RVA: 0x00031077 File Offset: 0x0002F277
		internal void WritePayloadEnd()
		{
			this.WritePayloadEnd(false);
		}

		/// <summary>
		/// Writes the end of the enitire JSON payload.
		/// </summary>
		/// <param name="disableResponseWrapper">When set to true the "d" response wrapper won't be written even in responses</param>
		// Token: 0x06000DF3 RID: 3571 RVA: 0x00031080 File Offset: 0x0002F280
		internal void WritePayloadEnd(bool disableResponseWrapper)
		{
			if (base.WritingResponse && !disableResponseWrapper)
			{
				this.JsonWriter.EndObjectScope();
			}
			ODataJsonWriterUtils.EndJsonPaddingIfRequired(this.JsonWriter, base.MessageWriterSettings);
		}

		/// <summary>
		/// Helper method to write the data wrapper around a JSON payload.
		/// </summary>
		/// <param name="payloadWriterAction">The action that writes the actual JSON payload that is being wrapped.</param>
		// Token: 0x06000DF4 RID: 3572 RVA: 0x000310A9 File Offset: 0x0002F2A9
		internal void WriteTopLevelPayload(Action payloadWriterAction)
		{
			this.WriteTopLevelPayload(payloadWriterAction, false);
		}

		/// <summary>
		/// Helper method to write the data wrapper around a JSON payload.
		/// </summary>
		/// <param name="payloadWriterAction">The action that writes the actual JSON payload that is being wrapped.</param>
		/// <param name="disableResponseWrapper">When set to true the "d" response wrapper won't be written even in responses</param>
		// Token: 0x06000DF5 RID: 3573 RVA: 0x000310B3 File Offset: 0x0002F2B3
		internal void WriteTopLevelPayload(Action payloadWriterAction, bool disableResponseWrapper)
		{
			this.WritePayloadStart(disableResponseWrapper);
			payloadWriterAction();
			this.WritePayloadEnd(disableResponseWrapper);
		}

		/// <summary>
		/// Write a top-level error message.
		/// </summary>
		/// <param name="error">The error instance to write.</param>
		/// <param name="includeDebugInformation">A flag indicating whether error details should be written (in debug mode only) or not.</param>
		// Token: 0x06000DF6 RID: 3574 RVA: 0x0003110C File Offset: 0x0002F30C
		internal void WriteTopLevelError(ODataError error, bool includeDebugInformation)
		{
			this.WriteTopLevelPayload(delegate
			{
				ODataJsonWriterUtils.WriteError(this.VerboseJsonOutputContext.JsonWriter, null, error, includeDebugInformation, this.MessageWriterSettings.MessageQuotas.MaxNestingDepth, false);
			}, true);
		}

		/// <summary>
		/// Converts the specified URI into an absolute URI.
		/// </summary>
		/// <param name="uri">The uri to process.</param>
		/// <returns>An absolute URI which is either the specified <paramref name="uri" /> if it was absolute,
		/// or it's a combination of the BaseUri and the relative <paramref name="uri" />.
		/// The return value is the string representation of the URI.</returns>
		/// <remarks>This method will fail if the specified <paramref name="uri" /> is relative and there's no base URI available.</remarks>
		// Token: 0x06000DF7 RID: 3575 RVA: 0x00031147 File Offset: 0x0002F347
		internal string UriToAbsoluteUriString(Uri uri)
		{
			return this.UriToUriString(uri, true);
		}

		/// <summary>
		/// Returns the string representation of the URI; Converts the URI into an absolute URI if the <paramref name="makeAbsolute" /> parameter is set to true.
		/// </summary>
		/// <param name="uri">The uri to process.</param>
		/// <param name="makeAbsolute">true, if the URI needs to be translated into an absolute URI; false otherwise.</param>
		/// <returns>If the <paramref name="makeAbsolute" /> parameter is set to true, then a string representation of an absolute URI which is either the 
		/// specified <paramref name="uri" /> if it was absolute, or it's a combination of the BaseUri and the relative <paramref name="uri" />; 
		/// otherwise a string representation of the specified <paramref name="uri" />.
		/// </returns>
		/// <remarks>This method will fail if <paramref name="makeAbsolute" /> is set to true and the specified <paramref name="uri" /> is relative and there's no base URI available.</remarks>
		// Token: 0x06000DF8 RID: 3576 RVA: 0x00031151 File Offset: 0x0002F351
		internal string UriToUriString(Uri uri, bool makeAbsolute)
		{
			return ODataJsonWriterUtils.UriToUriString(this.verboseJsonOutputContext, uri, makeAbsolute);
		}

		/// <summary>
		/// The Verbose JSON output context to write to.
		/// </summary>
		// Token: 0x040004AE RID: 1198
		private readonly ODataVerboseJsonOutputContext verboseJsonOutputContext;
	}
}
