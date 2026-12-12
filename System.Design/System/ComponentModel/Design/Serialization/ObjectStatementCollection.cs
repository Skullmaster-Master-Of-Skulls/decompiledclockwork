using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;

namespace System.ComponentModel.Design.Serialization
{
	/// <summary>Holds a table of statements that is offered by the <see cref="T:System.ComponentModel.Design.Serialization.StatementContext" />. This class cannot be inherited.</summary>
	// Token: 0x020001EC RID: 492
	public sealed class ObjectStatementCollection : IEnumerable
	{
		// Token: 0x06001264 RID: 4708 RVA: 0x0000362F File Offset: 0x0000182F
		internal ObjectStatementCollection()
		{
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x0006A4C4 File Offset: 0x000686C4
		private void AddOwner(object statementOwner, CodeStatementCollection statements)
		{
			if (this._table == null)
			{
				this._table = new List<ObjectStatementCollection.TableEntry>();
			}
			else
			{
				int i = 0;
				while (i < this._table.Count)
				{
					if (this._table[i].Owner == statementOwner)
					{
						if (this._table[i].Statements != null)
						{
							throw new InvalidOperationException();
						}
						if (statements != null)
						{
							this._table[i] = new ObjectStatementCollection.TableEntry(statementOwner, statements);
						}
						return;
					}
					else
					{
						i++;
					}
				}
			}
			this._table.Add(new ObjectStatementCollection.TableEntry(statementOwner, statements));
			this._version++;
		}

		/// <summary>Gets the statement collection for the given owner.</summary>
		/// <param name="statementOwner">The owner of the statement collection.</param>
		/// <returns>The statement collection for <paramref name="statementOwner" />, or <see langword="null" /> if <paramref name="statementOwner" /> is not in the table.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="statementOwner" /> is <see langword="null" />.</exception>
		// Token: 0x17000416 RID: 1046
		public CodeStatementCollection this[object statementOwner]
		{
			get
			{
				if (statementOwner == null)
				{
					throw new ArgumentNullException("statementOwner");
				}
				if (this._table != null)
				{
					for (int i = 0; i < this._table.Count; i++)
					{
						if (this._table[i].Owner == statementOwner)
						{
							if (this._table[i].Statements == null)
							{
								this._table[i] = new ObjectStatementCollection.TableEntry(statementOwner, new CodeStatementCollection());
							}
							return this._table[i].Statements;
						}
					}
					foreach (ObjectStatementCollection.TableEntry tableEntry in this._table)
					{
						if (tableEntry.Owner == statementOwner)
						{
							return tableEntry.Statements;
						}
					}
				}
				return null;
			}
		}

		/// <summary>Determines whether the table contains the given statement owner.</summary>
		/// <param name="statementOwner">The owner of the statement collection.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="statementOwner" /> is in the table; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="statementOwner" /> is <see langword="null" />.</exception>
		// Token: 0x06001267 RID: 4711 RVA: 0x0006A640 File Offset: 0x00068840
		public bool ContainsKey(object statementOwner)
		{
			if (statementOwner == null)
			{
				throw new ArgumentNullException("statementOwner");
			}
			return this._table != null && this[statementOwner] != null;
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.ComponentModel.Design.Serialization.ObjectStatementCollection" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.ComponentModel.Design.Serialization.ObjectStatementCollection" />.</returns>
		// Token: 0x06001268 RID: 4712 RVA: 0x0006A664 File Offset: 0x00068864
		public IDictionaryEnumerator GetEnumerator()
		{
			return new ObjectStatementCollection.TableEnumerator(this);
		}

		/// <summary>Populates the statement table with a collection of statement owners.</summary>
		/// <param name="statementOwners">A collection of statement owners to add to the table.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="statementOwner" /> is <see langword="null" />.</exception>
		// Token: 0x06001269 RID: 4713 RVA: 0x0006A674 File Offset: 0x00068874
		public void Populate(ICollection statementOwners)
		{
			if (statementOwners == null)
			{
				throw new ArgumentNullException("statementOwners");
			}
			foreach (object obj in statementOwners)
			{
				this.Populate(obj);
			}
		}

		/// <summary>Populates the statement table with a statement owner.</summary>
		/// <param name="owner">The statement owner to add to the table.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="owner" /> is <see langword="null" />.</exception>
		// Token: 0x0600126A RID: 4714 RVA: 0x0006A6D4 File Offset: 0x000688D4
		public void Populate(object owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this.AddOwner(owner, null);
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.IEnumerable.GetEnumerator" /> method.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x0600126B RID: 4715 RVA: 0x0006A6EC File Offset: 0x000688EC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000A07 RID: 2567
		private List<ObjectStatementCollection.TableEntry> _table;

		// Token: 0x04000A08 RID: 2568
		private int _version;

		// Token: 0x020004AC RID: 1196
		private struct TableEntry
		{
			// Token: 0x06002BD3 RID: 11219 RVA: 0x001058B9 File Offset: 0x00103AB9
			public TableEntry(object owner, CodeStatementCollection statements)
			{
				this.Owner = owner;
				this.Statements = statements;
			}

			// Token: 0x04001E65 RID: 7781
			public object Owner;

			// Token: 0x04001E66 RID: 7782
			public CodeStatementCollection Statements;
		}

		// Token: 0x020004AD RID: 1197
		private struct TableEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x06002BD4 RID: 11220 RVA: 0x001058C9 File Offset: 0x00103AC9
			public TableEnumerator(ObjectStatementCollection table)
			{
				this._table = table;
				this._version = this._table._version;
				this._position = -1;
			}

			// Token: 0x17000944 RID: 2372
			// (get) Token: 0x06002BD5 RID: 11221 RVA: 0x001058EA File Offset: 0x00103AEA
			public object Current
			{
				get
				{
					return this.Entry;
				}
			}

			// Token: 0x17000945 RID: 2373
			// (get) Token: 0x06002BD6 RID: 11222 RVA: 0x001058F8 File Offset: 0x00103AF8
			public DictionaryEntry Entry
			{
				get
				{
					if (this._version != this._table._version)
					{
						throw new InvalidOperationException();
					}
					if (this._position < 0 || this._table._table == null || this._position >= this._table._table.Count)
					{
						throw new InvalidOperationException();
					}
					if (this._table._table[this._position].Statements == null)
					{
						this._table._table[this._position] = new ObjectStatementCollection.TableEntry(this._table._table[this._position].Owner, new CodeStatementCollection());
					}
					ObjectStatementCollection.TableEntry tableEntry = this._table._table[this._position];
					return new DictionaryEntry(tableEntry.Owner, tableEntry.Statements);
				}
			}

			// Token: 0x17000946 RID: 2374
			// (get) Token: 0x06002BD7 RID: 11223 RVA: 0x001059D4 File Offset: 0x00103BD4
			public object Key
			{
				get
				{
					return this.Entry.Key;
				}
			}

			// Token: 0x17000947 RID: 2375
			// (get) Token: 0x06002BD8 RID: 11224 RVA: 0x001059F0 File Offset: 0x00103BF0
			public object Value
			{
				get
				{
					return this.Entry.Value;
				}
			}

			// Token: 0x06002BD9 RID: 11225 RVA: 0x00105A0B File Offset: 0x00103C0B
			public bool MoveNext()
			{
				if (this._table._table != null && this._position + 1 < this._table._table.Count)
				{
					this._position++;
					return true;
				}
				return false;
			}

			// Token: 0x06002BDA RID: 11226 RVA: 0x00105A45 File Offset: 0x00103C45
			public void Reset()
			{
				this._position = -1;
			}

			// Token: 0x04001E67 RID: 7783
			private ObjectStatementCollection _table;

			// Token: 0x04001E68 RID: 7784
			private int _version;

			// Token: 0x04001E69 RID: 7785
			private int _position;
		}
	}
}
