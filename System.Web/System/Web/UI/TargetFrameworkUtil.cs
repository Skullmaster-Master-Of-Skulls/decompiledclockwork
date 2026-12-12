using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection;
using System.Web.Compilation;

namespace System.Web.UI
{
	// Token: 0x02000309 RID: 777
	internal static class TargetFrameworkUtil
	{
		// Token: 0x060023CF RID: 9167 RVA: 0x00074E50 File Offset: 0x00073050
		private static TargetFrameworkUtil.MemberCache GetMemberCache(Type type)
		{
			TargetFrameworkUtil.MemberCache memberCache = null;
			if (!TargetFrameworkUtil.s_memberCache.TryGetValue(type, out memberCache))
			{
				memberCache = new TargetFrameworkUtil.MemberCache();
				TargetFrameworkUtil.s_memberCache.TryAdd(type, memberCache);
			}
			return memberCache;
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x00074E82 File Offset: 0x00073082
		private static Tuple<string, int> MakeTuple(string name, BindingFlags bindingAttr)
		{
			return new Tuple<string, int>(name, (int)bindingAttr);
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x060023D1 RID: 9169 RVA: 0x00074E8C File Offset: 0x0007308C
		private static TypeDescriptionProviderService TypeDescriptionProviderService
		{
			get
			{
				if (TargetFrameworkUtil.DesignerHost == null)
				{
					return null;
				}
				return TargetFrameworkUtil.DesignerHost.GetService(typeof(TypeDescriptionProviderService)) as TypeDescriptionProviderService;
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x060023D2 RID: 9170 RVA: 0x00074EBD File Offset: 0x000730BD
		// (set) Token: 0x060023D3 RID: 9171 RVA: 0x00074EC4 File Offset: 0x000730C4
		internal static IDesignerHost DesignerHost { get; set; }

		// Token: 0x17000A02 RID: 2562
		// (set) Token: 0x060023D4 RID: 9172 RVA: 0x00074ECC File Offset: 0x000730CC
		internal static ClientBuildManagerTypeDescriptionProviderBridge CBMTypeDescriptionProviderBridge
		{
			set
			{
				TargetFrameworkUtil.s_cbmTdpBridge = value;
			}
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x00074ED4 File Offset: 0x000730D4
		private static TypeDescriptionProvider GetTargetFrameworkProvider(object obj)
		{
			TypeDescriptionProviderService typeDescriptionProviderService = TargetFrameworkUtil.TypeDescriptionProviderService;
			if (typeDescriptionProviderService != null)
			{
				return typeDescriptionProviderService.GetProvider(obj);
			}
			return null;
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x00074EF4 File Offset: 0x000730F4
		private static TypeDescriptionProvider GetTargetFrameworkProvider(Type type)
		{
			TypeDescriptionProviderService typeDescriptionProviderService = TargetFrameworkUtil.TypeDescriptionProviderService;
			if (typeDescriptionProviderService != null)
			{
				return typeDescriptionProviderService.GetProvider(type);
			}
			return null;
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x00074F14 File Offset: 0x00073114
		private static ICustomTypeDescriptor GetTypeDescriptor(Type type)
		{
			TypeDescriptionProvider targetFrameworkProvider = TargetFrameworkUtil.GetTargetFrameworkProvider(type);
			if (targetFrameworkProvider != null)
			{
				ICustomTypeDescriptor typeDescriptor = targetFrameworkProvider.GetTypeDescriptor(type);
				if (typeDescriptor != null)
				{
					return typeDescriptor;
				}
			}
			return null;
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x00074F3C File Offset: 0x0007313C
		private static ICustomTypeDescriptor GetTypeDescriptor(object obj)
		{
			TypeDescriptionProvider targetFrameworkProvider = TargetFrameworkUtil.GetTargetFrameworkProvider(obj);
			if (targetFrameworkProvider != null)
			{
				ICustomTypeDescriptor typeDescriptor = targetFrameworkProvider.GetTypeDescriptor(obj);
				if (typeDescriptor != null)
				{
					return typeDescriptor;
				}
			}
			return null;
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x00074F64 File Offset: 0x00073164
		private static Type GetReflectionType(Type type)
		{
			if (type == null)
			{
				return null;
			}
			TypeDescriptionProvider targetFrameworkProvider = TargetFrameworkUtil.GetTargetFrameworkProvider(type);
			if (targetFrameworkProvider != null)
			{
				return targetFrameworkProvider.GetReflectionType(type);
			}
			return type;
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x00074F90 File Offset: 0x00073190
		private static Type[] GetReflectionTypes(Type[] types)
		{
			if (types == null)
			{
				return null;
			}
			IEnumerable<Type> enumerable = types.Select<Type, Type>((Type t) => TargetFrameworkUtil.GetReflectionType(t));
			return enumerable.ToArray<Type>();
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x00074FD0 File Offset: 0x000731D0
		internal static PropertyInfo GetProperty(Type type, string name, BindingFlags bindingAttr, Type returnType = null, Type[] types = null, bool throwAmbiguousMatchException = false)
		{
			if (types == null)
			{
				types = Type.EmptyTypes;
			}
			if (TargetFrameworkUtil.SkipCache || returnType != null || types != Type.EmptyTypes)
			{
				return TargetFrameworkUtil.GetPropertyHelper(type, name, bindingAttr, returnType, types, throwAmbiguousMatchException);
			}
			PropertyInfo propertyInfo = null;
			TargetFrameworkUtil.MemberCache memberCache = TargetFrameworkUtil.GetMemberCache(type);
			Tuple<string, int> tuple = TargetFrameworkUtil.MakeTuple(name, bindingAttr);
			if (!memberCache.Properties.TryGetValue(tuple, out propertyInfo))
			{
				propertyInfo = TargetFrameworkUtil.GetPropertyHelper(type, name, bindingAttr, returnType, types, throwAmbiguousMatchException);
				memberCache.Properties.TryAdd(tuple, propertyInfo);
			}
			return propertyInfo;
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x00075050 File Offset: 0x00073250
		private static PropertyInfo GetPropertyHelper(Type type, string name, BindingFlags bindingAttr, Type returnType, Type[] types, bool throwAmbiguousMatchException)
		{
			try
			{
				bool flag;
				if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
				{
					Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(type);
					flag = TargetFrameworkUtil.s_cbmTdpBridge.HasProperty(typeToUseForCBMBridge, name, bindingAttr, returnType, types);
				}
				else
				{
					Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
					Type reflectionType2 = TargetFrameworkUtil.GetReflectionType(returnType);
					Type[] reflectionTypes = TargetFrameworkUtil.GetReflectionTypes(types);
					PropertyInfo property = reflectionType.GetProperty(name, bindingAttr, null, reflectionType2, reflectionTypes, null);
					flag = property != null;
				}
				if (flag)
				{
					return type.GetProperty(name, bindingAttr, null, returnType, types, null);
				}
			}
			catch (AmbiguousMatchException)
			{
				if (throwAmbiguousMatchException)
				{
					throw;
				}
				return TargetFrameworkUtil.GetMostSpecificProperty(type, name, bindingAttr, returnType, types);
			}
			return null;
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x000750F8 File Offset: 0x000732F8
		internal static FieldInfo GetField(Type type, string name, BindingFlags bindingAttr)
		{
			if (TargetFrameworkUtil.SkipCache)
			{
				return TargetFrameworkUtil.GetFieldInfo(type, name, bindingAttr);
			}
			FieldInfo fieldInfo = null;
			TargetFrameworkUtil.MemberCache memberCache = TargetFrameworkUtil.GetMemberCache(type);
			Tuple<string, int> tuple = TargetFrameworkUtil.MakeTuple(name, bindingAttr);
			if (!memberCache.Fields.TryGetValue(tuple, out fieldInfo))
			{
				fieldInfo = TargetFrameworkUtil.GetFieldInfo(type, name, bindingAttr);
				memberCache.Fields.TryAdd(tuple, fieldInfo);
			}
			return fieldInfo;
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x00075150 File Offset: 0x00073350
		private static FieldInfo GetFieldInfo(Type type, string name, BindingFlags bindingAttr)
		{
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(type);
				bool flag = TargetFrameworkUtil.s_cbmTdpBridge.HasField(typeToUseForCBMBridge, name, bindingAttr);
				if (flag)
				{
					return type.GetField(name, bindingAttr);
				}
				return null;
			}
			else
			{
				Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
				FieldInfo field = reflectionType.GetField(name, bindingAttr);
				if (field != null)
				{
					return type.GetField(name, bindingAttr);
				}
				return null;
			}
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x000751B4 File Offset: 0x000733B4
		internal static EventInfo GetEvent(Type type, string name)
		{
			if (TargetFrameworkUtil.SkipCache)
			{
				return TargetFrameworkUtil.GetEventInfo(type, name);
			}
			EventInfo eventInfo = null;
			TargetFrameworkUtil.MemberCache memberCache = TargetFrameworkUtil.GetMemberCache(type);
			if (!memberCache.Events.TryGetValue(name, out eventInfo))
			{
				eventInfo = TargetFrameworkUtil.GetEventInfo(type, name);
				memberCache.Events.TryAdd(name, eventInfo);
			}
			return eventInfo;
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x00075200 File Offset: 0x00073400
		private static EventInfo GetEventInfo(Type type, string name)
		{
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(type);
				bool flag = TargetFrameworkUtil.s_cbmTdpBridge.HasEvent(typeToUseForCBMBridge, name);
				if (flag)
				{
					return type.GetEvent(name);
				}
				return null;
			}
			else
			{
				Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
				EventInfo @event = reflectionType.GetEvent(name);
				if (@event != null)
				{
					return type.GetEvent(name);
				}
				return null;
			}
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x00075260 File Offset: 0x00073460
		internal static PropertyDescriptorCollection GetProperties(Type type)
		{
			if (TargetFrameworkUtil.SkipCache)
			{
				return TargetFrameworkUtil.GetPropertyDescriptorCollection(type);
			}
			PropertyDescriptorCollection propertyDescriptorCollection = null;
			if (!TargetFrameworkUtil.s_typePropertyDescriptorCollectionDict.TryGetValue(type, out propertyDescriptorCollection))
			{
				propertyDescriptorCollection = TargetFrameworkUtil.GetPropertyDescriptorCollection(type);
				TargetFrameworkUtil.s_typePropertyDescriptorCollectionDict.TryAdd(type, propertyDescriptorCollection);
			}
			return propertyDescriptorCollection;
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x000752A4 File Offset: 0x000734A4
		private static PropertyDescriptorCollection GetPropertyDescriptorCollection(Type type)
		{
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				return TargetFrameworkUtil.GetFilteredPropertyDescriptorCollection(type, null);
			}
			ICustomTypeDescriptor typeDescriptor = TargetFrameworkUtil.GetTypeDescriptor(type);
			if (typeDescriptor != null)
			{
				return typeDescriptor.GetProperties();
			}
			return TypeDescriptor.GetProperties(type);
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x000752E0 File Offset: 0x000734E0
		internal static PropertyDescriptorCollection GetProperties(object obj)
		{
			if (TargetFrameworkUtil.SkipCache)
			{
				return TargetFrameworkUtil.GetPropertyDescriptorCollection(obj);
			}
			PropertyDescriptorCollection propertyDescriptorCollection = null;
			if (!TargetFrameworkUtil.s_objectPropertyDescriptorCollectionDict.TryGetValue(obj, out propertyDescriptorCollection))
			{
				propertyDescriptorCollection = TargetFrameworkUtil.GetPropertyDescriptorCollection(obj);
				TargetFrameworkUtil.s_objectPropertyDescriptorCollectionDict.TryAdd(obj, propertyDescriptorCollection);
			}
			return propertyDescriptorCollection;
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x00075324 File Offset: 0x00073524
		private static PropertyDescriptorCollection GetPropertyDescriptorCollection(object obj)
		{
			Type type = obj.GetType();
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				return TargetFrameworkUtil.GetFilteredPropertyDescriptorCollection(type, obj);
			}
			ICustomTypeDescriptor typeDescriptor = TargetFrameworkUtil.GetTypeDescriptor(obj);
			if (typeDescriptor != null)
			{
				return typeDescriptor.GetProperties();
			}
			return TypeDescriptor.GetProperties(obj);
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x00075368 File Offset: 0x00073568
		private static PropertyDescriptorCollection GetFilteredPropertyDescriptorCollection(Type objectType, object instance)
		{
			PropertyDescriptorCollection propertyDescriptors = null;
			if (instance != null)
			{
				propertyDescriptors = TypeDescriptor.GetProperties(instance);
			}
			else
			{
				if (!(objectType != null))
				{
					throw new ArgumentException("At least one argument should be non-null");
				}
				propertyDescriptors = TypeDescriptor.GetProperties(objectType);
			}
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
			Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(objectType);
			string[] filteredProperties = TargetFrameworkUtil.s_cbmTdpBridge.GetFilteredProperties(typeToUseForCBMBridge, bindingFlags);
			IEnumerable<PropertyDescriptor> enumerable = from p in filteredProperties
				let d = propertyDescriptors[p]
				where d != null
				select d;
			return new PropertyDescriptorCollection(enumerable.ToArray<PropertyDescriptor>());
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x00075434 File Offset: 0x00073634
		internal static EventDescriptorCollection GetEvents(Type type)
		{
			if (TargetFrameworkUtil.SkipCache)
			{
				return TargetFrameworkUtil.GetEventDescriptorCollection(type);
			}
			EventDescriptorCollection eventDescriptorCollection = null;
			if (!TargetFrameworkUtil.s_eventDescriptorCollectionDict.TryGetValue(type, out eventDescriptorCollection))
			{
				eventDescriptorCollection = TargetFrameworkUtil.GetEventDescriptorCollection(type);
				TargetFrameworkUtil.s_eventDescriptorCollectionDict.TryAdd(type, eventDescriptorCollection);
			}
			return eventDescriptorCollection;
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x00075478 File Offset: 0x00073678
		private static EventDescriptorCollection GetEventDescriptorCollection(Type type)
		{
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				return TargetFrameworkUtil.GetFilteredEventDescriptorCollection(type, null);
			}
			ICustomTypeDescriptor typeDescriptor = TargetFrameworkUtil.GetTypeDescriptor(type);
			if (typeDescriptor != null)
			{
				return typeDescriptor.GetEvents();
			}
			return TypeDescriptor.GetEvents(type);
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x000754B4 File Offset: 0x000736B4
		private static EventDescriptorCollection GetFilteredEventDescriptorCollection(Type objectType, object instance)
		{
			EventDescriptorCollection eventDescriptors = null;
			if (instance != null)
			{
				eventDescriptors = TypeDescriptor.GetEvents(instance);
			}
			else
			{
				if (!(objectType != null))
				{
					throw new ArgumentException("At least one argument should be non-null");
				}
				eventDescriptors = TypeDescriptor.GetEvents(objectType);
			}
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
			Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(objectType);
			string[] filteredEvents = TargetFrameworkUtil.s_cbmTdpBridge.GetFilteredEvents(typeToUseForCBMBridge, bindingFlags);
			IEnumerable<EventDescriptor> enumerable = from e in filteredEvents
				let d = eventDescriptors[e]
				where d != null
				select d;
			return new EventDescriptorCollection(enumerable.ToArray<EventDescriptor>());
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x00075580 File Offset: 0x00073780
		internal static AttributeCollection GetAttributes(Type type)
		{
			ICustomTypeDescriptor typeDescriptor = TargetFrameworkUtil.GetTypeDescriptor(type);
			if (typeDescriptor != null)
			{
				return typeDescriptor.GetAttributes();
			}
			return TypeDescriptor.GetAttributes(type);
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x000755A4 File Offset: 0x000737A4
		internal static object[] GetCustomAttributes(Type type, Type attributeType, bool inherit)
		{
			Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
			return reflectionType.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x000755C0 File Offset: 0x000737C0
		internal static string TypeNameConverter(Type type)
		{
			string text = null;
			if (type != null)
			{
				Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
				if (reflectionType != null)
				{
					text = reflectionType.AssemblyQualifiedName;
				}
			}
			return text;
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x000755F0 File Offset: 0x000737F0
		private static bool IsFrameworkType(Type type)
		{
			bool flag;
			if (!TargetFrameworkUtil.s_isFrameworkType.TryGetValue(type, out flag))
			{
				Assembly assembly = type.Assembly;
				string text;
				ReferenceAssemblyType pathToReferenceAssembly = AssemblyResolver.GetPathToReferenceAssembly(assembly, out text);
				flag = pathToReferenceAssembly != ReferenceAssemblyType.NonFrameworkAssembly;
				TargetFrameworkUtil.s_isFrameworkType.TryAdd(type, flag);
			}
			return flag;
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x00075634 File Offset: 0x00073834
		private static PropertyInfo GetMostSpecificProperty(Type type, string name, BindingFlags additionalFlags, Type returnType, Type[] types)
		{
			BindingFlags bindingFlags = BindingFlags.DeclaredOnly;
			bindingFlags |= additionalFlags;
			Type type2 = type;
			while (type2 != null)
			{
				PropertyInfo property = TargetFrameworkUtil.GetProperty(type2, name, bindingFlags, returnType, types, true);
				if (property != null)
				{
					return property;
				}
				type2 = type2.BaseType;
			}
			return null;
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x00075674 File Offset: 0x00073874
		private static Type GetTypeToUseForCBMBridge(Type type)
		{
			if (!type.IsGenericType)
			{
				return type;
			}
			return type.GetGenericTypeDefinition();
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x00075688 File Offset: 0x00073888
		internal static bool HasMethod(Type type, string name, BindingFlags bindingAttr)
		{
			bool flag;
			if (TargetFrameworkUtil.s_cbmTdpBridge != null && TargetFrameworkUtil.IsFrameworkType(type))
			{
				Type typeToUseForCBMBridge = TargetFrameworkUtil.GetTypeToUseForCBMBridge(type);
				flag = TargetFrameworkUtil.s_cbmTdpBridge.HasMethod(typeToUseForCBMBridge, name, bindingAttr);
			}
			else
			{
				Type reflectionType = TargetFrameworkUtil.GetReflectionType(type);
				MethodInfo method = reflectionType.GetMethod(name, bindingAttr);
				flag = method != null;
			}
			return flag;
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060023F0 RID: 9200 RVA: 0x000756D6 File Offset: 0x000738D6
		private static bool SkipCache
		{
			get
			{
				return TargetFrameworkUtil.s_cbmTdpBridge == null;
			}
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x000756E0 File Offset: 0x000738E0
		internal static bool IsSupportedType(Type type)
		{
			TypeDescriptionProvider typeDescriptionProvider = TargetFrameworkUtil.GetTargetFrameworkProvider(type);
			if (typeDescriptionProvider == null)
			{
				typeDescriptionProvider = TypeDescriptor.GetProvider(type);
			}
			return typeDescriptionProvider.IsSupportedType(type);
		}

		// Token: 0x04001CD4 RID: 7380
		private static ConcurrentDictionary<Type, TargetFrameworkUtil.MemberCache> s_memberCache = new ConcurrentDictionary<Type, TargetFrameworkUtil.MemberCache>();

		// Token: 0x04001CD5 RID: 7381
		private static ClientBuildManagerTypeDescriptionProviderBridge s_cbmTdpBridge;

		// Token: 0x04001CD6 RID: 7382
		private static ConcurrentDictionary<Type, PropertyDescriptorCollection> s_typePropertyDescriptorCollectionDict = new ConcurrentDictionary<Type, PropertyDescriptorCollection>();

		// Token: 0x04001CD7 RID: 7383
		private static ConcurrentDictionary<object, PropertyDescriptorCollection> s_objectPropertyDescriptorCollectionDict = new ConcurrentDictionary<object, PropertyDescriptorCollection>();

		// Token: 0x04001CD8 RID: 7384
		private static ConcurrentDictionary<Type, EventDescriptorCollection> s_eventDescriptorCollectionDict = new ConcurrentDictionary<Type, EventDescriptorCollection>();

		// Token: 0x04001CD9 RID: 7385
		private static ConcurrentDictionary<Type, bool> s_isFrameworkType = new ConcurrentDictionary<Type, bool>();

		// Token: 0x02000984 RID: 2436
		private class MemberCache
		{
			// Token: 0x06006A40 RID: 27200 RVA: 0x000030B5 File Offset: 0x000012B5
			internal MemberCache()
			{
			}

			// Token: 0x17001D3A RID: 7482
			// (get) Token: 0x06006A41 RID: 27201 RVA: 0x0017B65A File Offset: 0x0017985A
			internal ConcurrentDictionary<string, EventInfo> Events
			{
				get
				{
					if (this._events == null)
					{
						this._events = new ConcurrentDictionary<string, EventInfo>();
					}
					return this._events;
				}
			}

			// Token: 0x17001D3B RID: 7483
			// (get) Token: 0x06006A42 RID: 27202 RVA: 0x0017B675 File Offset: 0x00179875
			internal ConcurrentDictionary<Tuple<string, int>, FieldInfo> Fields
			{
				get
				{
					if (this._fields == null)
					{
						this._fields = new ConcurrentDictionary<Tuple<string, int>, FieldInfo>();
					}
					return this._fields;
				}
			}

			// Token: 0x17001D3C RID: 7484
			// (get) Token: 0x06006A43 RID: 27203 RVA: 0x0017B690 File Offset: 0x00179890
			internal ConcurrentDictionary<Tuple<string, int>, PropertyInfo> Properties
			{
				get
				{
					if (this._properties == null)
					{
						this._properties = new ConcurrentDictionary<Tuple<string, int>, PropertyInfo>();
					}
					return this._properties;
				}
			}

			// Token: 0x040038B4 RID: 14516
			private ConcurrentDictionary<string, EventInfo> _events;

			// Token: 0x040038B5 RID: 14517
			private ConcurrentDictionary<Tuple<string, int>, FieldInfo> _fields;

			// Token: 0x040038B6 RID: 14518
			private ConcurrentDictionary<Tuple<string, int>, PropertyInfo> _properties;
		}
	}
}
