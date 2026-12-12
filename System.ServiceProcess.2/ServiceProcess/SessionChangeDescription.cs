using System;

namespace System.ServiceProcess
{
	/// <summary>Identifies the reason for a Terminal Services session change.</summary>
	// Token: 0x0200001D RID: 29
	public struct SessionChangeDescription
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x00005FAF File Offset: 0x000041AF
		internal SessionChangeDescription(SessionChangeReason reason, int id)
		{
			this._reason = reason;
			this._id = id;
		}

		/// <summary>Gets the reason for the session change.</summary>
		/// <returns>One of the <see cref="T:System.ServiceProcess.SessionChangeReason" /> values.</returns>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00005FBF File Offset: 0x000041BF
		public SessionChangeReason Reason
		{
			get
			{
				return this._reason;
			}
		}

		/// <summary>Gets the session ID for the associated session.</summary>
		/// <returns>The session ID for the associated session.</returns>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00005FC7 File Offset: 0x000041C7
		public int SessionId
		{
			get
			{
				return this._id;
			}
		}

		/// <summary>Determines whether the specified object is equal to the current session change description.</summary>
		/// <param name="obj">The object to compare to the current <see cref="T:System.ServiceProcess.SessionChangeDescription" /> structure.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is equal to the current <see cref="T:System.ServiceProcess.SessionChangeDescription" /> structure; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000DC RID: 220 RVA: 0x00005FCF File Offset: 0x000041CF
		public override bool Equals(object obj)
		{
			return obj != null && obj is SessionChangeDescription && this.Equals((SessionChangeDescription)obj);
		}

		/// <summary>Gets a hash code for the current session change description.</summary>
		/// <returns>A hash code for the current session change description.</returns>
		// Token: 0x060000DD RID: 221 RVA: 0x00005FEA File Offset: 0x000041EA
		public override int GetHashCode()
		{
			return (int)(this._reason ^ (SessionChangeReason)this._id);
		}

		/// <summary>Determines whether the specified session change description is equal to the current session change description.</summary>
		/// <param name="changeDescription">The <see cref="T:System.ServiceProcess.SessionChangeDescription" /> structure to compare to the current <see cref="T:System.ServiceProcess.SessionChangeDescription" /> structure.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="changeDescription" /> is equal to the current <see cref="T:System.ServiceProcess.SessionChangeDescription" /> structure; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000DE RID: 222 RVA: 0x00005FF9 File Offset: 0x000041F9
		public bool Equals(SessionChangeDescription changeDescription)
		{
			return this._reason == changeDescription._reason && this._id == changeDescription._id;
		}

		/// <summary>Returns a value indicating whether two <see cref="T:System.ServiceProcess.SessionChangeDescription" /> structures are equal.</summary>
		/// <param name="a">A <see cref="T:System.ServiceProcess.SessionChangeDescription" /> structure.</param>
		/// <param name="b">A <see cref="T:System.ServiceProcess.SessionChangeDescription" /> structure.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> and <paramref name="b" /> are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000DF RID: 223 RVA: 0x00006019 File Offset: 0x00004219
		public static bool operator ==(SessionChangeDescription a, SessionChangeDescription b)
		{
			return a.Equals(b);
		}

		/// <summary>Returns a value indicating whether two <see cref="T:System.ServiceProcess.SessionChangeDescription" /> structures are not equal.</summary>
		/// <param name="a">A <see cref="T:System.ServiceProcess.SessionChangeDescription" /> structure.</param>
		/// <param name="b">A <see cref="T:System.ServiceProcess.SessionChangeDescription" /> structure.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> and <paramref name="b" /> are not equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000E0 RID: 224 RVA: 0x00006023 File Offset: 0x00004223
		public static bool operator !=(SessionChangeDescription a, SessionChangeDescription b)
		{
			return !a.Equals(b);
		}

		// Token: 0x040001BE RID: 446
		private SessionChangeReason _reason;

		// Token: 0x040001BF RID: 447
		private int _id;
	}
}
