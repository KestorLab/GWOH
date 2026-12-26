using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;


namespace GlibcWrapper;

public static partial class GlibcMethods
{
    public static nint Write(string value)
    {
        ReadOnlySpan<byte> buf = Encoding.UTF8.GetBytes(value);
        return WriteRaw(1, buf, (nuint)buf.Length);
    }

    public static nint WriteStderr(string value)
    {
        ReadOnlySpan<byte> buf = Encoding.UTF8.GetBytes(value);
        return WriteRaw(2, buf, (nuint)buf.Length);
    }
    
   

    public static nint WriteBinary(int fd, int value)
    {
        ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(
            MemoryMarshal.CreateReadOnlySpan(ref value, 1)
        );
        return WriteRaw(fd, bytes, (nuint)bytes.Length);

    }
    
    public static nint Write(int value)
    {
        Span<byte> buf = stackalloc byte[16];
        value.TryFormat(buf, out var written);
        return WriteRaw(1, buf[..written], (nuint)written);
    }
    public static nint Write(int fd, int value)
    {
        Span<byte> buf = stackalloc byte[16];
        value.TryFormat(buf, out var written);
        return WriteRaw(fd, buf[..written], (nuint)written);
    }

    public static nint WriteStderr(int value)
    {
        Span<byte> buf = stackalloc byte[16];
        value.TryFormat(buf, out var written);
        return WriteRaw(2, buf[..written], (nuint)written);
    }
    
    
    
    
    
    /// <summary>
    /// Низкоуровневый вызов функции GLIBC write 
    /// </summary>
    /// <param name="fd">Файловый дескриптор, 1 - STDOUT. 2 - STDERR, 2+ - Открытые с помошью Open</param>
    /// <param name="buf">Указатель на данные в UTF-8 включительно</param>
    /// <param name="len">Длина данных, советую <c>(nuint)(имя массива).Length</c></param>
    /// <returns>Количество точно записанных байтов</returns>
    [LibraryImport("libc", SetLastError = true, EntryPoint = "write")] 
    public static partial nint WriteRaw(int fd, ReadOnlySpan<byte> buf, nuint len );
    [LibraryImport("libc", EntryPoint = "open", SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int Open(string pathname, OpenFlags flags);

    [LibraryImport("libc", EntryPoint = "open", SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int Open(string pathname, OpenFlags flags, uint mode);
    
    [LibraryImport("libc", EntryPoint = "close", SetLastError = true)]
    public static partial int Close(int fd);
    [Experimental("GWOH001")]
    [LibraryImport("libc", EntryPoint = "read", SetLastError = true)]
    public static partial nint Read(int fd,  Span<byte> buf, nuint len);

    // данные дальше
    [Flags]
    public enum OpenFlags : int
    {
        // Modes
        MReadOnly = 0x0000, // O_RDONLY ReadOnly
        MWriteOnly = 0x0001, // O_WRONLY WriteOnly
        MReadWrite = 0x0002, // O_RDWR ReadWrite 
        // Flags
        /// <summary>
        /// Создать файл(требует указания режима)
        /// </summary>
        Create = 0x0040, // O_CREAT Create (mode)
        Exclusive = 0x0080, // O_EXCL Exclusive
        NoCtty = 0x0100, // O_NOCTTY 
        Truncate =  0x0200,// O_TRUNC (удалить содержимое)
        Append = 0x0400, // O_APPEND (писать в конец)
        NonBlock = 0x0800, // O_NONBLOCK 
        Sync = 0x101000, // O_SYNC
        CloseOnExec = 0x80000 // O_CLOEXEC
        
    }
}