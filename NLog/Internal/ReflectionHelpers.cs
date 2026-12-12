using System;
using System.Collections.Generic;
using System.Reflection;
using NLog.Common;

namespace NLog.Internal
{
	/// <summary>
	/// Reflection helpers.
	/// </summary>
	// Token: 0x020000AA RID: 170
	internal static class ReflectionHelpers
	{
		/// <summary>
		/// Gets all usable exported types from the given assembly.
		/// </summary>
		/// <param name="assembly">Assembly to scan.</param>
		/// <returns>Usable types from the given assembly.</returns>
		/// <remarks>Types which cannot be loaded are skipped.</remarks>
		// Token: 0x06000554 RID: 1364 RVA: 0x0000C0AC File Offset: 0x0000A2AC
		public static Type[] SafeGetTypes(this Assembly assembly)
		{
			Type[] array;
			try
			{
				array = assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				foreach (Exception ex2 in ex.LoaderExceptions)
				{
					InternalLogger.Warn(ex2, "Type load exception.");
				}
				List<Type> list = new List<Type>();
				foreach (Type type in ex.Types)
				{
					if (type != null)
					{
						list.Add(type);
					}
				}
				array = list.ToArray();
			}
			return array;
		}

		/// <summary>
		/// Is this a static class?
		/// </summary>
		/// <param name="type"></param>
		/// <returns></returns>
		/// <remarks>This is a work around, as Type doesn't have this property. 
		/// From: http://stackoverflow.com/questions/1175888/determine-if-a-type-is-static
		/// </remarks>
		// Token: 0x06000555 RID: 1365 RVA: 0x0000C144 File Offset: 0x0000A344
		public static bool IsStaticClass(this Type type)
		{
			return type.IsClass && type.IsAbstract && type.IsSealed;
		}
	}
}
