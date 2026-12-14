# Floppy FAT filesystem provider

Independent MNX archive plugin **1.0.0**, native ABI 1, host releases
**3.0.0–3.0.999**. `ext.format.disk.floppy.mnxp` opens sector-addressed floppy
images and exposes their actual FAT files and folders. It supports open,
browse, bounded in-memory read, seekable entry streams, extraction, creation,
add, replace, and recursive remove. No raw partition placeholder is substituted
for a filesystem.

The descriptor recognizes `.ima`, `.flp`, `.vfd`, and `.dsk`; `.img` is handled by the QCOW2/RAW provider when installed with a
boot-sector signature at byte 510. These suffixes are ambiguous: this provider
supports **raw sector images containing standard FAT12/16/32**, including
common PC 160/180/320/360/720 KiB and 1.2/1.44/2.88 MiB geometries when their
BPB is valid. It does not support flux/track dumps, Amstrad DSK containers,
compressed IMZ, FATX, exFAT, Amiga, or Macintosh filesystems. A non-FAT image
is rejected rather than shown as an opaque member. The boot signature alone
is only a candidate match; opening validates the filesystem.

New images are unpartitioned **1.44 MiB FAT12** data floppies. The public archive
ABI has no disk-capacity option. The internal formatter also supports FAT16
and FAT32 and alternate capacities; creation does not install bootloader code.
Existing raw FAT volumes larger than floppy media also work within the shared
core limits. MBR (including logical partitions) and GPT images expose supported
volumes under `partitionN`; unsupported partitions remain byte-for-byte intact
but their contents are not exposed. See [the FAT core contract](Fat/README.md).

All filesystem logic is internal C#. Editing copies the existing physical image
to a private staging file next to it, updates FAT/directory/data allocations in
that copy, validates the resulting catalogue, and then atomically replaces the
target. Cancellation, source errors, invalid paths, and lack of free clusters
leave the original in place. Existing geometry, unmodified file contents,
partitions, boot sectors, and unrelated directory metadata are preserved.
FAT32 FSInfo allocation hints become unknown after an edit. A replacement keeps
its original directory identity/creation fields and changes its modified time,
archive bit, allocation chain, and size. Staging requires space for the image
copy; it does not resize a full volume.

Reads and previews operate directly through bounded seekable streams. No
mounting, external process, whole-image memory load, or temporary preview
extraction is used. Native entry handles retain the disk session until closed;
cancellation callback pointers are scoped to their current ABI call. Mutations
and extraction use the existing sibling plugin's request/entry/pending-file
infrastructure, adapted to FAT disk operations.

## Contracts and limits

The descriptor and every operational request enforce host/plugin release ranges
in both directions. The host supplies `hostVersion`, `minPluginVersion`, and
`maxPluginVersion`; incompatible requests return an error before mutation.
`describe` is available before negotiation. Checked-in protocol and C header
match the archive ABI, including bounded read and open/read-at/close streams.

FAT limits: 4,194,304 clusters; 32 MiB FAT table; 16 MiB per directory;
250,000 entries; 128 levels; 4,096 path characters; 255 characters per name;
file size at most 4,294,967,295 bytes. FAT mirror disagreements, invalid chains,
cycles, cross-links, inconsistent geometry, and unsafe paths are rejected.
This implementation preserves normal FAT metadata but does not repair broken
filesystems. OEM short names use CP437; VFAT long names preserve UTF-16 and
new names receive unique ASCII 8.3 aliases. Case-only path collisions are
rejected. FAT local timestamps have two-second resolution. GPT uses 512-byte
logical sectors, validates its primary header/table CRC, and preserves existing
backup metadata. Unsupported filesystem partitions are never rewritten.

## Build and validation

```sh
./build.sh
```

Linux output: `../MNX_Builds/ext.format.disk.floppy/linux-x64/ext.format.disk.floppy.mnxp`.
An optional first build-script argument selects the output directory. The only
distributable is the `.mnxp`; no .NET runtime or image/filesystem package is
required. Normal operating-system runtime libraries remain dependencies.

Windows x64 builds use `./build.ps1` in a Windows .NET 10 NativeAOT build
environment. `NativeExtension.targets` uses the sibling project's explicit
x86-64-v3/AVX2 baseline and `.mnxp` naming. Windows builds have not been run.

One consolidated native smoke is available as `python3 tests/smoke.py` after
building both this provider and `ext.format.hdd.qcow2-raw`. It passed native
create/open/add/replace/read/range-read/extract/remove, Unicode nested names,
foreign FAT32 input, mtools interoperability, qemu-img QCOW2 check/conversion,
and byte-identical originals after out-of-space/incompatible-host failures.
It uses only temporary regular files and does not open the desktop or disks.

Format reference: [Microsoft FAT specification](https://www.scs.stanford.edu/~zyedidia/docs/_other/fat.pdf).
License: GPL-3.0-only, matching the reused MNX archive ABI infrastructure.

## Host compatibility and build numbering

This revision targets MNXArchiver **3.1** and `mnx` **1.4** (host contract 3.1). `mnxi` does not load archive modules. Release 1.1.0 uses an automatically incremented fourth version component from `BuildNumber.txt`; the native descriptor reports that exact assembly version. A normal project build or publish reserves a new counter. Set `PluginBuildNumber` explicitly only when reproducing an already reserved release across platforms.
