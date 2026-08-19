using System;

namespace BSPAccess
{
	[Flags]
	public enum FtdiModemStatusWord : uint
	{
		None = 0u,
		CTS = 0x10u,
		DSR = 0x20u,
		RI = 0x40u,
		DCD = 0x80u,
		OverrunError = 0x200u,
		ParityError = 0x400u,
		FramingError = 0x800u,
		BreakInterrupt = 0x1000u,
		Unknown = 0x2000u,
		Unknown2 = 0x4000u
	}
}
