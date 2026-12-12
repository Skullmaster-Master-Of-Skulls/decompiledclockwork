using System;
using System.Security.Permissions;

namespace System.Web.Caching
{
	/// <summary>Represents part of an output-cache entry that is stored in memory.</summary>
	// Token: 0x02000884 RID: 2180
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Unrestricted)]
	[Serializable]
	public class MemoryResponseElement : ResponseElement
	{
		/// <summary>Gets an array that contains all or part of an output-cache response.</summary>
		/// <returns>An array of byte objects.</returns>
		// Token: 0x17001CB6 RID: 7350
		// (get) Token: 0x06006696 RID: 26262 RVA: 0x001693BC File Offset: 0x001675BC
		public byte[] Buffer
		{
			get
			{
				return this._buffer;
			}
		}

		/// <summary>Gets the size of the array that is referenced by the <see cref="P:System.Web.Caching.MemoryResponseElement.Buffer" /> property.</summary>
		/// <returns>The size of the array.</returns>
		// Token: 0x17001CB7 RID: 7351
		// (get) Token: 0x06006697 RID: 26263 RVA: 0x001693C4 File Offset: 0x001675C4
		public long Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x06006698 RID: 26264 RVA: 0x0016931A File Offset: 0x0016751A
		private MemoryResponseElement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.MemoryResponseElement" /> class.</summary>
		/// <param name="buffer">An array of bytes that contains a part of an output-cache response. </param>
		/// <param name="length">The size of the array in <paramref name="buffer" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="buffer" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="length" /> is less than zero or greater than the size of <paramref name="buffer" />.</exception>
		// Token: 0x06006699 RID: 26265 RVA: 0x001693CC File Offset: 0x001675CC
		public MemoryResponseElement(byte[] buffer, long length)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (length < 0L || length > (long)buffer.Length)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			this._buffer = buffer;
			this._length = length;
		}

		// Token: 0x040034E8 RID: 13544
		private byte[] _buffer;

		// Token: 0x040034E9 RID: 13545
		private long _length;
	}
}
