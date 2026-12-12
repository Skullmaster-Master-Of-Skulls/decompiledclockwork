using System;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the results from a single successful subexpression capture.</summary>
	// Token: 0x0200068A RID: 1674
	[global::__DynamicallyInvokable]
	[Serializable]
	public class Capture
	{
		// Token: 0x06003DD1 RID: 15825 RVA: 0x000FD254 File Offset: 0x000FB454
		internal Capture(string text, int i, int l)
		{
			this._text = text;
			this._index = i;
			this._length = l;
		}

		/// <summary>The position in the original string where the first character of the captured substring is found.</summary>
		/// <returns>The zero-based starting position in the original string where the captured substring is found.</returns>
		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06003DD2 RID: 15826 RVA: 0x000FD271 File Offset: 0x000FB471
		[global::__DynamicallyInvokable]
		public int Index
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this._index;
			}
		}

		/// <summary>Gets the length of the captured substring.</summary>
		/// <returns>The length of the captured substring.</returns>
		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06003DD3 RID: 15827 RVA: 0x000FD279 File Offset: 0x000FB479
		[global::__DynamicallyInvokable]
		public int Length
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this._length;
			}
		}

		/// <summary>Gets the captured substring from the input string.</summary>
		/// <returns>The substring that is captured by the match.</returns>
		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06003DD4 RID: 15828 RVA: 0x000FD281 File Offset: 0x000FB481
		[global::__DynamicallyInvokable]
		public string Value
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this._text.Substring(this._index, this._length);
			}
		}

		/// <summary>Retrieves the captured substring from the input string by calling the <see cref="P:System.Text.RegularExpressions.Capture.Value" /> property.</summary>
		/// <returns>The substring that was captured by the match.</returns>
		// Token: 0x06003DD5 RID: 15829 RVA: 0x000FD29A File Offset: 0x000FB49A
		[global::__DynamicallyInvokable]
		public override string ToString()
		{
			return this.Value;
		}

		// Token: 0x06003DD6 RID: 15830 RVA: 0x000FD2A2 File Offset: 0x000FB4A2
		internal string GetOriginalString()
		{
			return this._text;
		}

		// Token: 0x06003DD7 RID: 15831 RVA: 0x000FD2AA File Offset: 0x000FB4AA
		internal string GetLeftSubstring()
		{
			return this._text.Substring(0, this._index);
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x000FD2BE File Offset: 0x000FB4BE
		internal string GetRightSubstring()
		{
			return this._text.Substring(this._index + this._length, this._text.Length - this._index - this._length);
		}

		// Token: 0x04002CDF RID: 11487
		internal string _text;

		// Token: 0x04002CE0 RID: 11488
		internal int _index;

		// Token: 0x04002CE1 RID: 11489
		internal int _length;
	}
}
