using System;

namespace System.Spatial
{
	/// <summary>
	/// A key consisting of multiple fields
	/// </summary>
	/// <typeparam name="T1">The type of the first field.</typeparam>
	/// <typeparam name="T2">The type of the second field.</typeparam>
	// Token: 0x02000012 RID: 18
	internal class CompositeKey<T1, T2> : IEquatable<CompositeKey<T1, T2>>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Spatial.CompositeKey`2" /> class.
		/// </summary>
		/// <param name="first">The first.</param>
		/// <param name="second">The second.</param>
		// Token: 0x060000CB RID: 203 RVA: 0x00003570 File Offset: 0x00001770
		public CompositeKey(T1 first, T2 second)
		{
			this.first = first;
			this.second = second;
		}

		/// <summary>
		/// Implements the operator ==.
		/// </summary>
		/// <param name="left">The left.</param>
		/// <param name="right">The right.</param>
		/// <returns>
		/// The result of the operator.
		/// </returns>
		// Token: 0x060000CC RID: 204 RVA: 0x00003586 File Offset: 0x00001786
		public static bool operator ==(CompositeKey<T1, T2> left, CompositeKey<T1, T2> right)
		{
			return object.Equals(left, right);
		}

		/// <summary>
		/// Implements the operator !=.
		/// </summary>
		/// <param name="left">The left.</param>
		/// <param name="right">The right.</param>
		/// <returns>
		/// The result of the operator.
		/// </returns>
		// Token: 0x060000CD RID: 205 RVA: 0x0000358F File Offset: 0x0000178F
		public static bool operator !=(CompositeKey<T1, T2> left, CompositeKey<T1, T2> right)
		{
			return !object.Equals(left, right);
		}

		/// <summary>
		/// Indicates whether the current object is equal to another object of the same type.
		/// </summary>
		/// <param name="other">An object to compare with this object.</param>
		/// <returns>
		/// true if the current object is equal to the <paramref name="other" /> parameter; otherwise, false.
		/// </returns>
		// Token: 0x060000CE RID: 206 RVA: 0x0000359C File Offset: 0x0000179C
		public bool Equals(CompositeKey<T1, T2> other)
		{
			return !object.ReferenceEquals(null, other) && (object.ReferenceEquals(this, other) || (object.Equals(other.first, this.first) && object.Equals(other.second, this.second)));
		}

		/// <summary>
		/// Determines whether the specified <see cref="T:System.Object" /> is equal to this instance.
		/// </summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with this instance.</param>
		/// <returns>
		///   <c>true</c> if the specified <see cref="T:System.Object" /> is equal to this instance; otherwise, <c>false</c>.
		/// </returns>
		/// <exception cref="T:System.NullReferenceException">The <paramref name="obj" /> parameter is null.</exception>
		// Token: 0x060000CF RID: 207 RVA: 0x000035F9 File Offset: 0x000017F9
		public override bool Equals(object obj)
		{
			return this.Equals(obj as CompositeKey<T1, T2>);
		}

		/// <summary>
		/// Returns a hash code for this instance.
		/// </summary>
		/// <returns>
		/// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
		/// </returns>
		// Token: 0x060000D0 RID: 208 RVA: 0x00003608 File Offset: 0x00001808
		public override int GetHashCode()
		{
			T1 t = this.first;
			int num = t.GetHashCode() * 397;
			T2 t2 = this.second;
			return num ^ t2.GetHashCode();
		}

		/// <summary>
		/// The first field
		/// </summary>
		// Token: 0x04000013 RID: 19
		private readonly T1 first;

		/// <summary>
		/// The second field
		/// </summary>
		// Token: 0x04000014 RID: 20
		private readonly T2 second;
	}
}
