using System.Runtime.InteropServices;
// ReSharper disable InconsistentNaming
// ReSharper disable ConvertToPrimaryConstructor

namespace PlainToolkit.ObjectiveC.Runtime;

[StructLayout(LayoutKind.Sequential)]
public struct NSInteger
{
    private nint _value;
    
    public NSInteger(nint value) => _value = value;
    
    public static implicit operator nint(NSInteger value) => value._value;
    public static implicit operator NSInteger(nint value) => new(value);
}