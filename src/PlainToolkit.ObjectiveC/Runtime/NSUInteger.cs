using System.Runtime.InteropServices;
// ReSharper disable InconsistentNaming
// ReSharper disable ConvertToPrimaryConstructor

namespace PlainToolkit.ObjectiveC.Runtime;

[StructLayout(LayoutKind.Sequential)]
public struct NSUInteger
{
    private nuint _value;
    
    public NSUInteger(nuint value) => _value = value;
    
    public static implicit operator nuint(NSUInteger value) => value._value;
    public static implicit operator NSUInteger(nuint value) => new(value);
}