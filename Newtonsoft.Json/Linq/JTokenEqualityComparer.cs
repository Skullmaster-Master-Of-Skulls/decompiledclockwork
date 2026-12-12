using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq
{
	/// <summary>
	/// Compares tokens to determine whether they are equal.
	/// </summary>
	// Token: 0x020000BA RID: 186
	public class JTokenEqualityComparer : IEqualityComparer<JToken>
	{
		/// <summary>
		/// Determines whether the specified objects are equal.
		/// </summary>
		/// <param name="x">The first object of type <see cref="T:Newtonsoft.Json.Linq.JToken" /> to compare.</param>
		/// <param name="y">The second object of type <see cref="T:Newtonsoft.Json.Linq.JToken" /> to compare.</param>
		/// <returns>
		/// <c>true</c> if the specified objects are equal; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000B0E RID: 2830 RVA: 0x0002C5EE File Offset: 0x0002A7EE
		public bool Equals(JToken x, JToken y)
		{
			return JToken.DeepEquals(x, y);
		}

		/// <summary>
		/// Returns a hash code for the specified object.
		/// </summary>
		/// <param name="obj">The <see cref="T:System.Object" /> for which a hash code is to be returned.</param>
		/// <returns>A hash code for the specified object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The type of <paramref name="obj" /> is a reference type and <paramref name="obj" /> is <c>null</c>.</exception>
		// Token: 0x06000B0F RID: 2831 RVA: 0x0002C5F7 File Offset: 0x0002A7F7
		public int GetHashCode(JToken obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.GetDeepHashCode();
		}
	}
}
