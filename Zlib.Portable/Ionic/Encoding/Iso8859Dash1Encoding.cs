using System;
using System.Text;

namespace Ionic.Encoding
{
	/// <summary>
	/// Provides a text encoder for the iso-8859-1 encoding, aka Latin1 encoding,
	/// for platforms that do not support it, for example on Silverlight or some
	/// Compact Framework platforms.
	/// </summary>
	// Token: 0x02000003 RID: 3
	public class Iso8859Dash1Encoding : Encoding
	{
		/// <summary>
		/// Gets the name registered with the
		/// Internet Assigned Numbers Authority (IANA) for the current encoding.
		/// </summary>
		/// <returns>
		/// Always returns "iso-8859-1".
		/// </returns>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000021EA File Offset: 0x000003EA
		public override string WebName
		{
			get
			{
				return "iso-8859-1";
			}
		}

		/// <summary>
		/// Encodes a set of characters from a character array into
		/// a byte array.
		/// </summary>
		/// <returns>
		/// The actual number of bytes written into <paramref name="bytes" />.
		/// </returns>
		/// <param name="chars">The character array containing the set of characters to encode.
		/// </param><param name="start">The index of the first character to encode.
		/// </param><param name="count">The number of characters to encode.
		/// </param><param name="bytes">The byte array to contain the resulting sequence of bytes.
		/// </param><param name="byteIndex">The index at which to start writing the resulting sequence of bytes.
		/// </param>
		// Token: 0x06000006 RID: 6 RVA: 0x000021F4 File Offset: 0x000003F4
		public override int GetBytes(char[] chars, int start, int count, byte[] bytes, int byteIndex)
		{
			if (chars == null)
			{
				throw new ArgumentNullException("chars", "null array");
			}
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes", "null array");
			}
			if (start < 0)
			{
				throw new ArgumentOutOfRangeException("start");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("charCount");
			}
			if (chars.Length - start < count)
			{
				throw new ArgumentOutOfRangeException("chars");
			}
			if (byteIndex < 0 || byteIndex > bytes.Length)
			{
				throw new ArgumentOutOfRangeException("byteIndex");
			}
			for (int i = 0; i < count; i++)
			{
				char c = chars[start + i];
				if (c >= 'ÿ')
				{
					bytes[byteIndex + i] = 63;
				}
				else
				{
					bytes[byteIndex + i] = (byte)c;
				}
			}
			return count;
		}

		/// <summary>
		/// Decodes a sequence of bytes from the specified byte array into the specified character array.
		/// </summary>
		/// <returns>
		/// The actual number of characters written into <paramref name="chars" />.
		/// </returns>
		/// <param name="bytes">The byte array containing the sequence of bytes to decode.
		/// </param><param name="start">The index of the first byte to decode.
		/// </param><param name="count">The number of bytes to decode.
		/// </param><param name="chars">The character array to contain the resulting set of characters.
		/// </param><param name="charIndex">The index at which to start writing the resulting set of characters.
		/// </param>
		// Token: 0x06000007 RID: 7 RVA: 0x000022A0 File Offset: 0x000004A0
		public override int GetChars(byte[] bytes, int start, int count, char[] chars, int charIndex)
		{
			if (chars == null)
			{
				throw new ArgumentNullException("chars", "null array");
			}
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes", "null array");
			}
			if (start < 0)
			{
				throw new ArgumentOutOfRangeException("start");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("charCount");
			}
			if (bytes.Length - start < count)
			{
				throw new ArgumentOutOfRangeException("bytes");
			}
			if (charIndex < 0 || charIndex > chars.Length)
			{
				throw new ArgumentOutOfRangeException("charIndex");
			}
			for (int i = 0; i < count; i++)
			{
				chars[charIndex + i] = (char)bytes[i + start];
			}
			return count;
		}

		/// <summary>
		/// Calculates the number of bytes produced by encoding a set of characters
		/// from the specified character array.
		/// </summary>
		/// <returns>
		/// The number of bytes produced by encoding the specified characters. This class
		/// alwas returns the value of <paramref name="count" />.
		/// </returns>
		// Token: 0x06000008 RID: 8 RVA: 0x00002336 File Offset: 0x00000536
		public override int GetByteCount(char[] chars, int index, int count)
		{
			return count;
		}

		/// <summary>
		/// Calculates the number of characters produced by decoding a sequence
		/// of bytes from the specified byte array.
		/// </summary>
		/// <returns>
		/// The number of characters produced by decoding the specified sequence of bytes. This class
		/// alwas returns the value of <paramref name="count" />.
		/// </returns>
		// Token: 0x06000009 RID: 9 RVA: 0x00002336 File Offset: 0x00000536
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return count;
		}

		/// <summary>
		/// Calculates the maximum number of bytes produced by encoding the specified number of characters.
		/// </summary>
		/// <returns>
		/// The maximum number of bytes produced by encoding the specified number of characters. This
		/// class alwas returns the value of <paramref name="charCount" />.
		/// </returns>
		/// <param name="charCount">The number of characters to encode.
		/// </param>
		// Token: 0x0600000A RID: 10 RVA: 0x0000233C File Offset: 0x0000053C
		public override int GetMaxByteCount(int charCount)
		{
			return charCount;
		}

		/// <summary>
		/// Calculates the maximum number of characters produced by decoding the specified number of bytes.
		/// </summary>
		/// <returns>
		/// The maximum number of characters produced by decoding the specified number of bytes. This class
		/// alwas returns the value of <paramref name="byteCount" />.
		/// </returns>
		/// <param name="byteCount">The number of bytes to decode.</param>
		// Token: 0x0600000B RID: 11 RVA: 0x0000233C File Offset: 0x0000053C
		public override int GetMaxCharCount(int byteCount)
		{
			return byteCount;
		}

		/// <summary>
		/// Gets the number of characters that are supported by this encoding.
		/// This property returns a maximum value of 256, as the encoding class
		/// only supports single byte encodings (1 byte == 256 possible values).
		/// </summary>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002342 File Offset: 0x00000542
		public static int CharacterCount
		{
			get
			{
				return 256;
			}
		}
	}
}
