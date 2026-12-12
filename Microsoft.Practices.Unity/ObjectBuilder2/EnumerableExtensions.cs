using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// The almost inevitable collection of extra helper methods on
	/// <see cref="T:System.Collections.Generic.IEnumerable`1" /> to augment the rich set of what
	/// LINQ already gives us.
	/// </summary>
	// Token: 0x02000030 RID: 48
	public static class EnumerableExtensions
	{
		/// <summary>
		/// Execute the provided <paramref name="action" /> on every item in <paramref name="sequence" />.
		/// </summary>
		/// <typeparam name="TItem">Type of the items stored in <paramref name="sequence" /></typeparam>
		/// <param name="sequence">Sequence of items to process.</param>
		/// <param name="action">Code to run over each item.</param>
		// Token: 0x060000B1 RID: 177 RVA: 0x00003690 File Offset: 0x00001890
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public static void ForEach<TItem>(this IEnumerable<TItem> sequence, Action<TItem> action)
		{
			Guard.ArgumentNotNull(sequence, "sequence");
			foreach (TItem titem in sequence)
			{
				action(titem);
			}
		}

		/// <summary>
		/// Create a single string from a sequence of items, separated by the provided <paramref name="separator" />,
		/// and with the conversion to string done by the given <paramref name="converter" />.
		/// </summary>
		/// <remarks>This method does basically the same thing as <see cref="M:System.String.Join(System.String,System.String[])" />,
		/// but will work on any sequence of items, not just arrays.</remarks>
		/// <typeparam name="TItem">Type of items in the sequence.</typeparam>
		/// <param name="sequence">Sequence of items to convert.</param>
		/// <param name="separator">Separator to place between the items in the string.</param>
		/// <param name="converter">The conversion function to change TItem -&gt; string.</param>
		/// <returns>The resulting string.</returns>
		// Token: 0x060000B2 RID: 178 RVA: 0x00003718 File Offset: 0x00001918
		public static string JoinStrings<TItem>(this IEnumerable<TItem> sequence, string separator, Func<TItem, string> converter)
		{
			StringBuilder stringBuilder = new StringBuilder();
			sequence.Aggregate(stringBuilder, delegate(StringBuilder builder, TItem item)
			{
				if (builder.Length > 0)
				{
					builder.Append(separator);
				}
				builder.Append(converter(item));
				return builder;
			});
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Create a single string from a sequence of items, separated by the provided <paramref name="separator" />,
		/// and with the conversion to string done by the item's <see cref="M:System.Object.ToString" /> method.
		/// </summary>
		/// <remarks>This method does basically the same thing as <see cref="M:System.String.Join(System.String,System.String[])" />,
		/// but will work on any sequence of items, not just arrays.</remarks>
		/// <typeparam name="TItem">Type of items in the sequence.</typeparam>
		/// <param name="sequence">Sequence of items to convert.</param>
		/// <param name="separator">Separator to place between the items in the string.</param>
		/// <returns>The resulting string.</returns>
		// Token: 0x060000B3 RID: 179 RVA: 0x00003768 File Offset: 0x00001968
		public static string JoinStrings<TItem>(this IEnumerable<TItem> sequence, string separator)
		{
			return sequence.JoinStrings<TItem>(separator, (TItem item) => item.ToString());
		}
	}
}
