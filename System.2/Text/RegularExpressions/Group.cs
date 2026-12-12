using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the results from a single capturing group.</summary>
	// Token: 0x02000696 RID: 1686
	[global::__DynamicallyInvokable]
	[Serializable]
	public class Group : Capture
	{
		// Token: 0x06003EAD RID: 16045 RVA: 0x00104C83 File Offset: 0x00102E83
		internal Group(string text, int[] caps, int capcount, string name)
			: base(text, (capcount == 0) ? 0 : caps[(capcount - 1) * 2], (capcount == 0) ? 0 : caps[capcount * 2 - 1])
		{
			this._caps = caps;
			this._capcount = capcount;
			this._name = name;
		}

		/// <summary>Gets a value indicating whether the match is successful.</summary>
		/// <returns>
		///   <see langword="true" /> if the match is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06003EAE RID: 16046 RVA: 0x00104CBC File Offset: 0x00102EBC
		[global::__DynamicallyInvokable]
		public bool Success
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this._capcount != 0;
			}
		}

		/// <summary>Returns the name of the capturing group represented by the current instance.</summary>
		/// <returns>The name of the capturing group represented by the current instance.</returns>
		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06003EAF RID: 16047 RVA: 0x00104CC7 File Offset: 0x00102EC7
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Gets a collection of all the captures matched by the capturing group, in innermost-leftmost-first order (or innermost-rightmost-first order if the regular expression is modified with the <see cref="F:System.Text.RegularExpressions.RegexOptions.RightToLeft" /> option). The collection may have zero or more items.</summary>
		/// <returns>The collection of substrings matched by the group.</returns>
		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06003EB0 RID: 16048 RVA: 0x00104CCF File Offset: 0x00102ECF
		[global::__DynamicallyInvokable]
		public CaptureCollection Captures
		{
			[global::__DynamicallyInvokable]
			get
			{
				if (this._capcoll == null)
				{
					this._capcoll = new CaptureCollection(this);
				}
				return this._capcoll;
			}
		}

		/// <summary>Returns a <see langword="Group" /> object equivalent to the one supplied that is safe to share between multiple threads.</summary>
		/// <param name="inner">The input <see cref="T:System.Text.RegularExpressions.Group" /> object.</param>
		/// <returns>A regular expression <see langword="Group" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="inner" /> is <see langword="null" />.</exception>
		// Token: 0x06003EB1 RID: 16049 RVA: 0x00104CEC File Offset: 0x00102EEC
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public static Group Synchronized(Group inner)
		{
			if (inner == null)
			{
				throw new ArgumentNullException("inner");
			}
			CaptureCollection captures = inner.Captures;
			if (inner._capcount > 0)
			{
				Capture capture = captures[0];
			}
			return inner;
		}

		// Token: 0x04002DBB RID: 11707
		internal static Group _emptygroup = new Group(string.Empty, new int[0], 0, string.Empty);

		// Token: 0x04002DBC RID: 11708
		internal int[] _caps;

		// Token: 0x04002DBD RID: 11709
		internal int _capcount;

		// Token: 0x04002DBE RID: 11710
		internal CaptureCollection _capcoll;

		// Token: 0x04002DBF RID: 11711
		[OptionalField]
		internal string _name;
	}
}
