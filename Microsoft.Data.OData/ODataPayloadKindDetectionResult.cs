using System;

namespace Microsoft.Data.OData
{
	/// <summary>Represents the result of running payload kind detection for a specified payload kind and format.</summary>
	/// <remarks>This class is used to represent the result of running payload kind detection using
	/// <see cref="M:Microsoft.Data.OData.ODataMessageReader.DetectPayloadKind" />. See the documentation of that method for more
	/// information.</remarks>
	// Token: 0x020001BE RID: 446
	public sealed class ODataPayloadKindDetectionResult
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="payloadKind">The detected payload kind.</param>
		/// <param name="format">The format for the detected payload kind.</param>
		// Token: 0x06000DDF RID: 3551 RVA: 0x000308DE File Offset: 0x0002EADE
		internal ODataPayloadKindDetectionResult(ODataPayloadKind payloadKind, ODataFormat format)
		{
			this.payloadKind = payloadKind;
			this.format = format;
		}

		/// <summary>Gets the detected payload kind.</summary>
		/// <returns>The detected payload kind.</returns>
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x000308F4 File Offset: 0x0002EAF4
		public ODataPayloadKind PayloadKind
		{
			get
			{
				return this.payloadKind;
			}
		}

		/// <summary>Gets the format for the detected payload kind.</summary>
		/// <returns>The format for the detected payload kind.</returns>
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x000308FC File Offset: 0x0002EAFC
		public ODataFormat Format
		{
			get
			{
				return this.format;
			}
		}

		/// <summary>The detected payload kind.</summary>
		// Token: 0x040004AA RID: 1194
		private readonly ODataPayloadKind payloadKind;

		/// <summary>The format for the detected payload kind.</summary>
		// Token: 0x040004AB RID: 1195
		private readonly ODataFormat format;
	}
}
