using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents the set of information available for payload kind detection.
	/// </summary>
	/// <remarks>This class is used to represent the input to run payload kind detection using
	/// <see cref="M:Microsoft.Data.OData.ODataMessageReader.DetectPayloadKind" />. See the documentation of that method for more 
	/// information.</remarks>
	// Token: 0x020001BC RID: 444
	internal sealed class ODataPayloadKindDetectionInfo
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="contentType">The parsed content type as <see cref="T:Microsoft.Data.OData.MediaType" />.</param>
		/// <param name="encoding">The encoding from the content type or the default encoding from <see cref="T:Microsoft.Data.OData.MediaType" />.</param>
		/// <param name="messageReaderSettings">The <see cref="T:Microsoft.Data.OData.ODataMessageReaderSettings" /> being used for reading the message.</param>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> for the payload.</param>
		/// <param name="possiblePayloadKinds">The possible payload kinds based on content type negotiation.</param>
		// Token: 0x06000DD7 RID: 3543 RVA: 0x0003083C File Offset: 0x0002EA3C
		internal ODataPayloadKindDetectionInfo(MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, IEdmModel model, IEnumerable<ODataPayloadKind> possiblePayloadKinds)
		{
			ExceptionUtils.CheckArgumentNotNull<MediaType>(contentType, "contentType");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "readerSettings");
			ExceptionUtils.CheckArgumentNotNull<IEnumerable<ODataPayloadKind>>(possiblePayloadKinds, "possiblePayloadKinds");
			this.contentType = contentType;
			this.encoding = encoding;
			this.messageReaderSettings = messageReaderSettings;
			this.model = model;
			this.possiblePayloadKinds = possiblePayloadKinds;
		}

		/// <summary>
		/// The <see cref="T:Microsoft.Data.OData.ODataMessageReaderSettings" /> being used for reading the message.
		/// </summary>
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00030896 File Offset: 0x0002EA96
		public ODataMessageReaderSettings MessageReaderSettings
		{
			get
			{
				return this.messageReaderSettings;
			}
		}

		/// <summary>
		/// The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> for the payload.
		/// </summary>
		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0003089E File Offset: 0x0002EA9E
		public IEdmModel Model
		{
			get
			{
				return this.model;
			}
		}

		/// <summary>
		/// The possible payload kinds based on content type negotiation.
		/// </summary>
		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x000308A6 File Offset: 0x0002EAA6
		public IEnumerable<ODataPayloadKind> PossiblePayloadKinds
		{
			get
			{
				return this.possiblePayloadKinds;
			}
		}

		/// <summary>
		/// The <see cref="T:Microsoft.Data.OData.ODataMessageReaderSettings" /> being used for reading the message.
		/// </summary>
		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x000308AE File Offset: 0x0002EAAE
		internal MediaType ContentType
		{
			get
			{
				return this.contentType;
			}
		}

		/// <summary>
		/// The format specific payload kind detection state.
		/// </summary>
		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x000308B6 File Offset: 0x0002EAB6
		internal object PayloadKindDetectionFormatState
		{
			get
			{
				return this.payloadKindDetectionFormatState;
			}
		}

		/// <summary>
		/// The encoding derived from the content type or the default encoding.
		/// </summary>
		/// <returns>The encoding derived from the content type or the default encoding.</returns>
		// Token: 0x06000DDD RID: 3549 RVA: 0x000308BE File Offset: 0x0002EABE
		public Encoding GetEncoding()
		{
			return this.encoding ?? this.contentType.SelectEncoding();
		}

		/// <summary>
		/// Sets a format specific state created during payload kind detection.
		/// </summary>
		/// <param name="state">A format specific state, the value is opaque to the message reader, it only stores the reference.</param>
		/// <remarks>
		/// The state will be stored on the message reader and passed to the format if it will be used
		/// for actually reading the payload.
		/// Format can store information which was already extracted from the payload during payload kind detection
		/// and which it wants to avoid to recompute again during actual reading.
		/// </remarks>
		// Token: 0x06000DDE RID: 3550 RVA: 0x000308D5 File Offset: 0x0002EAD5
		public void SetPayloadKindDetectionFormatState(object state)
		{
			this.payloadKindDetectionFormatState = state;
		}

		/// <summary>The parsed content type as <see cref="T:Microsoft.Data.OData.MediaType" />.</summary>
		// Token: 0x0400049B RID: 1179
		private readonly MediaType contentType;

		/// <summary>The encoding specified in the charset parameter of contentType or the default encoding from MediaType.</summary>
		// Token: 0x0400049C RID: 1180
		private readonly Encoding encoding;

		/// <summary>The <see cref="T:Microsoft.Data.OData.ODataMessageReaderSettings" /> being used for reading the message.</summary>
		// Token: 0x0400049D RID: 1181
		private readonly ODataMessageReaderSettings messageReaderSettings;

		/// <summary>The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> for the payload.</summary>
		// Token: 0x0400049E RID: 1182
		private readonly IEdmModel model;

		/// <summary>The possible payload kinds based on content type negotiation.</summary>
		// Token: 0x0400049F RID: 1183
		private readonly IEnumerable<ODataPayloadKind> possiblePayloadKinds;

		/// <summary>Format specific state created during payload kind detection for that format.</summary>
		/// <remarks>
		/// This instance will be stored on the message reader and passed to the format if it will be used
		/// for actually reading the payload.
		/// Format can store information which was already extracted from the payload during payload kind detection
		/// and which it wants to avoid to recompute again during actual reading.
		/// </remarks>
		// Token: 0x040004A0 RID: 1184
		private object payloadKindDetectionFormatState;
	}
}
