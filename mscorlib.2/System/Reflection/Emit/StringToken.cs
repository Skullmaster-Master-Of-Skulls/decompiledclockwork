using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	/// <summary>Represents a token that represents a string.</summary>
	// Token: 0x02000634 RID: 1588
	[ComVisible(true)]
	[Serializable]
	public struct StringToken
	{
		// Token: 0x06004C12 RID: 19474 RVA: 0x00113B2C File Offset: 0x00111D2C
		internal StringToken(int str)
		{
			this.m_string = str;
		}

		/// <summary>Retrieves the metadata token for this string.</summary>
		/// <returns>Read-only. Retrieves the metadata token of this string.</returns>
		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06004C13 RID: 19475 RVA: 0x00113B35 File Offset: 0x00111D35
		public int Token
		{
			get
			{
				return this.m_string;
			}
		}

		/// <summary>Returns the hash code for this string.</summary>
		/// <returns>The underlying string token.</returns>
		// Token: 0x06004C14 RID: 19476 RVA: 0x00113B3D File Offset: 0x00111D3D
		public override int GetHashCode()
		{
			return this.m_string;
		}

		/// <summary>Checks if the given object is an instance of <see langword="StringToken" /> and is equal to this instance.</summary>
		/// <param name="obj">The object to compare with this <see langword="StringToken" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see langword="StringToken" /> and is equal to this object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004C15 RID: 19477 RVA: 0x00113B45 File Offset: 0x00111D45
		public override bool Equals(object obj)
		{
			return obj is StringToken && this.Equals((StringToken)obj);
		}

		/// <summary>Indicates whether the current instance is equal to the specified <see cref="T:System.Reflection.Emit.StringToken" />.</summary>
		/// <param name="obj">The <see cref="T:System.Reflection.Emit.StringToken" /> to compare to the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if the value of <paramref name="obj" /> is equal to the value of the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004C16 RID: 19478 RVA: 0x00113B5D File Offset: 0x00111D5D
		public bool Equals(StringToken obj)
		{
			return obj.m_string == this.m_string;
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.StringToken" /> structures are equal.</summary>
		/// <param name="a">The <see cref="T:System.Reflection.Emit.StringToken" /> to compare to <paramref name="b" />.</param>
		/// <param name="b">The <see cref="T:System.Reflection.Emit.StringToken" /> to compare to <paramref name="a" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> is equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004C17 RID: 19479 RVA: 0x00113B6D File Offset: 0x00111D6D
		public static bool operator ==(StringToken a, StringToken b)
		{
			return a.Equals(b);
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.StringToken" /> structures are not equal.</summary>
		/// <param name="a">The <see cref="T:System.Reflection.Emit.StringToken" /> to compare to <paramref name="b" />.</param>
		/// <param name="b">The <see cref="T:System.Reflection.Emit.StringToken" /> to compare to <paramref name="a" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> is not equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004C18 RID: 19480 RVA: 0x00113B77 File Offset: 0x00111D77
		public static bool operator !=(StringToken a, StringToken b)
		{
			return !(a == b);
		}

		// Token: 0x040020EC RID: 8428
		internal int m_string;
	}
}
