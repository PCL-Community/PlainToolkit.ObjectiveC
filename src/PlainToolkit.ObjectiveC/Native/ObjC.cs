using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using PlainToolkit.ObjectiveC.Runtime;
// ReSharper disable InconsistentNaming
// ReSharper disable InvalidXmlDocComment

namespace PlainToolkit.ObjectiveC.Native;

public static partial class ObjC
{
    private const string Library = "/usr/lib/libobjc.A.dylib";
    
    /// <summary>
    /// <c>const char *sel_getName(SEL sel);</c>
    /// <para>Returns the name of the method specified by a given selector.</para>
    /// </summary>
    /// <param name="sel">The selector to query.</param>
    /// <returns>The name of <paramref name="sel"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/sel_getname(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint sel_getName(ObjCSel sel);
    
    /// <summary>
    /// <c>SEL sel_registerName(const char *str);</c>
    /// <para>Registers a method with the Objective-C runtime system, maps the method name to a selector, and returns the selector value.</para>
    /// </summary>
    /// <param name="str">A pointer to a C string.</param>
    /// <returns>A selector representing the method name passed in <paramref name="str"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/sel_registername(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCSel sel_registerName(nint str);
    
    /// <summary>
    /// <c>const char *object_getClassName(id obj);</c>
    /// <para>Returns the class name of a given object.</para>
    /// </summary>
    /// <param name="obj">An object.</param>
    /// <returns>The name of the class of <paramref name="obj"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/object_getclassname(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint object_getClassName(ObjCObject obj);
    
    /// <summary>
    /// <c>void *object_getIndexedIvars(id obj);</c>
    /// <para>Returns a pointer to any extra bytes allocated with an instance given object.</para>
    /// </summary>
    /// <param name="obj">An object.</param>
    /// <returns>A pointer to any extra bytes allocated with <paramref name="obj"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/object_getindexedivars(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint object_getIndexedIvars(ObjCObject obj);
    
    /// <summary>
    /// <c>BOOL sel_isMapped(SEL sel);</c>
    /// <para>Identifies a selector as being valid or invalid.</para>
    /// </summary>
    /// <param name="sel">The selector you want to identify.</param>
    /// <returns>YES if selector is valid and has a function implementation, NO otherwise.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/sel_ismapped(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool sel_isMapped(ObjCSel sel);
    
    /// <summary>
    /// <c>SEL sel_getUid(const char *str);</c>
    /// <para>Registers a method name with the Objective-C runtime system.</para>
    /// </summary>
    /// <param name="str">A pointer to a C string.</param>
    /// <returns>A selector representing the method name passed in <paramref name="str"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/sel_getuid(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCSel sel_getUid(nint str);

    #region Associative References

    /// <summary>
    /// <c>void objc_setAssociatedObject(id object, const void *key, id value, objc_AssociationPolicy policy);</c>
    /// <para>Sets an associated value for a given object using a given key and association policy.</para>
    /// </summary>
    /// <param name="object">The source object for the association.</param>
    /// <param name="key">The key for the association.</param>
    /// <param name="value">The value to associate with the key <paramref name="key"/> for <paramref name="object"/>.</param>
    /// <param name="policy">The policy for the association.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_setassociatedobject(_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void objc_setAssociatedObject(
        ObjCId @object, nint key, ObjCId value, ObjCAssociationPolicy policy);

    /// <summary>
    /// <c>id objc_getAssociatedObject(id object, const void *key);</c>
    /// <para>Returns the value associated with a given object for a given key.</para>
    /// </summary>
    /// <param name="object">The source object for the association.</param>
    /// <param name="key">The key for the association.</param>
    /// <returns>The value associated with <paramref name="key"/> for <paramref name="object"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_getassociatedobject(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCId objc_getAssociatedObject(ObjCId @object, nint key);

    /// <summary>
    /// <c>void objc_removeAssociatedObjects(id object);</c>
    /// <para>Removes all associations for a given object.</para>
    /// </summary>
    /// <param name="object">An object that has associations.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_removeassociatedobjects(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void objc_removeAssociatedObjects(ObjCId @object);

    #endregion

    #region Working with Classes

    /// <summary>
    /// <c>const char *class_getName(Class cls);</c>
    /// <para>Returns the name of a class.</para>
    /// </summary>
    /// <param name="cls">A class object.</param>
    /// <returns>The name of the class, or the empty string if <paramref name="cls"/> is <c>Nil</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getname(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint class_getName(ObjCClass cls);

    /// <summary>
    /// <c>Class class_getSuperclass(Class cls);</c>
    /// <para>Returns the superclass of a class.</para>
    /// </summary>
    /// <param name="cls">A class object.</param>
    /// <returns>
    /// The superclass of the class, or <c>Nil</c> if <paramref name="cls"/> is a root class,
    /// or <c>Nil</c> if <paramref name="cls"/> is <c>Nil</c>.
    /// </returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getsuperclass(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCClass class_getSuperclass(ObjCClass cls);

    /// <summary>
    /// <c>Class class_setSuperclass(Class cls, Class newSuper);</c>
    /// <para>Sets the superclass of a given class.</para>
    /// </summary>
    /// <param name="cls">The class whose superclass you want to set.</param>
    /// <param name="newSuper">The new superclass for <paramref name="cls"/>.</param>
    /// <returns>The old superclass for <paramref name="cls"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_setsuperclass(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [Obsolete("class_setSuperclass is deprecated: not recommended.")]
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCClass class_setSuperclass(ObjCClass cls, ObjCClass newSuper);

    /// <summary>
    /// <c>BOOL class_isMetaClass(Class cls);</c>
    /// <para>Returns a Boolean value that indicates whether a class object is a metaclass.</para>
    /// </summary>
    /// <param name="cls">A class object.</param>
    /// <returns>
    /// <see cref="ObjCBool.YES"/> if <paramref name="cls"/> is a metaclass,
    /// <see cref="ObjCBool.NO"/> if <paramref name="cls"/> is a non-meta class or <c>Nil</c>.
    /// </returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_ismetaclass(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool class_isMetaClass(ObjCClass cls);

    /// <summary>
    /// <c>size_t class_getInstanceSize(Class cls);</c>
    /// <para>Returns the size of instances of a class.</para>
    /// </summary>
    /// <param name="cls">A class object.</param>
    /// <returns>The size in bytes of instances of the class <paramref name="cls"/>, or 0 if <paramref name="cls"/> is <c>Nil</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getinstancesize(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint class_getInstanceSize(ObjCClass cls);

    /// <summary>
    /// <c>Ivar class_getInstanceVariable(Class cls, const char *name);</c>
    /// <para>Returns the <c>Ivar</c> for a specified instance variable of a given class.</para>
    /// </summary>
    /// <param name="cls">The class whose instance variable you wish to obtain.</param>
    /// <param name="name">The name of the instance variable definition to obtain.</param>
    /// <returns>A pointer to an <c>Ivar</c> data structure containing information about the instance variable specified by <paramref name="name"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getinstancevariable(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint class_getInstanceVariable(ObjCClass cls, nint name);

    /// <summary>
    /// <c>Ivar class_getClassVariable(Class cls, const char *name);</c>
    /// <para>Returns the <c>Ivar</c> for a specified class variable of a given class.</para>
    /// </summary>
    /// <param name="cls">The class definition whose class variable you wish to obtain.</param>
    /// <param name="name">The name of the class variable definition to obtain.</param>
    /// <returns>A pointer to an <c>Ivar</c> data structure containing information about the class variable specified by <paramref name="name"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getclassvariable(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint class_getClassVariable(ObjCClass cls, nint name);

    /// <summary>
    /// <c>BOOL class_addIvar(Class cls, const char *name, size_t size, uint8_t alignment, const char *types);</c>
    /// <para>Adds a new instance variable to a class.</para>
    /// </summary>
    /// <param name="cls">The class to which to add an instance variable.</param>
    /// <param name="name">The name of the instance variable.</param>
    /// <param name="size">The size of the instance variable.</param>
    /// <param name="alignment">The alignment of the instance variable, as a power of two.</param>
    /// <param name="types">The type encoding of the instance variable, or <c>NULL</c>.</param>
    /// <returns><see cref="ObjCBool.YES"/> if the instance variable was added successfully; otherwise, <see cref="ObjCBool.NO"/>.</returns>
    /// <remarks>
    /// <para>This function may only be called after <c>objc_allocateClassPair</c> and before <c>objc_registerClassPair</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_addivar(_:_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool class_addIvar(ObjCClass cls, nint name, nuint size, byte alignment, nint types);

    /// <summary>
    /// <c>Ivar *class_copyIvarList(Class cls, unsigned int *outCount);</c>
    /// <para>Describes the instance variables declared by a class.</para>
    /// </summary>
    /// <param name="cls">The class to inspect.</param>
    /// <param name="outCount">On return, contains the length of the returned array.</param>
    /// <returns>
    /// An array of <c>Ivar</c> pointers followed by a <c>NULL</c> terminator. You must free the array with <c>free()</c>.
    /// </returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_copyivarlist(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint class_copyIvarList(ObjCClass cls, out uint outCount);

    /// <summary>
    /// <c>const uint8_t *class_getIvarLayout(Class cls);</c>
    /// <para>Returns a description of the <c>Ivar</c> layout for a given class.</para>
    /// </summary>
    /// <param name="cls">The class to inspect.</param>
    /// <returns>A description of the <c>Ivar</c> layout for <paramref name="cls"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getivarlayout(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint class_getIvarLayout(ObjCClass cls);

    /// <summary>
    /// <c>void class_setIvarLayout(Class cls, const uint8_t *layout);</c>
    /// <para>Sets the <c>Ivar</c> layout for a given class.</para>
    /// </summary>
    /// <param name="cls">The class to modify.</param>
    /// <param name="layout">The layout of the <c>Ivar</c>s for <paramref name="cls"/>.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_setivarlayout(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void class_setIvarLayout(ObjCClass cls, nint layout);

    /// <summary>
    /// <c>const uint8_t *class_getWeakIvarLayout(Class cls);</c>
    /// <para>Returns a description of the layout of weak <c>Ivar</c>s for a given class.</para>
    /// </summary>
    /// <param name="cls">The class to inspect.</param>
    /// <returns>A description of the layout of the weak <c>Ivar</c>s for <paramref name="cls"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getweakivarlayout(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint class_getWeakIvarLayout(ObjCClass cls);

    /// <summary>
    /// <c>void class_setWeakIvarLayout(Class cls, const uint8_t *layout);</c>
    /// <para>Sets the layout for weak <c>Ivar</c>s for a given class.</para>
    /// </summary>
    /// <param name="cls">The class to modify.</param>
    /// <param name="layout">The layout of the weak <c>Ivar</c>s for <paramref name="cls"/>.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_setweakivarlayout(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void class_setWeakIvarLayout(ObjCClass cls, nint layout);

    /// <summary>
    /// <c>objc_property_t class_getProperty(Class cls, const char *name);</c>
    /// <para>Returns a property with a given name of a given class.</para>
    /// </summary>
    /// <param name="cls">The class you want to inspect.</param>
    /// <param name="name">The name of the property you want to obtain.</param>
    /// <returns>A pointer of type <c>objc_property_t</c>, or <c>NULL</c> if not found.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getproperty(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint class_getProperty(ObjCClass cls, nint name);

    /// <summary>
    /// <c>objc_property_t *class_copyPropertyList(Class cls, unsigned int *outCount);</c>
    /// <para>Describes the properties declared by a class.</para>
    /// </summary>
    /// <param name="cls">The class you want to inspect.</param>
    /// <param name="outCount">On return, contains the length of the returned array.</param>
    /// <returns>An array of <c>objc_property_t</c> pointers followed by a <c>NULL</c> terminator. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_copypropertylist(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint class_copyPropertyList(ObjCClass cls, out uint outCount);

    /// <summary>
    /// <c>BOOL class_addMethod(Class cls, SEL name, IMP imp, const char *types);</c>
    /// <para>Adds a new method to a class with a given name and implementation.</para>
    /// </summary>
    /// <param name="cls">The class to which to add a method.</param>
    /// <param name="name">A selector that specifies the name of the method being added.</param>
    /// <param name="imp">The implementation of the new method.</param>
    /// <param name="types">The type encoding of the method, or <c>NULL</c>.</param>
    /// <returns><see cref="ObjCBool.YES"/> if the method was added successfully; otherwise, <see cref="ObjCBool.NO"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_addmethod(_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool class_addMethod(ObjCClass cls, ObjCSel name, ObjCImp imp, nint types);

    /// <summary>
    /// <c>Method class_getInstanceMethod(Class cls, SEL name);</c>
    /// <para>Returns a specified instance method for a given class.</para>
    /// </summary>
    /// <param name="cls">The class you want to inspect.</param>
    /// <param name="name">The selector of the method you want to retrieve.</param>
    /// <returns>The method that corresponds to the implementation of the selector specified by <paramref name="name"/> for the class specified by <paramref name="cls"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getinstancemethod(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCMethod class_getInstanceMethod(ObjCClass cls, ObjCSel name);

    /// <summary>
    /// <c>Method class_getClassMethod(Class cls, SEL name);</c>
    /// <para>Returns a pointer to the data structure describing a given class method for a given class.</para>
    /// </summary>
    /// <param name="cls">A pointer to a class definition.</param>
    /// <param name="name">The selector of the class method you want to retrieve.</param>
    /// <returns>The method that corresponds to the implementation of the selector specified by <paramref name="name"/> for the class specified by <paramref name="cls"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getclassmethod(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCMethod class_getClassMethod(ObjCClass cls, ObjCSel name);

    /// <summary>
    /// <c>Method *class_copyMethodList(Class cls, unsigned int *outCount);</c>
    /// <para>Describes the instance methods implemented by a class.</para>
    /// </summary>
    /// <param name="cls">The class you want to inspect.</param>
    /// <param name="outCount">On return, contains the length of the returned array.</param>
    /// <returns>An array of <c>Method</c> pointers followed by a <c>NULL</c> terminator. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_copymethodlist(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint class_copyMethodList(ObjCClass cls, out uint outCount);

    /// <summary>
    /// <c>IMP class_replaceMethod(Class cls, SEL name, IMP imp, const char *types);</c>
    /// <para>Replaces the implementation of a method for a given class.</para>
    /// </summary>
    /// <param name="cls">The class you want to modify.</param>
    /// <param name="name">A selector that identifies the method whose implementation you want to replace.</param>
    /// <param name="imp">The new implementation for the method.</param>
    /// <param name="types">The type encoding of the method, or <c>NULL</c>.</param>
    /// <returns>The previous implementation of the method, or <c>NULL</c> if the method did not exist.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_replacemethod(_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCImp class_replaceMethod(ObjCClass cls, ObjCSel name, ObjCImp imp, nint types);

    /// <summary>
    /// <c>IMP class_getMethodImplementation(Class cls, SEL name);</c>
    /// <para>Returns the function pointer that would be called if a particular message were sent to an instance of a class.</para>
    /// </summary>
    /// <param name="cls">The class you want to inspect.</param>
    /// <param name="name">A selector.</param>
    /// <returns>The function pointer that would be called if a message with the selector <paramref name="name"/> were sent to an instance of <paramref name="cls"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getmethodimplementation(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCImp class_getMethodImplementation(ObjCClass cls, ObjCSel name);

    /// <summary>
    /// <c>IMP class_getMethodImplementation_stret(Class cls, SEL name);</c>
    /// <para>Returns the function pointer that would be called if a particular message were sent to an instance of a class.</para>
    /// </summary>
    /// <param name="cls">The class you want to inspect.</param>
    /// <param name="name">A selector.</param>
    /// <returns>The function pointer used for methods that return structures.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getmethodimplementation_stret(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCImp class_getMethodImplementation_stret(ObjCClass cls, ObjCSel name);

    /// <summary>
    /// <c>BOOL class_respondsToSelector(Class cls, SEL sel);</c>
    /// <para>Returns a Boolean value that indicates whether instances of a class respond to a particular selector.</para>
    /// </summary>
    /// <param name="cls">The class you want to inspect.</param>
    /// <param name="sel">A selector.</param>
    /// <returns><see cref="ObjCBool.YES"/> if instances of <paramref name="cls"/> respond to <paramref name="sel"/>; otherwise, <see cref="ObjCBool.NO"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_respondstoselector(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool class_respondsToSelector(ObjCClass cls, ObjCSel sel);

    /// <summary>
    /// <c>BOOL class_addProtocol(Class cls, Protocol *protocol);</c>
    /// <para>Adds a protocol to a class.</para>
    /// </summary>
    /// <param name="cls">The class to modify.</param>
    /// <param name="protocol">The protocol to add.</param>
    /// <returns><see cref="ObjCBool.YES"/> if the protocol was added successfully; otherwise, <see cref="ObjCBool.NO"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_addprotocol(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool class_addProtocol(ObjCClass cls, ObjCProtocol protocol);

    /// <summary>
    /// <c>BOOL class_addProperty(Class cls, const char *name, const objc_property_attribute_t *attributes, unsigned int attributeCount);</c>
    /// <para>Adds a property to a class.</para>
    /// </summary>
    /// <param name="cls">The class to modify.</param>
    /// <param name="name">The name of the property.</param>
    /// <param name="attributes">An array of property attributes.</param>
    /// <param name="attributeCount">The number of attributes in <paramref name="attributes"/>.</param>
    /// <returns><see cref="ObjCBool.YES"/> if the property was added successfully; otherwise, <see cref="ObjCBool.NO"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_addproperty(_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool class_addProperty(ObjCClass cls, nint name, nint attributes, uint attributeCount);

    /// <summary>
    /// <c>void class_replaceProperty(Class cls, const char *name, const objc_property_attribute_t *attributes, unsigned int attributeCount);</c>
    /// <para>Replace a property of a class.</para>
    /// </summary>
    /// <param name="cls">The class to modify.</param>
    /// <param name="name">The name of the property.</param>
    /// <param name="attributes">An array of property attributes.</param>
    /// <param name="attributeCount">The number of attributes in <paramref name="attributes"/>.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_replaceproperty(_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void class_replaceProperty(ObjCClass cls, nint name, nint attributes, uint attributeCount);

    /// <summary>
    /// <c>BOOL class_conformsToProtocol(Class cls, Protocol *protocol);</c>
    /// <para>Returns a Boolean value that indicates whether a class conforms to a given protocol.</para>
    /// </summary>
    /// <param name="cls">The class you want to inspect.</param>
    /// <param name="protocol">A protocol.</param>
    /// <returns><see cref="ObjCBool.YES"/> if <paramref name="cls"/> conforms to <paramref name="protocol"/>; otherwise, <see cref="ObjCBool.NO"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_conformstoprotocol(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool class_conformsToProtocol(ObjCClass cls, ObjCProtocol protocol);

    /// <summary>
    /// <c>Protocol **class_copyProtocolList(Class cls, unsigned int *outCount);</c>
    /// <para>Describes the protocols adopted by a class.</para>
    /// </summary>
    /// <param name="cls">The class you want to inspect.</param>
    /// <param name="outCount">On return, contains the length of the returned array.</param>
    /// <returns>An array of <c>Protocol</c> pointers followed by a <c>NULL</c> terminator. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_copyprotocollist(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint class_copyProtocolList(ObjCClass cls, out uint outCount);

    /// <summary>
    /// <c>int class_getVersion(Class cls);</c>
    /// <para>Returns the version number of a class definition.</para>
    /// </summary>
    /// <param name="cls">A pointer to a class definition.</param>
    /// <returns>The version number of the class definition <paramref name="cls"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getversion(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int class_getVersion(ObjCClass cls);

    /// <summary>
    /// <c>void class_setVersion(Class cls, int version);</c>
    /// <para>Sets the version number of a class definition.</para>
    /// </summary>
    /// <param name="cls">A pointer to a class definition.</param>
    /// <param name="version">The version number to set.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_setversion(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void class_setVersion(ObjCClass cls, int version);

    /// <summary>
    /// <c>void objc_setFutureClass(Class cls, const char *name);</c>
    /// <para>Used by CoreFoundation's toll-free bridging.</para>
    /// </summary>
    /// <param name="cls">The class to set.</param>
    /// <param name="name">The name of the class.</param>
    /// <remarks>
    /// <para>Do not call this function yourself.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/1808430-objc_setfutureclass?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void objc_setFutureClass(ObjCClass cls, nint name);

    #endregion
    
    #region Obtaining Class Definitions

    /// <summary>
    /// <c>int objc_getClassList(Class *buffer, int bufferCount);</c>
    /// <para>Obtains the list of registered class definitions.</para>
    /// </summary>
    /// <param name="buffer">An array of <c>Class</c> values. Pass <c>NULL</c> to obtain the number of classes without retrieving them.</param>
    /// <param name="bufferCount">The number of entries in <paramref name="buffer"/>.</param>
    /// <returns>The total number of registered classes, or the number of classes written to <paramref name="buffer"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_getclasslist(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int objc_getClassList(nint buffer, int bufferCount);

    /// <summary>
    /// <c>Class *objc_copyClassList(unsigned int *outCount);</c>
    /// <para>Creates and returns a list of pointers to all registered class definitions.</para>
    /// </summary>
    /// <param name="outCount">On return, contains the length of the returned array.</param>
    /// <returns>An array of <c>Class</c> pointers followed by a <c>NULL</c> terminator. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_copyclasslist(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint objc_copyClassList(out uint outCount);

    /// <summary>
    /// <c>Class objc_lookUpClass(const char *name);</c>
    /// <para>Returns the class definition of a specified class.</para>
    /// </summary>
    /// <param name="name">The name of the class to look up.</param>
    /// <returns>The class object for <paramref name="name"/>, or <c>Nil</c> if the class is not registered.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_lookupclass(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCClass objc_lookUpClass(nint name);

    /// <summary>
    /// <c>Class objc_getClass(const char *name);</c>
    /// <para>Returns the class definition of a specified class.</para>
    /// </summary>
    /// <param name="name">The name of the class to look up.</param>
    /// <returns>The class object for <paramref name="name"/>, or <c>Nil</c> if the class is not registered.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_getclass(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCClass objc_getClass(nint name);

    /// <summary>
    /// <c>Class objc_getRequiredClass(const char *name);</c>
    /// <para>Returns the class definition of a specified class.</para>
    /// </summary>
    /// <param name="name">The name of the class to look up.</param>
    /// <returns>The class object for <paramref name="name"/>.</returns>
    /// <remarks>
    /// <para>If the class is not registered, the runtime aborts the process.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_getrequiredclass(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCClass objc_getRequiredClass(nint name);

    /// <summary>
    /// <c>Class objc_getMetaClass(const char *name);</c>
    /// <para>Returns the metaclass definition of a specified class.</para>
    /// </summary>
    /// <param name="name">The name of the class whose metaclass you want to obtain.</param>
    /// <returns>The metaclass object for <paramref name="name"/>, or <c>Nil</c> if the class is not registered.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_getmetaclass(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCClass objc_getMetaClass(nint name);

    #endregion

    #region Instantiating Classes

    /// <summary>
    /// <c>id class_createInstance(Class cls, size_t extraBytes);</c>
    /// <para>Creates an instance of a class, allocating memory for the class in the default malloc memory zone.</para>
    /// </summary>
    /// <param name="cls">The class that you want to allocate an instance of.</param>
    /// <param name="extraBytes">The number of extra bytes to allocate, in addition to the instance variables of the class.</param>
    /// <returns>An instance of the class <paramref name="cls"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_createinstance(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCId class_createInstance(ObjCClass cls, nuint extraBytes);

    #endregion

    #region Working with Instances

    /// <summary>
    /// <c>void *object_getIndexedIvars(id obj);</c>
    /// <para>Returns a pointer to any extra bytes allocated with an instance given object.</para>
    /// </summary>
    /// <param name="obj">An object.</param>
    /// <returns>A pointer to any extra bytes allocated with <paramref name="obj"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/object_getindexedivars(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint object_getIndexedIvars(ObjCId obj);

    /// <summary>
    /// <c>id object_getIvar(id obj, Ivar ivar);</c>
    /// <para>Reads the value of an instance variable in an object.</para>
    /// </summary>
    /// <param name="obj">The object containing the instance variable whose value you want to read.</param>
    /// <param name="ivar">The Ivar structure describing the instance variable whose value you want to read.</param>
    /// <returns>The value of the instance variable specified by <paramref name="ivar"/>, or <c>nil</c> if <paramref name="obj"/> is <c>nil</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/object_getivar(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCId object_getIvar(ObjCId obj, ObjCIvar ivar);

    /// <summary>
    /// <c>void object_setIvar(id obj, Ivar ivar, id value);</c>
    /// <para>Sets the value of an instance variable in an object.</para>
    /// </summary>
    /// <param name="obj">The object containing the instance variable whose value you want to set.</param>
    /// <param name="ivar">The Ivar structure describing the instance variable whose value you want to set.</param>
    /// <param name="value">The new value for the instance variable.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/object_setivar(_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void object_setIvar(ObjCId obj, ObjCIvar ivar, ObjCId value);

    /// <summary>
    /// <c>const char *object_getClassName(id obj);</c>
    /// <para>Returns the class name of a given object.</para>
    /// </summary>
    /// <param name="obj">An object.</param>
    /// <returns>The name of the class of <paramref name="obj"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/object_getclassname(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint object_getClassName(ObjCId obj);

    /// <summary>
    /// <c>Class object_getClass(id obj);</c>
    /// <para>Returns the class of an object.</para>
    /// </summary>
    /// <param name="obj">The object you want to inspect.</param>
    /// <returns>The class of <paramref name="obj"/>, or <c>Nil</c> if <paramref name="obj"/> is <c>nil</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/object_getclass(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCClass object_getClass(ObjCId obj);

    /// <summary>
    /// <c>Class object_setClass(id obj, Class cls);</c>
    /// <para>Sets the class of an object.</para>
    /// </summary>
    /// <param name="obj">The object to modify.</param>
    /// <param name="cls">The new class for <paramref name="obj"/>.</param>
    /// <returns>The previous class of <paramref name="obj"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/object_setclass(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCClass object_setClass(ObjCId obj, ObjCClass cls);

    #endregion

    #region Working with Instance Variables

    /// <summary>
    /// <c>const char *ivar_getName(Ivar v);</c>
    /// <para>Returns the name of an instance variable.</para>
    /// </summary>
    /// <param name="v">An instance variable.</param>
    /// <returns>The name of <paramref name="v"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/ivar_getname(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint ivar_getName(ObjCIvar v);

    /// <summary>
    /// <c>const char *ivar_getTypeEncoding(Ivar v);</c>
    /// <para>Returns the type string of an instance variable.</para>
    /// </summary>
    /// <param name="v">An instance variable.</param>
    /// <returns>The type encoding of <paramref name="v"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/ivar_gettypeencoding(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint ivar_getTypeEncoding(ObjCIvar v);

    /// <summary>
    /// <c>ptrdiff_t ivar_getOffset(Ivar v);</c>
    /// <para>Returns the offset of an instance variable.</para>
    /// </summary>
    /// <param name="v">An instance variable.</param>
    /// <returns>The offset of <paramref name="v"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/ivar_getoffset(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint ivar_getOffset(ObjCIvar v);

    #endregion

    #region Using Objective-C Language Features

    /// <summary>
    /// <c>void objc_enumerationMutation(id obj);</c>
    /// <para>Inserted by the compiler when a mutation is detected during a foreach iteration.</para>
    /// </summary>
    /// <param name="obj">The object being enumerated when the mutation occurred.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_enumerationmutation(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void objc_enumerationMutation(ObjCId obj);

    /// <summary>
    /// <c>void objc_setEnumerationMutationHandler(void (*handler)(id));</c>
    /// <para>Sets the current mutation handler.</para>
    /// </summary>
    /// <param name="handler">A function pointer to the new mutation handler, or <c>NULL</c> to restore the default handler.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_setenumerationmutationhandler(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void objc_setEnumerationMutationHandler(nint handler);

    /// <summary>
    /// <c>IMP imp_implementationWithBlock(id block);</c>
    /// <para>Creates a pointer to a function that calls the specified block when the method is called.</para>
    /// </summary>
    /// <param name="block">The block that implements the method.</param>
    /// <returns>An <c>IMP</c> that calls <paramref name="block"/> when invoked.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/imp_implementationwithblock(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCImp imp_implementationWithBlock(ObjCId block);

    /// <summary>
    /// <c>id imp_getBlock(IMP anImp);</c>
    /// <para>Returns the block associated with an <c>IMP</c> that was created using <c>imp_implementationWithBlock</c>.</para>
    /// </summary>
    /// <param name="anImp">An <c>IMP</c> created by <c>imp_implementationWithBlock</c>.</param>
    /// <returns>The block associated with <paramref name="anImp"/>, or <c>NULL</c> if it was not created by <c>imp_implementationWithBlock</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/imp_getblock(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCId imp_getBlock(ObjCImp anImp);

    /// <summary>
    /// <c>BOOL imp_removeBlock(IMP anImp);</c>
    /// <para>Disassociates a block from an <c>IMP</c> that was created using <c>imp_implementationWithBlock</c>, and releases the copy of the block that was created.</para>
    /// </summary>
    /// <param name="anImp">An <c>IMP</c> created by <c>imp_implementationWithBlock</c>.</param>
    /// <returns><see cref="ObjCBool.YES"/> if the block was removed; otherwise, <see cref="ObjCBool.NO"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/imp_removeblock(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool imp_removeBlock(ObjCImp anImp);

    /// <summary>
    /// <c>id objc_loadWeak(id *location);</c>
    /// <para>Loads the object referenced by a weak pointer and returns it.</para>
    /// </summary>
    /// <param name="location">The address of a <c>__weak</c> variable.</param>
    /// <returns>The object referenced by <paramref name="location"/>, or <c>nil</c> if the weak pointer is <c>nil</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_loadweak(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCId objc_loadWeak(nint location);

    /// <summary>
    /// <c>id objc_storeWeak(id *location, id obj);</c>
    /// <para>Stores a new value in a <c>__weak</c> variable.</para>
    /// </summary>
    /// <param name="location">The address of a <c>__weak</c> variable.</param>
    /// <param name="obj">The object to store.</param>
    /// <returns>The previous value of <paramref name="location"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_storeweak(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCId objc_storeWeak(nint location, ObjCId obj);

    #endregion

    #region Working with Libraries

    /// <summary>
    /// <c>const char **objc_copyImageNames(unsigned int *outCount);</c>
    /// <para>Returns the names of all the loaded Objective-C frameworks and dynamic libraries.</para>
    /// </summary>
    /// <param name="outCount">On return, contains the number of names in the returned array.</param>
    /// <returns>An array of C strings followed by a <c>NULL</c> terminator. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_copyimagenames(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint objc_copyImageNames(out uint outCount);

    /// <summary>
    /// <c>const char *class_getImageName(Class cls);</c>
    /// <para>Returns the name of the dynamic library a class originated from.</para>
    /// </summary>
    /// <param name="cls">The class you want to inspect.</param>
    /// <returns>A C string containing the name of the library, or <c>NULL</c> if the class is not in a dynamic library.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/class_getimagename(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint class_getImageName(ObjCClass cls);

    /// <summary>
    /// <c>const char **objc_copyClassNamesForImage(const char *image, unsigned int *outCount);</c>
    /// <para>Returns the names of all the classes within a specified library or framework.</para>
    /// </summary>
    /// <param name="image">The library or framework to inspect.</param>
    /// <param name="outCount">On return, contains the number of names in the returned array.</param>
    /// <returns>An array of C strings followed by a <c>NULL</c> terminator. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_copyclassnamesforimage(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint objc_copyClassNamesForImage(nint image, out uint outCount);

    #endregion

    #region Sending Messages
    
    private static readonly Lazy<nint> _objcLibrary = new(() =>
    {
        var libraryHandle = NativeLibrary.Load(Library);
        AppDomain.CurrentDomain.ProcessExit += (_, _) => NativeLibrary.Free(libraryHandle);
        return libraryHandle;
    });

    private static nint GetObjCExport(string name) => NativeLibrary.GetExport(_objcLibrary.Value, name);

    private static readonly Lazy<nint> _objc_msgSend = new(() => GetObjCExport("objc_msgSend"));
    private static readonly Lazy<nint> _objc_msgSend_fpret = new(() => GetObjCExport("objc_msgSend_fpret"));
    private static readonly Lazy<nint> _objc_msgSend_stret = new(() => GetObjCExport("objc_msgSend_stret"));
    private static readonly Lazy<nint> _objc_msgSendSuper = new(() => GetObjCExport("objc_msgSendSuper"));
    private static readonly Lazy<nint> _objc_msgSendSuper_stret = new(() => GetObjCExport("objc_msgSendSuper_stret"));

    #region objc_msgSend

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend(
        ObjCId self, ObjCSel op)
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, void>) _objc_msgSend.Value;
        func(self, op);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<TResult>(
        ObjCId self, ObjCSel op)
        where TResult : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, TResult>) _objc_msgSend.Value;
        return func(self, op);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1>(
        ObjCId self, ObjCSel op, T1 arg1)
        where T1 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, void>) _objc_msgSend.Value;
        func(self, op, arg1);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, TResult>(
        ObjCId self, ObjCSel op, T1 arg1)
        where TResult : unmanaged
        where T1 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2)
        where T1 : unmanaged
        where T2 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5, T6>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, T6, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5, T6, T7>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, T6, T7, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, T15, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15,
        TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, T15, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14,
            arg15);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
        where T16 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, T15, T16, void>) _objc_msgSend.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15,
            arg16);
    }

    /// <summary>
    /// <c>void objc_msgSend(id self, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/>.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16,
        TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
        where T16 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, T15, T16, TResult>) _objc_msgSend.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14,
            arg15, arg16);
    }

    #endregion

    #region objc_msgSend_fpret

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret(
        ObjCId self, ObjCSel op)
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, void>) _objc_msgSend_fpret.Value;
        func(self, op);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<TResult>(
        ObjCId self, ObjCSel op)
        where TResult : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1>(
        ObjCId self, ObjCSel op, T1 arg1)
        where T1 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, TResult>(
        ObjCId self, ObjCSel op, T1 arg1)
        where TResult : unmanaged
        where T1 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2)
        where T1 : unmanaged
        where T2 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5, T6>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14,
        TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, T15, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15,
        TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, T15, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14,
            arg15);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
        where T16 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, T15, T16, void>) _objc_msgSend_fpret.Value;
        func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15,
            arg16);
    }

    /// <summary>
    /// <c>void objc_msgSend_fpret(id self, SEL op, ...);</c>
    /// <para>Sends a message with a floating-point return value to an instance of a class.</para>
    /// </summary>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) floating-point results are returned through <c>objc_msgSend</c>, so prefer the portable <c>TResult</c> overloads of <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_fpret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_fpret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15,
        T16, TResult>(
        ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
        where T16 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            T13, T14, T15, T16, TResult>) _objc_msgSend_fpret.Value;
        return func(self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14,
            arg15, arg16);
    }

    #endregion

    #region objc_msgSend_stret

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret(
        nint stretAddr, ObjCId self, ObjCSel op)
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<TResult>(
        nint stretAddr, ObjCId self, ObjCSel op)
        where TResult : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1)
        where T1 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1)
        where TResult : unmanaged
        where T1 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2)
        where T1 : unmanaged
        where T2 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5, T6>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, T6, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10,
            TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12,
            arg13);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13,
            arg14);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14,
        TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12,
            arg13, arg14);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, T15, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13,
            arg14, arg15);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15,
        TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, T15, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12,
            arg13, arg14, arg15);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
        where T16 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, T15, T16, void>) _objc_msgSend_stret.Value;
        func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13,
            arg14, arg15, arg16);
    }

    /// <summary>
    /// <c>void objc_msgSend_stret(void *stretAddr, id self, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="self">The receiver of the message.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSend</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsend_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSend_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15,
        T16, TResult>(
        nint stretAddr, ObjCId self, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
        where T16 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCId, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, T15, T16, TResult>) _objc_msgSend_stret.Value;
        return func(stretAddr, self, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12,
            arg13, arg14, arg15, arg16);
    }

    #endregion

    #region objc_msgSendSuper

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper(
        nint super, ObjCSel op)
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, void>) _objc_msgSendSuper.Value;
        func(super, op);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<TResult>(
        nint super, ObjCSel op)
        where TResult : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, TResult>) _objc_msgSendSuper.Value;
        return func(super, op);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1>(
        nint super, ObjCSel op, T1 arg1)
        where T1 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, TResult>(
        nint super, ObjCSel op, T1 arg1)
        where TResult : unmanaged
        where T1 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2>(
        nint super, ObjCSel op, T1 arg1, T2 arg2)
        where T1 : unmanaged
        where T2 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5, T6>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5, arg6);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, T6, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5, arg6);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12,
            TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
            void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
            TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
            T14, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14,
        TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
            T14, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
            T14, T15, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15,
        TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
            T14, T15, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13,
            arg14, arg15);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a void return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
        where T16 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
            T14, T15, T16, void>) _objc_msgSendSuper.Value;
        func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14,
            arg15, arg16);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper(struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message and interprets the returned value as <typeparamref name="TResult"/> from the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para><paramref name="super"/> must reference an initialized <c>struct objc_super</c> whose <c>receiver</c> and <c>super_class</c> fields describe the dispatch context.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15,
        T16, TResult>(
        nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9,
        T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
        where T16 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
            T14, T15, T16, TResult>) _objc_msgSendSuper.Value;
        return func(super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13,
            arg14, arg15, arg16);
    }

    #endregion

    #region objc_msgSendSuper_stret

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret(
        nint stretAddr, nint super, ObjCSel op)
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<TResult>(
        nint stretAddr, nint super, ObjCSel op)
        where TResult : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1)
        where T1 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1)
        where TResult : unmanaged
        where T1 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2)
        where T1 : unmanaged
        where T2 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13,
        TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12,
            arg13);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13,
            arg14);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14,
        TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12,
            arg13, arg14);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, T15, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13,
            arg14, arg15);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14,
        T15, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, T15, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12,
            arg13, arg14, arg15);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe void objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14,
        T15, T16>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16)
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
        where T16 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, T15, T16, void>) _objc_msgSendSuper_stret.Value;
        func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13,
            arg14, arg15, arg16);
    }

    /// <summary>
    /// <c>void objc_msgSendSuper_stret(void *stretAddr, struct objc_super *super, SEL op, ...);</c>
    /// <para>Sends a message with a data-structure return value to the superclass of an instance of a class.</para>
    /// </summary>
    /// <param name="stretAddr">The address at which to store the returned structure.</param>
    /// <param name="super">A pointer to an <c>objc_super</c> structure that identifies the receiver and its superclass.</param>
    /// <param name="op">The selector of the method that handles the message.</param>
    /// <returns>The value produced by the message, interpreted as <typeparamref name="TResult"/>.</returns>
    /// <remarks>
    /// <para>This declaration only describes the fixed arguments; the function is variadic, so every generic argument must match the ABI signature that <paramref name="op"/> selects.</para>
    /// <para>The result is written to <paramref name="stretAddr"/>; the function itself returns <c>void</c>.</para>
    /// <para>This symbol is only provided on i386 and x86_64. On arm64 (including Apple silicon) structure results are returned through <c>objc_msgSendSuper</c>.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_msgsendsuper_stret?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    public static unsafe TResult objc_msgSendSuper_stret<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14,
        T15, T16, TResult>(
        nint stretAddr, nint super, ObjCSel op, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7,
        T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16)
        where TResult : unmanaged
        where T1 : unmanaged
        where T2 : unmanaged
        where T3 : unmanaged
        where T4 : unmanaged
        where T5 : unmanaged
        where T6 : unmanaged
        where T7 : unmanaged
        where T8 : unmanaged
        where T9 : unmanaged
        where T10 : unmanaged
        where T11 : unmanaged
        where T12 : unmanaged
        where T13 : unmanaged
        where T14 : unmanaged
        where T15 : unmanaged
        where T16 : unmanaged
    {
        var func = (delegate *unmanaged[Cdecl] <nint, nint, ObjCSel, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11,
            T12, T13, T14, T15, T16, TResult>) _objc_msgSendSuper_stret.Value;
        return func(stretAddr, super, op, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12,
            arg13, arg14, arg15, arg16);
    }

    #endregion

    #endregion

    #region Working with Methods

    /// <summary>
    /// <c>SEL method_getName(Method m);</c>
    /// <para>Returns the name of a method.</para>
    /// </summary>
    /// <param name="m">A method.</param>
    /// <returns>The selector that represents the name of <paramref name="m"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/method_getname(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCSel method_getName(ObjCMethod m);

    /// <summary>
    /// <c>IMP method_getImplementation(Method m);</c>
    /// <para>Returns the implementation of a method.</para>
    /// </summary>
    /// <param name="m">A method.</param>
    /// <returns>The implementation of <paramref name="m"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/method_getimplementation(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCImp method_getImplementation(ObjCMethod m);

    /// <summary>
    /// <c>const char *method_getTypeEncoding(Method m);</c>
    /// <para>Returns a string describing a method's parameter and return types.</para>
    /// </summary>
    /// <param name="m">A method.</param>
    /// <returns>The type encoding of <paramref name="m"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/method_gettypeencoding(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint method_getTypeEncoding(ObjCMethod m);

    /// <summary>
    /// <c>char *method_copyReturnType(Method m);</c>
    /// <para>Returns a string describing a method's return type.</para>
    /// </summary>
    /// <param name="m">A method.</param>
    /// <returns>A C string describing the return type of <paramref name="m"/>. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/method_copyreturntype(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint method_copyReturnType(ObjCMethod m);

    /// <summary>
    /// <c>char *method_copyArgumentType(Method m, unsigned int index);</c>
    /// <para>Returns a string describing a single parameter type of a method.</para>
    /// </summary>
    /// <param name="m">A method.</param>
    /// <param name="index">The index of the parameter to inspect.</param>
    /// <returns>A C string describing the parameter type. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/method_copyargumenttype(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint method_copyArgumentType(ObjCMethod m, uint index);

    /// <summary>
    /// <c>void method_getReturnType(Method m, char *dst, size_t dst_len);</c>
    /// <para>Returns by reference a string describing a method's return type.</para>
    /// </summary>
    /// <param name="m">A method.</param>
    /// <param name="dst">A buffer to receive the return type string.</param>
    /// <param name="dstLen">The length of <paramref name="dst"/>.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/method_getreturntype(_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void method_getReturnType(ObjCMethod m, nint dst, nuint dstLen);

    /// <summary>
    /// <c>unsigned int method_getNumberOfArguments(Method m);</c>
    /// <para>Returns the number of arguments accepted by a method.</para>
    /// </summary>
    /// <param name="m">A method.</param>
    /// <returns>The number of arguments accepted by <paramref name="m"/>, including <c>self</c> and <c>_cmd</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/method_getnumberofarguments(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial uint method_getNumberOfArguments(ObjCMethod m);

    /// <summary>
    /// <c>void method_getArgumentType(Method m, unsigned int index, char *dst, size_t dst_len);</c>
    /// <para>Returns by reference a string describing a single parameter type of a method.</para>
    /// </summary>
    /// <param name="m">A method.</param>
    /// <param name="index">The index of the parameter to inspect.</param>
    /// <param name="dst">A buffer to receive the argument type string.</param>
    /// <param name="dstLen">The length of <paramref name="dst"/>.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/method_getargumenttype(_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void method_getArgumentType(ObjCMethod m, uint index, nint dst, nuint dstLen);

    /// <summary>
    /// <c>struct objc_method_description *method_getDescription(Method m);</c>
    /// <para>Returns a method description structure for a specified method.</para>
    /// </summary>
    /// <param name="m">A method.</param>
    /// <returns>A pointer to a method description structure for <paramref name="m"/>.</returns>
    /// <remarks>
    /// <para>Deprecated: use <c>method_getName</c> and <c>method_getTypeEncoding</c> instead.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/method_getdescription(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [Obsolete("Use method_getName and method_getTypeEncoding.")]
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint method_getDescription(ObjCMethod m);

    /// <summary>
    /// <c>IMP method_setImplementation(Method m, IMP imp);</c>
    /// <para>Sets the implementation of a method.</para>
    /// </summary>
    /// <param name="m">The method for which to set an implementation.</param>
    /// <param name="imp">The implementation to set.</param>
    /// <returns>The previous implementation of <paramref name="m"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/method_setimplementation(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCImp method_setImplementation(ObjCMethod m, ObjCImp imp);

    /// <summary>
    /// <c>void method_exchangeImplementations(Method m1, Method m2);</c>
    /// <para>Exchanges the implementations of two methods.</para>
    /// </summary>
    /// <param name="m1">A method.</param>
    /// <param name="m2">Another method.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/method_exchangeimplementations(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void method_exchangeImplementations(ObjCMethod m1, ObjCMethod m2);

    #endregion

    #region Working with Properties

    /// <summary>
    /// <c>const char *property_getName(objc_property_t property);</c>
    /// <para>Returns the name of a property.</para>
    /// </summary>
    /// <param name="property">A property.</param>
    /// <returns>The name of <paramref name="property"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/property_getname(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint property_getName(ObjCProperty property);

    /// <summary>
    /// <c>const char *property_getAttributes(objc_property_t property);</c>
    /// <para>Returns the attribute string of a property.</para>
    /// </summary>
    /// <param name="property">A property.</param>
    /// <returns>The attribute string of <paramref name="property"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/property_getattributes(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint property_getAttributes(ObjCProperty property);

    /// <summary>
    /// <c>char *property_copyAttributeValue(objc_property_t property, const char *attributeName);</c>
    /// <para>Returns the value of a property attribute given the attribute name.</para>
    /// </summary>
    /// <param name="property">A property.</param>
    /// <param name="attributeName">The name of the attribute whose value you want to obtain.</param>
    /// <returns>The value of the attribute, or <c>NULL</c> if the attribute is not present. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/property_copyattributevalue(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint property_copyAttributeValue(ObjCProperty property, nint attributeName);

    /// <summary>
    /// <c>objc_property_attribute_t *property_copyAttributeList(objc_property_t property, unsigned int *outCount);</c>
    /// <para>Returns an array of property attributes for a given property.</para>
    /// </summary>
    /// <param name="property">A property.</param>
    /// <param name="outCount">On return, contains the number of attributes in the returned array.</param>
    /// <returns>An array of <c>objc_property_attribute_t</c> structures followed by a <c>NULL</c> terminator. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/property_copyattributelist(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint property_copyAttributeList(ObjCProperty property, out uint outCount);

    #endregion

    #region Working with Protocols

    /// <summary>
    /// <c>Protocol *objc_getProtocol(const char *name);</c>
    /// <para>Returns a specified protocol.</para>
    /// </summary>
    /// <param name="name">The name of a protocol.</param>
    /// <returns>The protocol named <paramref name="name"/>, or <c>NULL</c> if no protocol by that name is currently registered.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_getprotocol(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCProtocol objc_getProtocol(nint name);

    /// <summary>
    /// <c>Protocol **objc_copyProtocolList(unsigned int *outCount);</c>
    /// <para>Returns an array of all the protocols known to the runtime.</para>
    /// </summary>
    /// <param name="outCount">On return, contains the number of protocols in the returned array.</param>
    /// <returns>An array of <c>Protocol</c> pointers followed by a <c>NULL</c> terminator. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_copyprotocollist(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint objc_copyProtocolList(out uint outCount);

    /// <summary>
    /// <c>Protocol *objc_allocateProtocol(const char *name);</c>
    /// <para>Creates a new protocol instance.</para>
    /// </summary>
    /// <param name="name">The name of the protocol to create.</param>
    /// <returns>A new protocol, or <c>NULL</c> if a protocol with that name already exists.</returns>
    /// <remarks>
    /// <para>You must call <c>objc_registerProtocol</c> before using the protocol.</para>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_allocateprotocol(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCProtocol objc_allocateProtocol(nint name);

    /// <summary>
    /// <c>void objc_registerProtocol(Protocol *proto);</c>
    /// <para>Registers a newly created protocol with the Objective-C runtime.</para>
    /// </summary>
    /// <param name="proto">The protocol to register.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/objc_registerprotocol(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void objc_registerProtocol(ObjCProtocol proto);

    /// <summary>
    /// <c>void protocol_addMethodDescription(Protocol *proto, SEL name, const char *types, BOOL isRequiredMethod, BOOL isInstanceMethod);</c>
    /// <para>Adds a method to a protocol.</para>
    /// </summary>
    /// <param name="proto">The protocol to modify.</param>
    /// <param name="name">The selector of the method to add.</param>
    /// <param name="types">The type encoding of the method.</param>
    /// <param name="isRequiredMethod"><see cref="ObjCBool.YES"/> if the method is required; <see cref="ObjCBool.NO"/> if it is optional.</param>
    /// <param name="isInstanceMethod"><see cref="ObjCBool.YES"/> if the method is an instance method; <see cref="ObjCBool.NO"/> if it is a class method.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/protocol_addmethoddescription(_:_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void protocol_addMethodDescription(
        ObjCProtocol proto, ObjCSel name, nint types, ObjCBool isRequiredMethod, ObjCBool isInstanceMethod);

    /// <summary>
    /// <c>void protocol_addProtocol(Protocol *proto, Protocol *addition);</c>
    /// <para>Adds a registered protocol to another protocol that is under construction.</para>
    /// </summary>
    /// <param name="proto">The protocol under construction.</param>
    /// <param name="addition">The protocol to add.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/protocol_addprotocol(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void protocol_addProtocol(ObjCProtocol proto, ObjCProtocol addition);

    /// <summary>
    /// <c>void protocol_addProperty(Protocol *proto, const char *name, const objc_property_attribute_t *attributes, unsigned int attributeCount, BOOL isRequiredProperty, BOOL isInstanceProperty);</c>
    /// <para>Adds a property to a protocol that is under construction.</para>
    /// </summary>
    /// <param name="proto">The protocol under construction.</param>
    /// <param name="name">The name of the property.</param>
    /// <param name="attributes">An array of property attributes.</param>
    /// <param name="attributeCount">The number of attributes in <paramref name="attributes"/>.</param>
    /// <param name="isRequiredProperty"><see cref="ObjCBool.YES"/> if the property is required; <see cref="ObjCBool.NO"/> if it is optional.</param>
    /// <param name="isInstanceProperty"><see cref="ObjCBool.YES"/> if the property is an instance property; <see cref="ObjCBool.NO"/> if it is a class property.</param>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/protocol_addproperty(_:_:_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void protocol_addProperty(
        ObjCProtocol proto, nint name, nint attributes, uint attributeCount,
        ObjCBool isRequiredProperty, ObjCBool isInstanceProperty);

    /// <summary>
    /// <c>const char *protocol_getName(Protocol *proto);</c>
    /// <para>Returns the name of a protocol.</para>
    /// </summary>
    /// <param name="proto">A protocol.</param>
    /// <returns>The name of <paramref name="proto"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/protocol_getname(_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint protocol_getName(ObjCProtocol proto);

    /// <summary>
    /// <c>BOOL protocol_isEqual(Protocol *proto, Protocol *other);</c>
    /// <para>Returns a Boolean value that indicates whether two protocols are equal.</para>
    /// </summary>
    /// <param name="proto">A protocol.</param>
    /// <param name="other">Another protocol.</param>
    /// <returns><see cref="ObjCBool.YES"/> if <paramref name="proto"/> and <paramref name="other"/> are equal; otherwise, <see cref="ObjCBool.NO"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/protocol_isequal(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool protocol_isEqual(ObjCProtocol proto, ObjCProtocol other);

    /// <summary>
    /// <c>struct objc_method_description *protocol_copyMethodDescriptionList(Protocol *proto, BOOL isRequiredMethod, BOOL isInstanceMethod, unsigned int *outCount);</c>
    /// <para>Returns an array of method descriptions of methods meeting a given specification for a given protocol.</para>
    /// </summary>
    /// <param name="proto">A protocol.</param>
    /// <param name="isRequiredMethod"><see cref="ObjCBool.YES"/> to include required methods; <see cref="ObjCBool.NO"/> to include optional methods.</param>
    /// <param name="isInstanceMethod"><see cref="ObjCBool.YES"/> to include instance methods; <see cref="ObjCBool.NO"/> to include class methods.</param>
    /// <param name="outCount">On return, contains the number of method descriptions in the returned array.</param>
    /// <returns>An array of method descriptions followed by a <c>NULL</c> terminator. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/protocol_copymethoddescriptionlist(_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint protocol_copyMethodDescriptionList(
        ObjCProtocol proto, ObjCBool isRequiredMethod, ObjCBool isInstanceMethod, out uint outCount);

    /// <summary>
    /// <c>struct objc_method_description protocol_getMethodDescription(Protocol *proto, SEL aSel, BOOL isRequiredMethod, BOOL isInstanceMethod);</c>
    /// <para>Returns a method description structure for a specified method of a given protocol.</para>
    /// </summary>
    /// <param name="proto">A protocol.</param>
    /// <param name="aSel">A selector.</param>
    /// <param name="isRequiredMethod"><see cref="ObjCBool.YES"/> to search required methods; <see cref="ObjCBool.NO"/> to search optional methods.</param>
    /// <param name="isInstanceMethod"><see cref="ObjCBool.YES"/> to search instance methods; <see cref="ObjCBool.NO"/> to search class methods.</param>
    /// <returns>An <c>objc_method_description</c> structure that describes the method, or a structure with <c>NULL</c> fields if not found.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/protocol_getmethoddescription(_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCMethodDescription protocol_getMethodDescription(
        ObjCProtocol proto, ObjCSel aSel, ObjCBool isRequiredMethod, ObjCBool isInstanceMethod);

    /// <summary>
    /// <c>objc_property_t *protocol_copyPropertyList(Protocol *proto, unsigned int *outCount);</c>
    /// <para>Returns an array of the properties declared by a protocol.</para>
    /// </summary>
    /// <param name="proto">A protocol.</param>
    /// <param name="outCount">On return, contains the number of properties in the returned array.</param>
    /// <returns>An array of <c>objc_property_t</c> pointers followed by a <c>NULL</c> terminator. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/protocol_copypropertylist(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint protocol_copyPropertyList(ObjCProtocol proto, out uint outCount);

    /// <summary>
    /// <c>objc_property_t protocol_getProperty(Protocol *proto, const char *name, BOOL isRequiredProperty, BOOL isInstanceProperty);</c>
    /// <para>Returns the specified property of a given protocol.</para>
    /// </summary>
    /// <param name="proto">A protocol.</param>
    /// <param name="name">The name of the property to obtain.</param>
    /// <param name="isRequiredProperty"><see cref="ObjCBool.YES"/> to search required properties; <see cref="ObjCBool.NO"/> to search optional properties.</param>
    /// <param name="isInstanceProperty"><see cref="ObjCBool.YES"/> to search instance properties; <see cref="ObjCBool.NO"/> to search class properties.</param>
    /// <returns>The property, or <c>NULL</c> if not found.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/protocol_getproperty(_:_:_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCProperty protocol_getProperty(
        ObjCProtocol proto, nint name, ObjCBool isRequiredProperty, ObjCBool isInstanceProperty);

    /// <summary>
    /// <c>Protocol **protocol_copyProtocolList(Protocol *proto, unsigned int *outCount);</c>
    /// <para>Returns an array of the protocols adopted by a protocol.</para>
    /// </summary>
    /// <param name="proto">A protocol.</param>
    /// <param name="outCount">On return, contains the number of protocols in the returned array.</param>
    /// <returns>An array of <c>Protocol</c> pointers followed by a <c>NULL</c> terminator. Free it with <c>free()</c>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/protocol_copyprotocollist(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint protocol_copyProtocolList(ObjCProtocol proto, out uint outCount);

    /// <summary>
    /// <c>BOOL protocol_conformsToProtocol(Protocol *proto, Protocol *other);</c>
    /// <para>Returns a Boolean value that indicates whether one protocol conforms to another protocol.</para>
    /// </summary>
    /// <param name="proto">A protocol.</param>
    /// <param name="other">Another protocol.</param>
    /// <returns><see cref="ObjCBool.YES"/> if <paramref name="proto"/> conforms to <paramref name="other"/>; otherwise, <see cref="ObjCBool.NO"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/protocol_conformstoprotocol(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool protocol_conformsToProtocol(ObjCProtocol proto, ObjCProtocol other);

    #endregion

    #region Working with Selectors

    /// <summary>
    /// <c>BOOL sel_isEqual(SEL lhs, SEL rhs);</c>
    /// <para>Returns a Boolean value that indicates whether two selectors are equal.</para>
    /// </summary>
    /// <param name="lhs">The selector to compare with <paramref name="rhs"/>.</param>
    /// <param name="rhs">The selector to compare with <paramref name="lhs"/>.</param>
    /// <returns><see cref="ObjCBool.YES"/> if <paramref name="lhs"/> and <paramref name="rhs"/> are equal; otherwise, <see cref="ObjCBool.NO"/>.</returns>
    /// <remarks>
    /// <see href="https://developer.apple.com/documentation/objectivec/sel_isequal(_:_:)?language=objc">Apple Developer Documentation</see>
    /// </remarks>
    [LibraryImport(Library)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial ObjCBool sel_isEqual(ObjCSel lhs, ObjCSel rhs);

    #endregion
}
