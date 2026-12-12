using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	/// <summary>Represents the <see langword="Token" /> returned by the metadata to represent an event.</summary>
	// Token: 0x0200060D RID: 1549
	[ComVisible(true)]
	[Serializable]
	public struct EventToken
	{
		// Token: 0x06004948 RID: 18760 RVA: 0x00108A75 File Offset: 0x00106C75
		internal EventToken(int str)
		{
			this.m_event = str;
		}

		/// <summary>Retrieves the metadata token for this event.</summary>
		/// <returns>Read-only. Retrieves the metadata token for this event.</returns>
		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06004949 RID: 18761 RVA: 0x00108A7E File Offset: 0x00106C7E
		public int Token
		{
			get
			{
				return this.m_event;
			}
		}

		/// <summary>Generates the hash code for this event.</summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x0600494A RID: 18762 RVA: 0x00108A86 File Offset: 0x00106C86
		public override int GetHashCode()
		{
			return this.m_event;
		}

		/// <summary>Checks if the given object is an instance of <see langword="EventToken" /> and is equal to this instance.</summary>
		/// <param name="obj">The object to be compared with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see langword="EventToken" /> and equals the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600494B RID: 18763 RVA: 0x00108A8E File Offset: 0x00106C8E
		public override bool Equals(object obj)
		{
			return obj is EventToken && this.Equals((EventToken)obj);
		}

		/// <summary>Indicates whether the current instance is equal to the specified <see cref="T:System.Reflection.Emit.EventToken" />.</summary>
		/// <param name="obj">The <see cref="T:System.Reflection.Emit.EventToken" /> to compare to the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if the value of <paramref name="obj" /> is equal to the value of the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600494C RID: 18764 RVA: 0x00108AA6 File Offset: 0x00106CA6
		public bool Equals(EventToken obj)
		{
			return obj.m_event == this.m_event;
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.EventToken" /> structures are equal.</summary>
		/// <param name="a">The <see cref="T:System.Reflection.Emit.EventToken" /> to compare to <paramref name="b" />.</param>
		/// <param name="b">The <see cref="T:System.Reflection.Emit.EventToken" /> to compare to <paramref name="a" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> is equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600494D RID: 18765 RVA: 0x00108AB6 File Offset: 0x00106CB6
		public static bool operator ==(EventToken a, EventToken b)
		{
			return a.Equals(b);
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.Emit.EventToken" /> structures are not equal.</summary>
		/// <param name="a">The <see cref="T:System.Reflection.Emit.EventToken" /> to compare to <paramref name="b" />.</param>
		/// <param name="b">The <see cref="T:System.Reflection.Emit.EventToken" /> to compare to <paramref name="a" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> is not equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600494E RID: 18766 RVA: 0x00108AC0 File Offset: 0x00106CC0
		public static bool operator !=(EventToken a, EventToken b)
		{
			return !(a == b);
		}

		/// <summary>The default <see langword="EventToken" /> with <see cref="P:System.Reflection.Emit.EventToken.Token" /> value 0.</summary>
		// Token: 0x04001DF8 RID: 7672
		public static readonly EventToken Empty;

		// Token: 0x04001DF9 RID: 7673
		internal int m_event;
	}
}
