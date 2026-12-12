using System;
using System.Collections.Generic;
using System.Globalization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000036 RID: 54
	internal class BidirectionalDictionary<TFirst, TSecond>
	{
		// Token: 0x060003FF RID: 1023 RVA: 0x0001006C File Offset: 0x0000E26C
		public BidirectionalDictionary()
			: this(EqualityComparer<TFirst>.Default, EqualityComparer<TSecond>.Default)
		{
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0001007E File Offset: 0x0000E27E
		public BidirectionalDictionary(IEqualityComparer<TFirst> firstEqualityComparer, IEqualityComparer<TSecond> secondEqualityComparer)
			: this(firstEqualityComparer, secondEqualityComparer, "Duplicate item already exists for '{0}'.", "Duplicate item already exists for '{0}'.")
		{
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00010092 File Offset: 0x0000E292
		public BidirectionalDictionary(IEqualityComparer<TFirst> firstEqualityComparer, IEqualityComparer<TSecond> secondEqualityComparer, string duplicateFirstErrorMessage, string duplicateSecondErrorMessage)
		{
			this._firstToSecond = new Dictionary<TFirst, TSecond>(firstEqualityComparer);
			this._secondToFirst = new Dictionary<TSecond, TFirst>(secondEqualityComparer);
			this._duplicateFirstErrorMessage = duplicateFirstErrorMessage;
			this._duplicateSecondErrorMessage = duplicateSecondErrorMessage;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x000100C4 File Offset: 0x0000E2C4
		public void Set(TFirst first, TSecond second)
		{
			TSecond tsecond;
			if (this._firstToSecond.TryGetValue(first, out tsecond) && !tsecond.Equals(second))
			{
				throw new ArgumentException(this._duplicateFirstErrorMessage.FormatWith(CultureInfo.InvariantCulture, first));
			}
			TFirst tfirst;
			if (this._secondToFirst.TryGetValue(second, out tfirst) && !tfirst.Equals(first))
			{
				throw new ArgumentException(this._duplicateSecondErrorMessage.FormatWith(CultureInfo.InvariantCulture, second));
			}
			this._firstToSecond.Add(first, second);
			this._secondToFirst.Add(second, first);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0001016D File Offset: 0x0000E36D
		public bool TryGetByFirst(TFirst first, out TSecond second)
		{
			return this._firstToSecond.TryGetValue(first, out second);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001017C File Offset: 0x0000E37C
		public bool TryGetBySecond(TSecond second, out TFirst first)
		{
			return this._secondToFirst.TryGetValue(second, out first);
		}

		// Token: 0x04000144 RID: 324
		private readonly IDictionary<TFirst, TSecond> _firstToSecond;

		// Token: 0x04000145 RID: 325
		private readonly IDictionary<TSecond, TFirst> _secondToFirst;

		// Token: 0x04000146 RID: 326
		private readonly string _duplicateFirstErrorMessage;

		// Token: 0x04000147 RID: 327
		private readonly string _duplicateSecondErrorMessage;
	}
}
