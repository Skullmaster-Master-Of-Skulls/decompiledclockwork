using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace iTextSharp.text.pdf
{
	/// This class takes any PDF and returns exactly the same but
	/// encrypted. All the content, links, outlines, etc, are kept.
	/// It is also possible to change the info dictionary.
	// Token: 0x02000052 RID: 82
	public sealed class PdfEncryptor
	{
		// Token: 0x06000244 RID: 580 RVA: 0x0000B55C File Offset: 0x0000A55C
		private PdfEncryptor()
		{
		}

		/// Entry point to encrypt a PDF document. The encryption parameters are the same as in
		/// <code>PdfWriter</code>. The userPassword and the
		///  ownerPassword can be null or have zero length. In this case the ownerPassword
		///  is replaced by a random string. The open permissions for the document can be
		///  AllowPrinting, AllowModifyContents, AllowCopy, AllowModifyAnnotations,
		///  AllowFillIn, AllowScreenReaders, AllowAssembly and AllowDegradedPrinting.
		///  The permissions can be combined by ORing them.
		/// @param reader the read PDF
		/// @param os the output destination
		/// @param userPassword the user password. Can be null or empty
		/// @param ownerPassword the owner password. Can be null or empty
		/// @param permissions the user permissions
		/// @param strength128Bits <code>true</code> for 128 bit key length, <code>false</code> for 40 bit key length
		/// @throws DocumentException on error
		/// @throws IOException on error 
		// Token: 0x06000245 RID: 581 RVA: 0x0000B564 File Offset: 0x0000A564
		public static void Encrypt(PdfReader reader, Stream os, byte[] userPassword, byte[] ownerPassword, int permissions, bool strength128Bits)
		{
			PdfStamper pdfStamper = new PdfStamper(reader, os);
			pdfStamper.SetEncryption(userPassword, ownerPassword, permissions, strength128Bits);
			pdfStamper.Close();
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000B58C File Offset: 0x0000A58C
		public static void Encrypt(PdfReader reader, Stream os, byte[] userPassword, byte[] ownerPassword, int permissions, bool strength128Bits, Dictionary<string, string> newInfo)
		{
			PdfStamper pdfStamper = new PdfStamper(reader, os);
			pdfStamper.SetEncryption(userPassword, ownerPassword, permissions, strength128Bits);
			pdfStamper.MoreInfo = newInfo;
			pdfStamper.Close();
		}

		/// Entry point to encrypt a PDF document. The encryption parameters are the same as in
		/// <code>PdfWriter</code>. The userPassword and the
		///  ownerPassword can be null or have zero length. In this case the ownerPassword
		///  is replaced by a random string. The open permissions for the document can be
		///  AllowPrinting, AllowModifyContents, AllowCopy, AllowModifyAnnotations,
		///  AllowFillIn, AllowScreenReaders, AllowAssembly and AllowDegradedPrinting.
		///  The permissions can be combined by ORing them.
		/// @param reader the read PDF
		/// @param os the output destination
		/// @param strength <code>true</code> for 128 bit key length, <code>false</code> for 40 bit key length
		/// @param userPassword the user password. Can be null or empty
		/// @param ownerPassword the owner password. Can be null or empty
		/// @param permissions the user permissions
		/// @throws DocumentException on error
		/// @throws IOException on error 
		// Token: 0x06000247 RID: 583 RVA: 0x0000B5BC File Offset: 0x0000A5BC
		public static void Encrypt(PdfReader reader, Stream os, bool strength, string userPassword, string ownerPassword, int permissions)
		{
			PdfStamper pdfStamper = new PdfStamper(reader, os);
			pdfStamper.SetEncryption(strength, userPassword, ownerPassword, permissions);
			pdfStamper.Close();
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000B5E4 File Offset: 0x0000A5E4
		public static void Encrypt(PdfReader reader, Stream os, bool strength, string userPassword, string ownerPassword, int permissions, Dictionary<string, string> newInfo)
		{
			PdfStamper pdfStamper = new PdfStamper(reader, os);
			pdfStamper.SetEncryption(strength, userPassword, ownerPassword, permissions);
			pdfStamper.MoreInfo = newInfo;
			pdfStamper.Close();
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000B614 File Offset: 0x0000A614
		public static void Encrypt(PdfReader reader, Stream os, int type, string userPassword, string ownerPassword, int permissions, Dictionary<string, string> newInfo)
		{
			PdfStamper pdfStamper = new PdfStamper(reader, os);
			pdfStamper.SetEncryption(type, userPassword, ownerPassword, permissions);
			pdfStamper.MoreInfo = newInfo;
			pdfStamper.Close();
		}

		/// Entry point to encrypt a PDF document. The encryption parameters are the same as in
		/// <code>PdfWriter</code>. The userPassword and the
		///  ownerPassword can be null or have zero length. In this case the ownerPassword
		///  is replaced by a random string. The open permissions for the document can be
		///  AllowPrinting, AllowModifyContents, AllowCopy, AllowModifyAnnotations,
		///  AllowFillIn, AllowScreenReaders, AllowAssembly and AllowDegradedPrinting.
		///  The permissions can be combined by ORing them.
		/// @param reader the read PDF
		/// @param os the output destination
		/// @param type the type of encryption. It can be one of STANDARD_ENCRYPTION_40, STANDARD_ENCRYPTION_128 or ENCRYPTION_AES128.
		/// Optionally DO_NOT_ENCRYPT_METADATA can be ored to output the metadata in cleartext
		/// @param userPassword the user password. Can be null or empty
		/// @param ownerPassword the owner password. Can be null or empty
		/// @param permissions the user permissions
		/// values delete the key in the original info dictionary
		/// @throws DocumentException on error
		/// @throws IOException on error
		// Token: 0x0600024A RID: 586 RVA: 0x0000B644 File Offset: 0x0000A644
		public static void Encrypt(PdfReader reader, Stream os, int type, string userPassword, string ownerPassword, int permissions)
		{
			PdfStamper pdfStamper = new PdfStamper(reader, os);
			pdfStamper.SetEncryption(type, userPassword, ownerPassword, permissions);
			pdfStamper.Close();
		}

		/// Give you a verbose analysis of the permissions.
		/// @param permissions the permissions value of a PDF file
		/// @return a String that explains the meaning of the permissions value
		// Token: 0x0600024B RID: 587 RVA: 0x0000B66C File Offset: 0x0000A66C
		public static string GetPermissionsVerbose(int permissions)
		{
			StringBuilder stringBuilder = new StringBuilder("Allowed:");
			if ((2052 & permissions) == 2052)
			{
				stringBuilder.Append(" Printing");
			}
			if ((8 & permissions) == 8)
			{
				stringBuilder.Append(" Modify contents");
			}
			if ((16 & permissions) == 16)
			{
				stringBuilder.Append(" Copy");
			}
			if ((32 & permissions) == 32)
			{
				stringBuilder.Append(" Modify annotations");
			}
			if ((256 & permissions) == 256)
			{
				stringBuilder.Append(" Fill in");
			}
			if ((512 & permissions) == 512)
			{
				stringBuilder.Append(" Screen readers");
			}
			if ((1024 & permissions) == 1024)
			{
				stringBuilder.Append(" Assembly");
			}
			if ((4 & permissions) == 4)
			{
				stringBuilder.Append(" Degraded printing");
			}
			return stringBuilder.ToString();
		}

		/// Tells you if printing is allowed.
		/// @param permissions the permissions value of a PDF file
		/// @return  true if printing is allowed
		///
		/// @since 2.0.7
		// Token: 0x0600024C RID: 588 RVA: 0x0000B73E File Offset: 0x0000A73E
		public static bool IsPrintingAllowed(int permissions)
		{
			return (2052 & permissions) == 2052;
		}

		/// Tells you if modifying content is allowed.
		/// @param permissions the permissions value of a PDF file
		/// @return  true if modifying content is allowed
		///
		/// @since 2.0.7
		// Token: 0x0600024D RID: 589 RVA: 0x0000B74E File Offset: 0x0000A74E
		public static bool IsModifyContentsAllowed(int permissions)
		{
			return (8 & permissions) == 8;
		}

		/// Tells you if copying is allowed.
		/// @param permissions the permissions value of a PDF file
		/// @return  true if copying is allowed
		///
		/// @since 2.0.7
		// Token: 0x0600024E RID: 590 RVA: 0x0000B756 File Offset: 0x0000A756
		public static bool IsCopyAllowed(int permissions)
		{
			return (16 & permissions) == 16;
		}

		/// Tells you if modifying annotations is allowed.
		/// @param permissions the permissions value of a PDF file
		/// @return  true if modifying annotations is allowed
		///
		/// @since 2.0.7
		// Token: 0x0600024F RID: 591 RVA: 0x0000B760 File Offset: 0x0000A760
		public static bool IsModifyAnnotationsAllowed(int permissions)
		{
			return (32 & permissions) == 32;
		}

		/// Tells you if filling in fields is allowed.
		/// @param permissions the permissions value of a PDF file
		/// @return  true if filling in fields is allowed
		///
		/// @since 2.0.7
		// Token: 0x06000250 RID: 592 RVA: 0x0000B76A File Offset: 0x0000A76A
		public static bool IsFillInAllowed(int permissions)
		{
			return (256 & permissions) == 256;
		}

		/// Tells you if repurposing for screenreaders is allowed.
		/// @param permissions the permissions value of a PDF file
		/// @return  true if repurposing for screenreaders is allowed
		///
		/// @since 2.0.7
		// Token: 0x06000251 RID: 593 RVA: 0x0000B77A File Offset: 0x0000A77A
		public static bool IsScreenReadersAllowed(int permissions)
		{
			return (512 & permissions) == 512;
		}

		/// Tells you if document assembly is allowed.
		/// @param permissions the permissions value of a PDF file
		/// @return  true if document assembly is allowed
		///
		/// @since 2.0.7
		// Token: 0x06000252 RID: 594 RVA: 0x0000B78A File Offset: 0x0000A78A
		public static bool IsAssemblyAllowed(int permissions)
		{
			return (1024 & permissions) == 1024;
		}

		/// Tells you if degraded printing is allowed.
		/// @param permissions the permissions value of a PDF file
		/// @return  true if degraded printing is allowed
		///
		/// @since 2.0.7
		// Token: 0x06000253 RID: 595 RVA: 0x0000B79A File Offset: 0x0000A79A
		public static bool IsDegradedPrintingAllowed(int permissions)
		{
			return (4 & permissions) == 4;
		}
	}
}
