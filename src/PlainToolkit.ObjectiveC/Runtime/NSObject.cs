using System.Runtime.InteropServices;
using PlainToolkit.ObjectiveC.Native;

namespace PlainToolkit.ObjectiveC.Runtime;

[StructLayout(LayoutKind.Sequential)]
public class NSObject : IDisposable
{
    
    
    protected virtual void Dispose(bool disposing)
    {
        
    }

    ~NSObject()
    {
        Dispose(false);
    }
    
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}