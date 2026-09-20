// .NET Framework 4.8 的 BCL 里没有 IsExternalInit，
// 但 C# 9 的 record / init 访问器编译时需要它。补一个内部定义即可。
namespace System.Runtime.CompilerServices;

[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
internal static class IsExternalInit
{
}
