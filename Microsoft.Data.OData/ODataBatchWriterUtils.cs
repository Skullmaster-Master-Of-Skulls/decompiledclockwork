using System;
using System.Globalization;
using System.IO;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Helper methods used by the ODataBatchWriter.
	/// </summary>
	// Token: 0x02000267 RID: 615
	internal static class ODataBatchWriterUtils
	{
		/// <summary>
		/// Creates a new batch boundary string based on a randomly created GUID.
		/// </summary>
		/// <param name="isResponse">A flag indicating whether the boundary should be created for a request or a resonse.</param>
		/// <returns>The newly created batch boundary as string.</returns>
		// Token: 0x06001450 RID: 5200 RVA: 0x0004BEDC File Offset: 0x0004A0DC
		internal static string CreateBatchBoundary(bool isResponse)
		{
			string text = (isResponse ? "batchresponse_{0}" : "batch_{0}");
			return string.Format(CultureInfo.InvariantCulture, text, new object[] { Guid.NewGuid().ToString() });
		}

		/// <summary>
		/// Creates a new changeset boundary string based on a randomly created GUID.
		/// </summary>
		/// <param name="isResponse">A flag indicating whether the boundary should be created for a request or a resonse.</param>
		/// <returns>The newly created changeset boundary as string.</returns>
		// Token: 0x06001451 RID: 5201 RVA: 0x0004BF24 File Offset: 0x0004A124
		internal static string CreateChangeSetBoundary(bool isResponse)
		{
			string text = (isResponse ? "changesetresponse_{0}" : "changeset_{0}");
			return string.Format(CultureInfo.InvariantCulture, text, new object[] { Guid.NewGuid().ToString() });
		}

		/// <summary>
		/// Creates the multipart/mixed content type with the specified boundary (if any).
		/// </summary>
		/// <param name="boundary">The boundary to be used for this operation or null if no boundary should be included.</param>
		/// <returns>The multipart/mixed content type with the specified boundary (if any).</returns>
		// Token: 0x06001452 RID: 5202 RVA: 0x0004BF6C File Offset: 0x0004A16C
		internal static string CreateMultipartMixedContentType(string boundary)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}; {1}={2}", new object[] { "multipart/mixed", "boundary", boundary });
		}

		/// <summary>
		/// Write the start boundary.
		/// </summary>
		/// <param name="writer">Writer to which the boundary needs to be written.</param>
		/// <param name="boundary">Boundary string.</param>
		/// <param name="firstBoundary">true if this is the first start boundary.</param>
		// Token: 0x06001453 RID: 5203 RVA: 0x0004BFA4 File Offset: 0x0004A1A4
		internal static void WriteStartBoundary(TextWriter writer, string boundary, bool firstBoundary)
		{
			if (!firstBoundary)
			{
				writer.WriteLine();
			}
			writer.WriteLine("--{0}", boundary);
		}

		/// <summary>
		/// Write the end boundary.
		/// </summary>
		/// <param name="writer">Writer to which the end boundary needs to be written.</param>
		/// <param name="boundary">Boundary string.</param>
		/// <param name="missingStartBoundary">true if there was no start boundary written before this end boundary.</param>
		// Token: 0x06001454 RID: 5204 RVA: 0x0004BFBB File Offset: 0x0004A1BB
		internal static void WriteEndBoundary(TextWriter writer, string boundary, bool missingStartBoundary)
		{
			if (!missingStartBoundary)
			{
				writer.WriteLine();
			}
			writer.Write("--{0}--", boundary);
		}

		/// <summary>
		/// Writes the headers, (optional) Content-ID and the request line
		/// </summary>
		/// <param name="writer">Writer to write to.</param>
		/// <param name="httpMethod">The Http method to be used for this request operation.</param>
		/// <param name="uri">The Uri to be used for this request operation.</param>
		// Token: 0x06001455 RID: 5205 RVA: 0x0004BFD4 File Offset: 0x0004A1D4
		internal static void WriteRequestPreamble(TextWriter writer, string httpMethod, Uri uri)
		{
			writer.WriteLine("{0}: {1}", "Content-Type", "application/http");
			writer.WriteLine("{0}: {1}", "Content-Transfer-Encoding", "binary");
			writer.WriteLine();
			writer.WriteLine("{0} {1} {2}", httpMethod, UriUtilsCommon.UriToString(uri), "HTTP/1.1");
		}

		/// <summary>
		/// Writes the headers and response line.
		/// </summary>
		/// <param name="writer">Writer to write to.</param>
		// Token: 0x06001456 RID: 5206 RVA: 0x0004C028 File Offset: 0x0004A228
		internal static void WriteResponsePreamble(TextWriter writer)
		{
			writer.WriteLine("{0}: {1}", "Content-Type", "application/http");
			writer.WriteLine("{0}: {1}", "Content-Transfer-Encoding", "binary");
			writer.WriteLine();
		}

		/// <summary>
		/// Writes the preamble for a change set (e.g., the content-type header).
		/// </summary>
		/// <param name="writer">Writer to write to.</param>
		/// <param name="changeSetBoundary">The boundary string to use for the change set.</param>
		// Token: 0x06001457 RID: 5207 RVA: 0x0004C05C File Offset: 0x0004A25C
		internal static void WriteChangeSetPreamble(TextWriter writer, string changeSetBoundary)
		{
			string text = ODataBatchWriterUtils.CreateMultipartMixedContentType(changeSetBoundary);
			writer.WriteLine("{0}: {1}", "Content-Type", text);
			writer.WriteLine();
		}
	}
}
