using MnxDisk.Fat;

namespace DiskPlugin;

internal static class DiskFormat {
    internal static readonly PluginFormat Description = new PluginFormat(
        "disk.floppy", "Floppy FAT filesystem", MnxPluginRelease.Version, "3.1.0", "3.1.999.65535",
        [".ima", ".flp", ".vfd", ".dsk"],
        [new PluginFormatVersion("1.0", "55AA", NativeExports.AllActions, MagicFlags.ExplicitRange, 510, 2)], "1.0");
    internal static Stream Open(Stream container, bool writable, Action check) {
        check();
        return new DiskStream(container);
        }
    internal static void Create(Stream container, string path, Action check) {
        container.SetLength(1440 * 1024);
        FatVolume.Format(container, 0, container.Length, check, "MNX FLOPPY", 12);
        }
    }

/// <summary>Leaves the host-owned container open when a disk view is disposed.</summary>
internal sealed class DiskStream : Stream {
    private readonly Stream _file;
    internal DiskStream(Stream file) { _file = file; }
    public override bool CanRead => _file.CanRead;
    public override bool CanWrite => _file.CanWrite;
    public override bool CanSeek => true;
    public override long Length => _file.Length;
    public override long Position { get => _file.Position; set => _file.Position = value; }
    public override int Read(byte[] buffer, int offset, int count) => _file.Read(buffer, offset, count);
    public override int Read(Span<byte> buffer) => _file.Read(buffer);
    public override void Write(byte[] buffer, int offset, int count) => _file.Write(buffer, offset, count);
    public override void Write(ReadOnlySpan<byte> buffer) => _file.Write(buffer);
    public override long Seek(long offset, SeekOrigin origin) => _file.Seek(offset, origin);
    public override void Flush() => _file.Flush();
    public override void SetLength(long value) => throw new NotSupportedException();
    }
