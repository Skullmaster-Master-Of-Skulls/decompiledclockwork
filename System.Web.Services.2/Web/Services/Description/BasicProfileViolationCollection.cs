using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace System.Web.Services.Description
{
	/// <summary>Contains a strongly typed collection of <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> objects.</summary>
	// Token: 0x020000A3 RID: 163
	public class BasicProfileViolationCollection : CollectionBase, IEnumerable<BasicProfileViolation>, IEnumerable
	{
		/// <summary>Gets or sets the <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> element at a specified index in the collection.</summary>
		/// <param name="index">The zero-based index in the collection.</param>
		/// <returns>A <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> object that exists at the specified index.</returns>
		// Token: 0x1700018D RID: 397
		public BasicProfileViolation this[int index]
		{
			get
			{
				return (BasicProfileViolation)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00031CC0 File Offset: 0x0002FEC0
		internal int Add(BasicProfileViolation violation)
		{
			BasicProfileViolation basicProfileViolation = (BasicProfileViolation)this.violations[violation.NormativeStatement];
			if (basicProfileViolation == null)
			{
				this.violations[violation.NormativeStatement] = violation;
				return base.List.Add(violation);
			}
			foreach (string text in violation.Elements)
			{
				basicProfileViolation.Elements.Add(text);
			}
			return this.IndexOf(basicProfileViolation);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00031D5C File Offset: 0x0002FF5C
		internal int Add(string normativeStatement)
		{
			return this.Add(new BasicProfileViolation(normativeStatement));
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00031D6A File Offset: 0x0002FF6A
		internal int Add(string normativeStatement, string element)
		{
			return this.Add(new BasicProfileViolation(normativeStatement, element));
		}

		/// <summary>Returns an enumerator that iterates through a collection of <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> objects.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.</returns>
		// Token: 0x060005CB RID: 1483 RVA: 0x00031D79 File Offset: 0x0002FF79
		IEnumerator<BasicProfileViolation> IEnumerable<BasicProfileViolation>.GetEnumerator()
		{
			return new BasicProfileViolationEnumerator(this);
		}

		/// <summary>Inserts a <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> to the collection at the specified location.</summary>
		/// <param name="index">The zero-based index in the collection at which to insert the <paramref name="violation" />.</param>
		/// <param name="violation">The <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> to insert.</param>
		// Token: 0x060005CC RID: 1484 RVA: 0x00006F53 File Offset: 0x00005153
		public void Insert(int index, BasicProfileViolation violation)
		{
			base.List.Insert(index, violation);
		}

		/// <summary>Returns the zero-based index of a specified <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> in the collection.</summary>
		/// <param name="violation">The <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> to find in the collection.</param>
		/// <returns>The zero-based index of the specified <see cref="T:System.Web.Services.Description.BasicProfileViolation" />, or -1 if the element was not found in the collection.</returns>
		// Token: 0x060005CD RID: 1485 RVA: 0x00006F62 File Offset: 0x00005162
		public int IndexOf(BasicProfileViolation violation)
		{
			return base.List.IndexOf(violation);
		}

		/// <summary>Checks whether the collection contains the specified <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> object.</summary>
		/// <param name="violation">The <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> object to locate in the collection.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> object exists in the collection; otherwise <see langword="false" />.</returns>
		// Token: 0x060005CE RID: 1486 RVA: 0x00006F70 File Offset: 0x00005170
		public bool Contains(BasicProfileViolation violation)
		{
			return base.List.Contains(violation);
		}

		/// <summary>Removes a specified <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> from the collection.</summary>
		/// <param name="violation">The <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> to remove from the collection.</param>
		// Token: 0x060005CF RID: 1487 RVA: 0x00006F7E File Offset: 0x0000517E
		public void Remove(BasicProfileViolation violation)
		{
			base.List.Remove(violation);
		}

		/// <summary>Copies the elements from the collection to an array, starting at a specified index of the array.</summary>
		/// <param name="array">An array of type <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> to which to copy the contents of the collection.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060005D0 RID: 1488 RVA: 0x00006F8C File Offset: 0x0000518C
		public void CopyTo(BasicProfileViolation[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Returns a <see cref="T:System.String" /> representation of the <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> objects in the collection.</summary>
		/// <returns>A <see cref="T:System.String" /> representation of the <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> objects in the collection.</returns>
		// Token: 0x060005D1 RID: 1489 RVA: 0x00031D84 File Offset: 0x0002FF84
		public override string ToString()
		{
			if (base.List.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < base.List.Count; i++)
				{
					BasicProfileViolation basicProfileViolation = this[i];
					if (i != 0)
					{
						stringBuilder.Append(Environment.NewLine);
					}
					stringBuilder.Append(basicProfileViolation.NormativeStatement);
					stringBuilder.Append(": ");
					stringBuilder.Append(basicProfileViolation.Details);
					foreach (string text in basicProfileViolation.Elements)
					{
						stringBuilder.Append(Environment.NewLine);
						stringBuilder.Append("  -  ");
						stringBuilder.Append(text);
					}
					if (basicProfileViolation.Recommendation != null && basicProfileViolation.Recommendation.Length > 0)
					{
						stringBuilder.Append(Environment.NewLine);
						stringBuilder.Append(basicProfileViolation.Recommendation);
					}
				}
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		// Token: 0x04000465 RID: 1125
		private Hashtable violations = new Hashtable();
	}
}
