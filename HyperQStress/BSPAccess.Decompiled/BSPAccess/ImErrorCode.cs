using System;

namespace BSPAccess
{
	[Flags]
	public enum ImErrorCode : ushort
	{
		None = 0,
		NoImSamCommunication = 1,
		ImWatchdogExpired = 2,
		PcReceiveBufferOverflow = 4,
		SamReceiveBufferOverflow = 8,
		EcgReceiveBufferOverflow = 0x10,
		EcgPacketSynchronizationError = 0x20,
		EcgRxTxCounterMismatch = 0x40,
		SamResponseTimeout = 0x80
	}
}
