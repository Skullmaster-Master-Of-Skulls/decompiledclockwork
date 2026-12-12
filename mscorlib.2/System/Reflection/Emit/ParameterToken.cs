using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	/// <summary>The <see langword="ParameterToken" /> struct is an opaque representation of the token returned by the metadata to represent a parameter.</summary>
	// Token: 0x0200062F RID: 1583
	[ComVisible(true)]
	[Serializable]
	public struct ParameterToken
	{
		// Token: 0x06004BA0 RID: 19360 RVA: 0x001124C8 File Offset: 0x001106C8
		internal ParameterToken(int tkParam)
		{
			this.m_tkParameter = tkParam;
		}

		/// <summary>Retrieves the metadata token for this parameter.</summary>
		/// <returns>Read-only. Retrieves the metadata token for this parameter.</returns>
		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x06004BA1 RID: 19361 RVA: 0x001124D1 File Offset: 0x001106D1
		public int Token
		{
			get
			{
				return this.m_tkParameter;
			}
		}

		/// <summary>Generates the hash code for this parameter.</summary>
		/// <returns>The hash code for this parameter.</returns>
		// Token: 0x06004BA2 RID: 19362 RVA: 0x001124D9 File Offset: 0x001106D9
		public override int GetHashCode()
		{
			return this.m_tkParameter;
		}

		/// <summary>Checks if the given object is an instance of <see langword="ParameterToken" /> and is equal to this instance.</summary>
		/// <param name="obj">The object to compare to this object.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see langword="ParameterToken" /> and equals the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004BA3 RID: 19363 RVA: 0x001124E1 File Offset: 0x001106E1
		public override bool Equals(object obj)
		{
			return obj is ParameterToken && this.Equals((ParameterToken)obj);
		}

		/// <summary>Indicates whether the current instance is equal to the specified <see cref="T:System.Reflection.Emit.ParameterToken" />.</summary>
		/// <param name="obj">The <see cref="T:System.Reflection.Emit.ParameterToken" /> to compare to the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if the value of <paramref name="obj" /> is equal to the value of the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004BA4 RID: 19364 RVA: 0x001124F9 File Offset: 0x001106F9
		public bool Equals(ParameterToken obj)
		{
			return obj.m_tkParameter == this.m_tkParameter;
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.ParameterToken" /> structures are equal.</summary>
		/// <param name="a">The <see cref="T:System.Reflection.Emit.ParameterToken" /> to compare to <paramref name="b" />.</param>
		/// <param name="b">The <see cref="T:System.Reflection.Emit.ParameterToken" /> to compare to <paramref name="a" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> is equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004BA5 RID: 19365 RVA: 0x00112509 File Offset: 0x00110709
		public static bool operator ==(ParameterToken a, ParameterToken b)
		{
			return a.Equals(b);
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.ParameterToken" /> structures are not equal.</summary>
		/// <param name="a">The <see cref="T:System.Reflection.Emit.ParameterToken" /> to compare to <paramref name="b" />.</param>
		/// <param name="b">The <see cref="T:System.Reflection.Emit.ParameterToken" /> to compare to <paramref name="a" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> is not equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004BA6 RID: 19366 RVA: 0x00112513 File Offset: 0x00110713
		public static bool operator !=(ParameterToken a, ParameterToken b)
		{
			return !(a == b);
		}

		/// <summary>The default <see langword="ParameterToken" /> with <see cref="P:System.Reflection.Emit.ParameterToken.Token" /> value 0.</summary>
		// Token: 0x040020D4 RID: 8404
		public static readonly ParameterToken Empty;

		// Token: 0x040020D5 RID: 8405
		internal int m_tkParameter;
	}
}
