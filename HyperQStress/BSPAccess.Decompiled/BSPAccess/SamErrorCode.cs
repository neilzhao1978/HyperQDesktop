using System;

namespace BSPAccess
{
	[Flags]
	public enum SamErrorCode : ushort
	{
		None = 0,
		AdcFault = 1,
		AdcBufferOverflow = 2,
		ImReceiveBufferOverflow = 4,
		LeadCheckFault = 8,
		PacemakerFault = 0x10
	}
}
